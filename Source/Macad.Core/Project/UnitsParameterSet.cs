using Macad.Common;

namespace Macad.Core;

/// <summary>
/// The application defaults for units and resolutions. A document uses them for every length group
/// it does not define itself (see <see cref="Topology.DocumentSettings"/>).
/// </summary>
[ParameterSet]
public sealed partial class UnitsParameterSet
{
    readonly Parameter<LengthSettings> _ModelLength = new()
    {
        Name = "ModelLength",
        DisplayName = "Model size",
        DefaultValue = new LengthSettings(LengthUnit.Millimeter, Resolution.Decimal(0.01)),
        Description = "Unit and resolution of model sizes, for documents that don't define their own.",
        EditorHints = new() { { "LengthGroup", "Model" } }
    };

    //--------------------------------------------------------------------------------------------------

    readonly Parameter<LengthSettings> _OriginalLength = new()
    {
        Name = "OriginalLength",
        DisplayName = "Original size",
        DefaultValue = new LengthSettings(LengthUnit.Meter, Resolution.Auto),
        Description = "Unit and resolution of original sizes, for documents with a scale that don't define their own.",
        EditorHints = new() { { "LengthGroup", "Original" } }
    };

    //--------------------------------------------------------------------------------------------------

    readonly Parameter<double> _AngleResolution = new()
    {
        Name = "AngleResolution",
        DefaultValue = 0.1,
        Description = "The step angles are rounded to, in degrees.",
        EditorHints = new()
        {
            { "Selector", "Choices" },
            { "Choices", new[] { 1.0, 0.5, 0.1, 0.05, 0.01, 0.001 } },
            { "ChoiceUnit", "°" }
        }
    };

    //--------------------------------------------------------------------------------------------------

    readonly Parameter<bool> _HideUnits = new()
    {
        Name = "HideUnits",
        DisplayName = "Hide units",
        DefaultValue = false,
        Description = "Lengths show only the number, like 12.50 instead of 12.50 mm, at model and original size. Angles and other values keep their unit."
    };

    //--------------------------------------------------------------------------------------------------
}
