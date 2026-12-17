using System;

namespace Macad.Common;

/// <summary>
/// An immutable snapshot of everything that decides how quantities are formatted and parsed.
/// See docs/adr/0003-formatting-snapshot-in-common.md.
/// </summary>
public sealed record UnitSettings
{
    /// <summary>Unit and resolution of model sizes. The resolution is never Auto.</summary>
    public LengthSettings Model { get; }

    /// <summary>Unit and resolution of original sizes as configured, possibly with an Auto resolution.</summary>
    public LengthSettings Original { get; }

    /// <summary>The resolution of original sizes, with Auto resolved. Equals the configured one if it is not Auto.</summary>
    public Resolution EffectiveOriginalResolution { get; }

    /// <summary>Resolution of angles in degrees.</summary>
    public double AngleResolution { get; }

    /// <summary>The ratio original : model (87 means 1:87), or null if the document has no scale.</summary>
    public double? Scale { get; }

    /// <summary>Whether scalable lengths are shown and typed at model or original size. Always Model if there is no scale.</summary>
    public DisplayMode DisplayMode { get; }

    /// <summary>
    /// Whether lengths show their unit, like <c>12.50 mm</c>, or only the number, like <c>12.50</c>. Feet-inch values
    /// always keep their ' and " marks, which are part of the number. Angles and other quantities always show their unit.
    /// </summary>
    public bool ShowLengthUnits { get; }

    //--------------------------------------------------------------------------------------------------

    public UnitSettings(LengthSettings model, LengthSettings original, double angleResolution, double? scale, DisplayMode displayMode,
                        bool showLengthUnits = true)
    {
        if (model == null)
            throw new ArgumentNullException(nameof(model));
        if (original == null)
            throw new ArgumentNullException(nameof(original));
        if (!model.IsValidForModelSize)
            throw new ArgumentException($"Invalid model length settings: {model}.", nameof(model));
        if (!original.IsValidForOriginalSize)
            throw new ArgumentException($"Invalid original length settings: {original}.", nameof(original));
        if (!(angleResolution > 0))
            throw new ArgumentOutOfRangeException(nameof(angleResolution));
        if (scale.HasValue && !(scale.Value > 0 && !double.IsInfinity(scale.Value)))
            throw new ArgumentOutOfRangeException(nameof(scale), "The scale must be a positive number.");

        Model = model;
        Original = original;
        AngleResolution = angleResolution;
        Scale = scale;
        DisplayMode = scale.HasValue ? displayMode : DisplayMode.Model; // without a scale, there is no original size
        ShowLengthUnits = showLengthUnits;
        EffectiveOriginalResolution = original.Resolution.Kind == ResolutionKind.Auto
                                          ? AutoResolution(model, original.Unit, scale ?? 1.0)
                                          : original.Resolution;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// These settings with another display mode. Drawings, for example, always show model sizes.
    /// </summary>
    public UnitSettings WithDisplayMode(DisplayMode displayMode)
    {
        return displayMode == DisplayMode ? this : new UnitSettings(Model, Original, AngleResolution, Scale, displayMode, ShowLengthUnits);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The settings used when no document defines anything: mm with 0.01 mm, original in m with Auto, 0.1°, no scale.
    /// </summary>
    public static UnitSettings Default { get; } = new(new LengthSettings(LengthUnit.Millimeter, Resolution.Decimal(0.01)),
                                                      new LengthSettings(LengthUnit.Meter, Resolution.Auto),
                                                      0.1, null, DisplayMode.Model);

    //--------------------------------------------------------------------------------------------------

    static UnitSettings _Current = Default;

    /// <summary>
    /// The settings of the active document. Set by Macad.Core whenever one of its inputs changes.
    /// </summary>
    public static UnitSettings Current
    {
        get { return _Current; }
        set
        {
            value ??= Default;
            if (Equals(_Current, value))
                return;

            _Current = value;
            CurrentChanged?.Invoke(null, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Raised after <see cref="Current"/> changed. Controls subscribe on Loaded and unsubscribe on Unloaded.
    /// </summary>
    public static event EventHandler CurrentChanged;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The model resolution at original size, rounded down to a round step in the original unit.
    /// Metric steps are 1, 2 or 5 × 10ⁿ; imperial steps are 1/64" to 1/2", 1", 6" and 1'.
    /// </summary>
    public static Resolution AutoResolution(LengthSettings model, LengthUnit originalUnit, double scale)
    {
        double stepMm = (double)model.Resolution.StepInUnit * UnitConversion.MillimetersPer(model.Unit) * scale;

        switch (originalUnit)
        {
            case LengthUnit.Millimeter:
                return Resolution.Decimal(_RoundStepDown(Math.Max(stepMm, 0.0001)));

            case LengthUnit.Centimeter:
                return Resolution.Decimal(_RoundStepDown(Math.Max(stepMm / 10.0, 0.00001)));

            case LengthUnit.Meter:
                return Resolution.Decimal(_RoundStepDown(Math.Max(stepMm / 1000.0, 0.000001)));

            case LengthUnit.Inch:
            case LengthUnit.FootInch:
                double inches = stepMm / 25.4;
                Resolution result = Resolution.Fraction(64);
                foreach (var (step, resolution) in UnitConversion.ImperialSteps)
                {
                    if (originalUnit == LengthUnit.Inch && resolution.Kind == ResolutionKind.Foot)
                        break;
                    if (step <= inches * (1 + 1e-9))
                        result = resolution;
                }
                return result;

            default:
                throw new NotImplementedException("Unknown length unit: " + originalUnit);
        }
    }

    static double _RoundStepDown(double value)
    {
        double exponent = Math.Floor(Math.Log10(value));
        double magnitude = Math.Pow(10, exponent);
        double mantissa = value / magnitude;
        double step = mantissa >= 5 * (1 - 1e-9) ? 5 : mantissa >= 2 * (1 - 1e-9) ? 2 : 1;
        return (double)(decimal)(step * magnitude); // removes binary noise like 0.00049999999
    }
}

//--------------------------------------------------------------------------------------------------

internal static class UnitConversion
{
    // Separate from UnitSettings, so that it is initialized before UnitSettings.Default is created.
    public static readonly (double, Resolution)[] ImperialSteps =
    {
        (1.0 / 64, Resolution.Fraction(64)), (1.0 / 32, Resolution.Fraction(32)), (1.0 / 16, Resolution.Fraction(16)),
        (1.0 / 8, Resolution.Fraction(8)), (1.0 / 4, Resolution.Fraction(4)), (1.0 / 2, Resolution.Fraction(2)),
        (1.0, Resolution.Decimal(1)), (6.0, Resolution.Decimal(6)), (12.0, Resolution.Foot)
    };

    //--------------------------------------------------------------------------------------------------

    public static double MillimetersPer(LengthUnit unit)
    {
        return unit switch
        {
            LengthUnit.Millimeter => 1.0,
            LengthUnit.Centimeter => 10.0,
            LengthUnit.Meter => 1000.0,
            LengthUnit.Inch => 25.4,
            LengthUnit.FootInch => 25.4, // feet-inch counts in inches
            _ => throw new NotImplementedException("Unknown length unit: " + unit)
        };
    }
}
