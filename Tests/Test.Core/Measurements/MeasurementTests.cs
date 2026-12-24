using System;
using System.Linq;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Geom;
using Macad.Core.Measurements;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Measurements;

[TestFixture]
public class MeasurementTests
{
    const double _Precision = 1e-6;

    Model _Model;
    Body _BoxBody;
    Box _Box;
    Body _CylinderBody;
    Cylinder _Cylinder;
    MeasurementSet _Set;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithDefault();
        _Model = CoreContext.Current.Document;

        // Box 20 x 10 x 10, its local origin at world (100, 0, 0)
        _Box = Box.Create(20, 10, 10);
        _BoxBody = TestGeomGenerator.CreateBody(_Box, new Pnt(100, 0, 0));
        _Model.Add(_BoxBody);

        // Cylinder with radius 5 and height 10 at the origin
        _Cylinder = Cylinder.Create(5, 10);
        _CylinderBody = TestGeomGenerator.CreateBody(_Cylinder, new Pnt(0, 0, 0));
        _Model.Add(_CylinderBody);

        _Set = MeasurementSet.Create();
        _Model.Add(_Set);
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

    // The length of a single curve in the XY plane
    EdgeLengthMeasurement _SketchCurveLength(Action<SketchBuilder> build)
    {
        var sketch = Sketch.Create();
        build(new SketchBuilder(sketch));
        var body = Body.Create(sketch);
        _Model.Add(body);
        var length = new EdgeLengthMeasurement(new MeasureReference(body, sketch.GetSubshapeReference(sketch.GetBRep().Edges().Single())));
        _Set.Add(length);
        return length;
    }

    //--------------------------------------------------------------------------------------------------

    static string _Formatted(double value, string prefix = "")
    {
        return prefix + QuantityFormatter.Format(value, QuantityKind.ScalableLength);
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Distance

    [Test]
    public void DistanceValueAndSecondaryValues()
    {
        var distance = new PointDistanceMeasurement(_BoxVertex(new Pnt(0, 0, 0)), _BoxVertex(new Pnt(20, 10, 10)));
        _Set.Add(distance);

        var result = distance.Evaluate();
        Assert.That(result.State, Is.EqualTo(MeasurementState.Ok));
        Assert.That(result.Value, Is.EqualTo(Math.Sqrt(600)).Within(_Precision));
        Assert.That(result.SecondaryValues.Select(v => v.Label), Is.EqualTo(new[] { "ΔX", "ΔY", "ΔZ" }));
        Assert.That(result.SecondaryValues.Select(v => v.Value), Is.EqualTo(new[] { 20.0, 10.0, 10.0 }).Within(_Precision));
        Assert.That(distance.FormatValueText(), Is.EqualTo(_Formatted(Math.Sqrt(600))));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LabelShowsSecondaryValuesWhenSwitchedOn()
    {
        var distance = new PointDistanceMeasurement(_BoxVertex(new Pnt(0, 0, 0)), _BoxVertex(new Pnt(20, 10, 10)));
        _Set.Add(distance);
        Assert.That(distance.FormatLabelText(), Is.EqualTo(distance.FormatValueText()));

        distance.ShowSecondaryValues = true;
        Assert.That(distance.FormatLabelText(),
                    Is.EqualTo($"{_Formatted(Math.Sqrt(600))} · ΔX {_Formatted(20)} · ΔY {_Formatted(10)} · ΔZ {_Formatted(10)}"));

        // Components that are zero are left out
        var alongX = new PointDistanceMeasurement(_BoxVertex(new Pnt(0, 0, 0)), _BoxVertex(new Pnt(20, 0, 10)))
        {
            ShowSecondaryValues = true
        };
        _Set.Add(alongX);
        Assert.That(alongX.FormatLabelText(), Is.EqualTo($"{_Formatted(Math.Sqrt(500))} · ΔX {_Formatted(20)} · ΔZ {_Formatted(10)}"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DistanceFollowsTheBody()
    {
        var distance = new PointDistanceMeasurement(_BoxVertex(new Pnt(0, 0, 0)), _BoxVertex(new Pnt(20, 0, 0)));
        _Set.Add(distance);
        Assert.That(distance.Evaluate().Value, Is.EqualTo(20).Within(_Precision));

        _Box.DimensionX = 35;
        Assert.That(distance.Evaluate().Value, Is.EqualTo(35).Within(_Precision), "Changing the shape re-evaluates");

        _BoxBody.Position = new Pnt(0, 50, 0);
        var geometry = distance.Evaluate().Geometry;
        Assert.That(geometry.Segments.Any(s => s.Start.IsEqual(new Pnt(0, 50, 0), _Precision)), Is.True, "Moving the body re-evaluates");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BrokenDistanceKeepsItsLastValue()
    {
        var distance = new PointDistanceMeasurement(_BoxVertex(new Pnt(0, 0, 0)), _BoxVertex(new Pnt(20, 0, 0)));
        _Set.Add(distance);
        distance.Evaluate();

        _Model.Remove(_BoxBody);

        var result = distance.Evaluate();
        Assert.That(result.State, Is.EqualTo(MeasurementState.Broken));
        Assert.That(result.BrokenReason, Is.EqualTo(MeasureReferenceState.BodyMissing));
        Assert.That(result.Value, Is.EqualTo(20).Within(_Precision));
        Assert.That(result.Geometry, Is.Not.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DistanceBetweenFreePoints()
    {
        var distance = new PointDistanceMeasurement(MeasurePoint.CreateFree(new Pnt(1, 2, 3)), MeasurePoint.CreateFree(new Pnt(4, 6, 3)));

        var result = distance.Evaluate();
        Assert.That(result.State, Is.EqualTo(MeasurementState.Ok));
        Assert.That(result.Value, Is.EqualTo(5).Within(_Precision));
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Edge length

    [Test]
    public void EdgeLengthOfAStraightEdge()
    {
        var length = new EdgeLengthMeasurement(_BoxEdge(new Pnt(0, 0, 0), new Pnt(20, 0, 0)))
        {
            OffsetDirection = Dir.DZ.Reversed(),
            OffsetDistance = 5
        };

        var result = length.Evaluate();
        Assert.That(result.State, Is.EqualTo(MeasurementState.Ok));
        Assert.That(result.Value, Is.EqualTo(20).Within(_Precision));

        var geometry = result.Geometry;
        Assert.That(geometry.Segments.Count(s => s.Kind == DimensionLineKind.Extension), Is.EqualTo(2));
        var line = geometry.Segments.Single(s => s.Kind == DimensionLineKind.Dimension);
        Assert.That(line.Start.Z, Is.EqualTo(-5).Within(_Precision));
        Assert.That(line.Start.Distance(line.End), Is.EqualTo(20).Within(_Precision));
        Assert.That(geometry.LabelAnchor.IsEqual(new Pnt(110, 0, -5), _Precision), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeLengthOfAFullCircleIsTheCircumference()
    {
        var length = new EdgeLengthMeasurement(_CylinderTopCircle()) { OffsetDirection = Dir.DX, OffsetDistance = 3 };

        var result = length.Evaluate();
        Assert.That(result.Value, Is.EqualTo(2 * Math.PI * 5).Within(1e-4));

        var leader = result.Geometry.Segments.Single();
        Assert.That(leader.Kind, Is.EqualTo(DimensionLineKind.Leader));
        Assert.That(leader.Start.IsEqual(new Pnt(5, 0, 10), _Precision), Is.True);
        Assert.That(leader.End.IsEqual(new Pnt(8, 0, 10), _Precision), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeLengthOfABezierSketchEdge()
    {
        // The edges of a sketch have no 3D curve
        var sketch = Sketch.Create();
        new SketchBuilder(sketch).Bezier(0, 0, 20, 0, 0, 10, 20, 10);
        var body = Body.Create(sketch);
        _Model.Add(body);
        var edge = sketch.GetBRep().Edges().Single();
        var length = new EdgeLengthMeasurement(new MeasureReference(body, sketch.GetSubshapeReference(edge)))
        {
            OffsetDirection = Dir.DY,
            OffsetDistance = 5
        };

        // Length of the curve as a fine polyline
        double expected = 0;
        var previous = new Pnt2d(0, 0);
        const int steps = 20000;
        for (int i = 1; i <= steps; i++)
        {
            double t = (double)i / steps;
            var point = new Pnt2d(20 * t * t * (3 - 2 * t), 30 * t * (1 - t));
            expected += previous.Distance(point);
            previous = point;
        }

        var result = length.Evaluate();
        Assert.That(result.State, Is.EqualTo(MeasurementState.Ok));
        Assert.That(result.Value, Is.EqualTo(expected).Within(1e-4));

        // Symmetric about X = 10
        Assert.That(edge.CenterOfMass().X, Is.EqualTo(10).Within(1e-4));

        // Measuring does not change the sketch
        double first = 0, last = 0;
        Assert.That(BRep_Tool.Curve(edge, ref first, ref last), Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OpenCurveOfAnArc()
    {
        var length = _SketchCurveLength(builder => builder.Arc(10, 0, 0, 10, 10 * Math.Sqrt(0.5), 10 * Math.Sqrt(0.5)));
        var curve = length.GetOpenCurve();
        Assert.That(curve, Is.Not.Null);
        Assert.That(curve.Value.Radius, Is.EqualTo(10).Within(_Precision));
        Assert.That(curve.Value.Circle.Location.IsEqual(Pnt.Origin, _Precision));

        // Counterclockwise around the circle's axis from the start to the end
        var axis = curve.Value.Circle.Direction.ToVec();
        Assert.That(new Vec(Pnt.Origin, curve.Value.Start).Crossed(new Vec(Pnt.Origin, curve.Value.End)).Dot(axis), Is.GreaterThan(0));
        Assert.That(curve.Value.Middle.IsEqual(new Pnt(10 * Math.Sqrt(0.5), 10 * Math.Sqrt(0.5), 0), _Precision));
        Assert.That(Math.Abs(curve.Value.MiddleTangent.Dot(new Vec(1, -1, 0).ToDir())), Is.EqualTo(1).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OpenCurveOfASplineHasNoCircle()
    {
        // The control points gather at the start, so the middle of the parameters is not the middle of the length
        var length = new EdgeLengthMeasurement(TestMeasurementGenerator.CreateBezierEdge(new Pnt2d(30, 0), new Pnt2d(0, 1), new Pnt2d(1, 2)));
        var curve = length.GetOpenCurve();
        Assert.That(curve, Is.Not.Null);
        Assert.That(curve.Value.Radius, Is.Zero);

        // Bezier point and its distance along the curve from the start
        Pnt2d __At(double t)
        {
            double a = 3 * (1 - t) * (1 - t) * t, b = 3 * (1 - t) * t * t, c = t * t * t;
            return new Pnt2d(b * 1 + c * 30, a * 1 + b * 2);
        }
        double walked = 0;
        double t = 0;
        while (walked < length.Evaluate().Value / 2)
        {
            walked += __At(t).Distance(__At(t + 1e-4));
            t += 1e-4;
        }
        Assert.That(new Pnt2d(curve.Value.Middle.X, curve.Value.Middle.Y).Distance(__At(t)), Is.LessThan(0.01));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ClosedEdgeHasNoOpenCurve()
    {
        var length = new EdgeLengthMeasurement(_CylinderTopCircle());
        Assert.That(length.GetOpenCurve(), Is.Null);
        Assert.That(length.GetLeaderCircle(), Is.Not.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OpenCurveSurvivesSavingAndABrokenReference()
    {
        var length = _SketchCurveLength(builder => builder.Arc(10, 0, 0, 10, 10 * Math.Sqrt(0.5), 10 * Math.Sqrt(0.5)));
        var curve = length.GetOpenCurve().Value;

        var serialized = Serializer.Serialize(length, new SerializationContext());
        var read = Serializer.Deserialize<EdgeLengthMeasurement>(serialized, new SerializationContext());
        Assert.That(read.GetOpenCurve().Value.Middle.IsEqual(curve.Middle, _Precision));
        Assert.That(read.GetOpenCurve().Value.Radius, Is.EqualTo(10).Within(_Precision));

        _Model.Remove(length.Edge.Body);
        Assert.That(length.Evaluate().State, Is.EqualTo(MeasurementState.Broken));
        Assert.That(length.GetOpenCurve().Value.Middle.IsEqual(curve.Middle, _Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeLengthNeedsAnEdge()
    {
        var face = _Box.GetSubshapeReference(SubshapeType.Face, 0);
        Assert.Throws<ArgumentException>(() => new EdgeLengthMeasurement(new MeasureReference(_BoxBody, face)));
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Radius

    [Test]
    public void RadiusAndDiameter()
    {
        var radius = new RadiusMeasurement(_CylinderTopCircle());
        _Set.Add(radius);

        Assert.That(radius.Evaluate().Value, Is.EqualTo(5).Within(_Precision));
        Assert.That(radius.FormatValueText(), Is.EqualTo(_Formatted(5, "R")));

        radius.Mode = RadiusMode.Diameter;
        Assert.That(radius.Evaluate().Value, Is.EqualTo(10).Within(_Precision));
        Assert.That(radius.FormatValueText(), Is.EqualTo(_Formatted(10, "Ø")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusOfAStraightEdgeIsUndefined()
    {
        var radius = new RadiusMeasurement(_BoxEdge(new Pnt(0, 0, 0), new Pnt(20, 0, 0)));

        Assert.That(radius.Evaluate().State, Is.EqualTo(MeasurementState.Undefined));
        Assert.That(radius.FormatValueText(), Is.EqualTo("—"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusFollowsTheCylinder()
    {
        var radius = new RadiusMeasurement(_CylinderTopCircle());
        _Set.Add(radius);
        radius.Evaluate();

        _Cylinder.Radius = 7;
        Assert.That(radius.Evaluate().Value, Is.EqualTo(7).Within(_Precision));
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Value override

    [Test]
    public void ValueOverrideIsShownInsteadOfTheMeasuredValue()
    {
        var length = new EdgeLengthMeasurement(_BoxEdge(new Pnt(0, 0, 0), new Pnt(20, 0, 0)));
        _Set.Add(length);

        length.ValueOverride = 25;
        Assert.That(length.Evaluate().Value, Is.EqualTo(20).Within(_Precision), "The measured value is kept");
        Assert.That(length.FormatValueText(), Is.EqualTo(_Formatted(25)));

        length.ValueOverride = null;
        Assert.That(length.FormatValueText(), Is.EqualTo(_Formatted(20)));
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Automatic placement

    [Test]
    public void PlacedInThePlaneOfTheFaceSeenBest()
    {
        // The top front edge of the box: between the top face and the front face (y = 0)
        var distance = new PointDistanceMeasurement(_BoxVertex(new Pnt(0, 0, 10)), _BoxVertex(new Pnt(20, 0, 10)));

        // Seen from the front, the dimension lies in the front face's plane, above the box
        distance.PlaceAutomatically(new Vec(0, -1, 0.2).ToDir());
        Assert.That(distance.OffsetDirection.IsEqual(Dir.DZ, _Precision), Is.True, $"Got {distance.OffsetDirection}");
        Assert.That(distance.OffsetDistance, Is.EqualTo(4).Within(_Precision), "A fifth of the span");
        Assert.That(distance.ValuePosition, Is.EqualTo(0.5));

        // Seen from above, it lies in the top face's plane, in front of the box
        distance.PlaceAutomatically(new Vec(0, -0.2, 1).ToDir());
        Assert.That(distance.OffsetDirection.IsEqual(Dir.DY.Reversed(), _Precision), Is.True, $"Got {distance.OffsetDirection}");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeLengthIsPlacedInThePlaneOfTheFaceSeenBest()
    {
        var length = new EdgeLengthMeasurement(_BoxEdge(new Pnt(0, 0, 10), new Pnt(20, 0, 10)));

        length.PlaceAutomatically(new Vec(0, -1, 0.2).ToDir());
        Assert.That(length.OffsetDirection.IsEqual(Dir.DZ, _Precision), Is.True, $"Got {length.OffsetDirection}");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WithoutACommonFaceAWorldAxisIsUsed()
    {
        var distance = new PointDistanceMeasurement(MeasurePoint.CreateFree(new Pnt(0, 0, 0)), MeasurePoint.CreateFree(new Pnt(10, 0, 0)));

        // Seen from above, +Y is perpendicular to the span and lies in the view plane
        distance.PlaceAutomatically(Dir.DZ);
        Assert.That(distance.OffsetDirection.IsEqual(Dir.DY, _Precision), Is.True, $"Got {distance.OffsetDirection}");

        // Seen from the front, +Z
        distance.PlaceAutomatically(Dir.DY.Reversed());
        Assert.That(distance.OffsetDirection.IsEqual(Dir.DZ, _Precision), Is.True, $"Got {distance.OffsetDirection}");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LeaderIsSeenAtFullLength()
    {
        var radius = new RadiusMeasurement(_CylinderTopCircle());

        // Seen from the front, the horizontal circle is edge-on; the leader goes sideways
        radius.PlaceAutomatically(Dir.DY.Reversed());
        Assert.That(Math.Abs(radius.OffsetDirection.Dot(Dir.DX)), Is.EqualTo(1).Within(_Precision), $"Got {radius.OffsetDirection}");
        Assert.That(radius.OffsetDistance, Is.EqualTo(5).Within(_Precision), "As long as the radius");

        // Seen from above, any direction in the plane will do
        radius.PlaceAutomatically(Dir.DZ);
        Assert.That(Math.Abs(radius.OffsetDirection.Dot(Dir.DZ)), Is.LessThan(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OffsetCandidatesOfAnEdge()
    {
        // The front top edge of the box, along X at y = 0, z = 10 in the box's coordinates
        var edgeLength = new EdgeLengthMeasurement(_BoxEdge(new Pnt(0, 0, 10), new Pnt(20, 0, 10)));
        var span = edgeLength.GetSpan();
        Assert.That(span, Is.Not.Null);
        Assert.That(span.Value.Start.Distance(span.Value.End), Is.EqualTo(20).Within(_Precision));
        Assert.That(edgeLength.GetLeaderCircle(), Is.Null);

        // Away from the top face (-Y) and the front face (+Z), and the world axes across the span, each once
        var candidates = edgeLength.GetOffsetCandidates();
        Assert.That(candidates.Count, Is.EqualTo(4));
        foreach (var expected in new[] { Dir.DY.Reversed(), Dir.DZ, Dir.DY, Dir.DZ.Reversed() })
        {
            Assert.That(candidates.Any(candidate => candidate.IsEqual(expected, _Precision)), Is.True, $"{expected} missing");
        }
        Assert.That(candidates[0].IsEqual(Dir.DY.Reversed(), _Precision) || candidates[0].IsEqual(Dir.DZ, _Precision), Is.True,
                    "Face directions come first");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OffsetCandidatesOfAnObliqueSpan()
    {
        var candidates = MeasurementPlacement.LinearOffsetCandidates(new Pnt(0, 0, 0), new Pnt(10, 10, 10), []);
        Assert.That(candidates.Count, Is.EqualTo(4), "Two perpendicular planes");
        var span = new Vec(1, 1, 1).Normalized();
        Assert.That(candidates.All(candidate => Math.Abs(candidate.ToVec().Dot(span)) < _Precision), Is.True);

        Assert.That(MeasurementPlacement.LinearOffsetCandidates(Pnt.Origin, Pnt.Origin, []), Is.Empty, "No span");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LeaderCircleOfARadius()
    {
        var radius = new RadiusMeasurement(_CylinderTopCircle());
        var leader = radius.GetLeaderCircle();
        Assert.That(leader, Is.Not.Null);
        Assert.That(leader.Value.Radius, Is.EqualTo(5).Within(_Precision));
        Assert.That(leader.Value.Circle.Location.IsEqual(new Pnt(0, 0, 10), _Precision), Is.True);
        Assert.That(radius.GetSpan(), Is.Null);
        Assert.That(radius.GetOffsetCandidates(), Is.Empty);
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Dimension geometry

    [Test]
    public void LinearGeometryWithoutOffsetHasNoExtensionLines()
    {
        var geometry = DimensionGeometry.CreateLinear(new Pnt(0, 0, 0), new Pnt(10, 0, 0), Dir.DZ, 0, 0.25);

        Assert.That(geometry.Segments.Single().Kind, Is.EqualTo(DimensionLineKind.Dimension));
        Assert.That(geometry.Dots.Count, Is.EqualTo(2));
        Assert.That(geometry.LabelAnchor.IsEqual(new Pnt(2.5, 0, 0), _Precision), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BoundingBoxEnclosesTheWholeDimension()
    {
        var geometry = DimensionGeometry.CreateLinear(new Pnt(0, 0, 0), new Pnt(10, 0, 0), Dir.DZ, 4, 0.5);

        double xMin = 0, yMin = 0, zMin = 0, xMax = 0, yMax = 0, zMax = 0;
        geometry.GetBoundingBox().Get(ref xMin, ref yMin, ref zMin, ref xMax, ref yMax, ref zMax);
        Assert.That(new[] { xMin, zMin, xMax, zMax }, Is.EqualTo(new[] { 0.0, 0.0, 10.0, 4.0 }).Within(1e-6));
    }

    #endregion
}
