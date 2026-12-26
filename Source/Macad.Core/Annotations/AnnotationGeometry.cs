using System;
using System.Collections.Generic;
using Macad.Occt;

namespace Macad.Core.Annotations;

/// <summary>
/// What a line of an annotation is for. The presentation draws each kind in its own style.
/// </summary>
public enum AnnotationLineKind
{
    /// <summary>From a measured point to the dimension line.</summary>
    Extension,
    /// <summary>The line the value is measured along.</summary>
    Dimension,
    /// <summary>From a point on a circle outwards to the value, for radii and circumferences.</summary>
    Leader,
    /// <summary>A thin dashed line to a computed point, like the extension of an edge to a virtual intersection.</summary>
    Construction,
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// One straight line of an annotation, in world coordinates.
/// </summary>
public readonly record struct AnnotationSegment(Pnt Start, Pnt End, AnnotationLineKind Kind);

//--------------------------------------------------------------------------------------------------

/// <summary>
/// A line of an annotation through several points, like an arc, in world coordinates. A dash pattern
/// runs on along it.
/// </summary>
public readonly record struct AnnotationPolyline(IReadOnlyList<Pnt> Points, AnnotationLineKind Kind);

//--------------------------------------------------------------------------------------------------

/// <summary>
/// What is shown at the anchor of an annotation. The value label of a measurement is not part of it, since
/// its text depends on the unit settings and is formatted when it is drawn.
/// </summary>
public abstract record AnnotationContent;

//--------------------------------------------------------------------------------------------------

/// <summary>
/// The geometry of an annotation as it is drawn, in world coordinates: lines, the dots at their ends, the
/// anchor and what is shown there. The same for every kind of annotation. It is plain data, computed in Core, so it can be tested without a
/// viewport and reused for other presentations.
/// </summary>
public sealed class AnnotationGeometry
{
    /// <summary>The straight lines.</summary>
    public IReadOnlyList<AnnotationSegment> Segments { get; }

    /// <summary>The lines through several points, like the arc of an angle.</summary>
    public IReadOnlyList<AnnotationPolyline> Polylines { get; }

    /// <summary>The points drawn as dots: the ends of the dimension line, or where a leader starts.</summary>
    public IReadOnlyList<Pnt> Dots { get; }

    /// <summary>Where the value label of a measurement, or the <see cref="Content"/>, is anchored.</summary>
    public Pnt Anchor { get; }

    /// <summary>What is shown at the anchor, or null for nothing or the value label of a measurement.</summary>
    public AnnotationContent Content { get; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the geometry of an annotation. Use <see cref="CreateLinear"/>, <see cref="CreateLeader"/>
    /// or <see cref="CreateAngle"/> for the common shapes of dimensions.
    /// </summary>
    /// <param name="segments">The straight lines, in world coordinates.</param>
    /// <param name="dots">The points drawn as dots, in world coordinates.</param>
    /// <param name="anchor">Where the label or the content is anchored, in world coordinates.</param>
    /// <param name="polylines">The lines through several points, in world coordinates, or null for none.</param>
    /// <param name="content">What is shown at the anchor, or null for nothing.</param>
    public AnnotationGeometry(IReadOnlyList<AnnotationSegment> segments, IReadOnlyList<Pnt> dots, Pnt anchor,
                              IReadOnlyList<AnnotationPolyline> polylines = null, AnnotationContent content = null)
    {
        Segments = segments;
        Dots = dots;
        Anchor = anchor;
        Polylines = polylines ?? [];
        Content = content;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The box enclosing every line, dot and the anchor, e.g. for zooming to an annotation.
    /// </summary>
    public Bnd_Box GetBoundingBox()
    {
        var box = new Bnd_Box();
        foreach (var segment in Segments)
        {
            box.Add(segment.Start);
            box.Add(segment.End);
        }
        foreach (var polyline in Polylines)
        {
            foreach (var point in polyline.Points)
            {
                box.Add(point);
            }
        }
        foreach (var dot in Dots)
        {
            box.Add(dot);
        }
        box.Add(Anchor);
        return box;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Builds a linear dimension between two points: a dimension line moved off the measured span,
    /// extension lines from the points to it, dots at its ends and the label on it.
    /// </summary>
    /// <param name="start">The first measured point.</param>
    /// <param name="end">The second measured point.</param>
    /// <param name="offsetDirection">The direction the dimension line is moved off the span.</param>
    /// <param name="offsetDistance">How far the dimension line is moved off the span, in mm.
    /// Without an offset there are no extension lines.</param>
    /// <param name="valuePosition">Where the label sits on the dimension line, from 0 (start) to 1 (end).</param>
    public static AnnotationGeometry CreateLinear(Pnt start, Pnt end, Dir offsetDirection, double offsetDistance, double valuePosition)
    {
        var offset = offsetDirection.ToVec().Multiplied(offsetDistance);
        var lineStart = start.Translated(offset);
        var lineEnd = end.Translated(offset);

        var segments = new List<AnnotationSegment>();
        if (offsetDistance > 0)
        {
            segments.Add(new(start, lineStart, AnnotationLineKind.Extension));
            segments.Add(new(end, lineEnd, AnnotationLineKind.Extension));
        }
        segments.Add(new(lineStart, lineEnd, AnnotationLineKind.Dimension));

        var labelAnchor = lineStart.Translated(new Vec(lineStart, lineEnd).Multiplied(valuePosition));
        return new AnnotationGeometry(segments, [lineStart, lineEnd], labelAnchor);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Builds a leader from a point on a circle outwards, with the label at its outer end.
    /// </summary>
    /// <param name="circle">The position of the circle: its centre and the normal of its plane.</param>
    /// <param name="radius">The radius of the circle, in mm.</param>
    /// <param name="direction">The direction of the leader. It is projected into the circle's plane.</param>
    /// <param name="length">The length of the leader outside the circle, in mm.</param>
    public static AnnotationGeometry CreateLeader(Ax2 circle, double radius, Dir direction, double length)
    {
        var inPlane = MeasurementPlacement.ProjectIntoPlane(direction, circle.Direction) ?? circle.XDirection;
        var onCircle = circle.Location.Translated(inPlane.ToVec().Multiplied(radius));
        var outer = onCircle.Translated(inPlane.ToVec().Multiplied(length));
        return new AnnotationGeometry([new(onCircle, outer, AnnotationLineKind.Leader)], [onCircle], outer);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Builds an angle dimension: an arc around the vertex from one arm to the other, dots at its ends and
    /// the label on its middle. Arms shorter than the arc radius get extension lines out to the arc.
    /// </summary>
    /// <param name="vertex">The vertex of the angle.</param>
    /// <param name="startArm">The direction of the arm the arc starts on.</param>
    /// <param name="normal">The normal of the plane of the arc. The arc turns counterclockwise around it.</param>
    /// <param name="sweep">The angle the arc turns by, in radians; negative turns clockwise.</param>
    /// <param name="radius">The radius of the arc, in mm.</param>
    /// <param name="startArmLength">The length of the measured start arm; shorter than the radius adds an extension line.</param>
    /// <param name="endArmLength">The length of the measured end arm; shorter than the radius adds an extension line.</param>
    /// <param name="extraSegments">More lines, like extension lines to a virtual vertex, or null.</param>
    /// <param name="extraDots">More dots, like a virtual vertex, or null.</param>
    public static AnnotationGeometry CreateAngle(Pnt vertex, Dir startArm, Dir normal, double sweep, double radius,
                                                double startArmLength = double.MaxValue, double endArmLength = double.MaxValue,
                                                IReadOnlyList<AnnotationSegment> extraSegments = null, IReadOnlyList<Pnt> extraDots = null)
    {
        var u = startArm.ToVec();
        var w = normal.ToVec().Crossed(u);
        Pnt PointAt(double angle) => vertex.Translated(u.Multiplied(radius * Math.Cos(angle)).Added(w.Multiplied(radius * Math.Sin(angle))));

        int steps = Math.Max(8, (int)Math.Ceiling(Math.Abs(sweep) / (Math.PI / 48)));
        var arc = new List<Pnt>(steps + 1);
        for (int i = 0; i <= steps; i++)
        {
            arc.Add(PointAt(sweep * i / steps));
        }
        var arcStart = arc[0];
        var arcEnd = arc[^1];

        var segments = new List<AnnotationSegment>();
        if (startArmLength < radius)
        {
            segments.Add(new(vertex.Translated(u.Multiplied(startArmLength)), arcStart, AnnotationLineKind.Extension));
        }
        if (endArmLength < radius)
        {
            var endArm = new Vec(vertex, arcEnd).Normalized();
            segments.Add(new(vertex.Translated(endArm.Multiplied(endArmLength)), arcEnd, AnnotationLineKind.Extension));
        }
        if (extraSegments != null)
        {
            segments.AddRange(extraSegments);
        }

        return new AnnotationGeometry(segments, [arcStart, arcEnd, .. extraDots ?? []], PointAt(sweep * 0.5),
                                     [new AnnotationPolyline(arc, AnnotationLineKind.Dimension)]);
    }
}
