using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using Macad.Common;
using Macad.Core;
using Macad.Core.Measurements;
using Macad.Presentation;

namespace Macad.Interaction.Editors.Measurements;

/// <summary>
/// One reference of a measurement, as shown in the measurement's property panel.
/// </summary>
/// <param name="Measurement">The measurement.</param>
/// <param name="Index">The position of the reference in <see cref="Measurement.References"/>.</param>
/// <param name="Name">The name shown, like "Start Point".</param>
/// <param name="Input">What is picked to replace it.</param>
public sealed record MeasureReferenceSlot(Measurement Measurement, int Index, string Name, MeasureInput Input)
{
    /// <summary>
    /// The reference in this slot.
    /// </summary>
    public MeasureReference Reference
    {
        get { return Measurement.References.ElementAtOrDefault(Index); }
    }
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// A measurement of a set, as listed in the set's property panel and shown in its own property panel.
/// </summary>
public sealed class MeasurementItem : BaseObject
{
    #region Properties

    /// <summary>
    /// The measurement.
    /// </summary>
    public Measurement Measurement { get; }


    /// <summary>
    /// The name of the measurement's type, like "Distance".
    /// </summary>
    public string TypeName
    {
        get
        {
            return Measurement switch
            {
                PointDistanceMeasurement => "Distance",
                EdgeLengthMeasurement => "Edge Length",
                RadiusMeasurement => "Radius",
                PointAngleMeasurement => "Angle",
                EdgeAngleMeasurement => "Edge Angle",
                _ => "Measurement"
            };
        }
    }


    /// <summary>
    /// The shown value, like "Ø35.00 mm": the override if there is one.
    /// </summary>
    public string ValueText
    {
        get { return Measurement.FormatValueText(); }
    }


    /// <summary>
    /// The measured value, even if it is overridden.
    /// </summary>
    public string MeasuredValueText
    {
        get
        {
            var result = Measurement.Evaluate();
            if (result.State == MeasurementState.Undefined)
                return "—";
            return Measurement.ValuePrefix + QuantityFormatter.Format(result.Value, Measurement.Quantity) + Measurement.ValueSuffix;
        }
    }


    /// <summary>
    /// Whether the measurement is Broken or its value cannot be computed.
    /// </summary>
    public bool HasWarning
    {
        get { return Measurement.Evaluate().State != MeasurementState.Ok; }
    }


    /// <summary>
    /// Why the measurement shows a warning, or null if it shows none.
    /// </summary>
    public string WarningText
    {
        get
        {
            return Measurement.Evaluate().State switch
            {
                MeasurementState.Broken => "A referenced element can no longer be found. Reselect it.",
                MeasurementState.Undefined => "The value cannot be computed from the referenced elements.",
                _ => null
            };
        }
    }


    /// <summary>
    /// Whether the measurement is Broken, so its references can be picked again from the context menu.
    /// </summary>
    public bool IsBroken
    {
        get { return Measurement.Evaluate().State == MeasurementState.Broken; }
    }


    /// <summary>
    /// The references, in the order of <see cref="Measurement.References"/>.
    /// </summary>
    public IReadOnlyList<MeasureReferenceSlot> ReferenceSlots
    {
        get { return GetReferenceSlots(Measurement); }
    }


    #endregion

    #region Creation and Update

    /// <summary>
    /// Creates the item of a measurement.
    /// </summary>
    /// <param name="measurement">The measurement.</param>
    public MeasurementItem(Measurement measurement)
    {
        Measurement = measurement;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Tells the bindings that the value, the state or the references may have changed.
    /// </summary>
    public void Refresh()
    {
        RaisePropertyChanged(nameof(ValueText));
        RaisePropertyChanged(nameof(MeasuredValueText));
        RaisePropertyChanged(nameof(HasWarning));
        RaisePropertyChanged(nameof(WarningText));
        RaisePropertyChanged(nameof(IsBroken));
        RaisePropertyChanged(nameof(ReferenceSlots));
    }

    #endregion

    #region Reference slots

    /// <summary>
    /// The references of a measurement with their names and what is picked to replace them.
    /// </summary>
    /// <param name="measurement">The measurement.</param>
    public static IReadOnlyList<MeasureReferenceSlot> GetReferenceSlots(Measurement measurement)
    {
        switch (measurement)
        {
            case PointDistanceMeasurement:
                return [new(measurement, 0, "Start Point", MeasureInput.Point), new(measurement, 1, "End Point", MeasureInput.Point)];

            case EdgeLengthMeasurement:
                return [new(measurement, 0, "Edge", MeasureInput.Edge)];

            case RadiusMeasurement:
                return [new(measurement, 0, "Edge", MeasureInput.Circle)];

            case PointAngleMeasurement:
                return [new(measurement, 0, "Start Point", MeasureInput.Point), new(measurement, 1, "Vertex", MeasureInput.Point),
                        new(measurement, 2, "End Point", MeasureInput.Point)];

            case EdgeAngleMeasurement edgeAngle:
                // Edges and faces are not mixed: a slot takes what the other one is
                bool faces = edgeAngle.A?.Subshape?.Type == SubshapeType.Face;
                var input = faces ? MeasureInput.Plane : MeasureInput.Line;
                return [new(measurement, 0, faces ? "First Face" : "First Edge", input), new(measurement, 1, faces ? "Second Face" : "Second Edge", input)];

            default:
                return measurement.References.Select((_, index) => new MeasureReferenceSlot(measurement, index, $"Reference {index + 1}", MeasureInput.Point)).ToList();
        }
    }

    #endregion
}
