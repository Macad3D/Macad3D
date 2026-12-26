using System.Collections.Generic;
using Macad.Core.Annotations;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// Measures the distance between two points.
/// </summary>
public sealed class DistanceMeasureTool : MeasureToolBase
{
    protected override string ToolName => "Distance";

    protected override IReadOnlyList<(MeasureInput Input, string Name)> Steps { get; } =
    [
        (MeasureInput.Point, "first point"),
        (MeasureInput.Point, "second point")
    ];

    //--------------------------------------------------------------------------------------------------

    protected override Measurement CreateMeasurement(IReadOnlyList<MeasurePick> picks)
    {
        return picks[0].Reference is MeasurePoint start && picks[1].Reference is MeasurePoint end
                   ? new PointDistanceMeasurement(start, end)
                   : null;
    }
}
