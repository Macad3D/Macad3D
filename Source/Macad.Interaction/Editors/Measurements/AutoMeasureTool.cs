using System.Collections.Generic;
using Macad.Core.Measurements;
using Macad.Occt;

namespace Macad.Interaction.Editors.Measurements;

/// <summary>
/// Measures an edge in the way that fits it: a straight edge by its length, a full circle by its
/// diameter, an arc by its radius. Other elements are not offered. Unlike the other tools, it stays
/// active after a measurement was placed, so the simple cases are measured one after another.
/// </summary>
public sealed class AutoMeasureTool : MeasureToolBase
{
    protected override string ToolName => "Auto";

    protected override IReadOnlyList<(MeasureInput Input, string Name)> Steps { get; } =
    [
        (MeasureInput.LineOrCircle, "straight edge, circle or arc")
    ];

    protected override bool RepeatsAfterCreation => true;

    //--------------------------------------------------------------------------------------------------

    protected override Measurement CreateMeasurement(IReadOnlyList<MeasurePick> picks)
    {
        var reference = picks[0].Reference;
        if (reference.Resolve(out var shape) != MeasureReferenceState.Resolved)
            return null;

        var edge = shape.ToEdge();
        var adaptor = new BRepAdaptor_Curve(edge);
        switch (adaptor.GetCurveType())
        {
            case GeomAbs_CurveType.Line:
                return new EdgeLengthMeasurement(reference);

            case GeomAbs_CurveType.Circle:
                var start = adaptor.Value(adaptor.FirstParameter());
                var end = adaptor.Value(adaptor.LastParameter());
                bool isFull = BRep_Tool.IsClosed(edge) || start.Distance(end) < 1e-7;
                return new RadiusMeasurement(reference, isFull ? RadiusMode.Diameter : RadiusMode.Radius);

            default:
                return null;
        }
    }
}
