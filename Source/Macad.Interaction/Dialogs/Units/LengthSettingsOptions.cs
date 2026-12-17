using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Macad.Common;

namespace Macad.Interaction.Dialogs;

/// <summary>
/// Which length group is edited: model sizes (no Auto resolution) or original sizes (with Auto resolution).
/// </summary>
public enum LengthGroupKind
{
    Model,
    Original
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// An entry of a choice list, with the text shown for it.
/// </summary>
public sealed record LengthOption<T>(T Value, string Label)
{
    public override string ToString() => Label;
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// The units and resolutions that can be chosen for a length group, and their display texts.
/// </summary>
public static class LengthSettingsOptions
{
    /// <summary>
    /// All units, for both groups: without a scale, the model unit is the only unit shown, so it can be any of them.
    /// </summary>
    public static IReadOnlyList<LengthOption<LengthUnit>> GetUnits()
    {
        var units = new[] { LengthUnit.Millimeter, LengthUnit.Centimeter, LengthUnit.Meter, LengthUnit.Inch, LengthUnit.FootInch };
        return units.Select(unit => new LengthOption<LengthUnit>(unit, UnitLabel(unit))).ToArray();
    }

    //--------------------------------------------------------------------------------------------------

    public static IReadOnlyList<LengthOption<Resolution>> GetResolutions(LengthGroupKind kind, LengthUnit unit)
    {
        var resolutions = new List<Resolution>();
        if (kind == LengthGroupKind.Original)
            resolutions.Add(Resolution.Auto);

        switch (unit)
        {
            case LengthUnit.Millimeter:
                resolutions.AddRange(new[] { 0.001, 0.01, 0.05, 0.1, 0.25, 0.5, 1.0 }.Select(Resolution.Decimal));
                break;

            case LengthUnit.Centimeter:
                resolutions.AddRange(new[] { 0.0001, 0.001, 0.005, 0.01, 0.025, 0.05, 0.1, 1.0 }.Select(Resolution.Decimal));
                break;

            case LengthUnit.Meter:
                resolutions.AddRange(new[] { 0.0001, 0.0005, 0.001, 0.01, 0.1 }.Select(Resolution.Decimal));
                break;

            case LengthUnit.Inch:
                resolutions.AddRange(new[] { 64, 32, 16, 8 }.Select(Resolution.Fraction));
                resolutions.AddRange(new[] { 0.001, 0.01, 0.1 }.Select(Resolution.Decimal));
                break;

            case LengthUnit.FootInch:
                resolutions.AddRange(new[] { 64, 32, 16, 8, 4, 2 }.Select(Resolution.Fraction));
                resolutions.AddRange(new[] { 1.0, 6.0 }.Select(Resolution.Decimal));
                resolutions.Add(Resolution.Foot);
                break;

            default:
                throw new NotImplementedException("Unknown length unit: " + unit);
        }

        return resolutions.Select(resolution => new LengthOption<Resolution>(resolution, ResolutionLabel(unit, resolution))).ToArray();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The settings a group gets when its unit is chosen: the unit's default resolution for model sizes, Auto for original sizes.
    /// </summary>
    public static LengthSettings ForUnit(LengthGroupKind kind, LengthUnit unit)
    {
        return new LengthSettings(unit, kind == LengthGroupKind.Model ? LengthSettings.DefaultResolution(unit) : Resolution.Auto);
    }

    //--------------------------------------------------------------------------------------------------

    public static string UnitLabel(LengthUnit unit)
    {
        return unit switch
        {
            LengthUnit.Millimeter => "mm",
            LengthUnit.Centimeter => "cm",
            LengthUnit.Meter => "m",
            LengthUnit.Inch => "in",
            LengthUnit.FootInch => "ft-in",
            _ => throw new NotImplementedException("Unknown length unit: " + unit)
        };
    }

    //--------------------------------------------------------------------------------------------------

    public static string ResolutionLabel(LengthUnit unit, Resolution resolution)
    {
        switch (resolution.Kind)
        {
            case ResolutionKind.Auto:
                return "Auto";

            case ResolutionKind.Foot:
                return "1'";

            case ResolutionKind.Fraction:
                return $"1/{resolution.Denominator}\"";

            case ResolutionKind.Decimal:
                string step = resolution.Step.ToString(CultureInfo.InvariantCulture);
                return unit switch
                {
                    LengthUnit.Millimeter => step + " mm",
                    LengthUnit.Centimeter => step + " cm",
                    LengthUnit.Meter => step + " m",
                    LengthUnit.Inch or LengthUnit.FootInch => step + "\"",
                    _ => throw new NotImplementedException("Unknown length unit: " + unit)
                };

            default:
                throw new NotImplementedException("Unknown resolution kind: " + resolution.Kind);
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The text of a whole group, like <c>mm, 0.01 mm</c>.
    /// </summary>
    public static string SettingsLabel(LengthSettings settings)
    {
        return settings == null ? "" : $"{UnitLabel(settings.Unit)}, {ResolutionLabel(settings.Unit, settings.Resolution)}";
    }
}
