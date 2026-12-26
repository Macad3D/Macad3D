using System;
using System.Collections.Generic;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Occt;

namespace Macad.Core.Annotations;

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
public sealed class MeasurementResult : AnnotationResult
{
    /// <summary>The measured value at model size, in mm or degrees. For a Broken measurement the last value.</summary>
    public double Value { get; }

    /// <summary>Additional values, like dX, dY and dZ of a distance.</summary>
    public IReadOnlyList<SecondaryValue> SecondaryValues { get; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the result of an evaluation.
    /// </summary>
    /// <param name="state">Whether the value could be computed.</param>
    /// <param name="brokenReason">For a Broken measurement, why its first broken reference failed; otherwise Resolved.</param>
    /// <param name="value">The measured value at model size, in mm or degrees; for a Broken measurement the last value.</param>
    /// <param name="secondaryValues">Additional values, or null if there are none.</param>
    /// <param name="geometry">The geometry to draw, or null if there is nothing to draw.</param>
    public MeasurementResult(AnnotationState state, MeasureReferenceState brokenReason, double value,
                             IReadOnlyList<SecondaryValue> secondaryValues, AnnotationGeometry geometry)
        : base(state, brokenReason, geometry)
    {
        Value = value;
        SecondaryValues = secondaryValues ?? [];
    }
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// A value measured on the model's geometry, such as a distance, an edge length or a radius. It follows
/// the geometry it was taken from when that geometry changes.
/// </summary>
[SerializeType]
public abstract class Measurement : Annotation
{
    #region Properties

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
                ChangeProperty(() => _ValueOverride = value);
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
                ChangeProperty(() => _ShowSecondaryValues = value);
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
                ChangeProperty(() => _OffsetDirection = value);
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
                ChangeProperty(() => _OffsetDistance = value);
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
                ChangeProperty(() => _ValuePosition = value);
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

    #endregion

    #region Members

    double? _ValueOverride;
    bool _ShowSecondaryValues;
    Dir _OffsetDirection = Dir.DZ;
    double _OffsetDistance;
    double _ValuePosition = 0.5;

    #endregion

    #region Evaluation

    /// <inheritdoc/>
    public override MeasurementResult Evaluate()
    {
        var result = (MeasurementResult)base.Evaluate();
        if (result.State == AnnotationState.Ok)
        {
            LastValue = result.Value;
        }
        return result;
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected abstract override MeasurementResult CreateResult(AnnotationState state, MeasureReferenceState reason);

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
        RaiseChanged();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Sets the offset direction and distance without recording undo or notifying the set, for a change
    /// made inside <see cref="Annotation.ChangeProperty"/>. The value position is kept.
    /// </summary>
    protected void SetPlacementQuietly(Dir offsetDirection, double offsetDistance)
    {
        _OffsetDirection = offsetDirection;
        _OffsetDistance = offsetDistance;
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
        if (ValueOverride == null && Evaluate().State == AnnotationState.Undefined)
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
}
