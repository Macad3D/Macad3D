using System;
using System.Collections.Generic;
using System.Linq;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Occt;

namespace Macad.Core.Measurements;

/// <summary>
/// Whether a measurement could be computed.
/// </summary>
public enum MeasurementState
{
    /// <summary>The value was measured on the current geometry.</summary>
    Ok,
    /// <summary>A reference can no longer be found; the last value and placement are shown.</summary>
    Broken,
    /// <summary>The references were found, but the value cannot be computed from them.</summary>
    Undefined,
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// An additional value shown with a measurement, like ΔX of a distance.
/// </summary>
/// <param name="Label">The short name shown before the value, like "ΔX".</param>
/// <param name="Value">The value at model size, in mm or degrees.</param>
/// <param name="Kind">What the value means, for formatting.</param>
public readonly record struct SecondaryValue(string Label, double Value, QuantityKind Kind);

//--------------------------------------------------------------------------------------------------

/// <summary>
/// The outcome of evaluating a measurement.
/// </summary>
public sealed class MeasurementResult
{
    /// <summary>Whether the value could be computed.</summary>
    public MeasurementState State { get; }

    /// <summary>For a Broken measurement, why its first broken reference failed; otherwise Resolved.</summary>
    public MeasureReferenceState BrokenReason { get; }

    /// <summary>The measured value at model size, in mm or degrees. For a Broken measurement the last value.</summary>
    public double Value { get; }

    /// <summary>Additional values, like dX, dY and dZ of a distance.</summary>
    public IReadOnlyList<SecondaryValue> SecondaryValues { get; }

    /// <summary>The geometry to draw, or null if there is nothing to draw.</summary>
    public DimensionGeometry Geometry { get; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the result of an evaluation.
    /// </summary>
    /// <param name="state">Whether the value could be computed.</param>
    /// <param name="brokenReason">For a Broken measurement, why its first broken reference failed; otherwise Resolved.</param>
    /// <param name="value">The measured value at model size, in mm or degrees; for a Broken measurement the last value.</param>
    /// <param name="secondaryValues">Additional values, or null if there are none.</param>
    /// <param name="geometry">The geometry to draw, or null if there is nothing to draw.</param>
    public MeasurementResult(MeasurementState state, MeasureReferenceState brokenReason, double value,
                             IReadOnlyList<SecondaryValue> secondaryValues, DimensionGeometry geometry)
    {
        State = state;
        BrokenReason = brokenReason;
        Value = value;
        SecondaryValues = secondaryValues ?? [];
        Geometry = geometry;
    }
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// A value measured on the model's geometry, such as a distance, an edge length or a radius. It follows
/// the geometry it was taken from when that geometry changes. A measurement belongs to a
/// <see cref="MeasurementSet"/>; changes to it are undone through the set.
/// </summary>
[SerializeType]
public abstract class Measurement
{
    #region Properties

    /// <summary>
    /// The set the measurement belongs to, or null if it was not added to a set yet.
    /// </summary>
    public MeasurementSet Set { get; internal set; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// A value shown instead of the measured one, at model size in the same quantity, or null to show the
    /// measured value.
    /// </summary>
    [SerializeMember]
    public double? ValueOverride
    {
        get { return _ValueOverride; }
        set
        {
            if (_ValueOverride != value)
            {
                _SaveUndo();
                _ValueOverride = value;
                _RaiseChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether the secondary values, like dX, dY and dZ of a distance, are shown.
    /// </summary>
    [SerializeMember]
    public bool ShowSecondaryValues
    {
        get { return _ShowSecondaryValues; }
        set
        {
            if (_ShowSecondaryValues != value)
            {
                _SaveUndo();
                _ShowSecondaryValues = value;
                _RaiseChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The direction the dimension line or leader points to, in world coordinates.
    /// </summary>
    [SerializeMember]
    public Dir OffsetDirection
    {
        get { return _OffsetDirection; }
        set
        {
            if (!_OffsetDirection.IsEqual(value, 1e-9))
            {
                _SaveUndo();
                _OffsetDirection = value;
                _RaiseChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// How far the dimension line is moved off the measured span, or the length of a leader, in mm.
    /// </summary>
    [SerializeMember]
    public double OffsetDistance
    {
        get { return _OffsetDistance; }
        set
        {
            if (_OffsetDistance != value)
            {
                _SaveUndo();
                _OffsetDistance = value;
                _RaiseChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Where the value sits on the dimension line, from 0 (start) to 1 (end).
    /// </summary>
    [SerializeMember]
    public double ValuePosition
    {
        get { return _ValuePosition; }
        set
        {
            value = Math.Clamp(value, 0.0, 1.0);
            if (_ValuePosition != value)
            {
                _SaveUndo();
                _ValuePosition = value;
                _RaiseChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The value measured when the measurement was last evaluated successfully, at model size.
    /// A Broken measurement shows this value.
    /// </summary>
    [SerializeMember]
    public double LastValue { get; protected set; }

    //--------------------------------------------------------------------------------------------------

    // The state when the references were last resolved; the cached result shows it
    [SerializeMember]
    MeasurementState LastState { get; set; }

    // For a Broken measurement, why its first broken reference failed when last resolved
    [SerializeMember]
    MeasureReferenceState LastBrokenReason { get; set; }

    // Whether a referenced body changed since the references were last resolved. Saved, so a
    // measurement that was outdated when saving resolves after loading; all others are drawn from
    // their last known geometry without building their bodies.
    [SerializeMember]
    bool ReferencesOutdated { get; set; } = true;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// What the measured value means, for formatting.
    /// </summary>
    public virtual QuantityKind Quantity
    {
        get { return QuantityKind.ScalableLength; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The text shown before the formatted value, like "R" or "Ø", or empty.
    /// </summary>
    public virtual string ValuePrefix
    {
        get { return string.Empty; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The text shown after the formatted value, like " skew", or empty.
    /// </summary>
    public virtual string ValueSuffix
    {
        get { return string.Empty; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// A symbol shown before the value, drawn in a symbol font, like "∥" for parallel edges; or null.
    /// It is not part of <see cref="FormatValueText"/>.
    /// </summary>
    public virtual string ValueSymbol
    {
        get { return null; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The references to the model's geometry this measurement is taken from.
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

    double? _ValueOverride;
    bool _ShowSecondaryValues;
    Dir _OffsetDirection = Dir.DZ;
    double _OffsetDistance;
    double _ValuePosition = 0.5;
    MeasurementResult _CachedResult;

    #endregion

    #region Evaluation

    /// <summary>
    /// Measures the geometry. The result is cached: the references are only resolved again after a
    /// referenced body signalled a change, see <see cref="InvalidateReferences"/>. Until then, and after
    /// loading, the measurement is drawn from its last known geometry, so its bodies need not be built.
    /// </summary>
    public MeasurementResult Evaluate()
    {
        if (_CachedResult != null)
            return _CachedResult;

        if (ReferencesOutdated)
        {
            (LastState, LastBrokenReason) = ReadReferences();
            ReferencesOutdated = false;
        }

        _CachedResult = CreateResult(LastState, LastBrokenReason);
        if (_CachedResult.State == MeasurementState.Ok)
        {
            LastValue = _CachedResult.Value;
        }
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
    /// A copy of the measurement for undo. The references are shared, since they do not change.
    /// </summary>
    internal Measurement CloneForUndo()
    {
        var clone = (Measurement)MemberwiseClone();
        clone.Set = null;
        return clone;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Resolves the references in the current geometry and keeps what is needed to draw the measurement,
    /// like the positions of its points. A Broken reference keeps its last known geometry.
    /// </summary>
    /// <returns>The state of the measurement, and for a Broken one why its first broken reference failed.</returns>
    protected abstract (MeasurementState State, MeasureReferenceState Reason) ReadReferences();

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Builds the result from the geometry kept by <see cref="ReadReferences"/> and the placement,
    /// without resolving the references.
    /// </summary>
    /// <param name="state">The state found when the references were last read.</param>
    /// <param name="reason">For a Broken measurement, why its first broken reference failed.</param>
    protected abstract MeasurementResult CreateResult(MeasurementState state, MeasureReferenceState reason);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Places the dimension line or leader in the plane of the adjacent face seen best, at the default
    /// distance, with the value in the middle. Not recorded for undo, since it is used while creating.
    /// </summary>
    /// <param name="towardsViewer">The direction from the model towards the viewer.</param>
    public abstract void PlaceAutomatically(Dir towardsViewer);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The measured span of a dimension drawn as a line between two points, for placing it with the
    /// mouse; null if the measurement is not drawn that way.
    /// </summary>
    public virtual (Pnt Start, Pnt End)? GetSpan()
    {
        return null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The directions the dimension line can be moved off the span to, see
    /// <see cref="MeasurementPlacement.LinearOffsetCandidates"/>; empty if there is no span.
    /// </summary>
    public virtual IReadOnlyList<Dir> GetOffsetCandidates()
    {
        return [];
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The directions the dimension line snaps to while it is turned around its span: those of
    /// <see cref="GetOffsetCandidates"/> and the normals of the adjacent planar faces; empty if there is
    /// no span.
    /// </summary>
    public virtual IReadOnlyList<Dir> GetOffsetSnapTargets()
    {
        return GetOffsetCandidates();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The plane the arc of an angle is drawn in, for placing it with the mouse; null if the measurement
    /// is not drawn with an arc, or the angle is undefined.
    /// </summary>
    public virtual Pln? GetArcPlane()
    {
        return null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// What an angle measures, as last resolved: vertex, arms and arc. A Broken measurement gives its
    /// last positions.
    /// </summary>
    /// <returns>The arms, or null if the measurement is no angle, or has no angle to draw, like parallel
    /// lines or coinciding points.</returns>
    public virtual AngleArms? GetAngleArms()
    {
        return null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Places the arc of an angle through a point, see <see cref="GetArcPlane"/>. Does nothing if the
    /// measurement is not drawn with an arc.
    /// </summary>
    /// <param name="point">The point the arc goes through, in world coordinates.</param>
    public virtual void PlaceArcAt(Pnt point)
    {
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The circle a leader starts on, for placing it with the mouse; null if the measurement is not drawn
    /// with a leader.
    /// </summary>
    public virtual (Ax2 Circle, double Radius)? GetLeaderCircle()
    {
        return null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Sets the placement without recording undo, for <see cref="PlaceAutomatically"/>.
    /// </summary>
    protected void SetPlacement(Dir offsetDirection, double offsetDistance)
    {
        _OffsetDirection = offsetDirection;
        _OffsetDistance = offsetDistance;
        _ValuePosition = 0.5;
        _RaiseChanged();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Sets the offset direction and distance without recording undo or notifying the set, for a change
    /// made inside <see cref="ChangeProperty"/>. The value position is kept.
    /// </summary>
    protected void SetPlacementQuietly(Dir offsetDirection, double offsetDistance)
    {
        _OffsetDirection = offsetDirection;
        _OffsetDistance = offsetDistance;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Combines the states of the references: Ok if all resolved, otherwise Broken with the first reason.
    /// </summary>
    protected static (MeasurementState State, MeasureReferenceState Reason) CombineStates(params MeasureReferenceState[] states)
    {
        var broken = states.FirstOrDefault(state => state != MeasureReferenceState.Resolved);
        return broken == MeasureReferenceState.Resolved
                   ? (MeasurementState.Ok, MeasureReferenceState.Resolved)
                   : (MeasurementState.Broken, broken);
    }

    #endregion

    #region Formatting

    /// <summary>
    /// Formats the shown value: the override if there is one, otherwise the measured value.
    /// </summary>
    /// <param name="settings">The unit settings to format with, or null for <see cref="UnitSettings.Current"/>.</param>
    /// <returns>The formatted quantity, without the <see cref="ValuePrefix"/>.</returns>
    public FormattedQuantity FormatValue(UnitSettings settings = null)
    {
        return QuantityFormatter.Format(ValueOverride ?? Evaluate().Value, Quantity, settings);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The text of the shown value, with its prefix and suffix, like "Ø35.00 mm". An undefined value is
    /// shown as "—".
    /// </summary>
    /// <param name="settings">The unit settings to format with, or null for <see cref="UnitSettings.Current"/>.</param>
    public string FormatValueText(UnitSettings settings = null)
    {
        if (ValueOverride == null && Evaluate().State == MeasurementState.Undefined)
            return "—";

        return ValuePrefix + FormatValue(settings) + ValueSuffix;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The text of the label in the viewport: the shown value, see <see cref="FormatValueText"/>, followed
    /// by the secondary values while <see cref="ShowSecondaryValues"/> is set, like
    /// "22.36 mm · ΔX 20.00 mm · ΔZ 10.00 mm". Values shown as zero are left out.
    /// </summary>
    /// <param name="settings">The unit settings to format with, or null for <see cref="UnitSettings.Current"/>.</param>
    public string FormatLabelText(UnitSettings settings = null)
    {
        var text = FormatValueText(settings);
        if (!ShowSecondaryValues)
            return text;

        foreach (var secondary in Evaluate().SecondaryValues)
        {
            var formatted = QuantityFormatter.Format(secondary.Value, secondary.Kind, settings).ToString();
            if (formatted == QuantityFormatter.Format(0.0, secondary.Kind, settings).ToString())
                continue; // Zero at the shown resolution
            text += $" · {secondary.Label} {formatted}";
        }
        return text;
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

    void _SaveUndo()
    {
        Set?.SaveMeasurementsUndo();
    }

    //--------------------------------------------------------------------------------------------------

    void _RaiseChanged()
    {
        _CachedResult = null; // The placement or an option changed; the references stay valid
        Set?.OnMeasurementChanged(this);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Records the measurement for undo and notifies the set, before and after a change of a subclass.
    /// </summary>
    protected void ChangeProperty(Action change)
    {
        _SaveUndo();
        change();
        _RaiseChanged();
    }

    #endregion
}
