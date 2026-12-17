using Macad.Common;
using Macad.Common.Serialization;

namespace Macad.Core.Drawing;

/// <summary>
/// How the automatic text of dimensions is formatted. Dimensions always show model sizes.
/// A dimension uses its own format, else the format of its drawing, else <see cref="Default"/>.
/// </summary>
[SerializeType]
public sealed record DimensionTextFormat
{
    /// <summary>
    /// The resolution of length texts, in the model unit of the document, or null to use
    /// the document's model resolution. Ignored if it doesn't fit the unit, e.g. a fraction for mm.
    /// </summary>
    [SerializeMember]
    public Resolution? LengthResolution { get; init; }

    /// <summary>
    /// The resolution of angle texts in degrees, or null to use the angle resolution of the unit settings.
    /// </summary>
    [SerializeMember]
    public double? AngleResolution { get; init; }

    /// <summary>
    /// If false, length texts show only the number, like <c>9.9</c>. Angles always show the degree sign.
    /// </summary>
    [SerializeMember]
    public bool ShowLengthUnit { get; init; } = true;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The document's unit settings with the unit shown.
    /// </summary>
    public static DimensionTextFormat Default { get; } = new();

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The classic bending template: lengths with one decimal and without unit, angles in whole degrees.
    /// The length resolution is in the model unit of the document: 0.1 means 0.1 mm or 0.1".
    /// </summary>
    public static DimensionTextFormat Classic { get; } = new()
    {
        LengthResolution = Resolution.Decimal(0.1),
        AngleResolution = 1.0,
        ShowLengthUnit = false
    };

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Formats a length at model size, using the current unit settings.
    /// </summary>
    public string FormatLength(double length)
    {
        var settings = UnitSettings.Current.WithDisplayMode(DisplayMode.Model);
        if (LengthResolution is { } resolution)
        {
            var model = new LengthSettings(settings.Model.Unit, resolution);
            if (model.IsValidForModelSize)
            {
                settings = new UnitSettings(model, settings.Original, settings.AngleResolution, settings.Scale, DisplayMode.Model, settings.ShowLengthUnits);
            }
        }

        var formatted = QuantityFormatter.Format(length, QuantityKind.ScalableLength, settings);
        return ShowLengthUnit ? formatted.ToString() : formatted.Number;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Formats an angle in degrees, using the current unit settings.
    /// </summary>
    public string FormatAngle(double degrees)
    {
        var settings = UnitSettings.Current;
        if (AngleResolution is double resolution && resolution > 0 && double.IsFinite(resolution))
        {
            settings = new UnitSettings(settings.Model, settings.Original, resolution, settings.Scale, settings.DisplayMode, settings.ShowLengthUnits);
        }

        return QuantityFormatter.Format(degrees, QuantityKind.Angle, settings).ToString();
    }
}
