using Macad.Common;
using NUnit.Framework;

namespace Macad.Test.Core.Common;

[TestFixture]
public class QuantityFormatterTests
{
    #region Settings

    static readonly LengthSettings _Mm = new(LengthUnit.Millimeter, Resolution.Decimal(0.01));
    static readonly LengthSettings _MAuto = new(LengthUnit.Meter, Resolution.Auto);

    static UnitSettings _Settings(LengthSettings model = null, LengthSettings original = null, double? scale = null,
                                  DisplayMode mode = DisplayMode.Model, double angleResolution = 0.1)
    {
        return new UnitSettings(model ?? _Mm, original ?? _MAuto, angleResolution, scale, mode);
    }

    static string _Format(double value, QuantityKind kind, UnitSettings settings)
    {
        return QuantityFormatter.Format(value, kind, settings).ToString();
    }

    static string _Length(double value, LengthSettings model)
    {
        return _Format(value, QuantityKind.ScalableLength, _Settings(model));
    }

    static string _Original(double value, LengthSettings original, double scale = 87)
    {
        return _Format(value, QuantityKind.ScalableLength, _Settings(original: original, scale: scale, mode: DisplayMode.Original));
    }

    static double _Parse(string text, QuantityKind kind, UnitSettings settings)
    {
        Assert.That(QuantityFormatter.TryParse(text, kind, out double value, out string error, settings), Is.True, error);
        return value;
    }

    static void _ParseFails(string text, QuantityKind kind, UnitSettings settings)
    {
        Assert.That(QuantityFormatter.TryParse(text, kind, out _, out string error, settings), Is.False, $"'{text}' should not parse");
        Assert.That(error, Is.Not.Null.And.Not.Empty);
    }

    #endregion

    #region Formatting

    [Test]
    public void FormatMetric()
    {
        Assert.That(_Length(12.5, _Mm), Is.EqualTo("12.50 mm"));
        Assert.That(_Length(0, _Mm), Is.EqualTo("0.00 mm"));
        Assert.That(_Length(-0.001, _Mm), Is.EqualTo("0.00 mm"), "no negative zero");
        Assert.That(_Length(-3.456, _Mm), Is.EqualTo("-3.46 mm"));
        Assert.That(_Length(1234567.891, _Mm), Is.EqualTo("1234567.89 mm"), "no thousands separator");
        Assert.That(_Length(2.675, _Mm), Is.EqualTo("2.68 mm"), "no binary noise in rounding");
    }

    [Test]
    public void FormatRoundsToSteps()
    {
        var quarter = new LengthSettings(LengthUnit.Millimeter, Resolution.Decimal(0.25));
        Assert.That(_Length(8.125, quarter), Is.EqualTo("8.25 mm"), "ties away from zero");
        Assert.That(_Length(-8.125, quarter), Is.EqualTo("-8.25 mm"), "ties away from zero");
        Assert.That(_Length(8.1, quarter), Is.EqualTo("8.00 mm"));

        var half = new LengthSettings(LengthUnit.Millimeter, Resolution.Decimal(0.5));
        Assert.That(_Length(3.3, half), Is.EqualTo("3.5 mm"));

        var five = new LengthSettings(LengthUnit.Millimeter, Resolution.Decimal(5));
        Assert.That(_Length(12.4, five), Is.EqualTo("10 mm"));
    }

    [Test]
    public void FormatInches()
    {
        var sixteenth = new LengthSettings(LengthUnit.Inch, Resolution.Fraction(16));
        Assert.That(_Length(3.3125 * 25.4, sixteenth), Is.EqualTo("3 5/16\""));
        Assert.That(_Length(0.5 * 25.4, sixteenth), Is.EqualTo("1/2\""), "fractions are reduced");
        Assert.That(_Length(4 * 25.4, sixteenth), Is.EqualTo("4\""));
        Assert.That(_Length(0, sixteenth), Is.EqualTo("0\""));
        Assert.That(_Length(-0.25 * 25.4, sixteenth), Is.EqualTo("-1/4\""));

        var decimalInch = new LengthSettings(LengthUnit.Inch, Resolution.Decimal(0.01));
        Assert.That(_Length(3.3125 * 25.4, decimalInch), Is.EqualTo("3.31\""));
    }

    [Test]
    public void FormatFeetInches()
    {
        var feetInch = new LengthSettings(LengthUnit.FootInch, Resolution.Fraction(4));
        Assert.That(_Original((12 * 12 + 6.25) * 25.4 / 87, feetInch), Is.EqualTo("12' 6 1/4\""));
        Assert.That(_Original(6.25 * 25.4 / 87, feetInch), Is.EqualTo("6 1/4\""), "under a foot only inches");
        Assert.That(_Original(12 * 12 * 25.4 / 87, feetInch), Is.EqualTo("12' 0\""), "whole feet keep 0\"");
        Assert.That(_Original(11.9 * 12 * 25.4 / 87, feetInch), Is.EqualTo("11' 10 3/4\""));
        Assert.That(_Original(11.999 * 12 * 25.4 / 87, feetInch), Is.EqualTo("12' 0\""), "rounding carries into feet");

        var wholeInches = new LengthSettings(LengthUnit.FootInch, Resolution.Decimal(1));
        Assert.That(_Original(30 * 25.4 * 12 / 87, wholeInches), Is.EqualTo("30' 0\""));

        var feet = new LengthSettings(LengthUnit.FootInch, Resolution.Foot);
        Assert.That(_Original(12.4 * 12 * 25.4 / 87, feet), Is.EqualTo("12'"), "no inches at a resolution of 1'");
    }

    [Test]
    public void FormatAngle()
    {
        Assert.That(_Format(45, QuantityKind.Angle, _Settings()), Is.EqualTo("45.0°"));
        Assert.That(_Format(45, QuantityKind.Angle, _Settings(scale: 87, mode: DisplayMode.Original)), Is.EqualTo("45.0°"), "angles are never scaled");
        Assert.That(_Format(33.333, QuantityKind.Angle, _Settings(angleResolution: 1)), Is.EqualTo("33°"));
    }

    [Test]
    public void FormatOtherQuantities()
    {
        var settings = _Settings();
        Assert.That(_Format(12.4, QuantityKind.Percent, settings), Is.EqualTo("12 %"));
        Assert.That(_Format(3, QuantityKind.Count, settings), Is.EqualTo("3"));
        Assert.That(_Format(300, QuantityKind.DotsPerInch, settings), Is.EqualTo("300 dpi"));
        Assert.That(_Format(1.25, QuantityKind.Seconds, settings), Is.EqualTo("1.3 s"));
        Assert.That(_Format(640, QuantityKind.Pixels, settings), Is.EqualTo("640 px"));
    }

    [Test]
    public void FormatParts()
    {
        var result = QuantityFormatter.Format(30, QuantityKind.ScalableLength, _Settings(scale: 87, mode: DisplayMode.Original));
        Assert.That(result.Number, Is.EqualTo("2.6100"));
        Assert.That(result.Unit, Is.EqualTo("m"));
        Assert.That(result.DisplayMode, Is.EqualTo(DisplayMode.Original));

        result = QuantityFormatter.Format(30, QuantityKind.ScalableLength, _Settings(scale: 87, mode: DisplayMode.Model));
        Assert.That(result.ToString(), Is.EqualTo("30.00 mm"));
        Assert.That(result.DisplayMode, Is.EqualTo(DisplayMode.Model));
    }

    [Test]
    public void FormatOriginalSize()
    {
        Assert.That(_Original(0.3, _MAuto), Is.EqualTo("0.0260 m"), "Auto at 1:87 gives 0.0005 m");
        Assert.That(_Original(30, new LengthSettings(LengthUnit.Millimeter, Resolution.Auto)), Is.EqualTo("2610.0 mm"));

        // Without a scale, Original mode shows model sizes
        var noScale = _Settings(mode: DisplayMode.Original);
        var result = QuantityFormatter.Format(30, QuantityKind.ScalableLength, noScale);
        Assert.That(result.ToString(), Is.EqualTo("30.00 mm"));
        Assert.That(result.DisplayMode, Is.EqualTo(DisplayMode.Model));
    }

    [Test]
    public void DisplayModeIsModelWithoutScale()
    {
        Assert.That(_Settings(mode: DisplayMode.Original).DisplayMode, Is.EqualTo(DisplayMode.Model));
        Assert.That(_Settings(scale: 87, mode: DisplayMode.Original).DisplayMode, Is.EqualTo(DisplayMode.Original));
        Assert.That(_Settings(mode: DisplayMode.Original), Is.EqualTo(_Settings(mode: DisplayMode.Model)), "equal snapshots without a scale");
    }

    [Test]
    public void FormatFixedLengthIgnoresScale()
    {
        var result = QuantityFormatter.Format(3.5, QuantityKind.FixedLength, _Settings(scale: 87, mode: DisplayMode.Original));
        Assert.That(result.ToString(), Is.EqualTo("3.50 mm"));
        Assert.That(result.DisplayMode, Is.EqualTo(DisplayMode.Model));
    }

    [Test]
    public void FormatOtherSize()
    {
        Assert.That(QuantityFormatter.FormatOtherSize(0.3, QuantityKind.ScalableLength, _Settings(scale: 87)), Is.EqualTo("Original size: 0.0260 m"));
        Assert.That(QuantityFormatter.FormatOtherSize(0.3, QuantityKind.ScalableLength, _Settings(scale: 87, mode: DisplayMode.Original)), Is.EqualTo("Model size: 0.30 mm"));

        var inchModel = _Settings(new LengthSettings(LengthUnit.Inch, Resolution.Fraction(16)), scale: 87, mode: DisplayMode.Original);
        Assert.That(QuantityFormatter.FormatOtherSize(25.4, QuantityKind.ScalableLength, inchModel), Is.EqualTo("Model size: 1\""), "model size in the model unit");

        Assert.That(QuantityFormatter.FormatOtherSize(0.3, QuantityKind.ScalableLength, _Settings()), Is.Null, "no scale");
        Assert.That(QuantityFormatter.FormatOtherSize(0.3, QuantityKind.FixedLength, _Settings(scale: 87)), Is.Null);
        Assert.That(QuantityFormatter.FormatOtherSize(45, QuantityKind.Angle, _Settings(scale: 87)), Is.Null);
    }

    #endregion

    #region Auto resolution

    [Test]
    public void AutoResolution()
    {
        Assert.That(UnitSettings.AutoResolution(_Mm, LengthUnit.Meter, 87), Is.EqualTo(Resolution.Decimal(0.0005)));
        Assert.That(UnitSettings.AutoResolution(_Mm, LengthUnit.Millimeter, 87), Is.EqualTo(Resolution.Decimal(0.5)));
        Assert.That(UnitSettings.AutoResolution(_Mm, LengthUnit.Millimeter, 10), Is.EqualTo(Resolution.Decimal(0.1)));
        Assert.That(UnitSettings.AutoResolution(_Mm, LengthUnit.Millimeter, 22.5), Is.EqualTo(Resolution.Decimal(0.2)));
        Assert.That(UnitSettings.AutoResolution(_Mm, LengthUnit.FootInch, 87), Is.EqualTo(Resolution.Fraction(32)));

        var inch64 = new LengthSettings(LengthUnit.Inch, Resolution.Fraction(64));
        Assert.That(UnitSettings.AutoResolution(inch64, LengthUnit.FootInch, 87), Is.EqualTo(Resolution.Decimal(1)));
        Assert.That(UnitSettings.AutoResolution(inch64, LengthUnit.FootInch, 1000), Is.EqualTo(Resolution.Foot));
        Assert.That(UnitSettings.AutoResolution(inch64, LengthUnit.FootInch, 1), Is.EqualTo(Resolution.Fraction(64)), "never finer than 1/64\"");
    }

    [Test]
    public void EveryUnitForBothGroups()
    {
        // Without a scale, the model unit is the only unit, so it can also be m or ft-in
        var meter = new LengthSettings(LengthUnit.Meter, Resolution.Decimal(0.001));
        Assert.That(_Length(12500, meter), Is.EqualTo("12.500 m"));
        Assert.That(_Parse("12.5", QuantityKind.ScalableLength, _Settings(meter)), Is.EqualTo(12500).Within(1e-9));

        var footInch = new LengthSettings(LengthUnit.FootInch, Resolution.Fraction(4));
        Assert.That(_Length(3810, footInch), Is.EqualTo("12' 6\""));
        Assert.That(_Parse("12' 6\"", QuantityKind.ScalableLength, _Settings(footInch)), Is.EqualTo(3810).Within(1e-9));

        // Fixed lengths, like paper sizes, stay in mm or inches
        Assert.That(_Format(3.5, QuantityKind.FixedLength, _Settings(meter)), Is.EqualTo("3.50 mm"), "mm with the default resolution");
        Assert.That(_Parse("3.5", QuantityKind.FixedLength, _Settings(meter)), Is.EqualTo(3.5).Within(1e-9));
        Assert.That(_Format(3.175, QuantityKind.FixedLength, _Settings(footInch)), Is.EqualTo("1/8\""), "inches, at 1/64\"");
        Assert.That(_Format(3.175, QuantityKind.FixedLength, _Settings(new LengthSettings(LengthUnit.Inch, Resolution.Fraction(4)))), Is.EqualTo("1/4\""), "model resolution in inches");
        Assert.That(_Format(3.5, QuantityKind.FixedLength, _Settings(new LengthSettings(LengthUnit.Millimeter, Resolution.Decimal(0.1)))), Is.EqualTo("3.5 mm"), "model resolution in mm");

        // Centimetres, also for Auto original resolutions
        var centimeter = new LengthSettings(LengthUnit.Centimeter, Resolution.Decimal(0.001));
        Assert.That(_Length(12.5, centimeter), Is.EqualTo("1.250 cm"));
        Assert.That(_Parse("1.25", QuantityKind.ScalableLength, _Settings(centimeter)), Is.EqualTo(12.5).Within(1e-9));
        Assert.That(_Original(30, new LengthSettings(LengthUnit.Centimeter, Resolution.Auto)), Is.EqualTo("261.00 cm"), "0.01 mm x 87 = 0.087 cm, rounded down to 0.05 cm");
        Assert.That(_Format(3.5, QuantityKind.FixedLength, _Settings(centimeter)), Is.EqualTo("3.50 mm"), "fixed lengths in mm");

        // Original sizes can also be in inches
        Assert.That(_Original(25.4, new LengthSettings(LengthUnit.Inch, Resolution.Decimal(1))), Is.EqualTo("87\""));
    }

    [Test]
    public void HiddenUnits()
    {
        static UnitSettings __Hidden(LengthSettings model, double? scale = null, DisplayMode mode = DisplayMode.Model)
            => new(model, new LengthSettings(LengthUnit.Meter, Resolution.Decimal(0.0001)), 0.1, scale, mode, false);

        var mm = __Hidden(_Mm);
        var result = QuantityFormatter.Format(12.5, QuantityKind.ScalableLength, mm);
        Assert.That(result.ToString(), Is.EqualTo("12.50"));
        Assert.That(result.Unit, Is.Empty);
        Assert.That(_Format(80.9625, QuantityKind.ScalableLength, __Hidden(new LengthSettings(LengthUnit.Inch, Resolution.Fraction(16)))), Is.EqualTo("3 3/16"));
        Assert.That(_Format(3810, QuantityKind.ScalableLength, __Hidden(new LengthSettings(LengthUnit.FootInch, Resolution.Fraction(4)))), Is.EqualTo("12' 6\""), "ft-in keeps its marks");
        Assert.That(_Format(3.5, QuantityKind.FixedLength, mm), Is.EqualTo("3.50"));

        // Model and original sizes alike, and only lengths
        Assert.That(_Format(30, QuantityKind.ScalableLength, __Hidden(_Mm, 87, DisplayMode.Original)), Is.EqualTo("2.6100"));
        Assert.That(QuantityFormatter.FormatOtherSize(30, QuantityKind.ScalableLength, __Hidden(_Mm, 87)), Is.EqualTo("Original size: 2.6100"));
        Assert.That(_Format(45, QuantityKind.Angle, mm), Is.EqualTo("45.0°"));
        Assert.That(_Format(12, QuantityKind.Percent, mm), Is.EqualTo("12 %"));

        // Values are still read in the field unit, and other units are still accepted
        Assert.That(_Parse("12.5", QuantityKind.ScalableLength, mm), Is.EqualTo(12.5).Within(1e-9));
        Assert.That(_Parse("1 cm", QuantityKind.ScalableLength, mm), Is.EqualTo(10).Within(1e-9));
    }

    #endregion

    #region Parsing

    [Test]
    public void ParseBareNumberInFieldUnit()
    {
        Assert.That(_Parse("12.5", QuantityKind.ScalableLength, _Settings()), Is.EqualTo(12.5).Within(1e-9));
        Assert.That(_Parse(" -3 ", QuantityKind.ScalableLength, _Settings()), Is.EqualTo(-3).Within(1e-9));
        Assert.That(_Parse("2", QuantityKind.ScalableLength, _Settings(new LengthSettings(LengthUnit.Inch, Resolution.Fraction(16)))), Is.EqualTo(50.8).Within(1e-9));

        // In Original mode, 2.61 means 2.61 m at original size: 30 mm at 1:87
        var original = _Settings(scale: 87, mode: DisplayMode.Original);
        Assert.That(_Parse("2.61", QuantityKind.ScalableLength, original), Is.EqualTo(30).Within(1e-9));
        Assert.That(_Parse("26 mm", QuantityKind.ScalableLength, original), Is.EqualTo(26.0 / 87).Within(1e-9), "a unit keeps the field's size kind");

        // A fixed length is always read at model size
        Assert.That(_Parse("3.5", QuantityKind.FixedLength, original), Is.EqualTo(3.5).Within(1e-9));
    }

    [Test]
    public void ParseUnits()
    {
        var settings = _Settings();
        Assert.That(_Parse("12mm", QuantityKind.ScalableLength, settings), Is.EqualTo(12).Within(1e-9));
        Assert.That(_Parse("1.5 cm", QuantityKind.ScalableLength, settings), Is.EqualTo(15).Within(1e-9));
        Assert.That(_Parse("0.2 M", QuantityKind.ScalableLength, settings), Is.EqualTo(200).Within(1e-9), "units are not case-sensitive");
        Assert.That(_Parse("1in", QuantityKind.ScalableLength, settings), Is.EqualTo(25.4).Within(1e-9));
        Assert.That(_Parse("1\"", QuantityKind.ScalableLength, settings), Is.EqualTo(25.4).Within(1e-9));
        Assert.That(_Parse("1 ft", QuantityKind.ScalableLength, settings), Is.EqualTo(304.8).Within(1e-9));
        Assert.That(_Parse("2'", QuantityKind.ScalableLength, settings), Is.EqualTo(609.6).Within(1e-9));
    }

    [Test]
    public void ParseFractionsAndFeetInches()
    {
        var settings = _Settings();
        Assert.That(_Parse("3 5/16\"", QuantityKind.ScalableLength, settings), Is.EqualTo(3.3125 * 25.4).Within(1e-9));
        Assert.That(_Parse("3-5/16\"", QuantityKind.ScalableLength, settings), Is.EqualTo(3.3125 * 25.4).Within(1e-9));
        Assert.That(_Parse("5/16\"", QuantityKind.ScalableLength, settings), Is.EqualTo(0.3125 * 25.4).Within(1e-9));
        Assert.That(_Parse("5/16", QuantityKind.ScalableLength, settings), Is.EqualTo(0.3125).Within(1e-9), "a bare fraction is in the field unit");
        Assert.That(_Parse("12'", QuantityKind.ScalableLength, settings), Is.EqualTo(144 * 25.4).Within(1e-9));
        Assert.That(_Parse("12' 6\"", QuantityKind.ScalableLength, settings), Is.EqualTo(150 * 25.4).Within(1e-9));
        Assert.That(_Parse("12'6\"", QuantityKind.ScalableLength, settings), Is.EqualTo(150 * 25.4).Within(1e-9));
        Assert.That(_Parse("12' 6 1/4\"", QuantityKind.ScalableLength, settings), Is.EqualTo(150.25 * 25.4).Within(1e-9));
        Assert.That(_Parse("12ft 6in", QuantityKind.ScalableLength, settings), Is.EqualTo(150 * 25.4).Within(1e-9));
        Assert.That(_Parse("-1' 6\"", QuantityKind.ScalableLength, settings), Is.EqualTo(-18 * 25.4).Within(1e-9));

        // A bare number in a feet-inch field is inches
        var feetInch = _Settings(original: new LengthSettings(LengthUnit.FootInch, Resolution.Fraction(16)), scale: 87, mode: DisplayMode.Original);
        Assert.That(_Parse("6", QuantityKind.ScalableLength, feetInch), Is.EqualTo(6 * 25.4 / 87).Within(1e-9));
    }

    [Test]
    public void ParseDecimalComma()
    {
        Assert.That(_Parse("1,5", QuantityKind.ScalableLength, _Settings()), Is.EqualTo(1.5).Within(1e-9), "a comma is a decimal point, not a thousands separator");
        _ParseFails("1,234.5", QuantityKind.ScalableLength, _Settings());
    }

    [Test]
    public void ParseAngle()
    {
        var settings = _Settings(scale: 87, mode: DisplayMode.Original);
        Assert.That(_Parse("45", QuantityKind.Angle, settings), Is.EqualTo(45).Within(1e-9), "angles are never scaled");
        Assert.That(_Parse("45°", QuantityKind.Angle, settings), Is.EqualTo(45).Within(1e-9));
        Assert.That(_Parse("45 deg", QuantityKind.Angle, settings), Is.EqualTo(45).Within(1e-9));
        Assert.That(_Parse("1 rad", QuantityKind.Angle, settings), Is.EqualTo(57.29577951308232).Within(1e-9));
        _ParseFails("45 mm", QuantityKind.Angle, settings);
        _ParseFails("12' 6\"", QuantityKind.Angle, settings);
    }

    [Test]
    public void ParseOtherQuantities()
    {
        var settings = _Settings();
        Assert.That(_Parse("50%", QuantityKind.Percent, settings), Is.EqualTo(50).Within(1e-9));
        Assert.That(_Parse("50", QuantityKind.Percent, settings), Is.EqualTo(50).Within(1e-9));
        Assert.That(_Parse("300 dpi", QuantityKind.DotsPerInch, settings), Is.EqualTo(300).Within(1e-9));
        Assert.That(_Parse("1.5s", QuantityKind.Seconds, settings), Is.EqualTo(1.5).Within(1e-9));
        Assert.That(_Parse("4", QuantityKind.Count, settings), Is.EqualTo(4).Within(1e-9));
        _ParseFails("50 mm", QuantityKind.Percent, settings);
        _ParseFails("4 px", QuantityKind.Count, settings);
    }

    [Test]
    public void ParseExpressions()
    {
        var settings = _Settings();
        Assert.That(_Parse("=2*3", QuantityKind.ScalableLength, settings), Is.EqualTo(6).Within(1e-9));
        Assert.That(_Parse("=30mm + 1in", QuantityKind.ScalableLength, settings), Is.EqualTo(55.4).Within(1e-9));
        Assert.That(_Parse("=12'6\" / 2", QuantityKind.ScalableLength, settings), Is.EqualTo(75 * 25.4).Within(1e-9));
        Assert.That(_Parse("=1 cm * 3", QuantityKind.ScalableLength, settings), Is.EqualTo(30).Within(1e-9));

        // The result is in the unit and size the field shows
        var original = _Settings(scale: 87, mode: DisplayMode.Original);
        Assert.That(_Parse("=2 + 0.61", QuantityKind.ScalableLength, original), Is.EqualTo(30).Within(1e-9));

        Assert.That(_Parse("=90 - 1 rad", QuantityKind.Angle, settings), Is.EqualTo(90 - 57.29577951308232).Within(1e-9));
        Assert.That(_Parse("=max(2; 3)", QuantityKind.Count, settings), Is.EqualTo(3).Within(1e-9), "the evaluator separates arguments with ';'");
        Assert.That(_Parse("=1,5 * 2", QuantityKind.ScalableLength, settings), Is.EqualTo(3).Within(1e-9), "a comma is a decimal point in expressions, too");

        _ParseFails("=2 + 3 mm", QuantityKind.Angle, settings);
        _ParseFails("=2 +* 3", QuantityKind.ScalableLength, settings);
    }

    [Test]
    public void ParseInvalid()
    {
        var settings = _Settings();
        _ParseFails("", QuantityKind.ScalableLength, settings);
        _ParseFails("abc", QuantityKind.ScalableLength, settings);
        _ParseFails("12 6", QuantityKind.ScalableLength, settings);
        _ParseFails("12mm 6\"", QuantityKind.ScalableLength, settings);
        _ParseFails("5/0\"", QuantityKind.ScalableLength, settings);
        _ParseFails("1.2.3", QuantityKind.ScalableLength, settings);
    }

    #endregion

    #region Round trip

    [TestCase(LengthUnit.Millimeter, ResolutionKind.Decimal, 0.01)]
    [TestCase(LengthUnit.Millimeter, ResolutionKind.Decimal, 0.25)]
    [TestCase(LengthUnit.Inch, ResolutionKind.Fraction, 16)]
    [TestCase(LengthUnit.Inch, ResolutionKind.Decimal, 0.01)]
    public void RoundTripModelSize(LengthUnit unit, ResolutionKind kind, double resolution)
    {
        var res = kind == ResolutionKind.Fraction ? Resolution.Fraction((int)resolution) : Resolution.Decimal(resolution);
        var settings = _Settings(new LengthSettings(unit, res));
        double stepMm = (kind == ResolutionKind.Fraction ? 1.0 / resolution : resolution) * (unit == LengthUnit.Millimeter ? 1 : 25.4);

        foreach (double value in new[] { 0.0, 0.3, 1.0, 12.5, 30.0, 123.456, -7.89, 1000.0 })
        {
            string text = _Format(value, QuantityKind.ScalableLength, settings);
            double parsed = _Parse(text, QuantityKind.ScalableLength, settings);
            Assert.That(parsed, Is.EqualTo(value).Within(stepMm / 2 + 1e-9), $"'{text}'");

            // Parsing the displayed value and formatting it again gives the same text
            Assert.That(_Format(parsed, QuantityKind.ScalableLength, settings), Is.EqualTo(text));
        }
    }

    [TestCase(LengthUnit.Meter)]
    [TestCase(LengthUnit.Millimeter)]
    [TestCase(LengthUnit.FootInch)]
    public void RoundTripOriginalSize(LengthUnit unit)
    {
        var settings = _Settings(original: new LengthSettings(unit, Resolution.Auto), scale: 87, mode: DisplayMode.Original);
        foreach (double value in new[] { 0.3, 30.0, 123.456, 1000.0 })
        {
            string text = _Format(value, QuantityKind.ScalableLength, settings);
            double parsed = _Parse(text, QuantityKind.ScalableLength, settings);
            Assert.That(_Format(parsed, QuantityKind.ScalableLength, settings), Is.EqualTo(text), $"'{text}'");
        }
    }

    #endregion

    #region Current

    [Test]
    public void CurrentRaisesChanged()
    {
        var previous = UnitSettings.Current;
        int count = 0;
        void Handler(object sender, System.EventArgs args) => count++;
        UnitSettings.CurrentChanged += Handler;
        try
        {
            UnitSettings.Current = _Settings(scale: 87);
            Assert.That(count, Is.EqualTo(1));

            UnitSettings.Current = _Settings(scale: 87);
            Assert.That(count, Is.EqualTo(1), "equal settings don't raise the event");

            UnitSettings.Current = null;
            Assert.That(UnitSettings.Current, Is.EqualTo(UnitSettings.Default));
            Assert.That(count, Is.EqualTo(2));
        }
        finally
        {
            UnitSettings.CurrentChanged -= Handler;
            UnitSettings.Current = previous;
        }
    }

    #endregion
}
