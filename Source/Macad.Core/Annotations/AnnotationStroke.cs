using System;
using System.Collections.Generic;
using System.Linq;
using Macad.Occt;

namespace Macad.Core.Annotations;

/// <summary>
/// One stroke of a symbol or a border shape: a polyline, a circular arc or a full circle. Every target can draw these,
/// so the viewport, the drawing exports and the icons are made from the same strokes.
/// </summary>
/// <remarks>
/// The origin is the centre of what the strokes surround, x points right and y up. The unit is the one the
/// strokes were asked for, like pixels or millimetres. All strokes have the same line width.
/// </remarks>
public abstract record AnnotationStroke
{
    /// <summary>
    /// The points of the stroke in drawing order, with curves flattened.
    /// </summary>
    /// <param name="circleSegments">How many straight lines a full circle is made of; an arc gets its share.</param>
    public abstract IReadOnlyList<Pnt2d> Flatten(int circleSegments = 48);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The same stroke in another size, scaled about the origin.
    /// </summary>
    /// <param name="factor">The factor, greater than zero.</param>
    public abstract AnnotationStroke Scaled(double factor);
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// A stroke of straight lines through several points. A closed one ends at its first point.
/// </summary>
/// <param name="Points">The points, at least two.</param>
public sealed record LineStroke(IReadOnlyList<Pnt2d> Points) : AnnotationStroke
{
    public override IReadOnlyList<Pnt2d> Flatten(int circleSegments = 48)
    {
        return Points;
    }

    //--------------------------------------------------------------------------------------------------

    public override AnnotationStroke Scaled(double factor)
    {
        return new LineStroke(Points.Select(point => new Pnt2d(point.X * factor, point.Y * factor)).ToArray());
    }
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// A stroke along a circular arc.
/// </summary>
/// <param name="Center">The centre of the circle.</param>
/// <param name="Radius">The radius of the circle.</param>
/// <param name="StartAngle">Where the arc starts, in radians, counterclockwise from the x-axis.</param>
/// <param name="EndAngle">Where the arc ends, in radians. Greater than the start angle, since arcs run counterclockwise.</param>
public sealed record ArcStroke(Pnt2d Center, double Radius, double StartAngle, double EndAngle) : AnnotationStroke
{
    public override IReadOnlyList<Pnt2d> Flatten(int circleSegments = 48)
    {
        double sweep = EndAngle - StartAngle;
        int count = Math.Max(1, (int)Math.Ceiling(circleSegments * sweep / (2.0 * Math.PI) - 1e-9));
        var points = new Pnt2d[count + 1];
        for (int i = 0; i <= count; i++)
        {
            double angle = StartAngle + sweep * i / count;
            points[i] = new Pnt2d(Center.X + Radius * Math.Cos(angle), Center.Y + Radius * Math.Sin(angle));
        }
        return points;
    }

    //--------------------------------------------------------------------------------------------------

    public override AnnotationStroke Scaled(double factor)
    {
        return new ArcStroke(new Pnt2d(Center.X * factor, Center.Y * factor), Radius * factor, StartAngle, EndAngle);
    }
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// A stroke along a full circle.
/// </summary>
/// <param name="Center">The centre of the circle.</param>
/// <param name="Radius">The radius of the circle.</param>
public sealed record CircleStroke(Pnt2d Center, double Radius) : AnnotationStroke
{
    public override IReadOnlyList<Pnt2d> Flatten(int circleSegments = 48)
    {
        return new ArcStroke(Center, Radius, 0, 2.0 * Math.PI).Flatten(circleSegments);
    }

    //--------------------------------------------------------------------------------------------------

    public override AnnotationStroke Scaled(double factor)
    {
        return new CircleStroke(new Pnt2d(Center.X * factor, Center.Y * factor), Radius * factor);
    }
}
