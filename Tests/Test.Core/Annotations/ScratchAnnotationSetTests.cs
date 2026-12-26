﻿using System.IO;
using System.Linq;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Annotations;

[TestFixture]
public class ScratchAnnotationSetTests
{
    const double _Precision = 1e-6;

    static Context _Context => Context.Current;
    Model _Model;
    WorkspaceController _WorkspaceController;
    Body _Body;
    Box _Box;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        _Model = Context.InitWithDefault().Document;
        _WorkspaceController = _Context.WorkspaceController;

        _Box = Box.Create(20, 10, 10);
        _Body = TestGeomGenerator.CreateBody(_Box, new Pnt(100, 0, 0));
        _Model.Add(_Body);
        _Model.UndoHandler.Commit();
        Assert.That(_Box.GetBRep(), Is.Not.Null); // Building the shape marks the document as unsaved
        _Model.ResetUnsavedChanges();
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        _Context.EditorState.IsScratchAnnotationSetVisible = true;
    }

    //--------------------------------------------------------------------------------------------------

    EdgeLengthMeasurement _CreateEdgeLength()
    {
        var edge = _Box.GetBRep().Edges().Single(e =>
        {
            var points = e.Vertices().Select(v => v.Pnt()).ToArray();
            return points.Any(p => p.IsEqual(new Pnt(0, 0, 0), _Precision)) && points.Any(p => p.IsEqual(new Pnt(20, 0, 0), _Precision));
        });
        return new EdgeLengthMeasurement(new MeasureReference(_Body, _Box.GetSubshapeReference(edge))) { OffsetDistance = 4 };
    }

    //--------------------------------------------------------------------------------------------------

    AnnotationSet _CreateSavedSet()
    {
        var annotationSet = AnnotationSet.Create();
        _Model.Add(annotationSet);
        _Model.UndoHandler.Commit();
        return annotationSet;
    }

    //--------------------------------------------------------------------------------------------------

    #region Scratch set

    [Test]
    public void IsCreatedOnFirstUse()
    {
        var scratch = _WorkspaceController.ScratchAnnotationSet;
        Assert.That(scratch, Is.Not.Null);
        Assert.That(scratch.IsScratch, Is.True);
        Assert.That(scratch.Layer, Is.Null, "Layers do not apply");
        Assert.That(scratch.Measurements(), Is.Empty);
        Assert.That(_WorkspaceController.ScratchAnnotationSet, Is.SameAs(scratch));
        Assert.That(_Model.Contains(scratch), Is.False, "Never part of the model");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MeasuringDoesNotChangeTheDocument()
    {
        var fileName = TestData.GetTempFilePath("ScratchAnnotationSet_NotSaved.model");
        var undoSteps = _Model.UndoHandler.UndoStack.Count;

        var measurement = _CreateEdgeLength();
        _WorkspaceController.ScratchAnnotationSet.Add(measurement);
        measurement.OffsetDistance = 8;
        measurement.ValueOverride = 30;
        _Model.UndoHandler.Commit();

        Assert.That(_Model.HasUnsavedChanges, Is.False);
        Assert.That(_Model.UndoHandler.HasPendingChanges, Is.False);
        Assert.That(_Model.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps));
        Assert.That(measurement.Evaluate().Value, Is.EqualTo(20).Within(_Precision));

        Assert.That(_Model.SaveToFile(fileName), Is.True);
        var loaded = Model.CreateFromFile(fileName, new SerializationContext());
        Assert.That(loaded.OfType<AnnotationSet>(), Is.Empty);
        Assert.That(File.ReadAllText(fileName), Does.Not.Contain("EdgeLengthMeasurement"));

        File.Delete(fileName);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShowAndHide()
    {
        var scratch = _WorkspaceController.ScratchAnnotationSet;

        AnnotationCommands.ToggleScratchSetVisibility.Execute();
        Assert.That(_Context.EditorState.IsScratchAnnotationSetVisible, Is.False);
        Assert.That(scratch.IsVisible, Is.False);

        AnnotationCommands.ToggleScratchSetVisibility.Execute();
        Assert.That(scratch.IsVisible, Is.True);
        Assert.That(_Model.HasUnsavedChanges, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AddingAMeasurementShowsTheSet()
    {
        var scratch = _WorkspaceController.ScratchAnnotationSet;
        _Context.EditorState.IsScratchAnnotationSetVisible = false;
        Assert.That(scratch.IsVisible, Is.False);

        scratch.Add(_CreateEdgeLength());
        Assert.That(_Context.EditorState.IsScratchAnnotationSetVisible, Is.True);
        Assert.That(scratch.IsVisible, Is.True);

        // Changing or removing a measurement does not show the set again
        _Context.EditorState.IsScratchAnnotationSetVisible = false;
        scratch.Measurements()[0].OffsetDistance = 8;
        scratch.Clear();
        Assert.That(scratch.IsVisible, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void VisibilityIsKeptForTheNextSession()
    {
        _Context.EditorState.IsScratchAnnotationSetVisible = false;

        // The editor state is saved with the local settings
        var serialized = Serializer.Serialize(_Context.EditorState, new SerializationContext());
        var loaded = Serializer.Deserialize<EditorState>(serialized, new SerializationContext());
        Assert.That(loaded.IsScratchAnnotationSetVisible, Is.False);
        loaded.Dispose();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ClearKeepsTheSet()
    {
        var scratch = _WorkspaceController.ScratchAnnotationSet;
        Assert.That(AnnotationCommands.ClearScratchAnnotationSet.CanExecute(), Is.False, "Nothing to clear");
        scratch.Add(_CreateEdgeLength());
        Assert.That(_Body.GetDependents(), Does.Contain(scratch));

        Assert.That(AnnotationCommands.ClearScratchAnnotationSet.CanExecute(), Is.True);
        AnnotationCommands.ClearScratchAnnotationSet.Execute();

        Assert.That(_WorkspaceController.ScratchAnnotationSet, Is.SameAs(scratch));
        Assert.That(scratch.Measurements(), Is.Empty);
        Assert.That(_Body.GetDependents(), Does.Not.Contain(scratch), "A cleared set no longer follows the body");
        Assert.That(AnnotationCommands.ClearScratchAnnotationSet.CanExecute(), Is.False);
        Assert.That(_Model.HasUnsavedChanges, Is.False);
        Assert.That(_Model.UndoHandler.HasPendingChanges, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateSetFromScratchSet()
    {
        var layer = new Layer { Name = "Measures" };
        _Model.Layers.Add(layer);
        _Model.Layers.ActiveLayer = layer;
        _Model.UndoHandler.Commit();
        var undoSteps = _Model.UndoHandler.UndoStack.Count;

        var scratch = _WorkspaceController.ScratchAnnotationSet;
        Assert.That(AnnotationCommands.CreateSetFromScratchSet.CanExecute(), Is.False, "An empty Scratch set is not kept");
        var measurement = _CreateEdgeLength();
        scratch.Add(measurement);
        Assert.That(AnnotationCommands.CreateSetFromScratchSet.CanExecute(), Is.True);

        AnnotationCommands.CreateSetFromScratchSet.Execute();

        var annotationSet = _Model.OfType<AnnotationSet>().Single();
        Assert.That(annotationSet, Is.Not.SameAs(scratch));
        Assert.That(annotationSet.IsScratch, Is.False);
        Assert.That(annotationSet.Name, Is.EqualTo("Annotations_1"));
        Assert.That(annotationSet.Layer, Is.EqualTo(layer));
        Assert.That(annotationSet.Measurements(), Is.EqualTo(new[] { measurement }), "The measurement moved");
        Assert.That(scratch.Measurements(), Is.Empty);
        Assert.That(_WorkspaceController.ScratchAnnotationSet, Is.SameAs(scratch), "The Scratch set is kept, empty");
        Assert.That(_Body.GetDependents(), Does.Contain(annotationSet).And.Not.Contain(scratch));
        Assert.That(_Context.WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { annotationSet }));
        Assert.That(_Model.HasUnsavedChanges, Is.True);
        Assert.That(_Model.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 1), "One undo step");

        // Changes are undoable now
        annotationSet.Measurements()[0].OffsetDistance = 9;
        _Model.UndoHandler.Commit();
        _Model.UndoHandler.DoUndo(1);
        Assert.That(annotationSet.Measurements()[0].OffsetDistance, Is.EqualTo(4));

        _Model.UndoHandler.DoUndo(1);
        Assert.That(_Model.OfType<AnnotationSet>(), Is.Empty);
        Assert.That(scratch.Measurements(), Is.Empty, "The Scratch set is not undone");

        _Model.UndoHandler.DoRedo(1);
        var restored = _Model.OfType<AnnotationSet>().Single();
        Assert.That(restored.Measurements().Single().Evaluate().Value, Is.EqualTo(20).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreatedSetIsSaved()
    {
        var fileName = TestData.GetTempFilePath("ScratchAnnotationSet_CreatedSetIsSaved.model");
        _WorkspaceController.ScratchAnnotationSet.Add(_CreateEdgeLength());
        AnnotationCommands.CreateSetFromScratchSet.Execute();

        Assert.That(_Model.SaveToFile(fileName), Is.True);
        var loaded = Model.CreateFromFile(fileName, new SerializationContext());
        var loadedSet = loaded.OfType<AnnotationSet>().Single();
        Assert.That(loadedSet.IsScratch, Is.False);
        Assert.That(loadedSet.Name, Is.EqualTo("Annotations_1"));
        Assert.That(loadedSet.Measurements().Single().Evaluate().Value, Is.EqualTo(20).Within(_Precision));

        File.Delete(fileName);
    }

    #endregion

    #region Active set

    [Test]
    public void ActiveSetIsTheScratchSetWithoutSelectedSet()
    {
        Assert.That(_WorkspaceController.HasActiveAnnotationSet, Is.True);

        var active = _WorkspaceController.GetActiveAnnotationSet();
        Assert.That(active, Is.SameAs(_WorkspaceController.ScratchAnnotationSet));

        _WorkspaceController.Selection.SelectEntity(_Body);
        Assert.That(_WorkspaceController.GetActiveAnnotationSet(), Is.SameAs(active), "Selecting a body means no set is selected");

        _WorkspaceController.Selection.SelectEntity(active);
        Assert.That(_WorkspaceController.GetActiveAnnotationSet(), Is.SameAs(active));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ActiveSetIsTheOneSelectedSet()
    {
        var annotationSet = _CreateSavedSet();

        _WorkspaceController.Selection.SelectEntity(annotationSet);
        Assert.That(_WorkspaceController.HasActiveAnnotationSet, Is.True);
        Assert.That(_WorkspaceController.GetActiveAnnotationSet(), Is.SameAs(annotationSet));

        _WorkspaceController.Selection.SelectEntities([annotationSet, _Body]);
        Assert.That(_WorkspaceController.GetActiveAnnotationSet(), Is.SameAs(annotationSet));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoActiveSetWithTwoSelectedSets()
    {
        var set1 = _CreateSavedSet();
        var set2 = _CreateSavedSet();

        _WorkspaceController.Selection.SelectEntities([set1, set2]);
        Assert.That(_WorkspaceController.HasActiveAnnotationSet, Is.False);
        Assert.That(_WorkspaceController.GetActiveAnnotationSet(), Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoActiveSetOnALockedLayer()
    {
        var annotationSet = _CreateSavedSet();
        _WorkspaceController.Selection.SelectEntity(annotationSet);

        annotationSet.Layer.IsLocked = true;
        Assert.That(_WorkspaceController.HasActiveAnnotationSet, Is.False);
        Assert.That(_WorkspaceController.GetActiveAnnotationSet(), Is.Null);

        annotationSet.Layer.IsLocked = false;
        Assert.That(_WorkspaceController.GetActiveAnnotationSet(), Is.SameAs(annotationSet));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ScratchSetIgnoresLockedLayers()
    {
        _Model.Layers.Default.IsLocked = true;
        _Model.Layers.ActiveLayer.IsLocked = true;

        var scratch = _WorkspaceController.GetActiveAnnotationSet();
        Assert.That(scratch, Is.SameAs(_WorkspaceController.ScratchAnnotationSet));

        _WorkspaceController.Selection.SelectEntity(scratch);
        Assert.That(_WorkspaceController.GetActiveAnnotationSet(), Is.SameAs(scratch));
    }

    #endregion
}
