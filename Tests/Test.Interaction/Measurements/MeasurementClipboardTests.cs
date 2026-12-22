using System.Linq;
using System.Windows.Input;
using Macad.Core;
using Macad.Core.Measurements;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction;
using Macad.Interaction.Dialogs;
using Macad.Interaction.Editors.Measurements;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Measurements;

[TestFixture]
public class MeasurementClipboardTests
{
    const double _Precision = 1e-6;

    Body _BoxBody;
    Box _Box;
    MeasurementSet _Set;
    EdgeLengthMeasurement _EdgeLength;
    PointDistanceMeasurement _Distance;

    static Context _Context => Context.Current;
    static WorkspaceController _WorkspaceController => Context.Current.WorkspaceController;
    static Model _Model => Context.Current.Document;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithView(500);

        // Box 20 x 10 x 10 at the origin
        _Box = Box.Create(20, 10, 10);
        _BoxBody = TestGeomGenerator.CreateBody(_Box, new Pnt(0, 0, 0));
        _Model.Add(_BoxBody);

        _Set = MeasurementSet.Create();
        _EdgeLength = new EdgeLengthMeasurement(_BoxEdge(new Pnt(0, 0, 10), new Pnt(20, 0, 10)));
        _Distance = new PointDistanceMeasurement(_BoxVertex(new Pnt(0, 10, 0)), _BoxVertex(new Pnt(20, 10, 10)));
        foreach (var measurement in new Measurement[] { _EdgeLength, _Distance })
        {
            measurement.PlaceAutomatically(new Dir(1, -1, 1));
            _Set.Add(measurement);
        }
        _Model.Add(_Set);
        _Context.UndoHandler.Commit();
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        Context.Current.Deinit();
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    MeasurePoint _BoxVertex(Pnt local)
    {
        var vertex = _Box.GetBRep().Vertices().Single(v => v.Pnt().IsEqual(local, _Precision));
        return MeasurePoint.CreateAtVertex(_BoxBody, _Box.GetSubshapeReference(vertex));
    }

    //--------------------------------------------------------------------------------------------------

    MeasureReference _BoxEdge(Pnt local1, Pnt local2)
    {
        var edge = _Box.GetBRep().Edges().Single(e =>
        {
            var points = e.Vertices().Select(v => v.Pnt()).ToArray();
            return points.Any(p => p.IsEqual(local1, _Precision)) && points.Any(p => p.IsEqual(local2, _Precision));
        });
        return new MeasureReference(_BoxBody, _Box.GetSubshapeReference(edge));
    }

    //--------------------------------------------------------------------------------------------------

    static MeasurementSetEditor _Editor => _WorkspaceController.CurrentEditor as MeasurementSetEditor;

    //--------------------------------------------------------------------------------------------------

    static void _SelectItem(MeasurementSet set, Measurement measurement)
    {
        _WorkspaceController.Selection.SelectEntity(set);
        Assert.That(_Editor?.Entity, Is.SameAs(set));
        _Editor.SelectMeasurement(measurement);
        Assert.That(_Editor.SelectedItem?.Measurement, Is.SameAs(measurement));
    }

    //--------------------------------------------------------------------------------------------------

    static Measurement _PastedInto(MeasurementSet set)
    {
        var pasted = set.Measurements.Last();
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { set }));
        Assert.That(_Editor?.SelectedItem?.Measurement, Is.SameAs(pasted), "The pasted measurement is selected");
        return pasted;
    }

    #endregion

    #region Delete and Duplicate

    [Test]
    public void DeleteRemovesTheMeasurementNotTheSet()
    {
        _SelectItem(_Set, _EdgeLength);
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        Assert.That(WorkspaceCommands.DeleteEntity.CanExecute(), Is.True);
        WorkspaceCommands.DeleteEntity.Execute();

        Assert.That(_Model.Contains(_Set), Is.True);
        Assert.That(_Set.Measurements, Is.EqualTo(new Measurement[] { _Distance }));
        Assert.That(_Editor?.SelectedItem, Is.Null);
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 1));

        _Context.UndoHandler.DoUndo(1);
        Assert.That(_Model.OfType<MeasurementSet>().Single().Measurements.Count, Is.EqualTo(2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DeleteThroughTheWorkspaceRemovesTheMeasurement()
    {
        // The viewport and Explorer keys, the ribbon and the main window all go through the workspace
        _SelectItem(_Set, _Distance);
        Assert.That(_WorkspaceController.CanDelete(), Is.True);
        _WorkspaceController.Delete();
        _Context.UndoHandler.Commit();

        Assert.That(_Model.Contains(_Set), Is.True);
        Assert.That(_Set.Measurements, Is.EqualTo(new Measurement[] { _EdgeLength }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DeleteWithoutASelectedMeasurementDeletesTheSet()
    {
        _WorkspaceController.Selection.SelectEntity(_Set);
        WorkspaceCommands.DeleteEntity.Execute();

        Assert.That(_Model.Contains(_Set), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DeleteInTheScratchSetIsNotUndoable()
    {
        var scratch = _WorkspaceController.ScratchMeasurementSet;
        var measurement = new EdgeLengthMeasurement(_BoxEdge(new Pnt(0, 10, 10), new Pnt(20, 10, 10)));
        scratch.Add(measurement);
        _SelectItem(scratch, measurement);
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        WorkspaceCommands.DeleteEntity.Execute();
        Assert.That(scratch.Measurements, Is.Empty);
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DuplicateIsDisabledWhileAMeasurementIsSelected()
    {
        _SelectItem(_Set, _EdgeLength);
        Assert.That(WorkspaceCommands.DuplicateEntity.CanExecute(), Is.False);

        _Editor.SelectedItem = null;
        Assert.That(WorkspaceCommands.DuplicateEntity.CanExecute(), Is.True, "The set can be duplicated");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EscGoesBackToTheSet()
    {
        _SelectItem(_Set, _EdgeLength);
        Assert.That(_WorkspaceController.KeyPressed(Key.Escape, ModifierKeys.None), Is.True);

        Assert.That(_Editor?.SelectedItem, Is.Null);
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { _Set }), "The set stays selected");
        Assert.That(WorkspaceCommands.DuplicateEntity.CanExecute(), Is.True);

        WorkspaceCommands.DeleteEntity.Execute();
        Assert.That(_Model.Contains(_Set), Is.False, "Delete acts on the set again");
    }

    #endregion

    #region Cut, Copy, Paste

    [Test]
    public void CopyPutsTheValueAsText()
    {
        _SelectItem(_Set, _EdgeLength);
        Assert.That(WorkspaceCommands.CopyToClipboard.CanExecute(), Is.True);
        WorkspaceCommands.CopyToClipboard.Execute();

        Assert.That(_Context.Clipboard.ContainsData(MeasurementClipboard.ClipboardContentFormat), Is.True);
        Assert.That(_Context.Clipboard.GetText(), Is.EqualTo(_EdgeLength.FormatValueText()));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CopyAndPasteWithinTheSet()
    {
        _Context.Dialogs.Answer(nameof(IDialogs.AskBodyCloneBehaviour), ReferencedBodiesAnswer.UseExisting);
        _SelectItem(_Set, _EdgeLength);
        WorkspaceCommands.CopyToClipboard.Execute();
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        Assert.That(WorkspaceCommands.PasteFromClipboard.CanExecute(), Is.True);
        WorkspaceCommands.PasteFromClipboard.Execute();

        Assert.That(_Set.Measurements.Count, Is.EqualTo(3));
        var pasted = (EdgeLengthMeasurement)_PastedInto(_Set);
        Assert.That(pasted, Is.Not.SameAs(_EdgeLength));
        Assert.That(pasted.Edge.Body, Is.SameAs(_BoxBody), "The existing body is used");
        Assert.That(pasted.Evaluate().Value, Is.EqualTo(20).Within(_Precision));
        Assert.That(_Model.OfType<Body>().Count(), Is.EqualTo(1));
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PasteWithDuplicatedBodies()
    {
        _Context.Dialogs.Answer(nameof(IDialogs.AskBodyCloneBehaviour), ReferencedBodiesAnswer.Duplicate);
        _SelectItem(_Set, _EdgeLength);
        WorkspaceCommands.CopyToClipboard.Execute();
        WorkspaceCommands.PasteFromClipboard.Execute();

        var pasted = (EdgeLengthMeasurement)_PastedInto(_Set);
        Assert.That(pasted.Edge.Body, Is.Not.SameAs(_BoxBody));
        Assert.That(_Model.Contains(pasted.Edge.Body), Is.True, "The duplicated body is added to the model");
        Assert.That(pasted.Evaluate().State, Is.EqualTo(MeasurementState.Ok));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CutAndPasteBetweenSets()
    {
        _Context.Dialogs.Answer(nameof(IDialogs.AskBodyCloneBehaviour), ReferencedBodiesAnswer.UseExisting);
        var other = MeasurementSet.Create();
        _Model.Add(other);
        _Context.UndoHandler.Commit();

        _SelectItem(_Set, _Distance);
        Assert.That(WorkspaceCommands.CutToClipboard.CanExecute(), Is.True);
        WorkspaceCommands.CutToClipboard.Execute();
        Assert.That(_Set.Measurements, Is.EqualTo(new Measurement[] { _EdgeLength }));

        _WorkspaceController.Selection.SelectEntity(other);
        WorkspaceCommands.PasteFromClipboard.Execute();
        var pasted = _PastedInto(other);
        Assert.That(pasted, Is.InstanceOf<PointDistanceMeasurement>());
        Assert.That(pasted.Evaluate().Value, Is.EqualTo(_Distance.Evaluate().Value).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CutFromScratchAndPasteIntoASet()
    {
        _Context.Dialogs.Answer(nameof(IDialogs.AskBodyCloneBehaviour), ReferencedBodiesAnswer.UseExisting);
        var scratch = _WorkspaceController.ScratchMeasurementSet;
        var measurement = new EdgeLengthMeasurement(_BoxEdge(new Pnt(0, 10, 10), new Pnt(20, 10, 10)));
        scratch.Add(measurement);
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        _SelectItem(scratch, measurement);
        WorkspaceCommands.CutToClipboard.Execute();
        Assert.That(scratch.Measurements, Is.Empty);
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps), "Cutting from scratch is outside undo");

        _WorkspaceController.Selection.SelectEntity(_Set);
        WorkspaceCommands.PasteFromClipboard.Execute();
        _PastedInto(_Set);
        Assert.That(_Set.Measurements.Count, Is.EqualTo(3));
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 1));

        // Undoing the paste removes it; it does not return to scratch
        _Context.UndoHandler.DoUndo(1);
        Assert.That(_Model.OfType<MeasurementSet>().Single().Measurements.Count, Is.EqualTo(2));
        Assert.That(scratch.Measurements, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PasteWithoutASelectedSetGoesToScratch()
    {
        _Context.Dialogs.Answer(nameof(IDialogs.AskBodyCloneBehaviour), ReferencedBodiesAnswer.UseExisting);
        _SelectItem(_Set, _EdgeLength);
        WorkspaceCommands.CopyToClipboard.Execute();

        _WorkspaceController.Selection.SelectEntity(_BoxBody);
        var undoSteps = _Context.UndoHandler.UndoStack.Count;
        Assert.That(WorkspaceCommands.PasteFromClipboard.CanExecute(), Is.True);
        WorkspaceCommands.PasteFromClipboard.Execute();

        var scratch = _WorkspaceController.ScratchMeasurementSet;
        Assert.That(scratch.Measurements.Count, Is.EqualTo(1));
        _PastedInto(scratch);
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps), "Pasting into scratch is outside undo");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PasteIsDisabledWithTwoSetsSelected()
    {
        _SelectItem(_Set, _EdgeLength);
        WorkspaceCommands.CopyToClipboard.Execute();

        var other = MeasurementSet.Create();
        _Model.Add(other);
        _WorkspaceController.Selection.SelectEntities([_Set, other]);
        Assert.That(WorkspaceCommands.PasteFromClipboard.CanExecute(), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PasteIntoAnotherDocumentBringsTheBodies()
    {
        _SelectItem(_Set, _EdgeLength);
        WorkspaceCommands.CopyToClipboard.Execute();
        var clipboardContent = _Context.Clipboard.GetDataAsString(MeasurementClipboard.ClipboardContentFormat);

        // Fresh context with a new document, like another application instance
        Context.Current.Deinit();
        Context.InitWithView(500);
        _Context.Clipboard.SetData(MeasurementClipboard.ClipboardContentFormat, clipboardContent);

        var set = MeasurementSet.Create();
        _Model.Add(set);
        _WorkspaceController.Selection.SelectEntity(set);
        WorkspaceCommands.PasteFromClipboard.Execute();

        var pasted = (EdgeLengthMeasurement)_PastedInto(set);
        Assert.That(_Model.OfType<Body>().Count(), Is.EqualTo(1), "The body came along without asking");
        Assert.That(_Model.Contains(pasted.Edge.Body), Is.True);
        Assert.That(pasted.Evaluate().Value, Is.EqualTo(20).Within(_Precision));
    }

    #endregion

    #region Sets and Broken references

    [Test]
    public void CopyASetWithoutItsBodies()
    {
        _Context.Dialogs.Answer(nameof(IDialogs.AskBodyCloneBehaviour), ReferencedBodiesAnswer.UseExisting);
        _WorkspaceController.Selection.SelectEntity(_Set);
        WorkspaceCommands.CopyToClipboard.Execute();
        WorkspaceCommands.PasteFromClipboard.Execute();

        var copy = _Model.OfType<MeasurementSet>().Single(set => set != _Set);
        Assert.That(((EdgeLengthMeasurement)copy.Measurements[0]).Edge.Body, Is.SameAs(_BoxBody), "The dialog decided: existing body");
        Assert.That(_Model.OfType<Body>().Count(), Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CopyASetWithItsBodies()
    {
        _WorkspaceController.Selection.SelectEntities([_Set, _BoxBody]);
        WorkspaceCommands.CopyToClipboard.Execute();
        WorkspaceCommands.PasteFromClipboard.Execute();

        var copy = _Model.OfType<MeasurementSet>().Single(set => set != _Set);
        var copiedBody = _Model.OfType<Body>().Single(body => body != _BoxBody);
        Assert.That(((EdgeLengthMeasurement)copy.Measurements[0]).Edge.Body, Is.SameAs(copiedBody), "Bodies in the selection go to their copies");
        Assert.That(_Context.Dialogs.WasShown(nameof(IDialogs.AskBodyCloneBehaviour)), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BrokenReferenceStaysBrokenWhenPasted()
    {
        _Context.Dialogs.Answer(nameof(IDialogs.AskDeleteReferringMeasurements), ReferringMeasurementsAnswer.Keep);
        _WorkspaceController.Selection.SelectEntity(_BoxBody);
        WorkspaceCommands.DeleteEntity.Execute();
        Assert.That(_EdgeLength.Evaluate().State, Is.EqualTo(MeasurementState.Broken));

        _SelectItem(_Set, _EdgeLength);
        WorkspaceCommands.CopyToClipboard.Execute();
        WorkspaceCommands.PasteFromClipboard.Execute();

        var pasted = _PastedInto(_Set);
        Assert.That(pasted.Evaluate().State, Is.EqualTo(MeasurementState.Broken));
        Assert.That(pasted.Evaluate().Value, Is.EqualTo(20).Within(_Precision), "The last value comes along");
        Assert.That(_Model.OfType<Body>(), Is.Empty, "The deleted body does not come back");

        // A whole set too
        _Editor.SelectedItem = null;
        WorkspaceCommands.CopyToClipboard.Execute();
        WorkspaceCommands.PasteFromClipboard.Execute();
        var copy = _Model.OfType<MeasurementSet>().Single(set => set != _Set);
        Assert.That(copy.Measurements.All(measurement => measurement.Evaluate().State == MeasurementState.Broken), Is.True);
        Assert.That(_Model.OfType<Body>(), Is.Empty);
    }

    #endregion
}
