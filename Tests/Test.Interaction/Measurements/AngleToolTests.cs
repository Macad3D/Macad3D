using System;
using System.Linq;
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
public class AngleToolTests
{
    const double _Precision = 1e-6;

    static Context _Context => Context.Current;
    static WorkspaceController _WorkspaceController => Context.Current.WorkspaceController;
    static MeasurementSet _Scratch => _WorkspaceController.ScratchMeasurementSet;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithView(500);
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        Context.Current.Deinit();
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    static void _ShowAll()
    {
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.XposYnegZpos);
        _Context.ViewportController.ZoomFitAll();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// A plate 40 x 40 x 2, its top face around the origin at z = 2.
    /// </summary>
    static void _CreatePlate()
    {
        var plate = TestGeomGenerator.CreateBody(Box.Create(40, 40, 2), new Pnt(-20, -20, 0));
        _Context.Document.Add(plate);
        _ShowAll();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// A box 20 x 10 x 10 at the origin.
    /// </summary>
    static void _CreateBox()
    {
        _Context.Document.Add(TestGeomGenerator.CreateBody(Box.Create(20, 10, 10), Pnt.Origin));
        _ShowAll();
    }

    //--------------------------------------------------------------------------------------------------

    static void _CreateLine(Pnt2d start, Pnt2d end)
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        sketch.Points.Add(0, start);
        sketch.Points.Add(1, end);
        sketch.Segments.Add(0, new SketchSegmentLine(0, 1));
        _Context.Document.Add(Body.Create(sketch));
    }

    //--------------------------------------------------------------------------------------------------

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

    static T _Start<T>(Macad.Presentation.ActionCommand command) where T : MeasureToolBase
    {
        Assert.That(command.CanExecute(), Is.True);
        command.Execute();
        var tool = _WorkspaceController.CurrentTool as T;
        Assert.That(tool, Is.Not.Null);
        return tool;
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Angle from three points

    [Test]
    public void SweepAcrossTheStartRayTogglesReflex()
    {
        _CreatePlate();
        var tool = _Start<PointAngleMeasureTool>(MeasurementCommands.MeasurePointAngle);

        // The vertex at the origin, the start ray along +X
        _ClickAt(new Pnt(0, 0, 2));
        _ClickAt(new Pnt(10, 0, 2));

        _MoveTo(new Pnt(10, 6, 2));
        var angle = (PointAngleMeasurement)tool.CurrentMeasurement;
        Assert.That(angle.Reflex, Is.False);
        Assert.That(angle.Evaluate().Value, Is.EqualTo(Math.Atan2(6, 10) * 180 / Math.PI).Within(2), "Picked on whole pixels");

        // Crossing the start ray keeps the side swept: the reflex angle
        _MoveTo(new Pnt(10, -6, 2));
        angle = (PointAngleMeasurement)tool.CurrentMeasurement;
        Assert.That(angle.Reflex, Is.True);
        Assert.That(angle.Evaluate().Value, Is.EqualTo(360 - Math.Atan2(6, 10) * 180 / Math.PI).Within(2));

        // And back again
        _MoveTo(new Pnt(10, 6, 2));
        Assert.That(((PointAngleMeasurement)tool.CurrentMeasurement).Reflex, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SweepAcrossTheOppositeRayDoesNotToggle()
    {
        _CreatePlate();
        var tool = _Start<PointAngleMeasureTool>(MeasurementCommands.MeasurePointAngle);
        _ClickAt(new Pnt(0, 0, 2));
        _ClickAt(new Pnt(10, 0, 2));

        _MoveTo(new Pnt(-10, 6, 2));
        Assert.That(((PointAngleMeasurement)tool.CurrentMeasurement).Reflex, Is.False);

        _MoveTo(new Pnt(-10, -6, 2));
        var angle = (PointAngleMeasurement)tool.CurrentMeasurement;
        Assert.That(angle.Reflex, Is.False);
        Assert.That(angle.Evaluate().Value, Is.LessThan(180));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TabAndPlacementToggleReflex()
    {
        _CreatePlate();
        var tool = _Start<PointAngleMeasureTool>(MeasurementCommands.MeasurePointAngle);
        _ClickAt(new Pnt(0, 0, 2));
        _ClickAt(new Pnt(10, 0, 2));
        _ClickAt(new Pnt(0, 10, 2));
        Assert.That(tool.IsPlacing, Is.True);
        var angle = (PointAngleMeasurement)tool.CurrentMeasurement;
        Assert.That(angle.Evaluate().Value, Is.EqualTo(90).Within(2), "Picked on whole pixels");

        // The arc follows the mouse, inside the angle
        _MoveTo(new Pnt(4, 4, 2));
        Assert.That(angle.Reflex, Is.False);
        Assert.That(angle.OffsetDistance, Is.EqualTo(Math.Sqrt(32)).Within(0.2));

        // On the other side it measures the reflex angle
        _MoveTo(new Pnt(-4, -4, 2));
        Assert.That(angle.Reflex, Is.True);

        Assert.That(_WorkspaceController.KeyPressed(Key.Tab, ModifierKeys.None), Is.True);
        Assert.That(angle.Reflex, Is.False);

        var (x, y) = _Screen(new Pnt(-4, -4, 2));
        _Context.ClickAt(x, y);
        Assert.That(_Scratch.Measurements.Single(), Is.InstanceOf<PointAngleMeasurement>());
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PicksMakingTheAngleUndefinedAreRefused()
    {
        _CreateBox();
        var tool = _Start<PointAngleMeasureTool>(MeasurementCommands.MeasurePointAngle);

        // Vertex and start at the ends of the front top edge
        _ClickAt(new Pnt(0, 0, 10));

        // The vertex again cannot be the start point
        _ClickAt(new Pnt(0, 0, 10));
        Assert.That(tool.Picks.Count, Is.EqualTo(1));

        _ClickAt(new Pnt(20, 0, 10));
        Assert.That(tool.Picks.Count, Is.EqualTo(2));

        // A point on the edge lies on the line of vertex and start: neither previewed nor picked
        _MoveTo(new Pnt(12, 0, 10));
        Assert.That(tool.CurrentMeasurement, Is.Null);
        _ClickAt(new Pnt(12, 0, 10));
        Assert.That(tool.Picks.Count, Is.EqualTo(2));
        Assert.That(tool.IsPlacing, Is.False);

        // The vertex again
        _ClickAt(new Pnt(0, 0, 10));
        Assert.That(tool.IsPlacing, Is.False);

        // Off the line it is fine
        _ClickAt(new Pnt(20, 10, 10));
        Assert.That(tool.IsPlacing, Is.True);
    }

    #endregion

    #region Edge angle

    [Test]
    public void EdgeAngleOfTwoEdges()
    {
        _CreateBox();
        var tool = _Start<EdgeAngleMeasureTool>(MeasurementCommands.MeasureEdgeAngle);

        // The front top edge, then the front left vertical edge
        _ClickAt(new Pnt(10, 0, 10));
        _MoveTo(new Pnt(0, 0, 5));
        Assert.That(tool.CurrentMeasurement, Is.InstanceOf<EdgeAngleMeasurement>());
        Assert.That(tool.CurrentMeasurement.Evaluate().Value, Is.EqualTo(90).Within(_Precision));

        _ClickAt(new Pnt(0, 0, 5));
        Assert.That(tool.IsPlacing, Is.True);
        _ClickAt(new Pnt(3, 0, 3));
        Assert.That(_Scratch.Measurements.Single().Evaluate().Value, Is.EqualTo(90).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeAngleOfTwoFaces()
    {
        _CreateBox();
        var tool = _Start<EdgeAngleMeasureTool>(MeasurementCommands.MeasureEdgeAngle);

        // The top face, then the front face
        _ClickAt(new Pnt(10, 5, 10));
        Assert.That(tool.Picks.Single().Reference.Subshape.Type, Is.EqualTo(SubshapeType.Face));
        _MoveTo(new Pnt(10, 0, 5));
        Assert.That(tool.CurrentMeasurement.Evaluate().Value, Is.EqualTo(90).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgesAndFacesCannotBeMixed()
    {
        _CreateBox();
        var tool = _Start<EdgeAngleMeasureTool>(MeasurementCommands.MeasureEdgeAngle);
        _ClickAt(new Pnt(10, 0, 10));
        Assert.That(tool.Picks.Single().Reference.Subshape.Type, Is.EqualTo(SubshapeType.Edge));

        // After an edge, a face is not offered
        _MoveTo(new Pnt(10, 0, 5));
        Assert.That(tool.CurrentMeasurement, Is.Null);
        _ClickAt(new Pnt(10, 0, 5));
        Assert.That(tool.Picks.Count, Is.EqualTo(1));

        // Nor the same edge again
        _MoveTo(new Pnt(14, 0, 10));
        Assert.That(tool.CurrentMeasurement, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PlacingTheArcSwitchesTheSector()
    {
        // Two lines at 60° from the origin, in the XY plane
        _CreateLine(new Pnt2d(0, 0), new Pnt2d(10, 0));
        _CreateLine(new Pnt2d(0, 0), new Pnt2d(5, 5 * Math.Sqrt(3)));

        // A short line far off, so the view also shows the other sectors
        _CreateLine(new Pnt2d(-10, -10), new Pnt2d(-9, -10));
        _ShowAll();

        var tool = _Start<EdgeAngleMeasureTool>(MeasurementCommands.MeasureEdgeAngle);
        _ClickAt(new Pnt(6, 0, 0));
        _ClickAt(new Pnt(3, 3 * Math.Sqrt(3), 0));
        Assert.That(tool.IsPlacing, Is.True);
        var angle = (EdgeAngleMeasurement)tool.CurrentMeasurement;
        Assert.That(angle.Evaluate().Value, Is.EqualTo(60).Within(_Precision));

        // Between +X and the opposite of the 60° line
        _MoveTo(new Pnt(3, -2, 0));
        Assert.That((angle.ReverseA, angle.ReverseB), Is.EqualTo((false, true)));
        Assert.That(angle.Evaluate().Value, Is.EqualTo(120).Within(_Precision));

        // The opposite sector, in its middle at 210°
        _MoveTo(new Pnt(-3.5, -2, 0));
        Assert.That((angle.ReverseA, angle.ReverseB), Is.EqualTo((true, true)));
        Assert.That(angle.Evaluate().Value, Is.EqualTo(60).Within(_Precision));
    }

    #endregion
}
