using System;
using System.Collections.Generic;
using System.Linq;
using Macad.Common.Serialization;

namespace Macad.Core.Annotations;

/// <summary>
/// Whether an annotation could be evaluated.
/// </summary>
public enum AnnotationState
{
    /// <summary>All references were found in the current geometry.</summary>
    Ok,
    /// <summary>A reference can no longer be found; the last known geometry is shown.</summary>
    Broken,
    /// <summary>The references were found, but the value cannot be computed from them. Only measurements
    /// report this.</summary>
    Undefined,
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// The outcome of evaluating an annotation.
/// </summary>
public class AnnotationResult
{
    /// <summary>Whether the annotation could be evaluated.</summary>
    public AnnotationState State { get; }

    /// <summary>For a Broken annotation, why its first broken reference failed; otherwise Resolved.</summary>
    public MeasureReferenceState BrokenReason { get; }

    /// <summary>The geometry to draw, or null if there is nothing to draw.</summary>
    public AnnotationGeometry Geometry { get; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the result of an evaluation.
    /// </summary>
    /// <param name="state">Whether the annotation could be evaluated.</param>
    /// <param name="brokenReason">For a Broken annotation, why its first broken reference failed; otherwise Resolved.</param>
    /// <param name="geometry">The geometry to draw, or null if there is nothing to draw.</param>
    public AnnotationResult(AnnotationState state, MeasureReferenceState brokenReason, AnnotationGeometry geometry)
    {
        State = state;
        BrokenReason = brokenReason;
        Geometry = geometry;
    }
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Something added to the model to describe it, without being part of its geometry, like a
/// <see cref="Measurement"/>. It follows the geometry it refers to when that geometry changes. An
/// annotation belongs to an <see cref="AnnotationSet"/>; changes to it are undone through the set.
/// </summary>
/// <remarks>
/// Code working with any kind of annotation uses only the list of <see cref="References"/> and never
/// assumes how many there are.
/// </remarks>
[SerializeType]
public abstract class Annotation
{
    #region Properties

    /// <summary>
    /// The set the annotation belongs to, or null if it was not added to a set yet.
    /// </summary>
    public AnnotationSet Set { get; internal set; }

    //--------------------------------------------------------------------------------------------------

    // The state when the references were last resolved; the cached result shows it
    [SerializeMember]
    AnnotationState LastState { get; set; }

    // For a Broken annotation, why its first broken reference failed when last resolved
    [SerializeMember]
    MeasureReferenceState LastBrokenReason { get; set; }

    // Whether a referenced body changed since the references were last resolved. Saved, so an
    // annotation that was outdated when saving resolves after loading; all others are drawn from
    // their last known geometry without building their bodies.
    [SerializeMember]
    bool ReferencesOutdated { get; set; } = true;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The references to the model's geometry this annotation is attached to.
    /// </summary>
    public abstract IEnumerable<MeasureReference> References { get; }


    /// <summary>
    /// The number of references, see <see cref="References"/>.
    /// </summary>
    public int ReferenceCount
    {
        get { return References.Count(); }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    AnnotationResult _CachedResult;

    #endregion

    #region Evaluation

    /// <summary>
    /// Evaluates the annotation on the current geometry. The result is cached: the references are only
    /// resolved again after a referenced body signalled a change, see <see cref="InvalidateReferences"/>.
    /// Until then, and after loading, the annotation is drawn from its last known geometry, so its bodies
    /// need not be built.
    /// </summary>
    public virtual AnnotationResult Evaluate()
    {
        if (_CachedResult != null)
            return _CachedResult;

        if (ReferencesOutdated)
        {
            (LastState, LastBrokenReason) = ReadReferences();
            ReferencesOutdated = false;
        }

        _CachedResult = CreateResult(LastState, LastBrokenReason);
        return _CachedResult;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Marks the references as outdated, e.g. after a referenced body changed or was deleted. They are
    /// resolved again on the next <see cref="Evaluate"/>.
    /// </summary>
    internal void InvalidateReferences()
    {
        ReferencesOutdated = true;
        _CachedResult = null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// A copy of the annotation for undo. The references are shared, since they do not change.
    /// </summary>
    internal Annotation CloneForUndo()
    {
        var clone = (Annotation)MemberwiseClone();
        clone.Set = null;
        return clone;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Resolves the references in the current geometry and keeps what is needed to draw the annotation,
    /// like the positions of its points. A Broken reference keeps its last known geometry.
    /// </summary>
    /// <returns>The state of the annotation, and for a Broken one why its first broken reference failed.</returns>
    protected abstract (AnnotationState State, MeasureReferenceState Reason) ReadReferences();

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Builds the result from the geometry kept by <see cref="ReadReferences"/> and the placement,
    /// without resolving the references.
    /// </summary>
    /// <param name="state">The state found when the references were last read.</param>
    /// <param name="reason">For a Broken annotation, why its first broken reference failed.</param>
    protected abstract AnnotationResult CreateResult(AnnotationState state, MeasureReferenceState reason);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Combines the states of the references: Ok if all resolved, otherwise Broken with the first reason.
    /// </summary>
    protected static (AnnotationState State, MeasureReferenceState Reason) CombineStates(params MeasureReferenceState[] states)
    {
        var broken = states.FirstOrDefault(state => state != MeasureReferenceState.Resolved);
        return broken == MeasureReferenceState.Resolved
                   ? (AnnotationState.Ok, MeasureReferenceState.Resolved)
                   : (AnnotationState.Broken, broken);
    }

    #endregion

    #region References

    /// <summary>
    /// Replaces one reference, e.g. after it was picked again or another shape of its body was pinned.
    /// Recorded for undo. The placement stays.
    /// </summary>
    /// <param name="index">The position of the reference in <see cref="References"/>.</param>
    /// <param name="reference">The new reference. A point is replaced only by a point, an edge or a face
    /// only by an edge or a face.</param>
    /// <exception cref="ArgumentNullException"><paramref name="reference"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="index"/> is not the position of a reference.</exception>
    /// <exception cref="ArgumentException"><paramref name="reference"/> is a point where none is expected, or no point where one is.</exception>
    public void ReplaceReference(int index, MeasureReference reference)
    {
        if (reference == null)
            throw new ArgumentNullException(nameof(reference));

        var current = References.ElementAtOrDefault(index);
        if (index < 0 || index >= ReferenceCount)
            throw new ArgumentOutOfRangeException(nameof(index));
        if ((current is MeasurePoint) != (reference is MeasurePoint))
            throw new ArgumentException("A point can only be replaced by a point, an edge or a face only by an edge or a face.", nameof(reference));
        if (current == reference)
            return;

        ChangeProperty(() =>
        {
            SetReference(index, reference);
            ReferencesOutdated = true;
        });
    }


    /// <summary>
    /// Sets one reference without recording undo or notifying the set, for <see cref="ReplaceReference"/>.
    /// The reference is checked already.
    /// </summary>
    /// <param name="index">The position of the reference in <see cref="References"/>.</param>
    /// <param name="reference">The new reference.</param>
    protected abstract void SetReference(int index, MeasureReference reference);

    #endregion

    #region Change handling

    /// <summary>
    /// Notifies the set after a change of the placement or an option. The references stay valid. Only
    /// needed for a change that is not recorded for undo, see <see cref="ChangeProperty"/>.
    /// </summary>
    protected void RaiseChanged()
    {
        _CachedResult = null;
        Set?.OnAnnotationChanged(this);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Records the annotation for undo and notifies the set, before and after a change of a subclass.
    /// </summary>
    protected void ChangeProperty(Action change)
    {
        Set?.SaveAnnotationsUndo();
        change();
        RaiseChanged();
    }

    #endregion
}
