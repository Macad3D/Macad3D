using System;
using System.Linq;
using System.Reflection;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Drawing;
using Macad.Core.Measurements;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Occt.Helper;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Drawings;

[TestFixture]
public class MeasurementSetDrawingTests
{
    const double _Precision = 1e-6;

    // Seen from the top: the drawing's x and y are the world's
    static readonly Ax3 _TopProjection = new(Pnt.Origin, Dir.DZ, Dir.DX);

    // An oblique view, in which the box's edges are shortened
    static readonly Ax3 _IsoProjection = new(Pnt.Origin, new Vec(1, 1, 1).ToDir(), new Vec(1, -1, 0).ToDir());

    // Seen from the front: the drawing's x and y are the world's x and z
    static readonly Ax3 _FrontProjection = new(Pnt.Origin, Dir.DY.Reversed(), Dir.DX);

    Model _Model;
    Box _Box;
    Body _BoxBody;
    MeasurementSet _Set;
    Cylinder _Cylinder; // Created by _AddRadius
    Body _CylinderBody;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithDefault();
        _Model = CoreContext.Current.Document;

        // Box 20 x 10 x 10 at the origin
        _Box = Box.Create(20, 10, 10);
        _BoxBody = TestGeomGenerator.CreateBody(_Box, Pnt.Origin);
        _Model.Add(_BoxBody);

        _Set = MeasurementSet.Create();
        _Model.Add(_Set);

        _Cylinder = null;
        _CylinderBody = null;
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

    PointDistanceMeasurement _AddDistance(Pnt start, Pnt end, Dir offsetDirection, double offsetDistance)
    {
        var distance = new PointDistanceMeasurement(_BoxVertex(start), _BoxVertex(end))
        {
            OffsetDirection = offsetDirection,
            OffsetDistance = offsetDistance
        };
        _Set.Add(distance);
        return distance;
    }

    //--------------------------------------------------------------------------------------------------

    static Pnt2d _Project(Ax3 projection, Pnt point)
    {
        return new Pln(projection).Parameters(point);
    }

    //--------------------------------------------------------------------------------------------------

    static (MeasurementSetDrawing Element, Drawing Drawing) _CreateDrawing(MeasurementSet set, Ax3 projection)
    {
        var element = MeasurementSetDrawing.Create(set, projection);
        var drawing = new Drawing();
        drawing.Add(element);
        return (element, drawing);
    }

    //--------------------------------------------------------------------------------------------------

    static LengthDimension _SingleLength(MeasurementSetDrawing element)
    {
        Assert.That(element.Elements.Count, Is.EqualTo(1));
        return element.Elements.Single() as LengthDimension;
    }

    //--------------------------------------------------------------------------------------------------

    PointAngleMeasurement _AddPointAngle(Pnt start, Pnt vertex, Pnt end, double radius)
    {
        var angle = new PointAngleMeasurement(_BoxVertex(start), _BoxVertex(vertex), _BoxVertex(end))
        {
            OffsetDistance = radius
        };
        _Set.Add(angle);
        return angle;
    }

    //--------------------------------------------------------------------------------------------------

    EdgeAngleMeasurement _AddEdgeAngle(MeasureReference a, MeasureReference b, double radius)
    {
        var angle = new EdgeAngleMeasurement(a, b)
        {
            OffsetDistance = radius
        };
        _Set.Add(angle);
        return angle;
    }

    //--------------------------------------------------------------------------------------------------

    // A body of a single line in the XY plane
    MeasureReference _LineEdge(double x1, double y1, double x2, double y2)
    {
        var sketch = Sketch.Create();
        new SketchBuilder(sketch).Line(x1, y1, x2, y2);
        var body = Body.Create(sketch);
        _Model.Add(body);
        return new MeasureReference(body, sketch.GetSubshapeReference(sketch.GetBRep().Edges().Single()));
    }

    //--------------------------------------------------------------------------------------------------

    // The circle on top of a cylinder of radius 5 and height 10, standing at (50, 0, 0)
    RadiusMeasurement _AddRadius(RadiusMode mode, Dir leaderDirection, double leaderLength)
    {
        if (_Cylinder == null)
        {
            _Cylinder = Cylinder.Create(5, 10);
            _CylinderBody = TestGeomGenerator.CreateBody(_Cylinder, new Pnt(50, 0, 0));
            _Model.Add(_CylinderBody);
        }
        var circle = _Cylinder.GetBRep().Edges().Single(e => new BRepAdaptor_Curve(e).GetCurveType() == GeomAbs_CurveType.Circle
                                                            && new BRepAdaptor_Curve(e).Circle().Location().Z > 5);
        var radius = new RadiusMeasurement(new MeasureReference(_CylinderBody, _Cylinder.GetSubshapeReference(circle)), mode)
        {
            OffsetDirection = leaderDirection,
            OffsetDistance = leaderLength
        };
        _Set.Add(radius);
        return radius;
    }

    //--------------------------------------------------------------------------------------------------

    // The length of the arc on top of a quarter cylinder of radius 30 and height 10, standing at (40, -10, 0)
    EdgeLengthMeasurement _AddArcLength(double offset)
    {
        var segment = Cylinder.Create(30, 10);
        segment.SegmentAngle = 90;
        var body = Body.Create(segment);
        body.Position = new Pnt(40, -10, 0);
        _Model.Add(body);
        return _AddCurveLength(TestMeasurementGenerator.GetCircularEdge(body, segment, 10), new Vec(1, 1, 0).ToDir(), offset);
    }

    //--------------------------------------------------------------------------------------------------

    static Pnt _OnSegmentArc(double radius, double angleDeg)
    {
        return _OnArc(new Pnt(40, -10, 10), Dir.DX, Dir.DY, radius, angleDeg);
    }

    //--------------------------------------------------------------------------------------------------

    // The length of the circle on top of a cylinder of radius 20 and height 15, standing at the origin
    EdgeLengthMeasurement _AddCircleLength(Dir leaderDirection, double leaderLength)
    {
        var cylinder = Cylinder.Create(20, 15);
        var body = TestGeomGenerator.CreateBody(cylinder, Pnt.Origin);
        _Model.Add(body);
        return _AddCurveLength(TestMeasurementGenerator.GetCircularEdge(body, cylinder, 15), leaderDirection, leaderLength);
    }

    //--------------------------------------------------------------------------------------------------

    // The length of a single curve in the XY plane
    EdgeLengthMeasurement _AddSketchCurve(Action<SketchBuilder> build, Dir offsetDirection, double offset)
    {
        var sketch = Sketch.Create();
        build(new SketchBuilder(sketch));
        var body = Body.Create(sketch);
        _Model.Add(body);
        var edge = sketch.GetBRep().Edges().Single();
        return _AddCurveLength(new MeasureReference(body, sketch.GetSubshapeReference(edge)), offsetDirection, offset);
    }

    //--------------------------------------------------------------------------------------------------

    EdgeLengthMeasurement _AddCurveLength(MeasureReference edge, Dir offsetDirection, double offset)
    {
        var length = new EdgeLengthMeasurement(edge)
        {
            OffsetDirection = offsetDirection,
            OffsetDistance = offset
        };
        _Set.Add(length);
        return length;
    }

    //--------------------------------------------------------------------------------------------------

    static void _AssertArcSymbol(DrawingElement element, Pnt2d textOrigin, double textRotation, bool expected)
    {
        var recorder = new TestDrawingRenderer();
        Assert.That(element.Render(recorder));
        var symbol = DrawingRenderHelper.GetArcSymbolPoints(textOrigin, textRotation, DrawingRenderHelper.GetDefaultFontStyle());
        Assert.That(symbol.All(point => recorder.Points.Any(drawn => drawn.IsEqual(point, _Precision))), Is.EqualTo(expected), "Arc symbol");
    }

    //--------------------------------------------------------------------------------------------------

    static AngleDimension _SingleAngle(MeasurementSetDrawing element)
    {
        Assert.That(element.Elements.Count, Is.EqualTo(1));
        return element.Elements.Single() as AngleDimension;
    }

    //--------------------------------------------------------------------------------------------------

    // The point of the measurement's arc at an angle from the start arm, in a plane given by two directions
    static Pnt _OnArc(Pnt vertex, Dir startArm, Dir towardsEnd, double radius, double angleDeg)
    {
        return vertex.Translated(startArm.ToVec().Multiplied(radius * Math.Cos(angleDeg.ToRad())))
                     .Translated(towardsEnd.ToVec().Multiplied(radius * Math.Sin(angleDeg.ToRad())));
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Mapping

    [Test]
    public void DistanceBecomesLengthDimension()
    {
        _AddDistance(new Pnt(0, 0, 0), new Pnt(20, 0, 0), Dir.DY.Reversed(), 5);
        var (element, _) = _CreateDrawing(_Set, _TopProjection);

        var dim = _SingleLength(element);
        Assert.That(dim, Is.Not.Null);
        Assert.That(dim.FirstPoint.IsEqual(new Pnt2d(0, 0), _Precision));
        Assert.That(dim.SecondPoint.IsEqual(new Pnt2d(20, 0), _Precision));
        Assert.That(dim.Position.Y, Is.EqualTo(-5).Within(_Precision));
        Assert.That(dim.ExtensionDirection, Is.Null, "Square in a view showing the true shape");
        Assert.That(dim.MeasuredValue, Is.EqualTo(20).Within(_Precision));
        Assert.That(dim.AutoText);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ObliqueView()
    {
        var offsetDirection = Dir.DY.Reversed();
        _AddDistance(new Pnt(0, 0, 0), new Pnt(20, 0, 0), offsetDirection, 5);
        var (element, _) = _CreateDrawing(_Set, _IsoProjection);

        var dim = _SingleLength(element);
        var first = _Project(_IsoProjection, new Pnt(0, 0, 0));
        var second = _Project(_IsoProjection, new Pnt(20, 0, 0));
        Assert.That(dim.FirstPoint.IsEqual(first, _Precision));
        Assert.That(dim.SecondPoint.IsEqual(second, _Precision));
        Assert.That(first.Distance(second), Is.LessThan(19), "The view shortens the span");

        // The extension lines follow the projected offset
        var projectedOffset = new Vec2d(_Project(_IsoProjection, Pnt.Origin), _Project(_IsoProjection, Pnt.Origin.Translated(offsetDirection.ToVec())));
        Assert.That(dim.ExtensionDirection, Is.Not.Null);
        Assert.That(Math.Abs(dim.ExtensionDirection.Value.ToVec().Crossed(projectedOffset.Normalized())), Is.LessThan(1e-6));

        // The dimension line goes through the projected offset span
        var offsetStart = _Project(_IsoProjection, new Pnt(0, -5, 0));
        Assert.That(new gp_Lin2d(offsetStart, new Vec2d(first, second).ToDir()).Distance(dim.Position), Is.LessThan(_Precision));
        Assert.That(dim.ComputeParameters(out var p));
        Assert.That(first.Translated(p.DimensionOffset).IsEqual(offsetStart, _Precision));

        // The text shows the true value
        Assert.That(dim.MeasuredValue, Is.EqualTo(20).Within(_Precision));
        Assert.That(dim.Text, Is.EqualTo("20.00 mm"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ValueOverrideIsShown()
    {
        var distance = _AddDistance(new Pnt(0, 0, 0), new Pnt(20, 0, 0), Dir.DY.Reversed(), 5);
        distance.ValueOverride = 25;
        var (element, _) = _CreateDrawing(_Set, _TopProjection);

        Assert.That(_SingleLength(element).MeasuredValue, Is.EqualTo(25).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TextFormat()
    {
        _AddDistance(new Pnt(0, 0, 0), new Pnt(20, 0, 0), Dir.DY.Reversed(), 5);
        var (element, drawing) = _CreateDrawing(_Set, _TopProjection);

        // Without a format of the drawing, the measurement's formatting
        var dim = _SingleLength(element);
        Assert.That(dim.TextFormat, Is.EqualTo(DimensionTextFormat.Default));
        dim.ComputeParameters(out _);
        Assert.That(dim.Text, Is.EqualTo("20.00 mm"));

        // The drawing's format wins, also when it is set later
        drawing.DimensionTextFormat = DimensionTextFormat.Classic;
        dim = _SingleLength(element);
        dim.ComputeParameters(out _);
        Assert.That(dim.Text, Is.EqualTo("20.0"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void StraightEdgeLengthBecomesLengthDimension()
    {
        var length = new EdgeLengthMeasurement(_BoxEdge(new Pnt(0, 0, 0), new Pnt(20, 0, 0)))
        {
            OffsetDirection = Dir.DY.Reversed(),
            OffsetDistance = 5
        };
        _Set.Add(length);
        var (element, _) = _CreateDrawing(_Set, _TopProjection);

        var dim = _SingleLength(element);
        Assert.That(dim, Is.Not.Null);
        Assert.That(dim.FirstPoint.Distance(dim.SecondPoint), Is.EqualTo(20).Within(_Precision));
        Assert.That(dim.MeasuredValue, Is.EqualTo(20).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OpenArcLengthBecomesArcLengthDimension()
    {
        _AddArcLength(8);
        var (element, _) = _CreateDrawing(_Set, _TopProjection);

        Assert.That(element.Elements.Count, Is.EqualTo(1));
        var dim = element.Elements.Single() as ArcLengthDimension;
        Assert.That(dim, Is.Not.Null);
        Assert.That(dim.CenterPoint.IsEqual(new Pnt2d(40, -10), _Precision));
        Assert.That(dim.FirstPoint.IsEqual(new Pnt2d(70, -10), _Precision));
        Assert.That(dim.SecondPoint.IsEqual(new Pnt2d(40, 20), _Precision));
        Assert.That(dim.ArcXAxis, Is.Null, "Circular in a view showing the true shape");
        Assert.That(dim.ArcYAxis, Is.Null);
        Assert.That(dim.MeasuredValue, Is.EqualTo(15 * Math.PI).Within(1e-4));
        Assert.That(dim.TextFormat, Is.EqualTo(DimensionTextFormat.Default));

        var p = dim.ComputeParameters();
        Assert.That(p.ArcMiddle.IsEqual(_Project(_TopProjection, _OnSegmentArc(38, 45)), _Precision));
        Assert.That(p.FirstExtensionEnd.IsEqual(new Pnt2d(80, -10), _Precision));
        Assert.That(dim.Text, Is.EqualTo("47.12 mm"));
        _AssertArcSymbol(dim, p.TextOrigin, p.TextRotation, true);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OpenArcLengthInObliqueView()
    {
        _AddArcLength(8);
        var (element, _) = _CreateDrawing(_Set, _IsoProjection);

        var dim = element.Elements.Single() as ArcLengthDimension;
        Assert.That(dim, Is.Not.Null);
        Assert.That(dim.CenterPoint.IsEqual(_Project(_IsoProjection, new Pnt(40, -10, 10)), _Precision));
        Assert.That(dim.FirstPoint.IsEqual(_Project(_IsoProjection, _OnSegmentArc(30, 0)), _Precision));
        Assert.That(dim.SecondPoint.IsEqual(_Project(_IsoProjection, _OnSegmentArc(30, 90)), _Precision));
        Assert.That(dim.ArcXAxis, Is.Not.Null);
        Assert.That(dim.ArcYAxis, Is.Not.Null);

        // The dimension arc is the arc moved outwards in its plane, then projected
        var p = dim.ComputeParameters();
        Assert.That(p.FirstArrow.Location.IsEqual(_Project(_IsoProjection, _OnSegmentArc(38, 0)), _Precision));
        Assert.That(p.ArcMiddle.IsEqual(_Project(_IsoProjection, _OnSegmentArc(38, 45)), _Precision));
        Assert.That(p.SecondArrow.Location.IsEqual(_Project(_IsoProjection, _OnSegmentArc(38, 90)), _Precision));

        Assert.That(dim.MeasuredValue, Is.EqualTo(15 * Math.PI).Within(1e-4), "The true length");
        Assert.That(dim.Text, Is.EqualTo("47.12 mm"));
        _AssertArcSymbol(dim, p.TextOrigin, p.TextRotation, true);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OpenArcLengthSeenFromBelow()
    {
        // The arc turns the other way round
        _AddArcLength(8);
        var projection = new Ax3(Pnt.Origin, Dir.DZ.Reversed(), Dir.DX);
        var (element, _) = _CreateDrawing(_Set, projection);

        var dim = element.Elements.Single() as ArcLengthDimension;
        Assert.That(dim, Is.Not.Null);
        Assert.That(dim.FirstPoint.IsEqual(_Project(projection, _OnSegmentArc(30, 90)), _Precision));
        Assert.That(dim.SecondPoint.IsEqual(_Project(projection, _OnSegmentArc(30, 0)), _Precision));
        Assert.That(dim.ComputeParameters().ArcMiddle.IsEqual(_Project(projection, _OnSegmentArc(38, 45)), _Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(1, 0, 0)]
    [TestCase(1, 1, 0)]
    [TestCase(0, -1, 0)]
    public void OpenArcLengthSeenEdgeOnBecomesLeader(double dx, double dy, double dz)
    {
        // Seen from the front, the arc is a line. Wherever the offset points in the arc's plane, the leader
        // stands square to that line instead of lying on it.
        _AddArcLength(8).OffsetDirection = new Vec(dx, dy, dz).ToDir();
        var (element, _) = _CreateDrawing(_Set, _FrontProjection);

        Assert.That(element.Elements.Count, Is.EqualTo(1));
        var leader = element.Elements.Single() as Leader;
        Assert.That(leader, Is.Not.Null);
        var middle = _Project(_FrontProjection, _OnSegmentArc(30, 45));
        Assert.That(leader.TipPoint.IsEqual(middle, _Precision), "The middle of the curve");
        Assert.That(leader.Position.IsEqual(middle.Translated(new Vec2d(0, 8)), _Precision));
        Assert.That(leader.ArcSymbol);
        Assert.That(leader.MeasuredValue, Is.EqualTo(15 * Math.PI).Within(1e-4));

        var p = leader.ComputeParameters();
        Assert.That(leader.Text, Is.EqualTo("47.12 mm"));
        _AssertArcSymbol(leader, p.TextOrigin, p.TextRotation, true);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LeaderOfAnArcSeenEdgeOnFollowsAnOffsetOutOfItsPlane()
    {
        _AddArcLength(8).OffsetDirection = new Vec(0, 0, -1).ToDir();
        var (element, _) = _CreateDrawing(_Set, _FrontProjection);

        var leader = element.Elements.Single() as Leader;
        Assert.That(leader.Position.IsEqual(leader.TipPoint.Translated(new Vec2d(0, -8)), _Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OtherOpenCurveLengthBecomesLeader()
    {
        // Symmetric, so its middle is on the axis; the curve is planar in XY
        var length = _AddCurveLength(TestMeasurementGenerator.CreateBezierEdge(new Pnt2d(20, 0), new Pnt2d(0, 10), new Pnt2d(20, 10)), Dir.DY, 8);
        var middle = new Pnt(10, 7.5, 0);
        foreach (var projection in new[] { _TopProjection, _IsoProjection, _FrontProjection })
        {
            var (element, _) = _CreateDrawing(_Set, projection);
            Assert.That(element.Elements.Count, Is.EqualTo(1));
            var leader = element.Elements.Single() as Leader;
            Assert.That(leader, Is.Not.Null);
            Assert.That(leader.TipPoint.IsEqual(_Project(projection, middle), 1e-3));
            Assert.That(leader.ArcSymbol);
            Assert.That(leader.MeasuredValue, Is.EqualTo(length.Evaluate().Value).Within(_Precision));

            // Along the placement; in the front view that points to the viewer, so square to the curve
            var knee = projection.Direction.IsEqual(_FrontProjection.Direction, 1e-9)
                           ? _Project(projection, middle).Translated(new Vec2d(0, 8))
                           : _Project(projection, middle.Translated(new Vec(0, 8, 0)));
            Assert.That(leader.Position.IsEqual(knee, 1e-3));

            var p = leader.ComputeParameters();
            _AssertArcSymbol(leader, p.TextOrigin, p.TextRotation, true);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ClosedCircleLengthBecomesLeader()
    {
        _AddCircleLength(Dir.DX, 12);
        foreach (var projection in new[] { _TopProjection, _IsoProjection, _FrontProjection })
        {
            var (element, _) = _CreateDrawing(_Set, projection);
            Assert.That(element.Elements.Count, Is.EqualTo(1));
            var leader = element.Elements.Single() as Leader;
            Assert.That(leader, Is.Not.Null);
            Assert.That(leader.TipPoint.IsEqual(_Project(projection, new Pnt(20, 0, 15)), _Precision), "The leader point of the measurement");
            Assert.That(leader.Position.IsEqual(_Project(projection, new Pnt(32, 0, 15)), _Precision), "Outwards");
            Assert.That(leader.ArcSymbol, Is.False);
            Assert.That(leader.MeasuredValue, Is.EqualTo(40 * Math.PI).Within(1e-4));
            Assert.That(leader.TextFormat, Is.EqualTo(DimensionTextFormat.Default));

            var p = leader.ComputeParameters();
            Assert.That(leader.Text, Is.EqualTo("125.66 mm"));
            _AssertArcSymbol(leader, p.TextOrigin, p.TextRotation, false);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(0, -1)] // Towards the viewer
    [TestCase(1, -1)] // Seen along the circle
    public void LeaderOfACircleSeenEdgeOnDoesNotLieOnIt(double dx, double dy)
    {
        var direction = new Vec(dx, dy, 0).ToDir();
        _AddCircleLength(direction, 12);
        var (element, _) = _CreateDrawing(_Set, _FrontProjection);

        var leader = element.Elements.Single() as Leader;
        var tip = new Pnt2d(20 * direction.X, 15);
        Assert.That(leader.TipPoint.IsEqual(tip, _Precision));
        Assert.That(leader.Position.IsEqual(tip.Translated(new Vec2d(0, 12)), _Precision));
        Assert.That(leader.ArcSymbol, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OtherClosedCurveLengthBecomesLeader()
    {
        var length = _AddSketchCurve(builder => builder.Ellipse(0, 0, 20, 10, 0), Dir.DX, 8);
        var start = length.GetLeaderCircle().Value.Circle.Location;
        foreach (var projection in new[] { _TopProjection, _IsoProjection, _FrontProjection })
        {
            var (element, _) = _CreateDrawing(_Set, projection);
            var leader = element.Elements.Single() as Leader;
            Assert.That(leader, Is.Not.Null);
            Assert.That(leader.TipPoint.IsEqual(_Project(projection, start), _Precision));
            Assert.That(leader.Position.IsEqual(_Project(projection, start.Translated(new Vec(8, 0, 0))), _Precision));
            Assert.That(leader.ArcSymbol, Is.False);
            Assert.That(leader.MeasuredValue, Is.EqualTo(length.Evaluate().Value).Within(_Precision));
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(1)]
    [TestCase(-1)]
    public void LeaderOfAClosedCurveDoesNotLieOnIt(int side)
    {
        // The ellipse runs along Y where it starts
        var length = _AddSketchCurve(builder => builder.Ellipse(0, 0, 20, 10, 0), new Vec(0, side, 0).ToDir(), 8);
        var tangent = length.GetLeaderTangent().Value;
        Assert.That(tangent.IsParallel(Dir.DY, _Precision));
        var read = Serializer.Deserialize<EdgeLengthMeasurement>(Serializer.Serialize(length, new SerializationContext()), new SerializationContext());
        Assert.That(read.GetLeaderTangent().Value.IsEqual(tangent, _Precision), "Kept in the file");

        var (element, _) = _CreateDrawing(_Set, _TopProjection);
        var leader = element.Elements.Single() as Leader;
        Assert.That(leader, Is.Not.Null);
        Assert.That(Math.Abs(leader.Position.X - leader.TipPoint.X), Is.EqualTo(8).Within(_Precision));
        Assert.That(leader.Position.Y, Is.EqualTo(leader.TipPoint.Y).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CurvedLengthValueOverrideIsShown()
    {
        _AddArcLength(8).ValueOverride = 50;
        _AddCircleLength(Dir.DX, 12).ValueOverride = 130;
        var (element, _) = _CreateDrawing(_Set, _TopProjection);

        Assert.That((element.Elements[0] as ArcLengthDimension).MeasuredValue, Is.EqualTo(50).Within(_Precision));
        Assert.That((element.Elements[1] as Leader).MeasuredValue, Is.EqualTo(130).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BrokenCurvedLengthsKeepTheirLastPositionsAndValue()
    {
        _AddArcLength(8);
        _AddCircleLength(Dir.DX, 12);
        foreach (var measurement in _Set.Measurements)
        {
            measurement.Evaluate();
        }
        foreach (var body in _Set.Measurements.SelectMany(measurement => measurement.References).Select(reference => reference.Body).ToList())
        {
            _Model.Remove(body);
        }
        Assert.That(_Set.Measurements.All(measurement => measurement.Evaluate().State == MeasurementState.Broken));

        var (element, _) = _CreateDrawing(_Set, _TopProjection);
        var dim = element.Elements[0] as ArcLengthDimension;
        Assert.That(dim.FirstPoint.IsEqual(new Pnt2d(70, -10), _Precision));
        Assert.That(dim.SecondPoint.IsEqual(new Pnt2d(40, 20), _Precision));
        Assert.That(dim.MeasuredValue, Is.EqualTo(15 * Math.PI).Within(1e-4));
        var leader = element.Elements[1] as Leader;
        Assert.That(leader.TipPoint.IsEqual(new Pnt2d(20, 0), _Precision));
        Assert.That(leader.MeasuredValue, Is.EqualTo(40 * Math.PI).Within(1e-4));

        // Seen edge-on, the leader still finds the middle
        element.Projection = _FrontProjection;
        Assert.That((element.Elements[0] as Leader).TipPoint.IsEqual(_Project(_FrontProjection, _OnSegmentArc(30, 45)), _Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TinyCurvesAreSkipped()
    {
        _AddSketchCurve(builder => builder.Circle(0, 0, 0.001), Dir.DX, 8);
        var (element, _) = _CreateDrawing(_Set, _TopProjection);
        Assert.That(element.Elements, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusBecomesRadiusDimension()
    {
        _AddRadius(RadiusMode.Radius, Dir.DX, 8);
        var (element, _) = _CreateDrawing(_Set, _TopProjection);

        Assert.That(element.Elements.Count, Is.EqualTo(1));
        var dim = element.Elements.Single() as RadiusDimension;
        Assert.That(dim, Is.Not.Null);
        Assert.That(dim.CenterPoint.IsEqual(new Pnt2d(50, 0), _Precision));
        Assert.That(dim.CurvePoint.IsEqual(new Pnt2d(55, 0), _Precision));
        Assert.That(dim.Position.IsEqual(new Pnt2d(63, 0), _Precision), "At the end of the leader");
        Assert.That(dim.MeasuredValue, Is.EqualTo(5).Within(_Precision));
        Assert.That(dim.TextFormat, Is.EqualTo(DimensionTextFormat.Default));
        Assert.That(dim.ComputeParameters(), Is.Not.Null);
        Assert.That(dim.Text, Is.EqualTo("R5.00 mm"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DiameterBecomesDiameterDimension()
    {
        _AddRadius(RadiusMode.Diameter, Dir.DY, 8);
        var (element, _) = _CreateDrawing(_Set, _TopProjection);

        Assert.That(element.Elements.Count, Is.EqualTo(1));
        var dim = element.Elements.Single() as DiameterDimension;
        Assert.That(dim, Is.Not.Null);
        Assert.That(dim.FirstPoint.IsEqual(new Pnt2d(50, 5), _Precision));
        Assert.That(dim.SecondPoint.IsEqual(new Pnt2d(50, -5), _Precision));
        Assert.That(dim.Position.IsEqual(new Pnt2d(50, 13), _Precision), "At the end of the leader");
        Assert.That(dim.MeasuredValue, Is.EqualTo(10).Within(_Precision));
        Assert.That(dim.ComputeParameters(), Is.Not.Null);
        Assert.That(dim.Text, Is.EqualTo("Ø10.00 mm"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusInObliqueView()
    {
        var radius = _AddRadius(RadiusMode.Radius, Dir.DX, 8);
        var (element, _) = _CreateDrawing(_Set, _IsoProjection);

        // The circle is seen as an ellipse: the points are projected, the text keeps the true value
        var dim = element.Elements.Single() as RadiusDimension;
        Assert.That(dim, Is.Not.Null);
        var center = radius.GetLeaderCircle().Value.Circle.Location;
        Assert.That(dim.CenterPoint.IsEqual(_Project(_IsoProjection, center), _Precision));
        Assert.That(dim.CurvePoint.IsEqual(_Project(_IsoProjection, center.Translated(new Vec(5, 0, 0))), _Precision));
        Assert.That(dim.Position.IsEqual(_Project(_IsoProjection, center.Translated(new Vec(13, 0, 0))), _Precision));
        Assert.That(dim.CenterPoint.Distance(dim.CurvePoint), Is.LessThan(4.5), "The view shortens the radius");
        Assert.That(dim.MeasuredValue, Is.EqualTo(5).Within(_Precision));
        dim.ComputeParameters();
        Assert.That(dim.Text, Is.EqualTo("R5.00 mm"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DiameterInObliqueView()
    {
        var diameter = _AddRadius(RadiusMode.Diameter, Dir.DY, 8);
        var (element, _) = _CreateDrawing(_Set, _IsoProjection);

        var dim = element.Elements.Single() as DiameterDimension;
        Assert.That(dim, Is.Not.Null);
        var center = diameter.GetLeaderCircle().Value.Circle.Location;
        Assert.That(dim.FirstPoint.IsEqual(_Project(_IsoProjection, center.Translated(new Vec(0, 5, 0))), _Precision));
        Assert.That(dim.SecondPoint.IsEqual(_Project(_IsoProjection, center.Translated(new Vec(0, -5, 0))), _Precision));
        Assert.That(dim.CenterPoint.IsEqual(_Project(_IsoProjection, center), _Precision));
        Assert.That(dim.Position.IsEqual(_Project(_IsoProjection, center.Translated(new Vec(0, 13, 0))), _Precision));
        Assert.That(dim.FirstPoint.Distance(dim.SecondPoint), Is.LessThan(9.5), "The view shortens the diameter");
        Assert.That(dim.MeasuredValue, Is.EqualTo(10).Within(_Precision));
        dim.ComputeParameters();
        Assert.That(dim.Text, Is.EqualTo("Ø10.00 mm"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TinyCircleIsSkipped()
    {
        var cylinder = Cylinder.Create(0.001, 10);
        var body = TestGeomGenerator.CreateBody(cylinder, new Pnt(50, 0, 0));
        _Model.Add(body);
        var circle = cylinder.GetBRep().Edges().First(e => new BRepAdaptor_Curve(e).GetCurveType() == GeomAbs_CurveType.Circle);
        _Set.Add(new RadiusMeasurement(new MeasureReference(body, cylinder.GetSubshapeReference(circle)))
        {
            OffsetDirection = Dir.DX,
            OffsetDistance = 8
        });

        var (element, _) = _CreateDrawing(_Set, _TopProjection);
        Assert.That(element.Elements, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LeaderOutOfTheCirclePlaneIsProjectedIntoIt()
    {
        // Like the viewport's leader, the direction is taken in the plane of the circle
        _AddRadius(RadiusMode.Radius, new Vec(1, 0, 1).ToDir(), 8);
        var (element, _) = _CreateDrawing(_Set, _TopProjection);

        var dim = element.Elements.Single() as RadiusDimension;
        Assert.That(dim.CurvePoint.IsEqual(new Pnt2d(55, 0), _Precision));
        Assert.That(dim.Position.IsEqual(new Pnt2d(63, 0), _Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(RadiusMode.Radius)]
    [TestCase(RadiusMode.Diameter)]
    public void CircleSeenEdgeOnIsSkipped(RadiusMode mode)
    {
        _AddRadius(mode, Dir.DX, 8);

        // Seen from the front, the circle on top of the cylinder is a line
        var (element, _) = _CreateDrawing(_Set, _FrontProjection);

        Assert.That(element.Elements, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusValueOverrideIsShown()
    {
        var radius = _AddRadius(RadiusMode.Radius, Dir.DX, 8);
        radius.ValueOverride = 6;
        var (element, _) = _CreateDrawing(_Set, _TopProjection);

        var dim = element.Elements.Single() as RadiusDimension;
        Assert.That(dim.MeasuredValue, Is.EqualTo(6).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BrokenRadiusKeepsItsLastPositionsAndValue()
    {
        _AddRadius(RadiusMode.Radius, Dir.DX, 8);
        _AddRadius(RadiusMode.Diameter, Dir.DY, 8);
        foreach (var measurement in _Set.Measurements)
        {
            measurement.Evaluate();
        }

        _Model.Remove(_CylinderBody);
        Assert.That(_Set.Measurements.All(measurement => measurement.Evaluate().State == MeasurementState.Broken));

        var (element, _) = _CreateDrawing(_Set, _TopProjection);
        Assert.That(element.Elements.Count, Is.EqualTo(2));
        var radius = element.Elements[0] as RadiusDimension;
        Assert.That(radius.CenterPoint.IsEqual(new Pnt2d(50, 0), _Precision));
        Assert.That(radius.CurvePoint.IsEqual(new Pnt2d(55, 0), _Precision));
        Assert.That(radius.MeasuredValue, Is.EqualTo(5).Within(_Precision));
        var diameter = element.Elements[1] as DiameterDimension;
        Assert.That(diameter.FirstPoint.IsEqual(new Pnt2d(50, 5), _Precision));
        Assert.That(diameter.SecondPoint.IsEqual(new Pnt2d(50, -5), _Precision));
        Assert.That(diameter.MeasuredValue, Is.EqualTo(10).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PointAngleBecomesAngleDimension()
    {
        _AddPointAngle(new Pnt(20, 0, 0), new Pnt(0, 0, 0), new Pnt(0, 10, 0), 5);
        var (element, _) = _CreateDrawing(_Set, _TopProjection);

        var dim = _SingleAngle(element);
        Assert.That(dim, Is.Not.Null);
        Assert.That(dim.CenterPoint.IsEqual(new Pnt2d(0, 0), _Precision));
        Assert.That(dim.FirstPoint.IsEqual(new Pnt2d(5, 0), _Precision), "On the arc, the start point is farther");
        Assert.That(dim.SecondPoint.IsEqual(new Pnt2d(0, 5), _Precision));
        Assert.That(dim.ArcXAxis, Is.Null, "Circular in a view showing the true shape");
        Assert.That(dim.ArcYAxis, Is.Null);
        Assert.That(dim.Reflex, Is.False);
        Assert.That(dim.MeasuredValue, Is.EqualTo(90).Within(_Precision));

        var p = dim.ComputeParameters();
        Assert.That(p, Is.Not.Null);
        Assert.That(p.ArcMiddle.IsEqual(new Pnt2d(5 * Math.Cos(Math.PI / 4), 5 * Math.Sin(Math.PI / 4)), _Precision));
        Assert.That(dim.Text, Is.EqualTo("90.0°"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PointAngleInObliqueViewHasEllipticalArc()
    {
        _AddPointAngle(new Pnt(20, 0, 0), new Pnt(0, 0, 0), new Pnt(0, 10, 0), 5);
        var (element, _) = _CreateDrawing(_Set, _IsoProjection);

        var dim = _SingleAngle(element);
        Assert.That(dim.CenterPoint.IsEqual(_Project(_IsoProjection, Pnt.Origin), _Precision));
        Assert.That(dim.FirstPoint.IsEqual(_Project(_IsoProjection, new Pnt(5, 0, 0)), _Precision));
        Assert.That(dim.SecondPoint.IsEqual(_Project(_IsoProjection, new Pnt(0, 5, 0)), _Precision));
        Assert.That(dim.ArcXAxis, Is.Not.Null);
        Assert.That(dim.ArcYAxis, Is.Not.Null);

        // The arc is the projected arc of the measurement
        var p = dim.ComputeParameters();
        Assert.That(p.ArcMiddle.IsEqual(_Project(_IsoProjection, _OnArc(Pnt.Origin, Dir.DX, Dir.DY, 5, 45)), _Precision));
        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder));
        Assert.That(recorder.CurvePoints, Is.Not.Empty);
        foreach (var point in recorder.CurvePoints)
        {
            // Back on the circle of radius 5 in the XY plane
            var local = point.Translated(new Vec2d(dim.CenterPoint, Pnt2d.Origin));
            var x = dim.ArcXAxis.Value;
            var y = dim.ArcYAxis.Value;
            var determinant = x.Crossed(y);
            var u = (y.Y * local.X - y.X * local.Y) / determinant;
            var v = (-x.Y * local.X + x.X * local.Y) / determinant;
            Assert.That(Math.Sqrt(u * u + v * v), Is.EqualTo(5).Within(1e-6));
        }

        // The true value, though the view shows another angle
        Assert.That(dim.MeasuredValue, Is.EqualTo(90).Within(_Precision));
        Assert.That(dim.Text, Is.EqualTo("90.0°"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReflexPointAngle()
    {
        var angle = _AddPointAngle(new Pnt(20, 0, 0), new Pnt(0, 0, 0), new Pnt(0, 10, 0), 5);
        angle.Reflex = true;
        var (element, _) = _CreateDrawing(_Set, _TopProjection);

        var dim = _SingleAngle(element);
        Assert.That(dim.Reflex);
        Assert.That(dim.MeasuredValue, Is.EqualTo(270).Within(_Precision));
        Assert.That(dim.ComputeParameters().ArcMiddle.IsEqual(new Pnt2d(-5 * Math.Cos(Math.PI / 4), -5 * Math.Sin(Math.PI / 4)), _Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ArcSeenEdgeOnIsSkipped()
    {
        // In the XZ plane, seen from the top
        _AddPointAngle(new Pnt(20, 0, 0), new Pnt(0, 0, 0), new Pnt(0, 0, 10), 5);
        var (element, _) = _CreateDrawing(_Set, _TopProjection);
        Assert.That(element.Elements, Is.Empty);

        element.Projection = _IsoProjection;
        Assert.That(_SingleAngle(element), Is.Not.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IntersectingEdgeAngle()
    {
        var angle = _AddEdgeAngle(_BoxEdge(new Pnt(0, 0, 0), new Pnt(20, 0, 0)), _BoxEdge(new Pnt(0, 0, 0), new Pnt(0, 10, 0)), 5);
        var (element, _) = _CreateDrawing(_Set, _TopProjection);
        angle.Evaluate();
        Assert.That(angle.Configuration, Is.EqualTo(EdgeAngleConfiguration.Intersecting));

        var dim = _SingleAngle(element);
        Assert.That(dim.CenterPoint.IsEqual(new Pnt2d(0, 0), _Precision));
        Assert.That(dim.FirstPoint.IsEqual(new Pnt2d(5, 0), _Precision));
        Assert.That(dim.SecondPoint.IsEqual(new Pnt2d(0, 5), _Precision));
        Assert.That(dim.MeasuredValue, Is.EqualTo(90).Within(_Precision));
        Assert.That(dim.ValueSuffix, Is.Null);

        element.Projection = _IsoProjection;
        dim = _SingleAngle(element);
        Assert.That(dim.ArcXAxis, Is.Not.Null);
        Assert.That(dim.ComputeParameters().ArcMiddle.IsEqual(_Project(_IsoProjection, _OnArc(Pnt.Origin, Dir.DX, Dir.DY, 5, 45)), _Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void VirtualIntersectionHasIsoMarks()
    {
        // The lines meet at (20, 0), outside both edges
        _Set.Name = "Angles";
        var angle = _AddEdgeAngle(_LineEdge(0, 0, 10, 0), _LineEdge(20, 5, 20, 15), 4);
        var (element, drawing) = _CreateDrawing(_Set, _TopProjection);
        angle.Evaluate();
        Assert.That(angle.Configuration, Is.EqualTo(EdgeAngleConfiguration.VirtualIntersection));

        Assert.That(element.Elements.Count, Is.EqualTo(2));
        var dim = element.Elements[0] as AngleDimension;
        Assert.That(dim, Is.Not.Null);
        Assert.That(dim.CenterPoint.IsEqual(new Pnt2d(20, 0), _Precision), "Around the virtual vertex");
        Assert.That(dim.FirstPoint.IsEqual(new Pnt2d(16, 0), _Precision));
        Assert.That(dim.SecondPoint.IsEqual(new Pnt2d(20, 4), _Precision));
        Assert.That(dim.MeasuredValue, Is.EqualTo(90).Within(_Precision));

        // From each edge's near end through the vertex and 2 mm past it, and a dot on the vertex
        var marks = element.Elements[1] as IntersectionMarks;
        Assert.That(marks, Is.Not.Null);
        Assert.That(marks.Point.IsEqual(new Pnt2d(20, 0), _Precision));
        Assert.That(marks.Lines.Count, Is.EqualTo(2));
        Assert.That(marks.Lines.Any(line => line.Start.IsEqual(new Pnt2d(10, 0), _Precision) && line.End.IsEqual(new Pnt2d(22, 0), _Precision)));
        Assert.That(marks.Lines.Any(line => line.Start.IsEqual(new Pnt2d(20, 5), _Precision) && line.End.IsEqual(new Pnt2d(20, -2), _Precision)));

        var recorder = new TestDrawingRenderer();
        drawing.Render(recorder);
        Assert.That(recorder.CurvePoints.Count(point => Math.Abs(point.Distance(new Pnt2d(20, 0)) - 0.25) < 1e-6), Is.GreaterThan(10), "The dot");
        Assert.That(recorder.Groups, Is.EqualTo(new[] { "Begin Angles", "Begin Dimension", "End", "End" }), "The marks are in the set's group");

        // The extents cover the marks
        Assert.That(element.Extents.IsOut(new Pnt2d(20, -2)), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void VirtualIntersectionMarksInObliqueView()
    {
        _AddEdgeAngle(_LineEdge(0, 0, 10, 0), _LineEdge(20, 5, 20, 15), 4);
        var (element, _) = _CreateDrawing(_Set, _IsoProjection);

        var marks = element.Elements.OfType<IntersectionMarks>().Single();
        var vertex = _Project(_IsoProjection, new Pnt(20, 0, 0));
        Assert.That(marks.Point.IsEqual(vertex, _Precision));
        foreach (var (start, end) in marks.Lines)
        {
            // Through the vertex, 2 mm past it on paper
            Assert.That(end.Distance(vertex), Is.EqualTo(2).Within(_Precision));
            Assert.That(start.Distance(vertex) + vertex.Distance(end), Is.EqualTo(start.Distance(end)).Within(_Precision));
        }
        Assert.That(marks.Lines.Select(line => line.Start), Is.EquivalentTo(new[] { _Project(_IsoProjection, new Pnt(10, 0, 0)), _Project(_IsoProjection, new Pnt(20, 5, 0)) })
                                                             .Using<Pnt2d>((a, b) => a.IsEqual(b, _Precision)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SkewEdgeAngle()
    {
        // A along X on the bottom, B along Y on the top: the vertex is on A, below B
        var angle = _AddEdgeAngle(_BoxEdge(new Pnt(0, 0, 0), new Pnt(20, 0, 0)), _BoxEdge(new Pnt(0, 0, 10), new Pnt(0, 10, 10)), 5);
        var (element, _) = _CreateDrawing(_Set, _IsoProjection);
        angle.Evaluate();
        Assert.That(angle.Configuration, Is.EqualTo(EdgeAngleConfiguration.Skew));

        var dim = _SingleAngle(element);
        Assert.That(dim.CenterPoint.IsEqual(_Project(_IsoProjection, Pnt.Origin), _Precision), "Around the vertex on A");
        Assert.That(dim.FirstPoint.IsEqual(_Project(_IsoProjection, new Pnt(5, 0, 0)), _Precision));
        Assert.That(dim.SecondPoint.IsEqual(_Project(_IsoProjection, new Pnt(0, 5, 0)), _Precision), "On the arc, B does not reach there");
        Assert.That(dim.ValueSuffix, Is.EqualTo(" skew"));
        dim.ComputeParameters();
        Assert.That(dim.Text, Is.EqualTo("90.0° skew"));

        // Seen from the top, the lines seem to meet at the vertex
        element.Projection = _TopProjection;
        dim = _SingleAngle(element);
        Assert.That(dim.CenterPoint.IsEqual(new Pnt2d(0, 0), _Precision));
        Assert.That(dim.ArcXAxis, Is.Null);
        Assert.That(dim.SecondPoint.IsEqual(new Pnt2d(0, 5), _Precision));
        Assert.That(dim.ValueSuffix, Is.EqualTo(" skew"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ParallelEdgeAngleIsSkipped()
    {
        var angle = _AddEdgeAngle(_BoxEdge(new Pnt(0, 0, 0), new Pnt(20, 0, 0)), _BoxEdge(new Pnt(0, 10, 0), new Pnt(20, 10, 0)), 5);
        var (element, _) = _CreateDrawing(_Set, _TopProjection);
        angle.Evaluate();
        Assert.That(angle.Configuration, Is.EqualTo(EdgeAngleConfiguration.Parallel));
        Assert.That(element.Elements, Is.Empty);

        element.Projection = _IsoProjection;
        Assert.That(element.Elements, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CollapsedSpanIsSkipped()
    {
        // A vertical edge, seen from the top
        _AddDistance(new Pnt(0, 0, 0), new Pnt(0, 0, 10), Dir.DX.Reversed(), 5);
        _AddDistance(new Pnt(0, 0, 0), new Pnt(20, 0, 0), Dir.DY.Reversed(), 5);
        var (element, _) = _CreateDrawing(_Set, _TopProjection);

        var dim = _SingleLength(element);
        Assert.That(dim.MeasuredValue, Is.EqualTo(20).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OffsetTowardsTheViewerHasNoOffset()
    {
        _AddDistance(new Pnt(0, 0, 10), new Pnt(20, 0, 10), Dir.DZ, 5);
        var (element, _) = _CreateDrawing(_Set, _TopProjection);

        var dim = _SingleLength(element);
        Assert.That(dim.ExtensionDirection, Is.Null);
        Assert.That(dim.Position.Y, Is.EqualTo(0).Within(_Precision));
        Assert.That(dim.ComputeParameters(out _));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OffsetSeenAlongTheSpanIsSquare()
    {
        // The offset points mostly towards the viewer and a little along the span
        var offsetDirection = new Vec(1, 0.01, 1).ToDir();
        _AddDistance(new Pnt(0, 0, 10), new Pnt(20, 0, 10), offsetDirection, 5);
        var (element, _) = _CreateDrawing(_Set, _TopProjection);

        var dim = _SingleLength(element);
        Assert.That(dim.ExtensionDirection, Is.Null);
        var projectedOffset = new Vec2d(offsetDirection.X, offsetDirection.Y).Magnitude() * 5;
        Assert.That(dim.Position.Y, Is.EqualTo(projectedOffset).Within(_Precision), "Off the edge, on the side of the offset");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BrokenMeasurementKeepsItsLastPositionsAndValue()
    {
        _AddDistance(new Pnt(0, 0, 0), new Pnt(20, 0, 0), Dir.DY.Reversed(), 5);
        var length = new EdgeLengthMeasurement(_BoxEdge(new Pnt(0, 10, 0), new Pnt(20, 10, 0)))
        {
            OffsetDirection = Dir.DY,
            OffsetDistance = 5
        };
        _Set.Add(length);
        foreach (var measurement in _Set.Measurements)
        {
            measurement.Evaluate();
        }

        _Model.Remove(_BoxBody);
        Assert.That(_Set.Measurements.All(measurement => measurement.Evaluate().State == MeasurementState.Broken));

        var (element, _) = _CreateDrawing(_Set, _TopProjection);
        Assert.That(element.Elements.Count, Is.EqualTo(2));
        var dims = element.Elements.Cast<LengthDimension>().ToList();
        Assert.That(dims[0].FirstPoint.IsEqual(new Pnt2d(0, 0), _Precision));
        Assert.That(dims[0].SecondPoint.IsEqual(new Pnt2d(20, 0), _Precision));
        Assert.That(dims[0].MeasuredValue, Is.EqualTo(20).Within(_Precision));
        Assert.That(dims[1].FirstPoint.Distance(dims[1].SecondPoint), Is.EqualTo(20).Within(_Precision));
        Assert.That(dims[1].MeasuredValue, Is.EqualTo(20).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ProjectedPointsLineUpWithHlrEdges()
    {
        _AddDistance(new Pnt(0, 0, 0), new Pnt(20, 0, 0), Dir.DY.Reversed(), 5);
        _AddDistance(new Pnt(20, 0, 0), new Pnt(20, 10, 10), Dir.DX, 5);
        var (element, drawing) = _CreateDrawing(_Set, _IsoProjection);
        var hlr = HlrDrawing.Create(_IsoProjection, HlrEdgeTypes.VisibleSharp | HlrEdgeTypes.HiddenSharp, new BodyBrepSource(_BoxBody));
        drawing.Add(hlr);

        var hlrPoints = new[] { HlrEdgeTypes.VisibleSharp, HlrEdgeTypes.HiddenSharp }
                        .Select(type => hlr.GetBrepShape(type))
                        .Where(shape => shape != null)
                        .SelectMany(shape => shape.Vertices())
                        .Select(vertex => vertex.Pnt())
                        .Select(point => new Pnt2d(point.X, point.Y))
                        .ToList();
        Assert.That(hlrPoints, Is.Not.Empty);

        var dims = element.Elements.Cast<LengthDimension>().ToList();
        Assert.That(dims.Count, Is.EqualTo(2));
        foreach (var point in dims.SelectMany(dim => new[] { dim.FirstPoint, dim.SecondPoint }))
        {
            Assert.That(hlrPoints.Any(hlrPoint => hlrPoint.IsEqual(point, 1e-4)), $"{point.X}, {point.Y} is no corner of the HLR drawing");
        }
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Element

    [Test]
    public void OneGroupPerSet()
    {
        _Set.Name = "Front sizes";
        _AddDistance(new Pnt(0, 0, 0), new Pnt(20, 0, 0), Dir.DY.Reversed(), 5);
        _AddDistance(new Pnt(0, 0, 0), new Pnt(0, 10, 0), Dir.DX.Reversed(), 5);
        var (element, drawing) = _CreateDrawing(_Set, _TopProjection);

        var recorder = new TestDrawingRenderer();
        drawing.Render(recorder);
        Assert.That(recorder.Groups, Is.EqualTo(new[] { "Begin Front sizes", "Begin Dimension", "End", "Begin Dimension", "End", "End" }));
        Assert.That(recorder.Points, Is.Not.Empty);

        // The extents cover the dimensions
        var extents = element.Extents;
        Assert.That(extents.IsVoid(), Is.False);
        foreach (var point in recorder.Points)
        {
            Assert.That(extents.IsOut(point), Is.False);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EmptySetDrawsNothing()
    {
        var (element, _) = _CreateDrawing(_Set, _TopProjection);

        var recorder = new TestDrawingRenderer();
        Assert.That(element.Render(recorder));
        Assert.That(recorder.Points, Is.Empty);
        Assert.That(element.Extents.IsVoid());
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ChangedMeasurementIsProjectedAgain()
    {
        var distance = _AddDistance(new Pnt(0, 0, 0), new Pnt(20, 0, 0), Dir.DY.Reversed(), 5);
        var (element, _) = _CreateDrawing(_Set, _TopProjection);
        Assert.That(_SingleLength(element).Position.Y, Is.EqualTo(-5).Within(_Precision));
        var extents = element.Extents;

        distance.OffsetDistance = 8;
        Assert.That(_SingleLength(element).Position.Y, Is.EqualTo(-8).Within(_Precision));
        Assert.That(element.Extents, Is.Not.SameAs(extents));

        // Added and removed measurements
        var second = _AddDistance(new Pnt(0, 0, 0), new Pnt(0, 10, 0), Dir.DX.Reversed(), 5);
        Assert.That(element.Elements.Count, Is.EqualTo(2));
        _Set.Remove(second);
        Assert.That(element.Elements.Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ChangedBodyIsProjectedAgain()
    {
        _AddDistance(new Pnt(0, 0, 0), new Pnt(20, 0, 0), Dir.DY.Reversed(), 5);
        var (element, _) = _CreateDrawing(_Set, _TopProjection);
        Assert.That(_SingleLength(element).SecondPoint.X, Is.EqualTo(20).Within(_Precision));

        _Box.DimensionX = 30;
        var dim = _SingleLength(element);
        Assert.That(dim.SecondPoint.X, Is.EqualTo(30).Within(_Precision));
        Assert.That(dim.MeasuredValue, Is.EqualTo(30).Within(_Precision));

        _BoxBody.Position = new Pnt(0, 50, 0);
        Assert.That(_SingleLength(element).FirstPoint.Y, Is.EqualTo(50).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ChangedProjectionIsProjectedAgain()
    {
        _AddDistance(new Pnt(0, 0, 0), new Pnt(20, 0, 0), Dir.DY.Reversed(), 5);
        var (element, _) = _CreateDrawing(_Set, _TopProjection);
        Assert.That(_SingleLength(element).ExtensionDirection, Is.Null);

        element.Projection = _IsoProjection;
        Assert.That(_SingleLength(element).ExtensionDirection, Is.Not.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializesReferenceToSet()
    {
        _AddDistance(new Pnt(0, 0, 0), new Pnt(20, 0, 0), Dir.DY.Reversed(), 5);
        var (element, _) = _CreateDrawing(_Set, _IsoProjection);
        Assert.That(element.Elements, Is.Not.Empty);

        // Drawing elements cannot be written as a whole yet (their extents have no serializer), so the
        // members are checked: the set is written as its guid, the dimensions are not written
        var members = typeof(MeasurementSetDrawing).GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)
                                                   .Where(property => property.IsDefined(typeof(SerializeMemberAttribute), false))
                                                   .ToDictionary(property => property.Name);
        Assert.That(members.Keys, Is.EquivalentTo(new[] { "MeasurementSetGuid", "Projection" }));
        Assert.That(members["MeasurementSetGuid"].GetValue(element), Is.EqualTo(_Set.Guid));

        // Read back, the set is found in the document
        var read = (MeasurementSetDrawing)Activator.CreateInstance(typeof(MeasurementSetDrawing), nonPublic: true);
        members["MeasurementSetGuid"].SetValue(read, _Set.Guid);
        members["Projection"].SetValue(read, _IsoProjection);
        Assert.That(read.MeasurementSet, Is.SameAs(_Set));
        Assert.That(read.Elements.Count, Is.EqualTo(1));

        // And follows it
        _Set.Measurements[0].OffsetDistance = 8;
        Assert.That(read.Elements.Cast<LengthDimension>().Single().ComputeParameters(out var p));
        Assert.That(p.DimensionOffset.Magnitude(), Is.GreaterThan(5));
    }

    #endregion
}
