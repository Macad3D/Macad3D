using System;
using System.IO;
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
public class AngleMeasurementTests
{
    const double _Precision = 1e-6;

    Model _Model;
    Body _BoxBody;
    Box _Box;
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

    static MeasureReference _Face(Body body, Shape shape, Dir normal)
    {
        var face = shape.GetBRep().Faces().Single(f =>
        {
            var center = f.CenterOfMass();
            return FaceAlgo.GetFaceNormal(f, center, out var faceNormal) && faceNormal.IsEqual(normal, 1e-6);
        });
        return new MeasureReference(body, shape.GetSubshapeReference(face));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// A body holding a single straight line, from a sketch in the XY plane at the given height.
    /// </summary>
    /// <param name="start">The start of the line in the XY plane.</param>
    /// <param name="end">The end of the line in the XY plane.</param>
    /// <param name="pickParameter">Where the line was picked, from 0 (start) to 1 (end), or null.</param>
    /// <param name="z">The height of the sketch plane.</param>
    MeasureReference _Line(Pnt2d start, Pnt2d end, double? pickParameter = null, double z = 0)
    {
        var sketch = Sketch.Create();
        sketch.Points.Add(0, start);
        sketch.Points.Add(1, end);
        sketch.Segments.Add(0, new SketchSegmentLine(0, 1));
        var body = Body.Create(sketch);
        body.Position = new Pnt(0, 0, z);
        _Model.Add(body);

        var edge = sketch.GetBRep().Edges().Single();
        return new MeasureReference(body, sketch.GetSubshapeReference(edge), null, pickParameter);
    }

    //--------------------------------------------------------------------------------------------------

    static string _FormattedAngle(double degrees)
    {
        return QuantityFormatter.Format(degrees, QuantityKind.Angle).ToString();
    }

    //--------------------------------------------------------------------------------------------------

    static readonly Pnt2d _Origin = new(0, 0);
    static readonly Pnt2d _AlongX = new(10, 0);
    static readonly Pnt2d _At60Degrees = new(5, 5 * Math.Sqrt(3));

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Angle from three points

    [Test]
    public void PointAngleInnerAndReflex()
    {
        var angle = new PointAngleMeasurement(_BoxVertex(new Pnt(20, 0, 0)), _BoxVertex(new Pnt(0, 0, 0)), _BoxVertex(new Pnt(0, 10, 0)));
        _Set.Add(angle);

        var result = angle.Evaluate();
        Assert.That(result.State, Is.EqualTo(MeasurementState.Ok));
        Assert.That(result.Value, Is.EqualTo(90).Within(_Precision));
        Assert.That(angle.Quantity, Is.EqualTo(QuantityKind.Angle));
        Assert.That(angle.FormatValueText(), Is.EqualTo(_FormattedAngle(90)));

        angle.Reflex = true;
        Assert.That(angle.Evaluate().Value, Is.EqualTo(270).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PointAngleLegs()
    {
        var angle = new PointAngleMeasurement(_BoxVertex(new Pnt(20, 0, 0)), _BoxVertex(new Pnt(0, 0, 0)), _BoxVertex(new Pnt(0, 10, 0)));

        // The box is placed at (100, 0, 0)
        var vertex = new Pnt(100, 0, 0);
        var start = new Pnt(120, 0, 0);
        var end = new Pnt(100, 10, 0);
        _Set.Add(angle);
        Assert.That(angle.Evaluate().Geometry.Dots.Count, Is.EqualTo(2), "Without legs only the ends of the arc");

        angle.ShowLegs = true;
        var geometry = angle.Evaluate().Geometry;
        bool __IsLeg(DimensionSegment segment, Pnt to)
            => segment.Kind == DimensionLineKind.Extension && segment.Start.IsEqual(vertex, _Precision) && segment.End.IsEqual(to, _Precision);
        Assert.That(geometry.Segments.Count(s => __IsLeg(s, start)), Is.EqualTo(1), "Thin solid line to the start point");
        Assert.That(geometry.Segments.Count(s => __IsLeg(s, end)), Is.EqualTo(1), "Thin solid line to the end point");
        Assert.That(geometry.Dots.Count(dot => dot.IsEqual(vertex, _Precision)), Is.EqualTo(1), "A dot where the legs meet");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PointAngleOfADiagonal()
    {
        var angle = new PointAngleMeasurement(_BoxVertex(new Pnt(20, 0, 0)), _BoxVertex(new Pnt(0, 0, 0)), _BoxVertex(new Pnt(20, 10, 10)));
        _Set.Add(angle);

        Assert.That(angle.Evaluate().Value, Is.EqualTo(Math.Acos(20 / Math.Sqrt(600)).ToDeg()).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PointAngleOfPointsOnALineIs180()
    {
        var angle = new PointAngleMeasurement(MeasurePoint.CreateFree(new Pnt(-5, 0, 0)), MeasurePoint.CreateFree(Pnt.Origin),
                                              MeasurePoint.CreateFree(new Pnt(8, 0, 0)));
        _Set.Add(angle);

        var result = angle.Evaluate();
        Assert.That(result.Value, Is.EqualTo(180).Within(_Precision));
        Assert.That(result.Geometry.Polylines.Single().Points.Count, Is.GreaterThan(2), "Drawn as a half circle");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PointAngleArcGeometry()
    {
        // Vertex at world (100, 0, 0), arms along +X and +Y
        var angle = new PointAngleMeasurement(_BoxVertex(new Pnt(20, 0, 0)), _BoxVertex(new Pnt(0, 0, 0)), _BoxVertex(new Pnt(0, 10, 0)))
        {
            OffsetDistance = 4
        };
        _Set.Add(angle);
        var vertex = new Pnt(100, 0, 0);

        var geometry = angle.Evaluate().Geometry;
        var arc = geometry.Polylines.Single();
        Assert.That(arc.Kind, Is.EqualTo(DimensionLineKind.Dimension));
        Assert.That(arc.Points.All(p => Math.Abs(p.Distance(vertex) - 4) < _Precision), Is.True, "The arc has the placed radius");
        Assert.That(geometry.Dots, Is.EquivalentTo(new[] { new Pnt(104, 0, 0), new Pnt(100, 4, 0) }).Using<Pnt>((a, b) => a.IsEqual(b, _Precision)));
        Assert.That(geometry.LabelAnchor.IsEqual(vertex.Translated(new Vec(1, 1, 0).Normalized().Multiplied(4)), _Precision), Is.True,
                    "The label sits on the bisector");

        // The reflex arc runs the other way round
        angle.Reflex = true;
        geometry = angle.Evaluate().Geometry;
        Assert.That(geometry.LabelAnchor.IsEqual(vertex.Translated(new Vec(-1, -1, 0).Normalized().Multiplied(4)), _Precision), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PointAngleArmsShorterThanTheArcGetExtensionLines()
    {
        var angle = new PointAngleMeasurement(MeasurePoint.CreateFree(new Pnt(2, 0, 0)), MeasurePoint.CreateFree(Pnt.Origin),
                                              MeasurePoint.CreateFree(new Pnt(0, 20, 0)))
        {
            OffsetDistance = 5
        };
        _Set.Add(angle);

        var extension = angle.Evaluate().Geometry.Segments.Single();
        Assert.That(extension.Kind, Is.EqualTo(DimensionLineKind.Extension));
        Assert.That(extension.Start.IsEqual(new Pnt(2, 0, 0), _Precision), Is.True);
        Assert.That(extension.End.IsEqual(new Pnt(5, 0, 0), _Precision), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PointAnglePlacingTheArcOnTheOtherSideTogglesReflex()
    {
        var angle = new PointAngleMeasurement(MeasurePoint.CreateFree(new Pnt(10, 0, 0)), MeasurePoint.CreateFree(Pnt.Origin),
                                              MeasurePoint.CreateFree(new Pnt(0, 10, 0)))
        {
            OffsetDistance = 4
        };
        _Set.Add(angle);
        _Model.UndoHandler.Commit();

        angle.PlaceArcAt(new Pnt(-2, -2, 3)); // Above the plane, outside the inner angle
        _Model.UndoHandler.Commit();
        Assert.That(angle.Reflex, Is.True);
        Assert.That(angle.OffsetDistance, Is.EqualTo(Math.Sqrt(8)).Within(_Precision));
        Assert.That(angle.Evaluate().Value, Is.EqualTo(270).Within(_Precision));

        angle.PlaceArcAt(new Pnt(3, 3, 0));
        Assert.That(angle.Reflex, Is.False);

        _Model.UndoHandler.Commit();
        _Model.UndoHandler.DoUndo(1);
        var restored = (PointAngleMeasurement)_Set.Measurements.Single();
        Assert.That(restored.Reflex, Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PointAngleWithCoincidingPointsIsUndefined()
    {
        var angle = new PointAngleMeasurement(MeasurePoint.CreateFree(Pnt.Origin), MeasurePoint.CreateFree(Pnt.Origin),
                                              MeasurePoint.CreateFree(new Pnt(0, 10, 0)));
        _Set.Add(angle);

        var result = angle.Evaluate();
        Assert.That(result.State, Is.EqualTo(MeasurementState.Undefined));
        Assert.That(angle.FormatValueText(), Is.EqualTo("—"));
        Assert.That(result.Geometry.LabelAnchor.IsEqual(Pnt.Origin, _Precision), Is.True, "The label stays at the vertex");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BrokenPointAngleKeepsItsLastValue()
    {
        var angle = new PointAngleMeasurement(_BoxVertex(new Pnt(20, 0, 0)), _BoxVertex(new Pnt(0, 0, 0)), _BoxVertex(new Pnt(0, 10, 0)));
        _Set.Add(angle);
        Assert.That(angle.Evaluate().Value, Is.EqualTo(90).Within(_Precision));

        _Model.Remove(_BoxBody);
        var result = angle.Evaluate();
        Assert.That(result.State, Is.EqualTo(MeasurementState.Broken));
        Assert.That(result.Value, Is.EqualTo(90).Within(_Precision));
        Assert.That(result.Geometry, Is.Not.Null, "Drawn at the last known positions");
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Edge angle

    [Test]
    public void EdgeAngleOfEdgesSharingAVertex()
    {
        var angle = new EdgeAngleMeasurement(_Line(_Origin, _AlongX), _Line(_Origin, _At60Degrees));
        _Set.Add(angle);

        var result = angle.Evaluate();
        Assert.That(result.State, Is.EqualTo(MeasurementState.Ok));
        Assert.That(result.Value, Is.EqualTo(60).Within(_Precision));
        Assert.That(angle.Configuration, Is.EqualTo(EdgeAngleConfiguration.Intersecting));
        Assert.That(result.SecondaryValues, Is.Empty);
        Assert.That(result.Geometry.Dots.Count, Is.EqualTo(2), "Only the ends of the arc");
        Assert.That(angle.ValueSymbol, Is.Null);
        Assert.That(angle.FormatValueText(), Is.EqualTo(_FormattedAngle(60)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeAngleOfBoxEdges()
    {
        var angle = new EdgeAngleMeasurement(_BoxEdge(new Pnt(0, 0, 0), new Pnt(20, 0, 0)), _BoxEdge(new Pnt(0, 0, 0), new Pnt(0, 0, 10)));
        _Set.Add(angle);

        Assert.That(angle.Evaluate().Value, Is.EqualTo(90).Within(_Precision));
        Assert.That(angle.Configuration, Is.EqualTo(EdgeAngleConfiguration.Intersecting));
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(false, false, 60)]
    [TestCase(true, false, 120)]
    [TestCase(false, true, 120)]
    [TestCase(true, true, 60)]
    public void EdgeAngleSectors(bool reverseA, bool reverseB, double expected)
    {
        var angle = new EdgeAngleMeasurement(_Line(_Origin, _AlongX), _Line(_Origin, _At60Degrees))
        {
            ReverseA = reverseA,
            ReverseB = reverseB
        };
        _Set.Add(angle);

        Assert.That(angle.Evaluate().Value, Is.EqualTo(expected).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeAnglePlacingTheArcSelectsTheSector()
    {
        var angle = new EdgeAngleMeasurement(_Line(_Origin, _AlongX), _Line(_Origin, _At60Degrees));
        _Set.Add(angle);
        _Model.UndoHandler.Commit();

        // Opposite sector, between -X and the reversed 60° arm
        angle.PlaceArcAt(new Pnt(-3, -3, 0));
        Assert.That((angle.ReverseA, angle.ReverseB), Is.EqualTo((true, true)));
        Assert.That(angle.Evaluate().Value, Is.EqualTo(60).Within(_Precision));
        Assert.That(angle.OffsetDistance, Is.EqualTo(Math.Sqrt(18)).Within(_Precision));

        // Between +X and the reversed 60° arm
        angle.PlaceArcAt(new Pnt(0, -3, 0));
        Assert.That((angle.ReverseA, angle.ReverseB), Is.EqualTo((false, true)));
        Assert.That(angle.Evaluate().Value, Is.EqualTo(120).Within(_Precision));

        // Back into the sector of the edges
        angle.PlaceArcAt(new Pnt(3, 1, 0));
        Assert.That((angle.ReverseA, angle.ReverseB), Is.EqualTo((false, false)));
        Assert.That(angle.Evaluate().Value, Is.EqualTo(60).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(0.9, 0.9, 60)]
    [TestCase(0.1, 0.9, 120)]
    [TestCase(0.9, 0.1, 120)]
    [TestCase(0.1, 0.1, 60)]
    public void EdgeAngleOfCrossingEdgesUsesThePickedSides(double pickA, double pickB, double expected)
    {
        // Both lines cross at (5, 0): A along X, B at 60°
        var a = _Line(new Pnt2d(0, 0), new Pnt2d(10, 0), pickA);
        var b = _Line(new Pnt2d(2, -3 * Math.Sqrt(3)), new Pnt2d(8, 3 * Math.Sqrt(3)), pickB);
        var angle = new EdgeAngleMeasurement(a, b);
        _Set.Add(angle);

        Assert.That(angle.Evaluate().Value, Is.EqualTo(expected).Within(_Precision));
        Assert.That(angle.Configuration, Is.EqualTo(EdgeAngleConfiguration.Intersecting));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeAngleWithTheIntersectionOutsideTheEdges()
    {
        // The line of B meets the end of A at (10, 0), B itself starts further out
        var angle = new EdgeAngleMeasurement(_Line(_Origin, _AlongX), _Line(new Pnt2d(15, 5), new Pnt2d(25, 15)))
        {
            OffsetDistance = 3
        };
        _Set.Add(angle);

        var result = angle.Evaluate();
        Assert.That(angle.Configuration, Is.EqualTo(EdgeAngleConfiguration.VirtualIntersection));
        Assert.That(result.Value, Is.EqualTo(135).Within(_Precision), "Between the edges, towards their middles");

        var geometry = result.Geometry;
        Assert.That(geometry.Dots.Count(dot => dot.IsEqual(new Pnt(10, 0, 0), _Precision)), Is.EqualTo(1), "A dot marks the computed vertex");
        Assert.That(geometry.Segments.Any(s => s.Kind == DimensionLineKind.Construction), Is.False, "No dashed lines");
        Assert.That(geometry.Segments.Count(s => s.Kind == DimensionLineKind.Extension
                                                 && s.Start.IsEqual(new Pnt(10, 0, 0), _Precision)
                                                 && s.End.IsEqual(new Pnt(15, 5, 0), _Precision)), Is.EqualTo(1),
                    "A thin solid line to the nearest end of B");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeAngleOfParallelEdges()
    {
        var angle = new EdgeAngleMeasurement(_Line(_Origin, _AlongX), _Line(new Pnt2d(0, 5), new Pnt2d(10, 5)));
        _Set.Add(angle);

        var result = angle.Evaluate();
        Assert.That(angle.Configuration, Is.EqualTo(EdgeAngleConfiguration.Parallel));
        Assert.That(result.Value, Is.EqualTo(0).Within(_Precision));
        Assert.That(result.SecondaryValues.Single().Value, Is.EqualTo(5).Within(_Precision), "The perpendicular distance");
        Assert.That(angle.ValueSymbol, Is.EqualTo("∥"));
        Assert.That(result.Geometry.Polylines, Is.Empty, "Only a label, no arc");
        Assert.That(result.Geometry.LabelAnchor.IsEqual(new Pnt(5, 2.5, 0), _Precision), Is.True);

        angle.ReverseB = true;
        Assert.That(angle.Evaluate().Value, Is.EqualTo(180).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeAngleOfSkewEdges()
    {
        // A along X at z = 0, picked right of x = 5; B at 60° in the plane z = 5, starting above x = 5
        var a = _Line(new Pnt2d(0, 0), new Pnt2d(10, 0), 0.9);
        var b = _Line(new Pnt2d(5, 0), new Pnt2d(5 + 5, 5 * Math.Sqrt(3)), null, 5);
        var angle = new EdgeAngleMeasurement(a, b);
        _Set.Add(angle);

        var result = angle.Evaluate();
        Assert.That(angle.Configuration, Is.EqualTo(EdgeAngleConfiguration.Skew));
        Assert.That(result.Value, Is.EqualTo(60).Within(_Precision), "The angle between the directions");
        Assert.That(result.SecondaryValues.Single().Value, Is.EqualTo(5).Within(_Precision), "The shortest distance");
        Assert.That(angle.ValueSuffix, Is.EqualTo(" skew"));
        Assert.That(angle.FormatValueText(), Is.EqualTo(_FormattedAngle(60) + " skew"));

        // Drawn at the point on A closest to B
        var arc = result.Geometry.Polylines.Single();
        double radius = angle.OffsetDistance > 0 ? angle.OffsetDistance : arc.Points[0].Distance(new Pnt(5, 0, 0));
        Assert.That(arc.Points.All(p => Math.Abs(p.Distance(new Pnt(5, 0, 0)) - radius) < _Precision), Is.True);
        Assert.That(result.Geometry.Segments.Any(s => s.Kind == DimensionLineKind.Construction
                                                      && s.Start.IsEqual(new Pnt(5, 0, 0), _Precision)
                                                      && s.End.IsEqual(new Pnt(5, 0, 5), _Precision)), Is.True,
                    "Dashed along the shortest distance");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeAngleOfSquareFaces()
    {
        // Top and front face of the box meet at a square edge
        var angle = new EdgeAngleMeasurement(_Face(_BoxBody, _Box, Dir.DZ), _Face(_BoxBody, _Box, Dir.DY.Reversed()));
        _Set.Add(angle);

        var result = angle.Evaluate();
        Assert.That(result.State, Is.EqualTo(MeasurementState.Ok));
        Assert.That(result.Value, Is.EqualTo(90).Within(_Precision));
        Assert.That(angle.Configuration, Is.EqualTo(EdgeAngleConfiguration.Intersecting));

        // Drawn perpendicular to the edge the faces meet at, which runs along X
        var arc = result.Geometry.Polylines.Single();
        Assert.That(arc.Points.All(p => Math.Abs(p.X - arc.Points[0].X) < _Precision), Is.True);
        Assert.That(arc.Points[0].X, Is.EqualTo(110).Within(_Precision), "At the middle of the faces");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeAngleOfABevelIsMeasuredThroughTheMaterial()
    {
        // Chamfer the top front edge by 3 mm on both sides: a 45° bevel
        var edge = _BoxEdge(new Pnt(0, 0, 10), new Pnt(20, 0, 10));
        var chamfer = Chamfer.Create(_BoxBody, [edge.Subshape]);
        chamfer.Mode = Chamfer.ChamferModes.Symmetric;
        chamfer.Distance = 3;
        Assert.That(chamfer.Make(Shape.MakeFlags.None), Is.True);

        var bevelNormal = new Dir(0, -1, 1);
        var angle = new EdgeAngleMeasurement(_Face(_BoxBody, chamfer, Dir.DZ), _Face(_BoxBody, chamfer, bevelNormal));
        _Set.Add(angle);

        Assert.That(angle.Evaluate().Value, Is.EqualTo(135).Within(_Precision));

        // The complement in the other sector
        angle.ReverseB = true;
        Assert.That(angle.Evaluate().Value, Is.EqualTo(45).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeAngleOfParallelFaces()
    {
        // Top and bottom: facing away from each other, 0° through the material
        var angle = new EdgeAngleMeasurement(_Face(_BoxBody, _Box, Dir.DZ), _Face(_BoxBody, _Box, Dir.DZ.Reversed()));
        _Set.Add(angle);

        var result = angle.Evaluate();
        Assert.That(angle.Configuration, Is.EqualTo(EdgeAngleConfiguration.Parallel));
        Assert.That(result.Value, Is.EqualTo(0).Within(_Precision));
        Assert.That(result.SecondaryValues.Single().Value, Is.EqualTo(10).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeAngleNeedsTwoEdgesOrTwoFaces()
    {
        var edge = _BoxEdge(new Pnt(0, 0, 0), new Pnt(20, 0, 0));
        var face = _Face(_BoxBody, _Box, Dir.DZ);
        Assert.Throws<ArgumentException>(() => new EdgeAngleMeasurement(edge, face));
        Assert.Throws<ArgumentNullException>(() => new EdgeAngleMeasurement(edge, null));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeAngleOfACurvedEdgeIsUndefined()
    {
        var cylinder = Cylinder.Create(5, 10);
        var cylinderBody = TestGeomGenerator.CreateBody(cylinder, new Pnt(0, 0, 0));
        _Model.Add(cylinderBody);
        var circle = cylinder.GetBRep().Edges().First(e => new BRepAdaptor_Curve(e).GetCurveType() == GeomAbs_CurveType.Circle);

        var angle = new EdgeAngleMeasurement(_Line(_Origin, _AlongX), new MeasureReference(cylinderBody, cylinder.GetSubshapeReference(circle)));
        _Set.Add(angle);

        var result = angle.Evaluate();
        Assert.That(result.State, Is.EqualTo(MeasurementState.Undefined));
        Assert.That(angle.FormatValueText(), Is.EqualTo("—"));
        Assert.That(result.Geometry, Is.Null, "Never measured, nothing to draw");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BrokenEdgeAngleKeepsItsLastValueAndShape()
    {
        var angle = new EdgeAngleMeasurement(_Line(_Origin, _AlongX), _Line(new Pnt2d(15, 5), new Pnt2d(25, 15)));
        _Set.Add(angle);
        Assert.That(angle.Evaluate().Value, Is.EqualTo(135).Within(_Precision));

        _Model.Remove(angle.B.Body);
        var result = angle.Evaluate();
        Assert.That(result.State, Is.EqualTo(MeasurementState.Broken));
        Assert.That(result.Value, Is.EqualTo(135).Within(_Precision));
        Assert.That(angle.Configuration, Is.EqualTo(EdgeAngleConfiguration.VirtualIntersection));
        Assert.That(result.Geometry.Dots.Count(dot => dot.IsEqual(new Pnt(10, 0, 0), _Precision)), Is.EqualTo(1));
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SaveAndLoad()
    {
        var fileName = TestData.GetTempFilePath("AngleMeasurements_SaveAndLoad.model");
        var pointAngle = new PointAngleMeasurement(_BoxVertex(new Pnt(20, 0, 0)), _BoxVertex(new Pnt(0, 0, 0)), _BoxVertex(new Pnt(0, 10, 0)), reflex: true)
        {
            OffsetDistance = 4
        };
        var edgeAngle = new EdgeAngleMeasurement(_Line(_Origin, _AlongX, 0.5), _Line(new Pnt2d(15, 5), new Pnt2d(25, 15)))
        {
            ReverseA = true,
            OffsetDistance = 3
        };
        _Set.Add(pointAngle);
        _Set.Add(edgeAngle);
        Assert.That(edgeAngle.Evaluate().Value, Is.EqualTo(45).Within(_Precision));
        Assert.That(_Model.SaveToFile(fileName), Is.True);

        var loaded = Model.CreateFromFile(fileName, new SerializationContext());
        var loadedSet = loaded.OfType<MeasurementSet>().Single();
        var loadedPointAngle = loadedSet.Measurements.OfType<PointAngleMeasurement>().Single();
        Assert.That(loadedPointAngle.Reflex, Is.True);
        Assert.That(loadedPointAngle.OffsetDistance, Is.EqualTo(4));
        Assert.That(loadedPointAngle.Evaluate().Value, Is.EqualTo(270).Within(_Precision));

        var loadedEdgeAngle = loadedSet.Measurements.OfType<EdgeAngleMeasurement>().Single();
        Assert.That(loadedEdgeAngle.ReverseA, Is.True);
        Assert.That(loadedEdgeAngle.A.EdgeParameter, Is.EqualTo(0.5));
        Assert.That(loadedEdgeAngle.Evaluate().Value, Is.EqualTo(45).Within(_Precision));
        Assert.That(loadedEdgeAngle.Configuration, Is.EqualTo(EdgeAngleConfiguration.VirtualIntersection));

        File.Delete(fileName);
    }
}
