using System;
using System.Collections.Generic;
using Macad.Common;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// The arc a dimension of an angle or an arc length is drawn along, circular or a circle seen as an ellipse,
/// and where its arrows and its text go outside, see <see cref="DimensionPlacement"/>. It runs
/// counter-clockwise from the start to the end angle, in radians. The point at the angle t is the centre plus
/// cos(t)·XVector + sin(t)·YVector.
/// </summary>
internal sealed class DimensionArc
{
    readonly Pnt2d _Center;
    readonly Vec2d _XVector;
    readonly Vec2d _YVector;
    readonly double _StartAngle;
    readonly double _EndAngle;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The length of the arc.
    /// </summary>
    internal double Length { get; }

    /// <summary>
    /// Whether the outside is at least as long as the arc, as up to a half circle. An arc of more than that has
    /// its ends turned towards each other: what goes outside at one end would run into the other one.
    /// </summary>
    internal bool HasRoomOutside { get; }

    // Of the length, so that a half circle does not depend on rounding
    const double _LengthTolerance = 1e-6;

    //--------------------------------------------------------------------------------------------------

    internal DimensionArc(Pnt2d center, Vec2d xVector, Vec2d yVector, double startAngle, double endAngle)
    {
        _Center = center;
        _XVector = xVector;
        _YVector = yVector;
        _StartAngle = startAngle;
        _EndAngle = endAngle;
        Length = DrawingRenderHelper.GetEllipticalArcLength(xVector, yVector, startAngle, endAngle);
        var outsideLength = DrawingRenderHelper.GetEllipticalArcLength(xVector, yVector, endAngle, startAngle + Maths.DoublePI);
        HasRoomOutside = Length <= outsideLength * (1 + _LengthTolerance);
    }

    //--------------------------------------------------------------------------------------------------

    internal Pnt2d PointAt(double angle)
    {
        return _Center.Translated(_XVector.Multiplied(Math.Cos(angle))).Translated(_YVector.Multiplied(Math.Sin(angle)));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The tangent, counter-clockwise; its length is how far the point moves for each radian.
    /// </summary>
    internal Vec2d TangentAt(double angle)
    {
        return _XVector.Multiplied(-Math.Sin(angle)).Added(_YVector.Multiplied(Math.Cos(angle)));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The arrow inside the start of the arc, pointing out of it.
    /// </summary>
    /// <param name="backAngle">The angle where the middle of its back is.</param>
    internal Ax2d GetStartArrowInside(out double backAngle)
    {
        return _GetArrow(_StartAngle, _EndAngle - _StartAngle, out backAngle);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The arrow inside the end of the arc, pointing out of it.
    /// </summary>
    /// <param name="backAngle">The angle where the middle of its back is.</param>
    internal Ax2d GetEndArrowInside(out double backAngle)
    {
        return _GetArrow(_EndAngle, _StartAngle - _EndAngle, out backAngle);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The arrow at an end of the arc: the tip on the end, the middle of its back on the arc. On an arc too
    /// short for it, it follows the chord.
    /// </summary>
    /// <param name="angle">The angle of the end.</param>
    /// <param name="sweep">The angle from this end to the other one.</param>
    /// <param name="backAngle">The angle where the middle of its back is.</param>
    Ax2d _GetArrow(double angle, double sweep, out double backAngle)
    {
        var tip = PointAt(angle);
        var length = DrawingRenderHelper.GetArrowSize().Length;

        // Walk to where the arc first is farther than the length. The far end alone does not tell, a flat
        // ellipse can turn back to the tip.
        const int steps = 64;
        double limit = Math.Clamp(sweep, -Maths.HalfPI, Maths.HalfPI);
        double near = 0;
        double far = limit / steps;
        for (int i = 2; i <= steps && tip.Distance(PointAt(angle + far)) <= length; i++)
        {
            near = far;
            far = limit * i / steps;
        }

        if (tip.Distance(PointAt(angle + far)) > length)
        {
            for (int i = 0; i < 40; i++)
            {
                var middle = (near + far) / 2;
                if (tip.Distance(PointAt(angle + middle)) > length)
                {
                    far = middle;
                }
                else
                {
                    near = middle;
                }
            }
        }
        backAngle = angle + far;
        return new Ax2d(tip, new Vec2d(PointAt(backAngle), tip).ToDir());
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Finds what goes outside the ends of the arc: the arrows if the arc is too short for them, and a text
    /// that does not fit along it. The dimension line runs on straight there, along the tangents at the ends;
    /// the text is above it, beyond the second arrow.
    /// </summary>
    /// <param name="textWidth">The width of the text, or zero if there is none.</param>
    internal Outside PlaceOutside(double textWidth)
    {
        var outside = new Outside();
        if (!HasRoomOutside)
            return outside;

        var end = PointAt(_EndAngle);
        var outwards = TangentAt(_EndAngle).ToDir();
        var secondArrow = DimensionPlacement.GetArrow(end, outwards, true, out var lineEnd);
        outside.HasArrows = DimensionPlacement.AreArrowsOutside(Length);
        if (outside.HasArrows)
        {
            var start = PointAt(_StartAngle);
            outside.FirstArrow = DimensionPlacement.GetArrow(start, TangentAt(_StartAngle).Reversed().ToDir(), true, out var firstBack);
            outside.SecondArrow = secondArrow;
            outside.Lines.Add((start, firstBack));
        }

        var isTextOutside = DimensionPlacement.IsTextOutside(Length, textWidth);
        if (isTextOutside)
        {
            var readingDirection = DimensionPlacement.GetReadingDirection(outwards);
            var origin = DimensionPlacement.PlaceTextOutside(lineEnd, outwards, readingDirection, textWidth, out lineEnd);
            outside.Text = (origin, readingDirection.Angle(Dir2d.DX));
        }

        if (outside.HasArrows || isTextOutside)
        {
            outside.Lines.Add((end, lineEnd));
        }
        return outside;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// What goes outside the ends of an arc.
    /// </summary>
    internal sealed class Outside
    {
        /// <summary>Whether the arrows are outside; the arc is then drawn from end to end.</summary>
        internal bool HasArrows;
        internal Ax2d FirstArrow;
        internal Ax2d SecondArrow;

        /// <summary>The straight lines the dimension line runs on in.</summary>
        internal List<(Pnt2d Start, Pnt2d End)> Lines = [];

        /// <summary>The left end of the baseline, and the rotation, clockwise as in <see cref="IDrawingRenderer.Text"/>;
        /// null if the text is not outside.</summary>
        internal (Pnt2d Origin, double Rotation)? Text;
    }
}
