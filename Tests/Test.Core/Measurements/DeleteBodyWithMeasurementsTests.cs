using System.Linq;
using Macad.Core;
using Macad.Core.Measurements;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction;
using Macad.Interaction.Dialogs;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Measurements;

[TestFixture]
public class DeleteBodyWithMeasurementsTests
{
    const double _Precision = 1e-6;

    static Context _Context => Context.Current;
    Model _Model;
    Body _Body1;
    Box _Box1;
    Body _Body2;
    Box _Box2;
    Body _Unmeasured;
    MeasurementSet _Set;
    EdgeLengthMeasurement _OnBody1;
    PointDistanceMeasurement _BetweenBodies;
    EdgeLengthMeasurement _OnBody2;
    EdgeLengthMeasurement _Scratch;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        _Model = Context.InitWithDefault().Document;

        _Box1 = Box.Create(20, 10, 10);
        _Body1 = TestGeomGenerator.CreateBody(_Box1, new Pnt(0, 0, 0));
        _Model.Add(_Body1);
        _Box2 = Box.Create(10, 10, 10);
        _Body2 = TestGeomGenerator.CreateBody(_Box2, new Pnt(50, 0, 0));
        _Model.Add(_Body2);
        _Unmeasured = TestGeomGenerator.CreateBody(Box.Create(5, 5, 5), new Pnt(100, 0, 0));
        _Model.Add(_Unmeasured);

        // Saved set: one measurement on each body and one between them
        _OnBody1 = _EdgeLength(_Body1, _Box1, 20);
        _BetweenBodies = new PointDistanceMeasurement(_Vertex(_Body1, _Box1, new Pnt(20, 0, 0)), _Vertex(_Body2, _Box2, new Pnt(0, 0, 0)));
        _OnBody2 = _EdgeLength(_Body2, _Box2, 10);
        _Set = MeasurementSet.Create();
        _Model.Add(_Set);
        _Set.Add(_OnBody1);
        _Set.Add(_BetweenBodies);
        _Set.Add(_OnBody2);

        // Scratch set: one measurement on body 1
        _Scratch = _EdgeLength(_Body1, _Box1, 20);
        _Context.WorkspaceController.ScratchMeasurementSet.Add(_Scratch);

        _Model.UndoHandler.Commit();
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    static EdgeLengthMeasurement _EdgeLength(Body body, Box box, double length)
    {
        var edge = box.GetBRep().Edges().First(e =>
        {
            var points = e.Vertices().Select(v => v.Pnt()).ToArray();
            return points[0].Distance(points[1]) > length - _Precision;
        });
        return new EdgeLengthMeasurement(new MeasureReference(body, box.GetSubshapeReference(edge)));
    }

    //--------------------------------------------------------------------------------------------------

    static MeasurePoint _Vertex(Body body, Box box, Pnt local)
    {
        var vertex = box.GetBRep().Vertices().Single(v => v.Pnt().IsEqual(local, _Precision));
        return MeasurePoint.CreateAtVertex(body, box.GetSubshapeReference(vertex));
    }

    //--------------------------------------------------------------------------------------------------

    void _Delete(params InteractiveEntity[] entities)
    {
        _Context.WorkspaceController.Selection.SelectEntities(entities);
        Assert.That(WorkspaceCommands.DeleteEntity.CanExecute(), Is.True);
        WorkspaceCommands.DeleteEntity.Execute();
    }

    //--------------------------------------------------------------------------------------------------

    MeasurementSet _ScratchSet => _Context.WorkspaceController.ScratchMeasurementSet;

    //--------------------------------------------------------------------------------------------------

    void _AssertAllHealed()
    {
        var measurementSet = _Model.OfType<MeasurementSet>().Single();
        Assert.That(measurementSet.Measurements.Count, Is.EqualTo(3));
        Assert.That(measurementSet.Measurements.Select(m => m.Evaluate().State), Is.All.EqualTo(MeasurementState.Ok), "Undo heals the measurements");
        Assert.That(measurementSet.Measurements[0].Evaluate().Value, Is.EqualTo(20).Within(_Precision));
        Assert.That(measurementSet.Measurements[1].Evaluate().Value, Is.EqualTo(30).Within(_Precision));

        var body1 = _Model.OfType<Body>().Single(body => body.Guid == _Body1.Guid);
        Assert.That(body1.GetDependents(), Does.Contain(measurementSet), "The set follows the restored body");
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoQuestionWithoutReferringMeasurements()
    {
        _Delete(_Unmeasured);

        Assert.That(_Context.Dialogs.WasShown(nameof(IDialogs.AskDeleteReferringMeasurements)), Is.False);
        Assert.That(_Model.Contains(_Unmeasured), Is.False);
        Assert.That(_Set.Measurements.Count, Is.EqualTo(3));
        Assert.That(_ScratchSet.Measurements.Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DeleteTheMeasurementsToo()
    {
        var undoSteps = _Model.UndoHandler.UndoStack.Count;
        _Context.Dialogs.Answer(nameof(IDialogs.AskDeleteReferringMeasurements), ReferringMeasurementsAnswer.Delete);

        _Delete(_Body1);

        var call = _Context.Dialogs.Calls.Single(c => c.Name == nameof(IDialogs.AskDeleteReferringMeasurements));
        Assert.That(call.Arguments, Is.EqualTo(new object[] { 2 }), "The measurement on the body and the one between the bodies");
        Assert.That(_Model.Contains(_Body1), Is.False);
        Assert.That(_Set.Measurements, Is.EqualTo(new[] { _OnBody2 }), "A measurement between bodies goes as a whole");
        Assert.That(_ScratchSet.Measurements, Is.Empty, "Scratch measurements go without asking");
        Assert.That(_Model.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 1), "One undo step");

        _Model.UndoHandler.DoUndo(1);
        Assert.That(_Model.OfType<Body>().Count(), Is.EqualTo(3));
        _AssertAllHealed();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void KeepTheMeasurementsBroken()
    {
        var undoSteps = _Model.UndoHandler.UndoStack.Count;
        _Context.Dialogs.Answer(nameof(IDialogs.AskDeleteReferringMeasurements), ReferringMeasurementsAnswer.Keep);

        _Delete(_Body1);

        Assert.That(_Model.Contains(_Body1), Is.False);
        Assert.That(_Set.Measurements.Count, Is.EqualTo(3));
        Assert.That(_OnBody1.Evaluate().State, Is.EqualTo(MeasurementState.Broken));
        Assert.That(_BetweenBodies.Evaluate().State, Is.EqualTo(MeasurementState.Broken));
        Assert.That(_OnBody2.Evaluate().State, Is.EqualTo(MeasurementState.Ok));
        Assert.That(_ScratchSet.Measurements, Is.Empty, "Scratch measurements go without asking");
        Assert.That(_Model.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 1));

        _Model.UndoHandler.DoUndo(1);
        _AssertAllHealed();

        // And Broken again on redo
        _Model.UndoHandler.DoRedo(1);
        Assert.That(_Set.Measurements[0].Evaluate().State, Is.EqualTo(MeasurementState.Broken));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CancelDeletesNothing()
    {
        var undoSteps = _Model.UndoHandler.UndoStack.Count;
        _Context.Dialogs.Answer(nameof(IDialogs.AskDeleteReferringMeasurements), ReferringMeasurementsAnswer.Cancel);

        _Delete(_Body1, _Unmeasured);

        Assert.That(_Model.Contains(_Body1), Is.True);
        Assert.That(_Model.Contains(_Unmeasured), Is.True);
        Assert.That(_Set.Measurements.Count, Is.EqualTo(3));
        Assert.That(_ScratchSet.Measurements.Count, Is.EqualTo(1));
        Assert.That(_Model.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CountsEveryMeasurementOfAllDeletedBodiesOnce()
    {
        _Context.Dialogs.Answer(nameof(IDialogs.AskDeleteReferringMeasurements), ReferringMeasurementsAnswer.Delete);

        _Delete(_Body1, _Body2);

        var call = _Context.Dialogs.Calls.Single(c => c.Name == nameof(IDialogs.AskDeleteReferringMeasurements));
        Assert.That(call.Arguments, Is.EqualTo(new object[] { 3 }));
        Assert.That(_Set.Measurements, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoQuestionWhenTheSetIsDeletedToo()
    {
        _Delete(_Body1, _Set);

        Assert.That(_Context.Dialogs.WasShown(nameof(IDialogs.AskDeleteReferringMeasurements)), Is.False);
        Assert.That(_Model.Contains(_Body1), Is.False);
        Assert.That(_Model.Contains(_Set), Is.False);
        Assert.That(_ScratchSet.Measurements, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SetRestoredByUndoHealsToo()
    {
        // Undo restores a deleted set as a new instance, which must watch the model again
        _Delete(_Set);
        _Model.UndoHandler.DoUndo(1);
        var restoredSet = _Model.OfType<MeasurementSet>().Single();
        Assert.That(restoredSet, Is.Not.SameAs(_Set));

        _Context.Dialogs.Answer(nameof(IDialogs.AskDeleteReferringMeasurements), ReferringMeasurementsAnswer.Keep);
        _Delete(_Body1);
        Assert.That(restoredSet.Measurements[0].Evaluate().State, Is.EqualTo(MeasurementState.Broken));

        _Model.UndoHandler.DoUndo(1);
        _AssertAllHealed();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DeletingWithoutAUserKeepsTheMeasurements()
    {
        // MCP tools and scripts delete through the model and are never asked
        _Model.SafeDelete([_Body1]);
        _Model.UndoHandler.Commit();

        Assert.That(_Context.Dialogs.WasShown(nameof(IDialogs.AskDeleteReferringMeasurements)), Is.False);
        Assert.That(_Set.Measurements.Count, Is.EqualTo(3));
        Assert.That(_OnBody1.Evaluate().State, Is.EqualTo(MeasurementState.Broken));
        Assert.That(_ScratchSet.Measurements.Count, Is.EqualTo(1));
        Assert.That(_Scratch.Evaluate().State, Is.EqualTo(MeasurementState.Broken));

        _Model.UndoHandler.DoUndo(1);
        _AssertAllHealed();
        Assert.That(_Scratch.Evaluate().State, Is.EqualTo(MeasurementState.Ok), "Scratch measurements heal too");
    }
}
