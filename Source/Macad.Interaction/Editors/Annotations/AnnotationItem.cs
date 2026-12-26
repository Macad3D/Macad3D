using System.Collections.Generic;
using System.Linq;
using System.Windows.Media;
using Macad.Common;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Presentation;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// One reference of an annotation, as shown in its property panel.
/// </summary>
/// <param name="Annotation">The annotation.</param>
/// <param name="Index">The position of the reference in <see cref="Annotation.References"/>.</param>
/// <param name="Name">The name shown, like "Start Point".</param>
/// <param name="Input">What is picked to replace it.</param>
public sealed record MeasureReferenceSlot(Annotation Annotation, int Index, string Name, MeasureInput Input)
{
    /// <summary>
    /// The reference in this slot.
    /// </summary>
    public MeasureReference Reference
    {
        get { return Annotation.References.ElementAtOrDefault(Index); }
    }
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// An annotation of a set, as listed in the set's property panel and shown in its own property panel.
/// </summary>
public sealed class AnnotationItem : BaseObject
{
    #region Properties

    /// <summary>
    /// The annotation.
    /// </summary>
    public Annotation Annotation { get; }


    /// <summary>
    /// The name of the annotation's type, like "Distance".
    /// </summary>
    public string TypeName
    {
        get
        {
            return Annotation switch
            {
                PointDistanceMeasurement => "Distance",
                EdgeLengthMeasurement => "Edge Length",
                RadiusMeasurement => "Radius",
                PointAngleMeasurement => "Angle",
                EdgeAngleMeasurement => "Edge Angle",
                Measurement => "Measurement",
                NumberAnnotation => "Number",
                SymbolAnnotation => "Symbol",
                NoteAnnotation => "Note",
                PointReference => "Point Reference",
                _ => "Annotation"
            };
        }
    }


    /// <summary>
    /// The shown value of a measurement, like "Ø35.00 mm": the override if there is one. The label of a
    /// Number, the name of a Symbol, the first line of a Note. Empty for other annotations.
    /// </summary>
    public string ValueText
    {
        get
        {
            return Annotation switch
            {
                Measurement measurement => measurement.FormatValueText(),
                NumberAnnotation number => number.Label,
                SymbolAnnotation symbol => symbol.Title,
                NoteAnnotation note => note.Text.Split('\n')[0],
                _ => string.Empty
            };
        }
    }


    /// <summary>
    /// The measured value of a measurement, even if it is overridden. Empty for other annotations.
    /// </summary>
    public string MeasuredValueText
    {
        get
        {
            if (Annotation is not Measurement measurement)
                return string.Empty;

            var result = measurement.Evaluate();
            if (result.State == AnnotationState.Undefined)
                return "—";
            return measurement.ValuePrefix + QuantityFormatter.Format(result.Value, measurement.Quantity) + measurement.ValueSuffix;
        }
    }


    /// <summary>
    /// Whether the annotation is Broken or its value cannot be computed.
    /// </summary>
    public bool HasWarning
    {
        get { return Annotation.Evaluate().State != AnnotationState.Ok; }
    }


    /// <summary>
    /// Why the annotation shows a warning, or null if it shows none.
    /// </summary>
    public string WarningText
    {
        get
        {
            return Annotation.Evaluate().State switch
            {
                AnnotationState.Broken => "A referenced element can no longer be found. Reselect it.",
                AnnotationState.Undefined => "The value cannot be computed from the referenced elements.",
                _ => null
            };
        }
    }


    /// <summary>
    /// Whether the annotation is Broken, so its references can be picked again from the context menu.
    /// </summary>
    public bool IsBroken
    {
        get { return Annotation.Evaluate().State == AnnotationState.Broken; }
    }


    /// <summary>
    /// The references, in the order of <see cref="Annotation.References"/>.
    /// </summary>
    public IReadOnlyList<MeasureReferenceSlot> ReferenceSlots
    {
        get { return GetReferenceSlots(Annotation); }
    }


    #endregion

    #region Creation and Update

    /// <summary>
    /// Creates the item of an annotation.
    /// </summary>
    /// <param name="annotation">The annotation.</param>
    public AnnotationItem(Annotation annotation)
    {
        Annotation = annotation;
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
    /// The references of an annotation with their names and what is picked to replace them.
    /// </summary>
    /// <param name="annotation">The annotation.</param>
    public static IReadOnlyList<MeasureReferenceSlot> GetReferenceSlots(Annotation annotation)
    {
        switch (annotation)
        {
            case PointDistanceMeasurement:
                return [new(annotation, 0, "Start Point", MeasureInput.Point), new(annotation, 1, "End Point", MeasureInput.Point)];

            case EdgeLengthMeasurement:
                return [new(annotation, 0, "Edge", MeasureInput.Edge)];

            case RadiusMeasurement:
                return [new(annotation, 0, "Edge", MeasureInput.Circle)];

            case PointAngleMeasurement:
                return [new(annotation, 0, "Start Point", MeasureInput.Point), new(annotation, 1, "Vertex", MeasureInput.Point),
                        new(annotation, 2, "End Point", MeasureInput.Point)];

            case EdgeAngleMeasurement edgeAngle:
                // Edges and faces are not mixed: a slot takes what the other one is
                bool faces = edgeAngle.A?.Subshape?.Type == SubshapeType.Face;
                var input = faces ? MeasureInput.Plane : MeasureInput.Line;
                return [new(annotation, 0, faces ? "First Face" : "First Edge", input), new(annotation, 1, faces ? "Second Face" : "Second Edge", input)];

            case PointAnnotation:
                return [new(annotation, 0, "Point", MeasureInput.Point)];

            default:
                return annotation.References.Select((reference, index) => new MeasureReferenceSlot(annotation, index, $"Reference {index + 1}", _InputFor(reference))).ToList();
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// What is picked to replace a reference: the same kind of element.
    /// </summary>
    static MeasureInput _InputFor(MeasureReference reference)
    {
        if (reference is MeasurePoint)
            return MeasureInput.Point;

        return reference?.Subshape?.Type switch
        {
            SubshapeType.Edge => MeasureInput.Edge,
            SubshapeType.Face => MeasureInput.Plane,
            _ => MeasureInput.Point
        };
    }

    #endregion
}
