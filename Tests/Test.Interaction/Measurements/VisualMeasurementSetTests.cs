using System;
using System.IO;
using System.Linq;
using Macad.Common;
using Macad.Core;
using Macad.Core.Measurements;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction.Visual;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Measurements;

[TestFixture]
public class VisualMeasurementSetTests
{
    const string _BasePath = @"Interaction\Measurements\VisualMeasurementSet";
    const double _Precision = 1e-6;

    Body _BoxBody;
    Box _Box;
    Body _CylinderBody;
    Cylinder _Cylinder;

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
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        Context.Current.Deinit();
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    static readonly Dir _TowardsViewer = new(1, -1, 1);

    //--------------------------------------------------------------------------------------------------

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

    MeasureReference _CylinderTopCircle()
    {
        var edge = _Cylinder.GetBRep().Edges().Single(e =>
        {
            var adaptor = new BRepAdaptor_Curve(e);
            return adaptor.GetCurveType() == GeomAbs_CurveType.Circle && adaptor.Circle().Location().Z > 5;
        });
        return new MeasureReference(_CylinderBody, _Cylinder.GetSubshapeReference(edge));
    }

    //--------------------------------------------------------------------------------------------------

    MeasurementSet _CreateSet()
    {
        var set = MeasurementSet.Create();

        // Length of the front top edge, a diagonal distance across the box, and the cylinder radius
        var edgeLength = new EdgeLengthMeasurement(_BoxEdge(new Pnt(0, 0, 10), new Pnt(20, 0, 10)));
        var distance = new PointDistanceMeasurement(_BoxVertex(new Pnt(0, 10, 0)), _BoxVertex(new Pnt(20, 10, 10)));
        var radius = new RadiusMeasurement(_CylinderTopCircle());
        foreach (var measurement in new Measurement[] { edgeLength, distance, radius })
        {
            measurement.PlaceAutomatically(_TowardsViewer);
            set.Add(measurement);
        }

        Context.Current.Document.Add(set);
        return set;
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Normal()
    {
        var ctx = Context.Current;
        _CreateSet();

        ctx.ViewportController.ZoomFitAll();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "Normal"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OwnColor()
    {
        var ctx = Context.Current;
        var set = _CreateSet();
        set.Color = new Color(0.3f, 0.6f, 1.0f);

        ctx.ViewportController.ZoomFitAll();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "OwnColor"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Selected()
    {
        var ctx = Context.Current;
        var set = _CreateSet();

        ctx.ViewportController.ZoomFitAll();
        ctx.WorkspaceController.Selection.SelectEntity(set);
        ctx.WorkspaceController.Invalidate();
        Assert.That(ctx.WorkspaceController.VisualObjects.Get(set).IsSelected, Is.True);
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "Selected"));

        ctx.WorkspaceController.Selection.SelectEntity(null);
        ctx.WorkspaceController.Invalidate();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "Normal"));
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(VisualParameterSet.HighlightStyles.Modern)]
    [TestCase(VisualParameterSet.HighlightStyles.Classic)]
    public void ClickSelectsTheSet(VisualParameterSet.HighlightStyles highlightStyle)
    {
        var ctx = Context.Current;
        var paramSet = ctx.Parameters.Get<VisualParameterSet>();
        paramSet.HighlightStyle = highlightStyle;
        try
        {
            var set = _CreateSet();

            ctx.ViewportController.ZoomFitAll();
            var visual = (VisualMeasurementSet)ctx.WorkspaceController.VisualObjects.Get(set);
            Assert.That(visual.IsSelectable, Is.True);

            // The radius label, right of the cylinder: the whole set is highlighted, in the highlight
            // colour; with the modern style as an outline
            ctx.MoveTo(420, 288);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, $"Hover{highlightStyle}"));

            ctx.ClickAt(420, 288);
            Assert.That(ctx.WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { set }));
            ctx.MoveTo(0, 0);

            // The first click selects the whole set
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "Selected"));
        }
        finally
        {
            paramSet.HighlightStyle = VisualParameterSet.HighlightStyles.Modern;
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LabelIsSelectableOverItsWholeWidth()
    {
        var ctx = Context.Current;

        // A vertical dimension right of the box, seen from the front: the pill sticks out sideways,
        // far beyond the lines
        var set = MeasurementSet.Create();
        var edgeLength = new EdgeLengthMeasurement(_BoxEdge(new Pnt(20, 0, 0), new Pnt(20, 0, 10)));
        edgeLength.PlaceAutomatically(new Dir(0, -1, 0));
        set.Add(edgeLength);
        ctx.Document.Add(set);
        ctx.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.Yneg);
        ctx.ViewportController.ZoomFitAll();

        Assert.That(ctx.ViewportController.PointToScreen(edgeLength.Evaluate().Geometry.LabelAnchor, out int x, out int y), Is.True);
        ctx.ClickAt(x + 30, y);
        Assert.That(ctx.WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { set }), "The outer end of the pill");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Broken()
    {
        var ctx = Context.Current;
        var set = _CreateSet();
        ctx.ViewportController.ZoomFitAll();

        ctx.Document.Remove(_BoxBody);
        _BoxBody.Remove();
        Assert.That(set.Measurements[0].Evaluate().State, Is.EqualTo(MeasurementState.Broken));

        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "Broken"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OriginalSizeAndOverride()
    {
        var ctx = Context.Current;
        var set = _CreateSet();
        ctx.ViewportController.ZoomFitAll();

        ctx.Document.Settings.Scale = 10;
        ctx.Workspace.DisplayMode = DisplayMode.Original;
        set.Measurements[0].ValueOverride = 25;
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();

        // Override: solid underline; Original size: dotted underline
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "OriginalSizeAndOverride"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FollowsMovedBody()
    {
        var ctx = Context.Current;
        var set = _CreateSet();
        ctx.ViewportController.ZoomFitAll();

        _CylinderBody.Position = new Pnt(35, 5, 8);
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "FollowsMovedBody"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void HiddenAndRemovedSetsAreNotDrawn()
    {
        var ctx = Context.Current;
        var set = _CreateSet();
        ctx.ViewportController.ZoomFitAll();

        set.IsVisible = false;
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        Assert.That(ctx.WorkspaceController.VisualObjects.Get(set), Is.Null);
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "NoMeasurements"));

        set.IsVisible = true;
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        Assert.That(ctx.WorkspaceController.VisualObjects.Get(set), Is.Not.Null);

        ctx.Document.Remove(set);
        set.Remove();
        ctx.WorkspaceController.Invalidate();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "NoMeasurements"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SelectedHiddenSetShowsAsGhost()
    {
        var ctx = Context.Current;
        var set = _CreateSet();
        ctx.ViewportController.ZoomFitAll();
        set.IsVisible = false;
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();

        ctx.WorkspaceController.Selection.SelectEntity(set);
        ctx.WorkspaceController.Invalidate();
        Assert.That(set.IsVisible, Is.False);
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "Ghost"));

        ctx.WorkspaceController.Selection.SelectEntity(null);
        ctx.WorkspaceController.Invalidate();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "NoMeasurements"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IsolateShowsOnlyAnIsolatedSet()
    {
        var ctx = Context.Current;
        var set = _CreateSet();
        ctx.ViewportController.ZoomFitAll();
        var visual = ctx.WorkspaceController.VisualObjects.Get(set);

        ctx.WorkspaceController.VisualObjects.SetIsolatedEntities(new InteractiveEntity[] { _BoxBody });
        Assert.That(ctx.WorkspaceController.AisContext.IsDisplayed(visual.AisObject), Is.False);

        ctx.WorkspaceController.VisualObjects.SetIsolatedEntities(new InteractiveEntity[] { _BoxBody, set });
        Assert.That(ctx.WorkspaceController.AisContext.IsDisplayed(visual.AisObject), Is.True);

        ctx.WorkspaceController.VisualObjects.SetIsolatedEntities(null);
        Assert.That(ctx.WorkspaceController.AisContext.IsDisplayed(visual.AisObject), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LockedLayerIsNotSelectable()
    {
        var ctx = Context.Current;
        var set = _CreateSet();
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        var visual = ctx.WorkspaceController.VisualObjects.Get(set);
        Assert.That(visual.IsSelectable, Is.True);

        set.Layer.IsLocked = true;
        Assert.That(visual.IsSelectable, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ZoomFitIncludesMeasurements()
    {
        var ctx = Context.Current;
        var set = _CreateSet();
        set.Measurements[2].OffsetDistance = 60;
        var leaderEnd = set.Measurements[2].Evaluate().Geometry.LabelAnchor;
        Assert.That(new Pnt(35, 5, 10).Distance(leaderEnd), Is.EqualTo(65).Within(_Precision));
        Assert.That(set.GetBoundingBox().IsOut(leaderEnd), Is.False);

        Macad.Interaction.Panels.DocumentExplorerPanelModel.ZoomFitCommand.Execute(set);
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "ZoomFitSet"));

        ctx.ViewportController.ZoomFitAll();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "ZoomFitAll"));
    }

    //--------------------------------------------------------------------------------------------------

    #region Scratch set

    MeasurementSet _CreateScratchSet()
    {
        var ctx = Context.Current;
        var scratch = ctx.WorkspaceController.ScratchMeasurementSet;
        var edgeLength = new EdgeLengthMeasurement(_BoxEdge(new Pnt(0, 0, 10), new Pnt(20, 0, 10)));
        var radius = new RadiusMeasurement(_CylinderTopCircle());
        foreach (var measurement in new Measurement[] { edgeLength, radius })
        {
            measurement.PlaceAutomatically(_TowardsViewer);
            scratch.Add(measurement);
        }
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        return scratch;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ScratchSet()
    {
        var ctx = Context.Current;
        _CreateScratchSet();

        // Fixed scratch colour, italic labels
        ctx.ViewportController.ZoomFitAll();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "ScratchSet"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ScratchSetIgnoresLayers()
    {
        var ctx = Context.Current;
        var scratch = _CreateScratchSet();
        var visual = ctx.WorkspaceController.VisualObjects.Get(scratch);

        ctx.Layers.Default.IsVisible = false;
        ctx.Layers.Default.IsLocked = true;
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        Assert.That(ctx.WorkspaceController.VisualObjects.Get(scratch), Is.SameAs(visual));
        Assert.That(ctx.WorkspaceController.AisContext.IsDisplayed(visual.AisObject), Is.True);
        Assert.That(visual.IsSelectable, Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IsolateKeepsTheScratchSetVisible()
    {
        var ctx = Context.Current;
        var scratch = _CreateScratchSet();
        var visual = ctx.WorkspaceController.VisualObjects.Get(scratch);

        ctx.WorkspaceController.VisualObjects.SetIsolatedEntities(new InteractiveEntity[] { _BoxBody });
        Assert.That(ctx.WorkspaceController.AisContext.IsDisplayed(visual.AisObject), Is.True);

        ctx.WorkspaceController.VisualObjects.SetIsolatedEntities(null);
        Assert.That(ctx.WorkspaceController.AisContext.IsDisplayed(visual.AisObject), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShowHideAndClearTheScratchSet()
    {
        var ctx = Context.Current;
        var scratch = _CreateScratchSet();
        ctx.ViewportController.ZoomFitAll();

        Macad.Interaction.MeasurementCommands.ToggleScratchSetVisibility.Execute();
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        Assert.That(ctx.EditorState.IsScratchMeasurementSetVisible, Is.False);
        Assert.That(ctx.WorkspaceController.VisualObjects.Get(scratch), Is.Null);

        Macad.Interaction.MeasurementCommands.ToggleScratchSetVisibility.Execute();
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        Assert.That(ctx.WorkspaceController.VisualObjects.Get(scratch), Is.Not.Null);

        var visual = ctx.WorkspaceController.VisualObjects.Get(scratch);
        Assert.That(ctx.WorkspaceController.AisContext.IsDisplayed(visual.AisObject), Is.True);

        // Clear keeps the Scratch set, its visual draws nothing
        Macad.Interaction.MeasurementCommands.ClearScratchMeasurementSet.Execute();
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        Assert.That(scratch.Measurements, Is.Empty);
        Assert.That(ctx.WorkspaceController.ScratchMeasurementSet, Is.SameAs(scratch));
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "ScratchCleared"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ClickSelectsTheScratchSet()
    {
        var ctx = Context.Current;
        var scratch = _CreateScratchSet();
        ctx.ViewportController.ZoomFitAll();

        // The radius label, right of the cylinder
        ctx.ClickAt(420, 288);
        Assert.That(ctx.WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { scratch }));
        Assert.That(ctx.WorkspaceController.CurrentEditor, Is.InstanceOf<Macad.Interaction.Editors.Measurements.MeasurementSetEditor>());
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreatedSetChangesToTheSetColor()
    {
        var ctx = Context.Current;
        _CreateScratchSet();
        ctx.ViewportController.ZoomFitAll();

        Macad.Interaction.MeasurementCommands.CreateSetFromScratchSet.Execute();
        ctx.WorkspaceController.Selection.SelectEntity(null);
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "CreatedFromScratch"));
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Angles

    /// <summary>
    /// A body holding a single straight line, from a sketch in the XY plane at the given height.
    /// </summary>
    MeasureReference _Line(Pnt2d start, Pnt2d end, double? pickParameter = null, double z = 0)
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        sketch.Points.Add(0, start);
        sketch.Points.Add(1, end);
        sketch.Segments.Add(0, new SketchSegmentLine(0, 1));
        var body = Body.Create(sketch);
        body.Position = new Pnt(0, 0, z);
        Context.Current.Document.Add(body);

        var edge = sketch.GetBRep().Edges().Single();
        return new MeasureReference(body, sketch.GetSubshapeReference(edge), null, pickParameter);
    }

    //--------------------------------------------------------------------------------------------------

    MeasurementSet _CreateSetWith(params Measurement[] measurements)
    {
        var measurementSet = MeasurementSet.Create();
        foreach (var measurement in measurements)
        {
            measurementSet.Add(measurement);
        }
        Context.Current.Document.Add(measurementSet);
        Context.Current.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        return measurementSet;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Angle()
    {
        var ctx = Context.Current;

        // On the top face of the box: 90° at its back left corner, and the reflex angle at the front left
        var inner = new PointAngleMeasurement(_BoxVertex(new Pnt(20, 10, 10)), _BoxVertex(new Pnt(0, 10, 10)), _BoxVertex(new Pnt(0, 0, 10)))
        {
            OffsetDistance = 5
        };
        var reflex = new PointAngleMeasurement(_BoxVertex(new Pnt(20, 0, 10)), _BoxVertex(new Pnt(0, 0, 10)), _BoxVertex(new Pnt(0, 10, 10)), reflex: true)
        {
            OffsetDistance = 3
        };
        _CreateSetWith(inner, reflex);

        ctx.ViewportController.ZoomFitAll();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "Angle"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeAngleWithVirtualIntersection()
    {
        var ctx = Context.Current;

        // The line of B meets the end of A, B itself starts further out
        var angle = new EdgeAngleMeasurement(_Line(new Pnt2d(-30, 0), new Pnt2d(-20, 0)), _Line(new Pnt2d(-15, 5), new Pnt2d(-5, 15)))
        {
            OffsetDistance = 4
        };
        var measurementSet = _CreateSetWith(angle);
        Assert.That(angle.Configuration, Is.EqualTo(EdgeAngleConfiguration.VirtualIntersection));

        Macad.Interaction.Panels.DocumentExplorerPanelModel.ZoomFitCommand.Execute(measurementSet);
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "EdgeAngleVirtualIntersection"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeAngleOfParallelEdges()
    {
        var ctx = Context.Current;

        var angle = new EdgeAngleMeasurement(_Line(new Pnt2d(-30, 0), new Pnt2d(-20, 0)), _Line(new Pnt2d(-30, 8), new Pnt2d(-20, 8)));
        var measurementSet = _CreateSetWith(angle);
        Assert.That(angle.Configuration, Is.EqualTo(EdgeAngleConfiguration.Parallel));

        // A small "∥ 0°" label between the edges
        Macad.Interaction.Panels.DocumentExplorerPanelModel.ZoomFitCommand.Execute(measurementSet);
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "EdgeAngleParallel"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeAngleOfSkewEdges()
    {
        var ctx = Context.Current;

        // A along X at z = 0, B at 60° in the plane z = 8, starting above A
        var a = _Line(new Pnt2d(-30, 0), new Pnt2d(-20, 0), 0.9);
        var b = _Line(new Pnt2d(-25, 0), new Pnt2d(-20, 5 * Math.Sqrt(3)), null, 8);
        var angle = new EdgeAngleMeasurement(a, b)
        {
            OffsetDistance = 4
        };
        var measurementSet = _CreateSetWith(angle);
        Assert.That(angle.Configuration, Is.EqualTo(EdgeAngleConfiguration.Skew));

        Macad.Interaction.Panels.DocumentExplorerPanelModel.ZoomFitCommand.Execute(measurementSet);
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "EdgeAngleSkew"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UndefinedAngleShowsAWarning()
    {
        var ctx = Context.Current;

        // Start and vertex coincide
        var angle = new PointAngleMeasurement(_BoxVertex(new Pnt(0, 0, 10)), _BoxVertex(new Pnt(0, 0, 10)), _BoxVertex(new Pnt(20, 0, 10)));
        _CreateSetWith(angle);
        Assert.That(angle.Evaluate().State, Is.EqualTo(MeasurementState.Undefined));

        // "—" with the warning symbol, not drawn as Broken
        ctx.ViewportController.ZoomFitAll();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "AngleUndefined"));
    }

    #endregion
}
