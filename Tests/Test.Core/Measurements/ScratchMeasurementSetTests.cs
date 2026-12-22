﻿using System.IO;
using System.Linq;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Measurements;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Measurements;

[TestFixture]
public class ScratchMeasurementSetTests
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
        _Context.EditorState.IsScratchMeasurementSetVisible = true;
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

    MeasurementSet _CreateSavedSet()
    {
        var measurementSet = MeasurementSet.Create();
        _Model.Add(measurementSet);
        _Model.UndoHandler.Commit();
        return measurementSet;
    }

    //--------------------------------------------------------------------------------------------------

    #region Scratch set

    [Test]
    public void IsCreatedOnFirstUse()
    {
        var scratch = _WorkspaceController.ScratchMeasurementSet;
        Assert.That(scratch, Is.Not.Null);
        Assert.That(scratch.IsScratch, Is.True);
        Assert.That(scratch.Layer, Is.Null, "Layers do not apply");
        Assert.That(scratch.Measurements, Is.Empty);
        Assert.That(_WorkspaceController.ScratchMeasurementSet, Is.SameAs(scratch));
        Assert.That(_Model.Contains(scratch), Is.False, "Never part of the model");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MeasuringDoesNotChangeTheDocument()
    {
        var fileName = TestData.GetTempFilePath("ScratchMeasurementSet_NotSaved.model");
        var undoSteps = _Model.UndoHandler.UndoStack.Count;

        var measurement = _CreateEdgeLength();
        _WorkspaceController.ScratchMeasurementSet.Add(measurement);
        measurement.OffsetDistance = 8;
        measurement.ValueOverride = 30;
        _Model.UndoHandler.Commit();

        Assert.That(_Model.HasUnsavedChanges, Is.False);
        Assert.That(_Model.UndoHandler.HasPendingChanges, Is.False);
        Assert.That(_Model.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps));
        Assert.That(measurement.Evaluate().Value, Is.EqualTo(20).Within(_Precision));

        Assert.That(_Model.SaveToFile(fileName), Is.True);
        var loaded = Model.CreateFromFile(fileName, new SerializationContext());
        Assert.That(loaded.OfType<MeasurementSet>(), Is.Empty);
        Assert.That(File.ReadAllText(fileName), Does.Not.Contain("EdgeLengthMeasurement"));

        File.Delete(fileName);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShowAndHide()
    {
        var scratch = _WorkspaceController.ScratchMeasurementSet;

        MeasurementCommands.ToggleScratchSetVisibility.Execute();
        Assert.That(_Context.EditorState.IsScratchMeasurementSetVisible, Is.False);
        Assert.That(scratch.IsVisible, Is.False);

        MeasurementCommands.ToggleScratchSetVisibility.Execute();
        Assert.That(scratch.IsVisible, Is.True);
        Assert.That(_Model.HasUnsavedChanges, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AddingAMeasurementShowsTheSet()
    {
        var scratch = _WorkspaceController.ScratchMeasurementSet;
        _Context.EditorState.IsScratchMeasurementSetVisible = false;
        Assert.That(scratch.IsVisible, Is.False);

        scratch.Add(_CreateEdgeLength());
        Assert.That(_Context.EditorState.IsScratchMeasurementSetVisible, Is.True);
        Assert.That(scratch.IsVisible, Is.True);

        // Changing or removing a measurement does not show the set again
        _Context.EditorState.IsScratchMeasurementSetVisible = false;
        scratch.Measurements[0].OffsetDistance = 8;
        scratch.Clear();
        Assert.That(scratch.IsVisible, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void VisibilityIsKeptForTheNextSession()
    {
        _Context.EditorState.IsScratchMeasurementSetVisible = false;

        // The editor state is saved with the local settings
        var serialized = Serializer.Serialize(_Context.EditorState, new SerializationContext());
        var loaded = Serializer.Deserialize<EditorState>(serialized, new SerializationContext());
        Assert.That(loaded.IsScratchMeasurementSetVisible, Is.False);
        loaded.Dispose();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ClearKeepsTheSet()
    {
        var scratch = _WorkspaceController.ScratchMeasurementSet;
        Assert.That(MeasurementCommands.ClearScratchMeasurementSet.CanExecute(), Is.False, "Nothing to clear");
        scratch.Add(_CreateEdgeLength());
        Assert.That(_Body.GetDependents(), Does.Contain(scratch));

        Assert.That(MeasurementCommands.ClearScratchMeasurementSet.CanExecute(), Is.True);
        MeasurementCommands.ClearScratchMeasurementSet.Execute();

        Assert.That(_WorkspaceController.ScratchMeasurementSet, Is.SameAs(scratch));
        Assert.That(scratch.Measurements, Is.Empty);
        Assert.That(_Body.GetDependents(), Does.Not.Contain(scratch), "A cleared set no longer follows the body");
        Assert.That(MeasurementCommands.ClearScratchMeasurementSet.CanExecute(), Is.False);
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

        var scratch = _WorkspaceController.ScratchMeasurementSet;
        Assert.That(MeasurementCommands.CreateSetFromScratchSet.CanExecute(), Is.False, "An empty Scratch set is not kept");
        var measurement = _CreateEdgeLength();
        scratch.Add(measurement);
        Assert.That(MeasurementCommands.CreateSetFromScratchSet.CanExecute(), Is.True);

        MeasurementCommands.CreateSetFromScratchSet.Execute();

        var measurementSet = _Model.OfType<MeasurementSet>().Single();
        Assert.That(measurementSet, Is.Not.SameAs(scratch));
        Assert.That(measurementSet.IsScratch, Is.False);
        Assert.That(measurementSet.Name, Is.EqualTo("Measurements_1"));
        Assert.That(measurementSet.Layer, Is.EqualTo(layer));
        Assert.That(measurementSet.Measurements, Is.EqualTo(new[] { measurement }), "The measurement moved");
        Assert.That(scratch.Measurements, Is.Empty);
        Assert.That(_WorkspaceController.ScratchMeasurementSet, Is.SameAs(scratch), "The Scratch set is kept, empty");
        Assert.That(_Body.GetDependents(), Does.Contain(measurementSet).And.Not.Contain(scratch));
        Assert.That(_Context.WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { measurementSet }));
        Assert.That(_Model.HasUnsavedChanges, Is.True);
        Assert.That(_Model.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 1), "One undo step");

        // Changes are undoable now
        measurementSet.Measurements[0].OffsetDistance = 9;
        _Model.UndoHandler.Commit();
        _Model.UndoHandler.DoUndo(1);
        Assert.That(measurementSet.Measurements[0].OffsetDistance, Is.EqualTo(4));

        _Model.UndoHandler.DoUndo(1);
        Assert.That(_Model.OfType<MeasurementSet>(), Is.Empty);
        Assert.That(scratch.Measurements, Is.Empty, "The Scratch set is not undone");

        _Model.UndoHandler.DoRedo(1);
        var restored = _Model.OfType<MeasurementSet>().Single();
        Assert.That(restored.Measurements.Single().Evaluate().Value, Is.EqualTo(20).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreatedSetIsSaved()
    {
        var fileName = TestData.GetTempFilePath("ScratchMeasurementSet_CreatedSetIsSaved.model");
        _WorkspaceController.ScratchMeasurementSet.Add(_CreateEdgeLength());
        MeasurementCommands.CreateSetFromScratchSet.Execute();

        Assert.That(_Model.SaveToFile(fileName), Is.True);
        var loaded = Model.CreateFromFile(fileName, new SerializationContext());
        var loadedSet = loaded.OfType<MeasurementSet>().Single();
        Assert.That(loadedSet.IsScratch, Is.False);
        Assert.That(loadedSet.Name, Is.EqualTo("Measurements_1"));
        Assert.That(loadedSet.Measurements.Single().Evaluate().Value, Is.EqualTo(20).Within(_Precision));

        File.Delete(fileName);
    }

    #endregion

    #region Active set

    [Test]
    public void ActiveSetIsTheScratchSetWithoutSelectedSet()
    {
        Assert.That(_WorkspaceController.HasActiveMeasurementSet, Is.True);

        var active = _WorkspaceController.GetActiveMeasurementSet();
        Assert.That(active, Is.SameAs(_WorkspaceController.ScratchMeasurementSet));

        _WorkspaceController.Selection.SelectEntity(_Body);
        Assert.That(_WorkspaceController.GetActiveMeasurementSet(), Is.SameAs(active), "Selecting a body means no set is selected");

        _WorkspaceController.Selection.SelectEntity(active);
        Assert.That(_WorkspaceController.GetActiveMeasurementSet(), Is.SameAs(active));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ActiveSetIsTheOneSelectedSet()
    {
        var measurementSet = _CreateSavedSet();

        _WorkspaceController.Selection.SelectEntity(measurementSet);
        Assert.That(_WorkspaceController.HasActiveMeasurementSet, Is.True);
        Assert.That(_WorkspaceController.GetActiveMeasurementSet(), Is.SameAs(measurementSet));

        _WorkspaceController.Selection.SelectEntities([measurementSet, _Body]);
        Assert.That(_WorkspaceController.GetActiveMeasurementSet(), Is.SameAs(measurementSet));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoActiveSetWithTwoSelectedSets()
    {
        var set1 = _CreateSavedSet();
        var set2 = _CreateSavedSet();

        _WorkspaceController.Selection.SelectEntities([set1, set2]);
        Assert.That(_WorkspaceController.HasActiveMeasurementSet, Is.False);
        Assert.That(_WorkspaceController.GetActiveMeasurementSet(), Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoActiveSetOnALockedLayer()
    {
        var measurementSet = _CreateSavedSet();
        _WorkspaceController.Selection.SelectEntity(measurementSet);

        measurementSet.Layer.IsLocked = true;
        Assert.That(_WorkspaceController.HasActiveMeasurementSet, Is.False);
        Assert.That(_WorkspaceController.GetActiveMeasurementSet(), Is.Null);

        measurementSet.Layer.IsLocked = false;
        Assert.That(_WorkspaceController.GetActiveMeasurementSet(), Is.SameAs(measurementSet));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ScratchSetIgnoresLockedLayers()
    {
        _Model.Layers.Default.IsLocked = true;
        _Model.Layers.ActiveLayer.IsLocked = true;

        var scratch = _WorkspaceController.GetActiveMeasurementSet();
        Assert.That(scratch, Is.SameAs(_WorkspaceController.ScratchMeasurementSet));

        _WorkspaceController.Selection.SelectEntity(scratch);
        Assert.That(_WorkspaceController.GetActiveMeasurementSet(), Is.SameAs(scratch));
    }

    #endregion
}
