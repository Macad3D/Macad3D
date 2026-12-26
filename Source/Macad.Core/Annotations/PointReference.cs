using System;
using System.Collections.Generic;
using Macad.Common.Serialization;
using Macad.Occt;

namespace Macad.Core.Annotations;

/// <summary>
/// The directions of the two lines of a Point reference lying in a face, in world coordinates.
/// </summary>
/// <param name="Horizontal">The direction of the horizontal line; world X on a horizontal face.</param>
/// <param name="Upward">The direction of the line running up the face; world Y on a horizontal face.</param>
public readonly record struct PointReferenceDirections(Dir Horizontal, Dir Upward)
{
    /// <summary>A face sloped less than this sine is horizontal; the way up is only noise there.</summary>
    const double _HorizontalSine = 1e-4;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The directions in a face, or in the tangent plane of a curved one.
    /// </summary>
    /// <param name="normal">The normal of the face at the point, in world coordinates.</param>
    public static PointReferenceDirections FromNormal(Dir normal)
    {
        var horizontal = Dir.DZ.ToVec().Crossed(normal.ToVec());
        if (horizontal.Magnitude() < _HorizontalSine)
            return new(Dir.DX, Dir.DY);

        return new(horizontal.ToDir(), normal.ToVec().Crossed(horizontal).ToDir());
    }
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// What a Point reference shows: two short crossing lines.
/// </summary>
/// <param name="Directions">The directions of the lines in the face, or null if they face the viewer.</param>
public sealed record PointReferenceContent(PointReferenceDirections? Directions) : AnnotationContent;

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Marks a point with two crossing lines. On a face, the lines lie in the face; on a vertex, an edge or a free
/// point they face the viewer. It is always shown on its point and has no leader.
/// </summary>
[SerializeType]
public sealed class PointReference : PointAnnotation
{
    #region Properties

    /// <summary>
    /// The normal of the face the point is on, at the point, in world coordinates, when the point was last
    /// resolved; null if the point is not on a face. It is saved, so the lines lie in the face also after
    /// loading, before the body is built, and while Broken.
    /// </summary>
    [SerializeMember]
    public Dir? LastKnownNormal { get; private set; } // Setter needed for serialization

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override bool CanBeMoved
    {
        get { return false; }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Creation

    /// <summary>
    /// Creates a Point reference.
    /// </summary>
    /// <param name="point">The point.</param>
    /// <exception cref="ArgumentNullException"><paramref name="point"/> is <c>null</c>.</exception>
    public PointReference(MeasurePoint point)
        : base(point)
    {
    }

    //--------------------------------------------------------------------------------------------------

    PointReference()
    {
        // needed for serialization
    }

    #endregion

    #region Annotation

    protected override (AnnotationState State, MeasureReferenceState Reason) ReadReferences()
    {
        var result = base.ReadReferences();
        if (result.State == AnnotationState.Ok || Point.Kind != MeasurePointKind.OnFace)
        {
            LastKnownNormal = Point.GetFaceNormal();
        }
        return result;
    }

    //--------------------------------------------------------------------------------------------------

    protected override IReadOnlyList<Pnt> GetDots(Pnt position)
    {
        return []; // The lines mark the point
    }

    //--------------------------------------------------------------------------------------------------

    protected override AnnotationContent CreateContent()
    {
        return new PointReferenceContent(LastKnownNormal is { } normal ? PointReferenceDirections.FromNormal(normal) : null);
    }

    #endregion
}
