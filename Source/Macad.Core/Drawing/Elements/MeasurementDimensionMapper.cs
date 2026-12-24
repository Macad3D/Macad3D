using System;
using System.Collections.Generic;
using System.Linq;
using Macad.Common;
using Macad.Core.Measurements;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// Projects a measurement into the plane of a drawing as an ordinary dimension (ADR 0007). It reads what
/// the measurement measures, like its span and offset, not the viewport's geometry. Measurements that
/// cannot be shown yet, and those that collapse in the view, give no dimension.
/// </summary>
internal static class MeasurementDimensionMapper
{
    // A span shorter than this, in mm on paper, is seen end-on
    const double _MinProjectedLength = 0.01;

    // A span shortened below this share of its length is seen (nearly) end-on
    const double _MinProjectedRatio = 0.02;

    // An offset shortened below this share of its length points (nearly) towards the viewer
    const double _MinProjectedOffsetRatio = 0.02;

    // An edge is straight if its length differs from its span by less than this share, or this length in mm
    const double _StraightTolerance = 1e-6;

    // Below this, a length or a cosine counts as zero
    const double _Tolerance = 1e-9;

    // An offset whose cosine to the span is below this is seen square to it
    const double _SquareCosine = 1e-6;

    // A circle shortened below this share of its width in one direction is seen (nearly) edge-on
    const double _MinProjectedCircleRatio = 0.02;

    // An angle smaller than this, in radians, cannot be drawn
    const double _MinSweep = 1e-6;

    // Projected radii differing less than this, in length or from square, show a circle as a circle
    const double _CircularTolerance = 1e-9;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the drawing elements of a measurement: its dimension, and for an angle between lines that
    /// meet outside the edges, the marks of the point they meet at.
    /// </summary>
    /// <param name="measurement">The measurement. A Broken one is drawn from its last positions with its last value.</param>
    /// <param name="projection">The projection of the drawing; the elements' points are the local x and y of it.</param>
    /// <param name="drawingFormat">The dimension text format of the drawing, or null if it has none.</param>
    /// <returns>The elements, empty if the measurement gives none.</returns>
    public static IReadOnlyList<DrawingElement> Map(Measurement measurement, Ax3 projection, DimensionTextFormat drawingFormat)
    {
        var result = measurement.Evaluate();
        if (result.State == MeasurementState.Undefined)
            return [];

        var value = measurement.ValueOverride ?? result.Value;
        var plane = new Pln(projection);

        // The measurement's formatting, unless the drawing has a format
        var textFormat = drawingFormat == null ? DimensionTextFormat.Default : null;
        switch (measurement)
        {
            case PointDistanceMeasurement:
            case EdgeLengthMeasurement when _IsStraight(measurement, result.Value):
                var length = _MapLength(measurement, plane, value);
                if (length == null)
                    return [];
                length.TextFormat = textFormat;
                return [length];

            case EdgeLengthMeasurement edgeLength:
                if (_MapCurvedLength(edgeLength, plane, value) is not { } curvedLength)
                    return [];
                curvedLength.TextFormat = textFormat;
                return [curvedLength];

            case PointAngleMeasurement:
            case EdgeAngleMeasurement:
                if (_MapAngle(measurement, plane, value) is not { } angle)
                    return [];
                angle.TextFormat = textFormat;
                if (measurement is EdgeAngleMeasurement edgeAngle && _MapIntersectionMarks(edgeAngle, plane, angle) is { } marks)
                    return [angle, marks];
                return [angle];

            case RadiusMeasurement radius:
                if (_MapRadial(radius, plane, value) is not { } radial)
                    return [];
                radial.TextFormat = textFormat;
                return [radial];

            default:
                return [];
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether an edge length is measured along a straight edge, that is the edge is as long as its span.
    /// </summary>
    static bool _IsStraight(Measurement measurement, double length)
    {
        if (measurement.GetSpan() is not var (start, end))
            return false; // Closed

        var spanLength = start.Distance(end);
        return Math.Abs(length - spanLength) <= Math.Max(_StraightTolerance, spanLength * _StraightTolerance);
    }

    //--------------------------------------------------------------------------------------------------

    static LengthDimension _MapLength(Measurement measurement, Pln plane, double value)
    {
        if (measurement.GetSpan() is not var (start, end))
            return null;

        var first = plane.Parameters(start);
        var second = plane.Parameters(end);
        var projectedLength = first.Distance(second);
        if (projectedLength < _MinProjectedLength || projectedLength < start.Distance(end) * _MinProjectedRatio)
            return null; // Collapsed

        // The dimension line goes through the middle of the offset span
        var offset = measurement.OffsetDirection.ToVec(measurement.OffsetDistance);
        var projectedOffset = new Vec2d(first, plane.Parameters(start.Translated(offset)));
        var middle = first.Lerped(second, 0.5);
        var position = middle;
        Dir2d? extensionDirection = null;
        var offsetLength = projectedOffset.Magnitude();
        if (offsetLength >= Math.Abs(measurement.OffsetDistance) * _MinProjectedOffsetRatio
            && offsetLength > _Tolerance)
        {
            var direction = projectedOffset.ToDir();
            var spanDirection = new Vec2d(first, second).ToDir();
            var cosine = direction.ToVec().Dot(spanDirection.ToVec());
            var sine = spanDirection.ToVec().Crossed(direction.ToVec());
            if (Math.Abs(sine) < LengthDimension.MinObliqueSine)
            {
                // Seen (nearly) along the span: square, as far off the span as the offset is seen,
                // so the dimension line does not lie on the edge
                var normal = new Dir2d(-spanDirection.Y, spanDirection.X);
                position = middle.Translated(normal.ToVec(sine < 0 ? -offsetLength : offsetLength));
            }
            else
            {
                position = middle.Translated(projectedOffset);

                // Oblique, unless the offset is seen square to the span
                if (Math.Abs(cosine) > _SquareCosine)
                {
                    extensionDirection = direction;
                }
            }
        }

        return new LengthDimension
        {
            FirstPoint = first,
            SecondPoint = second,
            Position = position,
            ExtensionDirection = extensionDirection,
            MeasuredValue = value,
        };
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The image of a vector at a point.
    /// </summary>
    static Vec2d _Project(Pln plane, Pnt point, Vec vector)
    {
        return new Vec2d(plane.Parameters(point), plane.Parameters(point.Translated(vector)));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The images of two perpendicular unit radii of a circle, or null if the circle is seen edge-on.
    /// </summary>
    static (Vec2d XAxis, Vec2d YAxis)? _ProjectCircle(Pln plane, Pnt center, Dir normal, Dir startArm)
    {
        var xAxis = _Project(plane, center, startArm.ToVec());
        var yAxis = _Project(plane, center, normal.Crossed(startArm).ToVec());

        // The area of the projected unit circle shrinks with the cosine of the angle to the view
        return Math.Abs(xAxis.Crossed(yAxis)) < _MinProjectedCircleRatio ? null : (xAxis, yAxis);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether a circle is seen in its true shape, from the images of two perpendicular unit radii.
    /// </summary>
    static bool _IsCircular(Vec2d xAxis, Vec2d yAxis)
    {
        return Math.Abs(xAxis.Magnitude() - 1) < _CircularTolerance
               && Math.Abs(yAxis.Magnitude() - 1) < _CircularTolerance
               && Math.Abs(xAxis.Dot(yAxis)) < _CircularTolerance;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The direction of the leader as the viewport draws it, in the plane of the circle.
    /// </summary>
    static Dir _GetLeaderDirection(Measurement measurement, Ax2 circle)
    {
        return MeasurementPlacement.ProjectIntoPlane(measurement.OffsetDirection, circle.Direction) ?? circle.XDirection;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The length of a curved edge: an arc length dimension for a circular arc, a leader from its middle
    /// for any other open curve and for an arc seen edge-on, and a leader with the plain value for a
    /// closed curve.
    /// </summary>
    static DimensionElement _MapCurvedLength(EdgeLengthMeasurement measurement, Pln plane, double value)
    {
        if (measurement.Evaluate().Value < _MinProjectedLength)
            return null; // Collapsed

        if (measurement.GetLeaderCircle() is var (circle, radius))
        {
            // No arc symbol, it is not used for a full circle
            var direction = _GetLeaderDirection(measurement, circle);
            var onCircle = circle.Location.Translated(direction.ToVec(radius));
            var tangent = radius > 0 ? circle.Direction.Crossed(direction) : measurement.GetLeaderTangent();
            return _MapLeader(plane, onCircle, tangent, direction.ToVec(measurement.OffsetDistance), value, false);
        }

        if (measurement.GetOpenCurve() is not { } curve)
            return null;

        return (DimensionElement)_MapArcLength(curve, plane, measurement.OffsetDistance, value)
               ?? _MapLeader(plane, curve.Middle, curve.MiddleTangent, measurement.OffsetDirection.ToVec(measurement.OffsetDistance), value, true);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The length of a circular arc, with the dimension arc moved outwards in the plane of the arc by the
    /// offset. Gives none if the curve is no arc or is seen edge-on.
    /// </summary>
    static ArcLengthDimension _MapArcLength(OpenCurve curve, Pln plane, double offset, double value)
    {
        if (curve.Radius <= 0)
            return null;

        var center = curve.Circle.Location;
        if (_ProjectCircle(plane, center, curve.Circle.Direction, new Vec(center, curve.Start).ToDir()) is not var (xAxis, yAxis))
            return null; // Edge-on

        // The dimension runs counter-clockwise as it is drawn; seen from behind, the arc turns the other way
        var (first, second) = xAxis.Crossed(yAxis) > 0 ? (curve.Start, curve.End) : (curve.End, curve.Start);
        var circular = _IsCircular(xAxis, yAxis);
        var outwards = new Vec(center, curve.Middle).ToDir();
        return new ArcLengthDimension
        {
            CenterPoint = plane.Parameters(center),
            FirstPoint = plane.Parameters(first),
            SecondPoint = plane.Parameters(second),
            Position = plane.Parameters(center.Translated(outwards.ToVec(curve.Radius + Math.Abs(offset)))),
            ArcXAxis = circular ? null : xAxis,
            ArcYAxis = circular ? null : yAxis,
            MeasuredValue = value,
        };
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// A leader from a point of a curve along the offset. Where the offset points towards the viewer or
    /// runs along the curve as it is seen, the leader would vanish or lie on the curve; it then stands
    /// square to the curve, on the side of the offset or upwards.
    /// </summary>
    /// <param name="plane">The plane of the drawing.</param>
    /// <param name="tip">The point of the curve.</param>
    /// <param name="tangent">The direction of the curve at the point, or null if it is not known.</param>
    /// <param name="offset">From the point to the knee of the leader.</param>
    /// <param name="value">The true value.</param>
    /// <param name="arcSymbol">Whether the arc symbol is shown.</param>
    static Leader _MapLeader(Pln plane, Pnt tip, Dir? tangent, Vec offset, double value, bool arcSymbol)
    {
        var line = _Project(plane, tip, offset);
        var lineLength = line.Magnitude();
        bool collapsed = lineLength < _MinProjectedLength || lineLength < offset.Magnitude() * _MinProjectedOffsetRatio;

        Vec2d? along = tangent.HasValue ? _Project(plane, tip, tangent.Value.ToVec()) : null;
        if (along?.Magnitude() < _MinProjectedRatio)
        {
            along = null; // The curve runs towards the viewer, no direction is along it
        }

        if (collapsed || (along.HasValue && Math.Abs(along.Value.Normalized().Crossed(line.Normalized())) < LengthDimension.MinObliqueSine))
        {
            // Upwards, or to the right if the curve is vertical
            var square = along.HasValue ? along.Value.ToDir().Rotated(Maths.HalfPI) : Dir2d.DY;
            if (square.Y < -_SquareCosine || (Math.Abs(square.Y) <= _SquareCosine && square.X < 0))
            {
                square.Reverse();
            }
            if (lineLength > _Tolerance && line.Normalized().Dot(square.ToVec()) < -_SquareCosine)
            {
                square.Reverse();
            }
            line = square.ToVec(Math.Max(offset.Magnitude(), 2 * DrawingRenderHelper.GetArrowSize().Length));
        }

        var tipPoint = plane.Parameters(tip);
        return new Leader
        {
            TipPoint = tipPoint,
            Position = tipPoint.Translated(line),
            ArcSymbol = arcSymbol,
            MeasuredValue = value,
        };
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The angle as a dimension around the projected vertex. Its arc is the projected arc of the
    /// measurement, an ellipse where the view is oblique; arcs seen edge-on give none.
    /// </summary>
    static AngleDimension _MapAngle(Measurement measurement, Pln plane, double value)
    {
        if (measurement.GetAngleArms() is not { } arms)
            return null;
        if (arms.Sweep < _MinSweep || arms.Sweep > 2 * Math.PI - _MinSweep)
            return null;

        var center = plane.Parameters(arms.Vertex);
        if (_ProjectCircle(plane, arms.Vertex, arms.Normal, arms.StartArm) is not var (xAxis, yAxis))
            return null; // Edge-on
        if (arms.Radius * Math.Max(xAxis.Magnitude(), yAxis.Magnitude()) < _MinProjectedLength)
            return null; // Collapsed

        Pnt2d __At(double angle, double radius) => center.Translated(xAxis.Multiplied(radius * Math.Cos(angle)))
                                                         .Translated(yAxis.Multiplied(radius * Math.Sin(angle)));

        // The extension lines start where the measured points or edges are, or on the arc if they are
        // farther or do not reach along the arm
        double __Reach(double reach) => reach > _Tolerance ? Math.Min(reach, arms.Radius) : arms.Radius;

        bool circular = _IsCircular(xAxis, yAxis);
        return new AngleDimension
        {
            CenterPoint = center,
            FirstPoint = __At(0, __Reach(arms.StartReach)),
            SecondPoint = __At(arms.Sweep, __Reach(arms.EndReach)),
            Position = __At(arms.Sweep / 2, arms.Radius),
            ArcXAxis = circular ? null : xAxis,
            ArcYAxis = circular ? null : yAxis,
            Reflex = arms.Sweep > Math.PI,
            MeasuredValue = value,
            ValueSuffix = measurement.ValueSuffix.IsNullOrEmpty() ? null : measurement.ValueSuffix,
        };
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The radius or diameter as a dimension along the measurement's leader, projected point by point:
    /// the arrow where the leader leaves the circle, the text at its outer end. A circle seen edge-on
    /// gives none.
    /// </summary>
    static RadialDimension _MapRadial(RadiusMeasurement measurement, Pln plane, double value)
    {
        if (measurement.GetLeaderCircle() is not var (circle, radius))
            return null;

        var center = plane.Parameters(circle.Location);
        if (_ProjectCircle(plane, circle.Location, circle.Direction, circle.XDirection) is not var (xAxis, yAxis))
            return null; // Edge-on
        if (radius * Math.Max(xAxis.Magnitude(), yAxis.Magnitude()) < _MinProjectedLength)
            return null; // Collapsed

        var leader = _GetLeaderDirection(measurement, circle);
        var onCircle = circle.Location.Translated(leader.ToVec(radius));
        var curvePoint = plane.Parameters(onCircle);
        if (curvePoint.Distance(center) < _MinProjectedLength)
            return null; // Collapsed
        var position = plane.Parameters(onCircle.Translated(leader.ToVec(measurement.OffsetDistance)));

        if (measurement.Mode == RadiusMode.Diameter)
        {
            return new DiameterDimension
            {
                FirstPoint = curvePoint,
                SecondPoint = plane.Parameters(circle.Location.Translated(leader.ToVec(-radius))),
                Position = position,
                MeasuredValue = value,
            };
        }

        return new RadiusDimension
        {
            CenterPoint = center,
            CurvePoint = curvePoint,
            Position = position,
            MeasuredValue = value,
        };
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The ISO 129 marks of the vertex an edge angle is measured at, if its lines meet outside an edge.
    /// </summary>
    static IntersectionMarks _MapIntersectionMarks(EdgeAngleMeasurement measurement, Pln plane, AngleDimension angle)
    {
        var ends = measurement.GetNearEdgeEnds();
        if (ends.Count == 0)
            return null;

        return new IntersectionMarks(angle.CenterPoint, ends.Select(end => plane.Parameters(end)));
    }
}
