using System;
using System.Collections.Generic;
using Macad.Core.Geom;
using Macad.Occt;

namespace Macad.Core.Measurements;

/// <summary>
/// Computes where a new measurement is placed before the user moves it: pure functions of the measured
/// geometry and the direction towards the viewer.
/// </summary>
public static class MeasurementPlacement
{
    static readonly Dir[] _AxisCandidates = [Dir.DZ, Dir.DX, Dir.DY, Dir.DZ.Reversed(), Dir.DX.Reversed(), Dir.DY.Reversed()];

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The direction a linear dimension is moved off its span. It lies in the plane of the adjacent planar
    /// face seen best, pointing away from that face. Without such a face, it is the world axis
    /// perpendicular to the span that lies best in the view plane.
    /// </summary>
    /// <param name="start">The first measured point, in world coordinates.</param>
    /// <param name="end">The second measured point, in world coordinates.</param>
    /// <param name="adjacentFaces">The faces touching both measured points, in world coordinates.</param>
    /// <param name="towardsViewer">The direction from the model towards the viewer.</param>
    public static Dir LinearOffsetDirection(Pnt start, Pnt end, IEnumerable<TopoDS_Face> adjacentFaces, Dir towardsViewer)
    {
        Dir? best = null;
        double bestFacing = double.MinValue;
        foreach (var face in adjacentFaces)
        {
            var direction = FacePlaneOffsetDirection(start, end, face, out var normal);
            if (direction == null)
                continue;

            var facing = normal.Dot(towardsViewer);
            if (facing > bestFacing)
            {
                bestFacing = facing;
                best = direction;
            }
        }

        return best ?? AxisOffsetDirection(start, end, towardsViewer);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The directions a linear dimension can be moved off its span to, while it is placed with the mouse:
    /// away from each adjacent planar face in its plane, and the world axes perpendicular to the span.
    /// An oblique span, with no perpendicular axis, gets the directions of two perpendicular planes.
    /// </summary>
    /// <param name="start">The first measured point, in world coordinates.</param>
    /// <param name="end">The second measured point, in world coordinates.</param>
    /// <param name="adjacentFaces">The faces touching both measured points, in world coordinates.</param>
    /// <returns>The candidate directions, each one once; empty if the points coincide.</returns>
    public static IReadOnlyList<Dir> LinearOffsetCandidates(Pnt start, Pnt end, IEnumerable<TopoDS_Face> adjacentFaces)
    {
        var candidates = new List<Dir>();
        var spanDirection = _Direction(start, end);
        if (spanDirection == null)
            return candidates;

        void AddCandidate(Dir? direction)
        {
            if (direction == null
                || Math.Abs(direction.Value.Dot(spanDirection.Value)) > 1e-6
                || candidates.Exists(candidate => candidate.Dot(direction.Value) > 1.0 - 1e-6))
                return;
            candidates.Add(direction.Value);
        }

        foreach (var face in adjacentFaces)
        {
            AddCandidate(FacePlaneOffsetDirection(start, end, face, out _));
        }
        foreach (var axis in _AxisCandidates)
        {
            AddCandidate(axis);
        }

        if (candidates.Count == 0)
        {
            var first = ProjectIntoPlane(Dir.DZ, spanDirection.Value) ?? ProjectIntoPlane(Dir.DX, spanDirection.Value) ?? Dir.DY;
            var second = spanDirection.Value.Crossed(first);
            AddCandidate(first);
            AddCandidate(first.Reversed());
            AddCandidate(second);
            AddCandidate(second.Reversed());
        }
        return candidates;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The directions a linear dimension snaps to while it is turned around its span: those of
    /// <see cref="LinearOffsetCandidates"/>, and the outward normals of the adjacent planar faces that are
    /// perpendicular to the span, for a dimension standing off a face.
    /// </summary>
    /// <param name="start">The first measured point, in world coordinates.</param>
    /// <param name="end">The second measured point, in world coordinates.</param>
    /// <param name="adjacentFaces">The faces touching both measured points, in world coordinates.</param>
    /// <returns>The directions, each one once; empty if the points coincide.</returns>
    public static IReadOnlyList<Dir> LinearOffsetSnapTargets(Pnt start, Pnt end, IEnumerable<TopoDS_Face> adjacentFaces)
    {
        var faces = adjacentFaces as IReadOnlyCollection<TopoDS_Face> ?? new List<TopoDS_Face>(adjacentFaces);
        var targets = new List<Dir>(LinearOffsetCandidates(start, end, faces));
        var spanDirection = _Direction(start, end);
        if (spanDirection == null)
            return targets;

        foreach (var face in faces)
        {
            if (FacePlaneOffsetDirection(start, end, face, out var normal) == null
                || Math.Abs(normal.Dot(spanDirection.Value)) > 1e-6
                || targets.Exists(target => target.Dot(normal) > 1.0 - 1e-6))
                continue;
            targets.Add(normal);
        }
        return targets;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The direction in the plane of a planar face that is perpendicular to the span and points away from
    /// the face, like a dimension drawn on that face.
    /// </summary>
    /// <param name="start">The first measured point, in world coordinates.</param>
    /// <param name="end">The second measured point, in world coordinates.</param>
    /// <param name="face">A planar face touching both points, in world coordinates.</param>
    /// <param name="normal">The outward normal of the face.</param>
    /// <returns>The direction, or null if the face is not planar or no such direction exists.</returns>
    public static Dir? FacePlaneOffsetDirection(Pnt start, Pnt end, TopoDS_Face face, out Dir normal)
    {
        normal = Dir.DZ;
        if (new BRepAdaptor_Surface(face).GetSurfaceType() != GeomAbs_SurfaceType.Plane)
            return null;

        var faceCenter = face.CenterOfMass();
        if (!FaceAlgo.GetFaceNormal(face, faceCenter, out normal))
            return null;

        var spanDirection = _Direction(start, end);
        if (spanDirection == null)
            return null;

        // From the middle of the span towards the inside of the face, within the face's plane
        var middle = start.Translated(new Vec(start, end).Multiplied(0.5));
        var inwards = ProjectIntoPlane(new Vec(middle, faceCenter), spanDirection.Value, normal);
        return inwards?.Reversed();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The world axis perpendicular to the span that lies best in the view plane, preferring +Z, +X, +Y.
    /// </summary>
    /// <param name="start">The first measured point.</param>
    /// <param name="end">The second measured point.</param>
    /// <param name="towardsViewer">The direction from the model towards the viewer.</param>
    public static Dir AxisOffsetDirection(Pnt start, Pnt end, Dir towardsViewer)
    {
        var spanDirection = _Direction(start, end);
        Dir best = Dir.DZ;
        double bestScore = double.MinValue;
        foreach (var axis in _AxisCandidates)
        {
            if (spanDirection.HasValue && Math.Abs(axis.Dot(spanDirection.Value)) > 1e-6)
                continue;

            var score = 1.0 - Math.Abs(axis.Dot(towardsViewer));
            if (score > bestScore + 1e-9)
            {
                bestScore = score;
                best = axis;
            }
        }

        if (bestScore == double.MinValue && spanDirection.HasValue)
        {
            // Oblique span: no axis is perpendicular, take the one in the view plane
            return ProjectIntoPlane(towardsViewer.ToVec().Crossed(spanDirection.Value.ToVec()), spanDirection.Value) ?? Dir.DZ;
        }
        return best;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The direction of a leader from a circle: in the circle's plane and in the view plane, so it is
    /// seen at full length.
    /// </summary>
    /// <param name="circle">The position of the circle: its centre and the normal of its plane.</param>
    /// <param name="towardsViewer">The direction from the model towards the viewer.</param>
    public static Dir LeaderDirection(Ax2 circle, Dir towardsViewer)
    {
        // Perpendicular to the normal and to the view direction: in the circle's plane and in the view plane.
        // Seen along the normal, every direction in the plane is seen at full length.
        return ProjectIntoPlane(circle.Direction.ToVec().Crossed(towardsViewer.ToVec()), circle.Direction) ?? circle.XDirection;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The default distance of a dimension line from its span: a fifth of the span, at least 1 mm.
    /// </summary>
    public static double DefaultOffsetDistance(double spanLength)
    {
        return Math.Max(spanLength * 0.2, 1.0);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The default radius of the arc of an angle: two fifths of the shorter arm, at least 1 mm.
    /// </summary>
    public static double DefaultArcRadius(double shorterArmLength)
    {
        return Math.Max(shorterArmLength * 0.4, 1.0);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The polar coordinates of a point projected into a plane, around a centre.
    /// </summary>
    /// <param name="center">The centre, in the plane.</param>
    /// <param name="xDirection">The direction of angle 0, in the plane.</param>
    /// <param name="normal">The normal of the plane; angles turn counterclockwise around it.</param>
    /// <param name="point">The point, projected into the plane first.</param>
    /// <returns>The distance from the centre and the angle from <paramref name="xDirection"/>, in radians from -π to π.</returns>
    public static (double Radius, double Angle) PolarInPlane(Pnt center, Dir xDirection, Dir normal, Pnt point)
    {
        var vector = new Vec(center, point);
        var x = vector.Dot(xDirection.ToVec());
        var y = vector.Dot(normal.ToVec().Crossed(xDirection.ToVec()));
        return (Math.Sqrt(x * x + y * y), Math.Atan2(y, x));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Removes the components along the given directions and normalizes the rest.
    /// </summary>
    /// <returns>The normalized direction, or null if nothing is left.</returns>
    public static Dir? ProjectIntoPlane(Vec vector, params Dir[] removedDirections)
    {
        foreach (var removed in removedDirections)
        {
            vector = vector.Subtracted(removed.ToVec().Multiplied(vector.Dot(removed.ToVec())));
        }
        return vector.Magnitude() < 1e-9 ? null : vector.ToDir();
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc cref="ProjectIntoPlane(Vec, Dir[])"/>
    public static Dir? ProjectIntoPlane(Dir direction, params Dir[] removedDirections)
    {
        return ProjectIntoPlane(direction.ToVec(), removedDirections);
    }

    //--------------------------------------------------------------------------------------------------

    static Dir? _Direction(Pnt start, Pnt end)
    {
        var vector = new Vec(start, end);
        return vector.Magnitude() < 1e-9 ? null : vector.ToDir();
    }
}
