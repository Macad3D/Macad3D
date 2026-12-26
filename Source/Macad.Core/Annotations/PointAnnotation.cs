using System;
using System.Collections.Generic;
using Macad.Common.Serialization;
using Macad.Occt;

namespace Macad.Core.Annotations;

/// <summary>
/// An annotation that belongs to one point and is shown there or beside it, connected by a leader. The base of
/// all annotations that are no <see cref="Measurement"/>.
/// </summary>
[SerializeType]
public abstract class PointAnnotation : Annotation
{
    #region Properties

    /// <summary>
    /// The point the annotation belongs to.
    /// </summary>
    [SerializeMember]
    public MeasurePoint Point { get; private set; } // Setter needed for serialization

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether the annotation can be shown beside its point. Otherwise it is always on it.
    /// </summary>
    public virtual bool CanBeMoved
    {
        get { return true; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Where the annotation is shown, from its point, in world coordinates. Without an offset it is on its
    /// point and has no leader. When the body moves or turns, the annotation follows its point and keeps
    /// this offset. Recorded for undo. It stays zero if the annotation cannot be moved, see <see cref="CanBeMoved"/>.
    /// </summary>
    [SerializeMember]
    public Vec Offset
    {
        get { return _Offset; }
        set
        {
            if (!CanBeMoved || _Offset.IsEqual(value, Precision.Confusion(), Precision.Angular()))
                return;

            ChangeProperty(() => _Offset = value);
        }
    }

    Vec _Offset = Vec.Zero;

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override IEnumerable<MeasureReference> References
    {
        get { return [Point]; }
    }

    #endregion

    #region Creation

    /// <summary>
    /// Creates an annotation on a point, without an offset.
    /// </summary>
    /// <param name="point">The point.</param>
    /// <exception cref="ArgumentNullException"><paramref name="point"/> is <c>null</c>.</exception>
    protected PointAnnotation(MeasurePoint point)
    {
        Point = point ?? throw new ArgumentNullException(nameof(point));
    }

    //--------------------------------------------------------------------------------------------------

    protected PointAnnotation()
    {
        // needed for serialization
    }

    #endregion

    #region Annotation

    protected override void SetReference(int index, MeasureReference reference)
    {
        Point = (MeasurePoint)reference;
    }

    //--------------------------------------------------------------------------------------------------

    protected override (AnnotationState State, MeasureReferenceState Reason) ReadReferences()
    {
        return CombineStates(Point.Resolve(out _));
    }

    //--------------------------------------------------------------------------------------------------

    protected override AnnotationResult CreateResult(AnnotationState state, MeasureReferenceState reason)
    {
        // A Broken point keeps its last known position
        var position = Point.LastKnownPosition;
        var anchor = position.Translated(_Offset);
        IReadOnlyList<AnnotationSegment> leader = position.Distance(anchor) > Precision.Confusion()
                                                      ? [new(position, anchor, AnnotationLineKind.Leader)]
                                                      : [];
        return new AnnotationResult(state, reason, new AnnotationGeometry(leader, GetDots(position), anchor, content: CreateContent()));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The points drawn as dots. By default the point of the annotation.
    /// </summary>
    /// <param name="position">The position of the point, in world coordinates.</param>
    protected virtual IReadOnlyList<Pnt> GetDots(Pnt position)
    {
        return [position];
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// What is shown at the end of the leader, or on the point.
    /// </summary>
    protected abstract AnnotationContent CreateContent();

    #endregion
}
