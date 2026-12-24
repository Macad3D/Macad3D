using System;
using System.Linq;
using Macad.Common;
using Macad.Core;
using Macad.Core.Drawing;
using Macad.Core.Measurements;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Occt.Helper;

namespace Macad.Test.Utils;

/// <summary>
/// Small models with measurements, drawn with their measurement set in an oblique view.
/// </summary>
public static class TestMeasurementGenerator
{
    const double _Precision = 1e-6;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the drawing. Needs a context with a document.
    /// </summary>
    public static Drawing Create()
    {
        var model = CoreContext.Current.Document;

        // Box 20 x 10 x 10. Not at the origin: the SVG exporter cannot yet join a path through the origin
        var box = Box.Create(20, 10, 10);
        var body = TestGeomGenerator.CreateBody(box, new Pnt(5, 5, 0));
        model.Add(body);

        MeasurePoint __Vertex(Pnt point)
        {
            var vertex = box.GetBRep().Vertices().Single(v => v.Pnt().IsEqual(point, _Precision));
            return MeasurePoint.CreateAtVertex(body, box.GetSubshapeReference(vertex));
        }

        MeasureReference __Edge(Pnt point1, Pnt point2)
        {
            var edge = box.GetBRep().Edges().Single(e =>
            {
                var points = e.Vertices().Select(v => v.Pnt()).ToArray();
                return points.Any(p => p.IsEqual(point1, _Precision)) && points.Any(p => p.IsEqual(point2, _Precision));
            });
            return new MeasureReference(body, box.GetSubshapeReference(edge));
        }

        var set = MeasurementSet.Create();
        set.Name = "Box sizes";
        set.Add(new PointDistanceMeasurement(__Vertex(new Pnt(0, 0, 0)), __Vertex(new Pnt(20, 0, 0)))
        {
            OffsetDirection = Dir.DY.Reversed(),
            OffsetDistance = 8
        });
        set.Add(new EdgeLengthMeasurement(__Edge(new Pnt(20, 0, 0), new Pnt(20, 0, 10)))
        {
            OffsetDirection = Dir.DX,
            OffsetDistance = 6
        });
        set.Add(new PointDistanceMeasurement(__Vertex(new Pnt(0, 10, 10)), __Vertex(new Pnt(20, 10, 10)))
        {
            OffsetDirection = Dir.DZ,
            OffsetDistance = 6
        });
        model.Add(set);

        var projection = new Ax3(Pnt.Origin, new Vec(1, 1, 1).ToDir(), new Vec(-2, 0, -1).ToDir());
        var drawing = new Drawing();
        drawing.Add(HlrDrawing.Create(projection, HlrEdgeTypes.VisibleSharp | HlrEdgeTypes.VisibleOutline | HlrEdgeTypes.HiddenSharp,
                                      new BodyBrepSource(body)));
        drawing.Add(MeasurementSetDrawing.Create(set, projection));
        return drawing;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates a drawing of two plates with an intersecting, a virtual and a skew edge angle. Needs a
    /// context with a document.
    /// </summary>
    public static Drawing CreateAngles()
    {
        var model = CoreContext.Current.Document;

        // A plate 60 x 40 x 10 at the origin, and a plate 40 x 25 x 10 next to it, turned by 30° about Z
        var plate1 = Box.Create(60, 40, 10);
        var body1 = TestGeomGenerator.CreateBody(plate1, Pnt.Origin);
        model.Add(body1);
        var plate2 = Box.Create(40, 25, 10);
        var body2 = TestGeomGenerator.CreateBody(plate2, new Pnt(80, 5, 0));
        body2.Rotation = new Quaternion(Dir.DZ.ToVec(), 30.0.ToRad());
        model.Add(body2);

        MeasureReference __Edge(Body body, Box box, Pnt point1, Pnt point2)
        {
            var edge = box.GetBRep().Edges().Single(e =>
            {
                var points = e.Vertices().Select(v => v.Pnt()).ToArray();
                return points.Any(p => p.IsEqual(point1, _Precision)) && points.Any(p => p.IsEqual(point2, _Precision));
            });
            return new MeasureReference(body, box.GetSubshapeReference(edge));
        }

        var set = MeasurementSet.Create();
        set.Name = "Angles";

        // The top front edge and the top left edge of the first plate meet at its corner
        set.Add(new EdgeAngleMeasurement(__Edge(body1, plate1, new Pnt(0, 0, 10), new Pnt(60, 0, 10)),
                                         __Edge(body1, plate1, new Pnt(0, 0, 10), new Pnt(0, 40, 10)))
        {
            OffsetDistance = 10
        });

        // The top front edges meet only when extended, between the plates
        set.Add(new EdgeAngleMeasurement(__Edge(body1, plate1, new Pnt(0, 0, 10), new Pnt(60, 0, 10)),
                                         __Edge(body2, plate2, new Pnt(0, 0, 10), new Pnt(40, 0, 10)))
        {
            OffsetDistance = 20
        });

        // The bottom front edge of the first plate passes below the top front edge of the second
        set.Add(new EdgeAngleMeasurement(__Edge(body1, plate1, new Pnt(0, 0, 0), new Pnt(60, 0, 0)),
                                         __Edge(body2, plate2, new Pnt(0, 0, 10), new Pnt(40, 0, 10)))
        {
            OffsetDistance = 5
        });
        model.Add(set);

        var projection = new Ax3(Pnt.Origin, new Vec(1, 1, 1).ToDir(), new Vec(-2, 0, -1).ToDir());
        var drawing = new Drawing();
        drawing.Add(HlrDrawing.Create(projection, HlrEdgeTypes.VisibleSharp | HlrEdgeTypes.VisibleOutline | HlrEdgeTypes.HiddenSharp,
                                      new BodyBrepSource(body1), new BodyBrepSource(body2)));
        drawing.Add(MeasurementSetDrawing.Create(set, projection));
        return drawing;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates a drawing of a cylinder with the radius of its top circle and the diameter of its bottom
    /// circle. The view is oblique, so both circles are seen as ellipses. Needs a context with a document.
    /// </summary>
    public static Drawing CreateRadii()
    {
        var model = CoreContext.Current.Document;

        // Cylinder of radius 15 and height 20, off the origin
        var cylinder = Cylinder.Create(15, 20);
        var body = TestGeomGenerator.CreateBody(cylinder, new Pnt(30, 30, 0));
        model.Add(body);

        var set = MeasurementSet.Create();
        set.Name = "Radii";
        set.Add(new RadiusMeasurement(GetCircularEdge(body, cylinder, 20), RadiusMode.Radius)
        {
            OffsetDirection = Dir.DX.Reversed(),
            OffsetDistance = 15
        });
        set.Add(new RadiusMeasurement(GetCircularEdge(body, cylinder, 0), RadiusMode.Diameter)
        {
            OffsetDirection = Dir.DY.Reversed(),
            OffsetDistance = 20
        });
        model.Add(set);

        var projection = new Ax3(Pnt.Origin, new Vec(1, 1, 1).ToDir(), new Vec(-2, 0, -1).ToDir());
        var drawing = new Drawing();
        drawing.Add(HlrDrawing.Create(projection, HlrEdgeTypes.VisibleSharp | HlrEdgeTypes.VisibleOutline | HlrEdgeTypes.HiddenSharp,
                                      new BodyBrepSource(body)));
        drawing.Add(MeasurementSetDrawing.Create(set, projection));
        return drawing;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates a drawing of a cylinder with the length of its closed top circle, and of a quarter cylinder
    /// with the length of its open top arc. Needs a context with a document.
    /// </summary>
    public static Drawing CreateCurvedLengths()
    {
        var model = CoreContext.Current.Document;

        var cylinder = Cylinder.Create(20, 15);
        var cylinderBody = TestGeomGenerator.CreateBody(cylinder, new Pnt(30, 30, 0));
        model.Add(cylinderBody);

        var segment = Cylinder.Create(30, 10);
        segment.SegmentAngle = 90;
        var segmentBody = Body.Create(segment);
        segmentBody.Position = new Pnt(70, 20, 0);
        model.Add(segmentBody);

        var set = MeasurementSet.Create();
        set.Name = "Curved lengths";
        set.Add(new EdgeLengthMeasurement(GetCircularEdge(cylinderBody, cylinder, 15))
        {
            OffsetDirection = new Vec(-1, 1, 0).ToDir(),
            OffsetDistance = 15
        });
        set.Add(new EdgeLengthMeasurement(GetCircularEdge(segmentBody, segment, 10))
        {
            OffsetDirection = new Vec(1, 1, 0).ToDir(),
            OffsetDistance = 8
        });
        model.Add(set);

        var view = new Ax3(Pnt.Origin, new Vec(1, 1, 1).ToDir(), new Vec(-2, 0, -1).ToDir());
        var drawing = new Drawing();
        drawing.Add(HlrDrawing.Create(view, HlrEdgeTypes.VisibleSharp | HlrEdgeTypes.VisibleOutline | HlrEdgeTypes.HiddenSharp,
                                      new BodyBrepSource(cylinderBody), new BodyBrepSource(segmentBody)));
        drawing.Add(MeasurementSetDrawing.Create(set, view));
        return drawing;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The only circular edge, open or closed, of a shape in a plane of constant local Z.
    /// </summary>
    public static MeasureReference GetCircularEdge(Body body, Shape shape, double z)
    {
        var edge = shape.GetBRep().Edges().Single(e =>
        {
            var curve = new BRepAdaptor_Curve(e);
            return curve.GetCurveType() == GeomAbs_CurveType.Circle && Math.Abs(curve.Circle().Location().Z - z) < _Precision;
        });
        return new MeasureReference(body, shape.GetSubshapeReference(edge));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adds a plate of height 5 on the XY plane, bounded by a straight line and a Bezier curve, and returns
    /// the bottom edge along the curve. Needs a context with a document.
    /// </summary>
    /// <param name="end">The end of the curve, which starts at the origin.</param>
    /// <param name="control1">The control point next to the start.</param>
    /// <param name="control2">The control point next to the end.</param>
    public static MeasureReference CreateBezierEdge(Pnt2d end, Pnt2d control1, Pnt2d control2)
    {
        var sketch = Sketch.Create();
        var builder = new SketchBuilder(sketch);
        builder.StartPath(0, 0);
        builder.BezierTo(end.X, end.Y, control1.X, control1.Y, control2.X, control2.Y);
        builder.LineTo(0, 0);
        var body = Body.Create(sketch);
        CoreContext.Current.Document.Add(body);
        var extrude = Extrude.Create(body);
        extrude.Depth = 5;

        var edge = extrude.GetBRep().Edges().Single(e =>
        {
            var curve = new BRepAdaptor_Curve(e);
            return curve.GetCurveType() is GeomAbs_CurveType.BezierCurve or GeomAbs_CurveType.BSplineCurve
                   && Math.Abs(curve.Value(curve.FirstParameter()).Z) < _Precision
                   && Math.Abs(curve.Value(curve.LastParameter()).Z) < _Precision;
        });
        return new MeasureReference(body, extrude.GetSubshapeReference(edge));
    }
}
