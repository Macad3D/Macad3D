using System.Collections.Generic;
using Macad.Core.Measurements;

namespace Macad.Interaction.Editors.Measurements;

/// <summary>
/// Measures the radius or the diameter of a circle or an arc. <c>Tab</c> toggles between them while
/// placing.
/// </summary>
public sealed class RadiusMeasureTool : MeasureToolBase
{
    protected override string ToolName => "Radius";

    protected override IReadOnlyList<(MeasureInput Input, string Name)> Steps { get; } =
    [
        (MeasureInput.Circle, "circle or arc")
    ];

    protected override string OptionName => "R/Ø";

    RadiusMode _Mode = RadiusMode.Radius;

    //--------------------------------------------------------------------------------------------------

    protected override Measurement CreateMeasurement(IReadOnlyList<MeasurePick> picks)
    {
        return new RadiusMeasurement(picks[0].Reference, _Mode);
    }

    //--------------------------------------------------------------------------------------------------

    protected override bool ToggleOption(Measurement measurement)
    {
        if (measurement is not RadiusMeasurement radius)
            return false;

        _Mode = radius.Mode == RadiusMode.Radius ? RadiusMode.Diameter : RadiusMode.Radius;
        radius.Mode = _Mode;
        return true;
    }
}
