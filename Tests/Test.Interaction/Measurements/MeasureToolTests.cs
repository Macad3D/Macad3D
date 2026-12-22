using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Macad.Core;
using Macad.Core.Measurements;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction;
using Macad.Interaction.Editors.Measurements;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Measurements;

[TestFixture]
public class MeasureToolTests
{
    const double _Precision = 1e-6;

    Body _BoxBody;
    Box _Box;
    Body _CylinderBody;
    Cylinder _Cylinder;

    static Context _Context => Context.Current;
    static WorkspaceController _WorkspaceController => Context.Current.WorkspaceController;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithView(500);
        var ctx = Context.Current;

        // Box 20 x 10 x 10 at the origin, cylinder with radius 5 and height 10 beside it
        _Box = Box.Create(20, 10, 10);
        _BoxBody = TestGeomGenerator.CreateBody(_Box, new Pnt(0, 0, 0));
        ctx.Document.Add(_BoxBody);

        _Cylinder = Cylinder.Create(5, 10);
        _CylinderBody = TestGeomGenerator.CreateBody(_Cylinder, new Pnt(35, 5, 0));
        ctx.Document.Add(_CylinderBody);

        ctx.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.XposYnegZpos);
        ctx.ViewportController.ZoomFitAll();
        ctx.Document.UndoHandler.Commit();
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        Context.Current.Deinit();
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    static (int X, int Y) _Screen(Pnt point)
    {
        Assert.That(_Context.ViewportController.PointToScreen(point, out int x, out int y), Is.True);
        return (x, y);
    }

    //--------------------------------------------------------------------------------------------------

    static void _MoveTo(Pnt point)
    {
        var (x, y) = _Screen(point);
        _Context.MoveTo(x, y);
    }

    //--------------------------------------------------------------------------------------------------

    static void _ClickAt(Pnt point)
    {
        var (x, y) = _Screen(point);
        _Context.ClickAt(x, y);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Picks an element and confirms the placement with a second click at the same spot.
    /// </summary>
    static void _PickAndPlaceAt(Pnt point)
    {
        _ClickAt(point);
        _ClickAt(point);
    }

    //--------------------------------------------------------------------------------------------------

    static T _Start<T>(Macad.Presentation.ActionCommand command) where T : MeasureToolBase
    {
        Assert.That(command.CanExecute(), Is.True);
        command.Execute();
        var tool = _WorkspaceController.CurrentTool as T;
        Assert.That(tool, Is.Not.Null);
        return tool;
    }

    //--------------------------------------------------------------------------------------------------

    static MeasurementSet _Scratch => _WorkspaceController.ScratchMeasurementSet;

    // The front top edge of the box runs from (0, 0, 10) to (20, 0, 10)
    static readonly Pnt _FrontTopLeft = new(0, 0, 10);
    static readonly Pnt _FrontTopRight = new(20, 0, 10);
    static readonly Pnt _FrontTopMiddle = new(10, 0, 10);

    // A point on the top circle of the cylinder, towards the viewer
    static readonly Pnt _OnTopCircle = new(35 + 5 * Math.Sqrt(0.5), 5 - 5 * Math.Sqrt(0.5), 10);

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Distance

    [Test]
    public void DistanceIsPickedPreviewedPlacedAndConfirmed()
    {
        var tool = _Start<DistanceMeasureTool>(MeasurementCommands.MeasureDistance);
        Assert.That(tool.TargetSet, Is.SameAs(_Scratch));
        Assert.That(_Context.EditorState.LastMeasureTool, Is.EqualTo(nameof(DistanceMeasureTool)));

        // First point: nothing to preview yet
        _MoveTo(_FrontTopLeft);
        Assert.That(tool.CurrentMeasurement, Is.Null);
        _ClickAt(_FrontTopLeft);
        Assert.That(tool.Picks.Count, Is.EqualTo(1));
        Assert.That(((MeasurePoint)tool.Picks[0].Reference).Kind, Is.EqualTo(MeasurePointKind.Vertex));

        // Hovering the second point previews the whole measurement
        _MoveTo(_FrontTopRight);
        Assert.That(tool.CurrentMeasurement, Is.InstanceOf<PointDistanceMeasurement>());
        Assert.That(tool.CurrentMeasurement.Evaluate().Value, Is.EqualTo(20).Within(_Precision));
        Assert.That(_Scratch.Measurements, Is.Empty, "Only previewed");

        // The mouse places the dimension line: above the edge on screen is up in the model
        _ClickAt(_FrontTopRight);
        Assert.That(tool.IsPlacing, Is.True);
        var (x, y) = _Screen(_FrontTopMiddle);
        _Context.MoveTo(x, y - 60);
        Assert.That(tool.CurrentMeasurement.OffsetDirection.IsEqual(Dir.DZ, 1e-6), Is.True);
        Assert.That(tool.CurrentMeasurement.OffsetDistance, Is.GreaterThan(1));
        var placedDistance = tool.CurrentMeasurement.OffsetDistance;

        // A click confirms; the tool ends and the new measurement is selected
        _Context.ClickAt(x, y - 60);
        var measurement = (PointDistanceMeasurement)_Scratch.Measurements.Single();
        Assert.That(measurement.Evaluate().Value, Is.EqualTo(20).Within(_Precision));
        Assert.That(measurement.OffsetDistance, Is.EqualTo(placedDistance).Within(_Precision));
        Assert.That(_WorkspaceController.CurrentTool, Is.Null);
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { _Scratch }));
        Assert.That((_WorkspaceController.CurrentEditor as MeasurementSetEditor)?.SelectedItem?.Measurement, Is.SameAs(measurement));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DistanceToAPointOnAFace()
    {
        var tool = _Start<DistanceMeasureTool>(MeasurementCommands.MeasureDistance);
        _ClickAt(_FrontTopLeft);

        // The middle of the front face, away from its edges
        _ClickAt(new Pnt(10, 0, 5));
        Assert.That(tool.IsPlacing, Is.True);
        var end = ((PointDistanceMeasurement)tool.CurrentMeasurement).End;
        Assert.That(end.Kind, Is.EqualTo(MeasurePointKind.OnFace));
        end.Resolve(out Pnt position);
        Assert.That(position.Y, Is.EqualTo(0).Within(1e-4), "On the front face");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DistanceToAFreePointOnTheWorkingPlane()
    {
        var tool = _Start<DistanceMeasureTool>(MeasurementCommands.MeasureDistance);
        _ClickAt(_FrontTopLeft);

        // On the floor between box and cylinder, where there is no geometry
        _ClickAt(new Pnt(25, -3, 0));
        Assert.That(tool.IsPlacing, Is.True);
        var end = ((PointDistanceMeasurement)tool.CurrentMeasurement).End;
        Assert.That(end.Kind, Is.EqualTo(MeasurePointKind.Free));
        end.Resolve(out Pnt position);
        Assert.That(position.Z, Is.EqualTo(0).Within(1e-4), "On the working plane");
    }

    #endregion

    #region Edge length and radius

    [Test]
    public void EdgeLength()
    {
        var tool = _Start<EdgeLengthMeasureTool>(MeasurementCommands.MeasureEdgeLength);

        _MoveTo(_FrontTopMiddle);
        Assert.That(tool.CurrentMeasurement, Is.InstanceOf<EdgeLengthMeasurement>(), "The only input is previewed right away");
        Assert.That(tool.CurrentMeasurement.Evaluate().Value, Is.EqualTo(20).Within(_Precision));

        _ClickAt(_FrontTopMiddle);
        Assert.That(tool.IsPlacing, Is.True);
        _ClickAt(_FrontTopMiddle.Translated(new Vec(0, 0, 4)));
        Assert.That(_Scratch.Measurements.Single().Evaluate().Value, Is.EqualTo(20).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeLengthOfAFullCircleIsTheCircumference()
    {
        var tool = _Start<EdgeLengthMeasureTool>(MeasurementCommands.MeasureEdgeLength);

        _MoveTo(_OnTopCircle);
        Assert.That(tool.CurrentMeasurement.Evaluate().Value, Is.EqualTo(10 * Math.PI).Within(1e-4));
        Assert.That(tool.CurrentMeasurement.GetLeaderCircle(), Is.Not.Null, "Drawn with a leader");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusTabTogglesDiameter()
    {
        var tool = _Start<RadiusMeasureTool>(MeasurementCommands.MeasureRadius);

        // Straight edges are not offered
        _MoveTo(_FrontTopMiddle);
        Assert.That(tool.CurrentMeasurement, Is.Null);

        _ClickAt(_OnTopCircle);
        Assert.That(tool.IsPlacing, Is.True);
        var radius = (RadiusMeasurement)tool.CurrentMeasurement;
        Assert.That(radius.FormatValueText(), Does.StartWith("R"));

        // The leader follows the mouse in the plane of the circle
        var (x, y) = _Screen(new Pnt(35, 5, 10));
        _Context.MoveTo(x + 80, y);
        Assert.That(radius.OffsetDistance, Is.GreaterThan(0));

        Assert.That(_WorkspaceController.KeyPressed(Key.Tab, ModifierKeys.None), Is.True);
        Assert.That(radius.Mode, Is.EqualTo(RadiusMode.Diameter));
        Assert.That(radius.FormatValueText(), Does.StartWith("Ø"));

        _Context.ClickAt(x + 80, y);
        Assert.That(((RadiusMeasurement)_Scratch.Measurements.Single()).Mode, Is.EqualTo(RadiusMode.Diameter));
    }

    #endregion

    #region Auto

    [Test]
    public void AutoMeasuresAStraightEdgeByItsLength()
    {
        var tool = _Start<AutoMeasureTool>(MeasurementCommands.MeasureAuto);

        _MoveTo(_FrontTopMiddle);
        Assert.That(tool.CurrentMeasurement, Is.InstanceOf<EdgeLengthMeasurement>());

        // A click picks it, the mouse places it, a click adds it
        _ClickAt(_FrontTopMiddle);
        Assert.That(tool.IsPlacing, Is.True);
        _ClickAt(_FrontTopMiddle);
        var first = _Scratch.Measurements.Single();
        Assert.That(first, Is.InstanceOf<EdgeLengthMeasurement>());

        // Auto stays for the next one, with the last one selected
        Assert.That(tool.IsPlacing, Is.False);
        Assert.That(_WorkspaceController.CurrentTool, Is.SameAs(tool));
        Assert.That((_WorkspaceController.CurrentEditor as MeasurementSetEditor)?.SelectedItem?.Measurement, Is.SameAs(first));

        _PickAndPlaceAt(_OnTopCircle);
        var second = _Scratch.Measurements.Last();
        Assert.That(second, Is.InstanceOf<RadiusMeasurement>());

        // Ending it keeps the last one selected
        Assert.That(_WorkspaceController.KeyPressed(Key.Escape, ModifierKeys.None), Is.False, "Esc is left to the Escape shortcut");
        WorkspaceCommands.Escape.Execute();
        Assert.That(_WorkspaceController.CurrentTool, Is.Null);
        Assert.That((_WorkspaceController.CurrentEditor as MeasurementSetEditor)?.SelectedItem?.Measurement, Is.SameAs(second));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AutoMeasuresAFullCircleByItsDiameter()
    {
        var tool = _Start<AutoMeasureTool>(MeasurementCommands.MeasureAuto);

        _PickAndPlaceAt(_OnTopCircle);
        var radius = (RadiusMeasurement)_Scratch.Measurements.Single();
        Assert.That(radius.Mode, Is.EqualTo(RadiusMode.Diameter));
        Assert.That(radius.Evaluate().Value, Is.EqualTo(10).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AutoMeasuresAnArcByItsRadius()
    {
        // A half cylinder: its top edge is an arc
        var sketch = Macad.Core.Shapes.Sketch.Create();
        sketch.Points.Add(0, new Pnt2d(-5, 0));
        sketch.Points.Add(1, new Pnt2d(0, 5));
        sketch.Points.Add(2, new Pnt2d(5, 0));
        sketch.Segments.Add(0, new SketchSegmentArc(0, 2, 1));
        sketch.Segments.Add(1, new SketchSegmentLine(2, 0));
        var halfCylinder = Body.Create(sketch);
        halfCylinder.Position = new Pnt(10, 30, 0);
        _Context.Document.Add(halfCylinder);
        Extrude.Create(halfCylinder).Depth = 10;
        _Context.ViewportController.ZoomFitAll();

        var tool = _Start<AutoMeasureTool>(MeasurementCommands.MeasureAuto);
        _PickAndPlaceAt(new Pnt(10 + 5 * Math.Sqrt(0.5), 30 + 5 * Math.Sqrt(0.5), 10));
        var radius = (RadiusMeasurement)_Scratch.Measurements.Single();
        Assert.That(radius.Mode, Is.EqualTo(RadiusMode.Radius));
        Assert.That(radius.Evaluate().Value, Is.EqualTo(5).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AutoOffersNothingForAFaceOrAVertex()
    {
        var tool = _Start<AutoMeasureTool>(MeasurementCommands.MeasureAuto);

        // The middle of the front face
        _MoveTo(new Pnt(10, 0, 5));
        Assert.That(tool.CurrentMeasurement, Is.Null);
        _ClickAt(new Pnt(10, 0, 5));
        Assert.That(_Scratch.Measurements, Is.Empty);

        // A corner of the box
        _MoveTo(new Pnt(20, 0, 0));
        _ClickAt(new Pnt(20, 0, 0));
        Assert.That(_Scratch.Measurements.Where(m => m is not EdgeLengthMeasurement), Is.Empty);
    }

    #endregion

    #region Escape, copy

    [Test]
    public void EscapeEndsTheTool()
    {
        var tool = _Start<DistanceMeasureTool>(MeasurementCommands.MeasureDistance);
        _ClickAt(_FrontTopLeft);
        _ClickAt(_FrontTopRight);
        Assert.That(tool.IsPlacing, Is.True);

        // Like every tool, it leaves the key to the Escape shortcut, which ends it
        Assert.That(_WorkspaceController.KeyPressed(Key.Escape, ModifierKeys.None), Is.False);
        WorkspaceCommands.Escape.Execute();
        Assert.That(_WorkspaceController.CurrentTool, Is.Null);
        Assert.That(_Scratch.Measurements, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CtrlCCopiesTheShownValue()
    {
        var tool = _Start<EdgeLengthMeasureTool>(MeasurementCommands.MeasureEdgeLength);
        Assert.That(WorkspaceCommands.CopyToClipboard.CanExecute(), Is.False, "Nothing shown");

        _MoveTo(_FrontTopMiddle);
        Assert.That(WorkspaceCommands.CopyToClipboard.CanExecute(), Is.True);
        WorkspaceCommands.CopyToClipboard.Execute();
        Assert.That(_Context.Clipboard.GetDataAsString(DataFormats.UnicodeText), Is.EqualTo(tool.CurrentMeasurement.FormatValueText()));
    }

    #endregion

    #region Target set

    [Test]
    public void ScratchMeasurementsAreNotUndoable()
    {
        var undoSteps = _Context.UndoHandler.UndoStack.Count;
        _Context.Document.ResetUnsavedChanges();

        _Start<AutoMeasureTool>(MeasurementCommands.MeasureAuto);
        _PickAndPlaceAt(_FrontTopMiddle);

        Assert.That(_Scratch.Measurements.Count, Is.EqualTo(1));
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps));
        Assert.That(_Context.Document.HasUnsavedChanges, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MeasurementsGoIntoTheSelectedSet()
    {
        var measurementSet = MeasurementSet.Create();
        _Context.Document.Add(measurementSet);
        _Context.UndoHandler.Commit();
        _WorkspaceController.Selection.SelectEntity(measurementSet);
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        var tool = _Start<AutoMeasureTool>(MeasurementCommands.MeasureAuto);
        Assert.That(tool.TargetSet, Is.SameAs(measurementSet));
        _PickAndPlaceAt(_FrontTopMiddle);

        Assert.That(measurementSet.Measurements.Count, Is.EqualTo(1));
        Assert.That(_Scratch.Measurements, Is.Empty);
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 1), "One undo step");

        tool.Stop();
        _Context.UndoHandler.DoUndo(1);
        Assert.That(measurementSet.Measurements, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ClosingTheWorkspaceLeavesNoEditorBehind()
    {
        // A selected set and a Scratch set that is removed when the workspace goes
        var measurementSet = MeasurementSet.Create();
        _Context.Document.Add(measurementSet);
        _WorkspaceController.Selection.SelectEntity(measurementSet);
        Assert.That(_Scratch, Is.Not.Null);

        // An editor started while closing would still follow the layers of the next workspace
        _Context.Deinit();
        Context.InitWithView(500);
        Assert.DoesNotThrow(() => Context.Current.Layers.Default.IsVisible = false);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ToolsAreDisabledWithoutActiveSet()
    {
        var set1 = MeasurementSet.Create();
        var set2 = MeasurementSet.Create();
        _Context.Document.Add(set1);
        _Context.Document.Add(set2);
        _WorkspaceController.Selection.SelectEntities([set1, set2]);

        Assert.That(MeasurementCommands.MeasureAuto.CanExecute(), Is.False);
        Assert.That(MeasurementCommands.MeasureDistance.CanExecute(), Is.False);
        Assert.That(MeasurementCommands.MeasureEdgeLength.CanExecute(), Is.False);
        Assert.That(MeasurementCommands.MeasureRadius.CanExecute(), Is.False);
    }

    #endregion
}
