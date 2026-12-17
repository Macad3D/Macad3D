using Macad.Common;
using Macad.Core.Drawing;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Drawings.Dimension;

[TestFixture]
public class DimensionTextFormatTests
{
    UnitSettings _PreviousSettings;

    [SetUp]
    public void SetUp()
    {
        Context.InitEmpty();
        _PreviousSettings = UnitSettings.Current;
    }

    [TearDown]
    public void TearDown()
    {
        UnitSettings.Current = _PreviousSettings;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DefaultUsesDocumentSettings()
    {
        Assert.That(DimensionTextFormat.Default.FormatLength(9.94), Is.EqualTo("9.94 mm"));
        Assert.That(DimensionTextFormat.Default.FormatAngle(44.3), Is.EqualTo("44.3°"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ResolutionAndUnit()
    {
        var format = new DimensionTextFormat
        {
            LengthResolution = Resolution.Decimal(0.1),
            AngleResolution = 1,
            ShowLengthUnit = false
        };
        Assert.That(format.FormatLength(9.94), Is.EqualTo("9.9"));
        Assert.That(format.FormatLength(6.98), Is.EqualTo("7.0"));
        Assert.That(format.FormatAngle(44.6), Is.EqualTo("45°"), "angles keep the degree sign");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AlwaysModelSize()
    {
        UnitSettings.Current = new UnitSettings(new LengthSettings(LengthUnit.Inch, Resolution.Fraction(16)),
                                                new LengthSettings(LengthUnit.Meter, Resolution.Auto),
                                                0.1, 87, DisplayMode.Original);
        Assert.That(DimensionTextFormat.Default.FormatLength(30), Is.EqualTo("1 3/16\""));

        // The resolution is in the model unit: 0.1 means 0.1" in an inch document
        var format = new DimensionTextFormat { LengthResolution = Resolution.Decimal(0.1) };
        Assert.That(format.FormatLength(30), Is.EqualTo("1.2\""));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ResolutionNotFittingTheUnitIsIgnored()
    {
        // A fraction makes no sense for mm: the document's resolution is used
        var format = new DimensionTextFormat { LengthResolution = Resolution.Fraction(16) };
        Assert.That(format.FormatLength(9.94), Is.EqualTo("9.94 mm"));
    }
}
