using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Macad.Common;

/// <summary>
/// A formatted quantity, split into parts so that surfaces can style them
/// (an original size is dot-underlined).
/// </summary>
public readonly struct FormattedQuantity
{
    /// <summary>The number, including the sign and, for feet-inch, the feet part (<c>12' 6 1/4</c>).</summary>
    public string Number { get; }

    /// <summary>The unit symbol, or empty for counts.</summary>
    public string Unit { get; }

    /// <summary>The text between number and unit: a space, or nothing for °, " and '.</summary>
    public string Separator { get; }

    /// <summary>Whether the value is shown at model size or original size. Always Model for everything but scalable lengths.</summary>
    public DisplayMode DisplayMode { get; }

    public FormattedQuantity(string number, string unit, string separator, DisplayMode displayMode)
    {
        Number = number;
        Unit = unit;
        Separator = separator;
        DisplayMode = displayMode;
    }

    public override string ToString()
    {
        return Unit.Length == 0 ? Number : Number + Separator + Unit;
    }
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Formats and parses every displayed and typed quantity. Values are always passed in and returned at
/// model size, in millimetres or degrees. See CONTEXT.md for the vocabulary.
/// </summary>
public static class QuantityFormatter
{
    #region Formatting

    /// <summary>
    /// Formats a model-size value for display, using <see cref="UnitSettings.Current"/> unless other settings are given.
    /// </summary>
    public static FormattedQuantity Format(double value, QuantityKind kind, UnitSettings settings = null)
    {
        settings ??= UnitSettings.Current;
        switch (kind)
        {
            case QuantityKind.ScalableLength:
            case QuantityKind.FixedLength:
                var field = _LengthField(kind, settings);
                return _FormatLength(value * field.Factor, field.Unit, field.Resolution, field.DisplayMode, settings.ShowLengthUnits);

            case QuantityKind.Angle:
                return new FormattedQuantity(_FormatDecimal(value, (decimal)settings.AngleResolution), "°", "", DisplayMode.Model);

            default:
                var other = _OtherQuantities[kind];
                return new FormattedQuantity(_FormatDecimal(value, other.Step), other.Symbol, " ", DisplayMode.Model);
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The text shown in the tooltip of a value: the size that is not displayed, like <c>Model size: 0.30 mm</c>.
    /// Returns null if there is nothing to show: for fixed lengths, angles, other quantities and documents without a scale.
    /// </summary>
    public static string FormatOtherSize(double value, QuantityKind kind, UnitSettings settings = null)
    {
        settings ??= UnitSettings.Current;
        if (kind != QuantityKind.ScalableLength || !settings.Scale.HasValue)
            return null;

        if (settings.DisplayMode == DisplayMode.Original)
        {
            return "Model size: " + _FormatLength(value / UnitConversion.MillimetersPer(settings.Model.Unit),
                                                  settings.Model.Unit, settings.Model.Resolution, DisplayMode.Model, settings.ShowLengthUnits);
        }

        return "Original size: " + _FormatLength(value * settings.Scale.Value / UnitConversion.MillimetersPer(settings.Original.Unit),
                                                   settings.Original.Unit, settings.EffectiveOriginalResolution, DisplayMode.Original, settings.ShowLengthUnits);
    }

    //--------------------------------------------------------------------------------------------------

    static FormattedQuantity _FormatLength(double valueInUnit, LengthUnit unit, Resolution resolution, DisplayMode displayMode, bool showUnit)
    {
        switch (unit)
        {
            case LengthUnit.Millimeter:
                return _WithUnit(_FormatDecimal(valueInUnit, resolution.StepInUnit), "mm", " ", displayMode, showUnit);

            case LengthUnit.Centimeter:
                return _WithUnit(_FormatDecimal(valueInUnit, resolution.StepInUnit), "cm", " ", displayMode, showUnit);

            case LengthUnit.Meter:
                return _WithUnit(_FormatDecimal(valueInUnit, resolution.StepInUnit), "m", " ", displayMode, showUnit);

            case LengthUnit.Inch:
                return _WithUnit(_FormatInches(valueInUnit, resolution), "\"", "", displayMode, showUnit);

            case LengthUnit.FootInch:
                return _FormatFeetInches(valueInUnit, resolution, displayMode);

            default:
                throw new NotImplementedException("Unknown length unit: " + unit);
        }
    }

    //--------------------------------------------------------------------------------------------------

    static FormattedQuantity _WithUnit(string number, string unit, string separator, DisplayMode displayMode, bool showUnit)
    {
        return showUnit
                   ? new FormattedQuantity(number, unit, separator, displayMode)
                   : new FormattedQuantity(number, "", "", displayMode);
    }

    //--------------------------------------------------------------------------------------------------

    static FormattedQuantity _FormatFeetInches(double inches, Resolution resolution, DisplayMode displayMode)
    {
        if (resolution.Kind == ResolutionKind.Foot)
        {
            return new FormattedQuantity(_FormatDecimal(inches / 12.0, 1m), "'", "", displayMode);
        }

        var step = resolution.StepInUnit;
        var ticks = _RoundTicks(inches, step);
        if (ticks == null)
            return new FormattedQuantity(_FormatDecimal(inches, step), "\"", "", displayMode);

        string sign = ticks.Value < 0 ? "-" : "";
        decimal rounded = Math.Abs(ticks.Value) * step;
        decimal feet = Math.Floor(rounded / 12m);
        decimal remainder = rounded - feet * 12m;
        string inchText = resolution.Kind == ResolutionKind.Fraction
                              ? _FormatFraction(remainder, resolution.Denominator)
                              : remainder.ToString("F" + _DecimalsOf(step), CultureInfo.InvariantCulture);

        string number = feet > 0 ? $"{sign}{feet.ToString("F0", CultureInfo.InvariantCulture)}' {inchText}" : sign + inchText;
        return new FormattedQuantity(number, "\"", "", displayMode);
    }

    //--------------------------------------------------------------------------------------------------

    static string _FormatInches(double inches, Resolution resolution)
    {
        if (resolution.Kind != ResolutionKind.Fraction)
            return _FormatDecimal(inches, resolution.StepInUnit);

        var ticks = _RoundTicks(inches, resolution.StepInUnit);
        if (ticks == null)
            return _FormatDecimal(inches, 0.001m);

        string sign = ticks.Value < 0 ? "-" : "";
        return sign + _FormatFraction(Math.Abs(ticks.Value) * resolution.StepInUnit, resolution.Denominator);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Formats a non-negative value that is already a multiple of 1/denominator, like <c>3 5/16</c>.
    /// </summary>
    static string _FormatFraction(decimal value, int denominator)
    {
        long numerator = (long)Math.Round(value * denominator);
        long whole = numerator / denominator;
        long rest = numerator % denominator;
        if (rest == 0)
            return whole.ToString(CultureInfo.InvariantCulture);

        long gcd = _Gcd(rest, denominator);
        string fraction = $"{rest / gcd}/{denominator / gcd}";
        return whole > 0 ? $"{whole} {fraction}" : fraction;
    }

    static long _Gcd(long a, long b)
    {
        while (b != 0)
        {
            (a, b) = (b, a % b);
        }
        return a;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Rounds to the step, ties away from zero, and shows as many decimals as the step has.
    /// Never shows a negative zero.
    /// </summary>
    static string _FormatDecimal(double value, decimal step)
    {
        int decimals = _DecimalsOf(step);
        var ticks = _RoundTicks(value, step);
        if (ticks == null)
        {
            // Out of the decimal range, or not a number: fall back to double formatting
            return double.IsFinite(value) ? value.ToString("F" + decimals, CultureInfo.InvariantCulture) : value.ToString(CultureInfo.InvariantCulture);
        }

        decimal rounded = ticks.Value * step;
        string text = rounded.ToString("F" + decimals, CultureInfo.InvariantCulture);
        return ticks.Value == 0 && text.StartsWith("-") ? text.Substring(1) : text;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The number of steps the value is rounded to, or null if it can't be computed as a decimal.
    /// Decimal arithmetic avoids binary noise like 2.675 / 0.01 = 267.49999.
    /// </summary>
    static decimal? _RoundTicks(double value, decimal step)
    {
        if (!double.IsFinite(value) || Math.Abs(value) > 1e15)
            return null;

        try
        {
            return Math.Round((decimal)value / step, MidpointRounding.AwayFromZero);
        }
        catch (OverflowException)
        {
            return null;
        }
    }

    //--------------------------------------------------------------------------------------------------

    static int _DecimalsOf(decimal step)
    {
        string text = step.ToString("0.############################", CultureInfo.InvariantCulture); // without trailing zeros
        int dot = text.IndexOf('.');
        return dot < 0 ? 0 : text.Length - dot - 1;
    }

    #endregion

    #region Parsing

    /// <summary>
    /// Parses typed text into a model-size value (mm or degrees), using <see cref="UnitSettings.Current"/> unless
    /// other settings are given. A bare number is read in the unit and size the field currently shows.
    /// Text starting with <c>=</c> is an expression; its numbers may carry units.
    /// </summary>
    public static bool TryParse(string text, QuantityKind kind, out double value, out string error, UnitSettings settings = null)
    {
        settings ??= UnitSettings.Current;
        value = 0;
        error = null;

        if (string.IsNullOrWhiteSpace(text))
        {
            error = "Enter a value.";
            return false;
        }

        // A comma is a decimal point; there are no thousands separators. The evaluator separates
        // function arguments with ';', so this is safe in expressions, too.
        text = text.Trim().Replace(',', '.');
        double? result = text.StartsWith("=")
                             ? _ParseExpression(text.Substring(1), kind, settings, out error)
                             : _ParsePlain(text, kind, settings, out error);
        if (!result.HasValue || !double.IsFinite(result.Value))
        {
            error ??= "The value is not a valid number.";
            return false;
        }

        value = result.Value;
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    const string _NumberPattern = @"\d+(?:\.\d*)?|\.\d+";
    const string _LengthUnitPattern = @"mm|cm|m|in|ft|""|'|″|′";

    static readonly Regex _LengthRegex = new(
        @"^(?<sign>[+-])?\s*" +
        $@"(?:(?<w1>{_NumberPattern})(?:(?:\s+|\s*-\s*)(?<n1>\d+)\s*/\s*(?<d1>\d+))?|(?<n1>\d+)\s*/\s*(?<d1>\d+))" +
        $@"\s*(?<u1>{_LengthUnitPattern})?" +
        $@"(?:\s*(?:(?<w2>{_NumberPattern})(?:(?:\s+|\s*-\s*)(?<n2>\d+)\s*/\s*(?<d2>\d+))?|(?<n2>\d+)\s*/\s*(?<d2>\d+))" +
        @"\s*(?<u2>in|""|″)?)?\s*$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    static readonly Regex _AngleRegex = new(
        $@"^(?<sign>[+-])?\s*(?<v>{_NumberPattern})\s*(?<u>°|deg|rad)?\s*$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    //--------------------------------------------------------------------------------------------------

    static double? _ParsePlain(string text, QuantityKind kind, UnitSettings settings, out string error)
    {
        error = null;
        switch (kind)
        {
            case QuantityKind.ScalableLength:
            case QuantityKind.FixedLength:
                return _ParseLength(text, kind, settings, out error);

            case QuantityKind.Angle:
                var angleMatch = _AngleRegex.Match(text);
                if (!angleMatch.Success)
                {
                    error = $"'{text}' is not a valid angle.";
                    return null;
                }
                double angle = _Number(angleMatch.Groups["v"].Value);
                if (angleMatch.Groups["u"].Value.Equals("rad", StringComparison.OrdinalIgnoreCase))
                    angle = angle.ToDeg();
                return angleMatch.Groups["sign"].Value == "-" ? -angle : angle;

            default:
                var other = _OtherQuantities[kind];
                string pattern = other.Symbol.Length > 0
                                     ? $@"^(?<sign>[+-])?\s*(?<v>{_NumberPattern})\s*(?:{Regex.Escape(other.Symbol)})?\s*$"
                                     : $@"^(?<sign>[+-])?\s*(?<v>{_NumberPattern})\s*$";
                var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
                if (!match.Success)
                {
                    error = $"'{text}' is not a valid value.";
                    return null;
                }
                double number = _Number(match.Groups["v"].Value);
                return match.Groups["sign"].Value == "-" ? -number : number;
        }
    }

    //--------------------------------------------------------------------------------------------------

    static double? _ParseLength(string text, QuantityKind kind, UnitSettings settings, out string error)
    {
        error = null;
        var match = _LengthRegex.Match(text);
        if (!match.Success)
        {
            error = $"'{text}' is not a valid length.";
            return null;
        }

        var field = _LengthField(kind, settings);
        double fieldUnitMm = UnitConversion.MillimetersPer(field.Unit);

        string unit1 = match.Groups["u1"].Value.ToLowerInvariant();
        double magnitude1 = _Magnitude(match, "1");
        double valueMm;

        if (match.Groups["w2"].Success || match.Groups["n2"].Success)
        {
            // Feet and inches: the first part must be feet
            if (unit1 != "ft" && unit1 != "'" && unit1 != "′")
            {
                error = $"'{text}' is not a valid length. Only feet can be followed by inches, like 12' 6\".";
                return null;
            }
            valueMm = magnitude1 * 304.8 + _Magnitude(match, "2") * 25.4;
        }
        else
        {
            valueMm = unit1.Length == 0 ? magnitude1 * fieldUnitMm : magnitude1 * _MillimetersPerTypedUnit(unit1);
        }

        if (match.Groups["sign"].Value == "-")
            valueMm = -valueMm;

        // The field shows modelMm * Factor in its unit; convert back from the size the field shows to model size
        return valueMm / (field.Factor * fieldUnitMm);
    }

    //--------------------------------------------------------------------------------------------------

    static double _Magnitude(Match match, string index)
    {
        double whole = match.Groups["w" + index].Success ? _Number(match.Groups["w" + index].Value) : 0;
        if (match.Groups["n" + index].Success)
        {
            double denominator = _Number(match.Groups["d" + index].Value);
            if (denominator == 0)
                return double.NaN;
            whole += _Number(match.Groups["n" + index].Value) / denominator;
        }
        return whole;
    }

    //--------------------------------------------------------------------------------------------------

    static double _MillimetersPerTypedUnit(string unit)
    {
        return unit switch
        {
            "mm" => 1.0,
            "cm" => 10.0,
            "m" => 1000.0,
            "in" or "\"" or "″" => 25.4,
            "ft" or "'" or "′" => 304.8,
            _ => throw new ArgumentException("Unknown length unit: " + unit)
        };
    }

    //--------------------------------------------------------------------------------------------------

    static double _Number(string text)
    {
        return double.Parse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture);
    }

    //--------------------------------------------------------------------------------------------------

    static readonly Regex _ExpressionFeetInchRegex = new(
        $@"(?<f>{_NumberPattern})\s*(?:ft|'|′)\s*(?<i>{_NumberPattern})\s*(?:in|""|″)(?![a-z_])",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    static readonly Regex _ExpressionUnitRegex = new(
        $@"(?<v>{_NumberPattern})\s*(?<u>mm|cm|m|in|ft|deg|rad|°|""|'|″|′)(?![a-z_])",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    /// <summary>
    /// Converts every number with a unit to a plain number in the unit of the field, then evaluates the expression.
    /// The result is in the unit and size the field shows.
    /// </summary>
    static double? _ParseExpression(string expression, QuantityKind kind, UnitSettings settings, out string error)
    {
        error = null;
        bool isLength = kind is QuantityKind.ScalableLength or QuantityKind.FixedLength;
        bool isAngle = kind == QuantityKind.Angle;
        double fieldUnitMm = 1.0, factor = 1.0;
        if (isLength)
        {
            var field = _LengthField(kind, settings);
            fieldUnitMm = UnitConversion.MillimetersPer(field.Unit);
            factor = field.Factor;
        }

        string unitError = null;
        string converted = expression;

        if (isLength)
        {
            converted = _ExpressionFeetInchRegex.Replace(converted, m =>
            {
                double mm = _Number(m.Groups["f"].Value) * 304.8 + _Number(m.Groups["i"].Value) * 25.4;
                return _ExpressionNumber(mm / fieldUnitMm);
            });
        }

        converted = _ExpressionUnitRegex.Replace(converted, m =>
        {
            string unit = m.Groups["u"].Value.ToLowerInvariant();
            double number = _Number(m.Groups["v"].Value);
            bool isAngleUnit = unit is "deg" or "rad" or "°";

            if (isLength && !isAngleUnit)
                return _ExpressionNumber(number * _MillimetersPerTypedUnit(unit) / fieldUnitMm);
            if (isAngle && isAngleUnit)
                return _ExpressionNumber(unit == "rad" ? number.ToDeg() : number);

            unitError ??= $"The unit '{m.Groups["u"].Value}' can't be used here.";
            return m.Value;
        });

        if (unitError != null)
        {
            error = unitError;
            return null;
        }

        double? result = Evaluator.Evaluator.EvaluateExpression(converted, out string description);
        if (!result.HasValue)
        {
            error = description;
            return null;
        }

        return isLength ? result.Value / factor : result.Value;
    }

    static string _ExpressionNumber(double value)
    {
        return "(" + value.ToString("R", CultureInfo.InvariantCulture) + ")";
    }

    #endregion

    #region Helpers

    /// <summary>
    /// How a length field shows values: its unit, its resolution, whether it shows model or original size, and the
    /// factor that turns model millimetres into the displayed number.
    /// </summary>
    readonly record struct _LengthFieldInfo(LengthUnit Unit, Resolution Resolution, DisplayMode DisplayMode, double Factor);

    static _LengthFieldInfo _LengthField(QuantityKind kind, UnitSettings settings)
    {
        // DisplayMode is only Original if the settings have a scale
        if (kind == QuantityKind.ScalableLength && settings.DisplayMode == DisplayMode.Original)
        {
            return new _LengthFieldInfo(settings.Original.Unit, settings.EffectiveOriginalResolution, DisplayMode.Original,
                                        settings.Scale!.Value / UnitConversion.MillimetersPer(settings.Original.Unit));
        }

        if (kind == QuantityKind.FixedLength)
        {
            var fixedLength = FixedLengthSettings(settings.Model);
            return new _LengthFieldInfo(fixedLength.Unit, fixedLength.Resolution, DisplayMode.Model,
                                        1.0 / UnitConversion.MillimetersPer(fixedLength.Unit));
        }

        return new _LengthFieldInfo(settings.Model.Unit, settings.Model.Resolution, DisplayMode.Model,
                                    1.0 / UnitConversion.MillimetersPer(settings.Model.Unit));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Unit and resolution of fixed lengths, like paper or font sizes: mm with a metric model unit, inches with an
    /// imperial one, so they never show as fractions of a metre or a foot. They keep the model resolution if the
    /// model unit is mm or in, and get the unit's default resolution otherwise.
    /// </summary>
    public static LengthSettings FixedLengthSettings(LengthSettings model)
    {
        var unit = model.Unit switch
        {
            LengthUnit.Millimeter or LengthUnit.Centimeter or LengthUnit.Meter => LengthUnit.Millimeter,
            LengthUnit.Inch or LengthUnit.FootInch => LengthUnit.Inch,
            _ => throw new NotImplementedException("Unknown length unit: " + model.Unit)
        };
        return unit == model.Unit ? model : new LengthSettings(unit, LengthSettings.DefaultResolution(unit));
    }

    //--------------------------------------------------------------------------------------------------

    readonly record struct _OtherQuantity(string Symbol, decimal Step);

    static readonly System.Collections.Generic.Dictionary<QuantityKind, _OtherQuantity> _OtherQuantities = new()
    {
        [QuantityKind.Percent] = new("%", 1m),
        [QuantityKind.Count] = new("", 1m),
        [QuantityKind.DotsPerInch] = new("dpi", 1m),
        [QuantityKind.Seconds] = new("s", 0.1m),
        [QuantityKind.Pixels] = new("px", 1m),
    };

    #endregion
}
