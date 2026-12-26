using System.Collections.Generic;
using Macad.Core.Annotations;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// Measures the length of an edge; for a full circle, its circumference.
/// </summary>
public sealed class EdgeLengthMeasureTool : MeasureToolBase
{
    protected override string ToolName => "Edge Length";

    protected override IReadOnlyList<(MeasureInput Input, string Name)> Steps { get; } =
    [
        (MeasureInput.Edge, "edge")
    ];

    //--------------------------------------------------------------------------------------------------

    protected override Measurement CreateMeasurement(IReadOnlyList<MeasurePick> picks)
    {
        return new EdgeLengthMeasurement(picks[0].Reference);
    }
}
