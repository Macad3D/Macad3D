using System.Linq;
using System.Windows.Media;
using Macad.Presentation;
using NUnit.Framework;

namespace Macad.Test.App.Presentation;

[TestFixture]
public class ColorNameTests
{
    [Test]
    public void EveryPaletteColorHasItsOwnName()
    {
        // Also ensures that no two palette colors share the same RGB value
        Assert.Multiple(() =>
        {
            foreach (var paletteColor in Palette.Colors)
            {
                Assert.That(ColorName.Of(paletteColor.Color), Is.EqualTo(paletteColor.Name));
            }
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PaletteColorNameIsHueAndShade()
    {
        var blue = Palette.Colors.First(c => c.Hue == "Blue" && c.Shade == 600);

        Assert.That(ColorName.Of(blue.Color), Is.EqualTo("Blue 600"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WhiteAndBlackAreNotInPalette()
    {
        Assert.That(Palette.Find(Colors.White), Is.Null);
        Assert.That(Palette.Find(Colors.Black), Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(0x00, 0x00, 0x00, "Black")]
    [TestCase(0xFF, 0xFF, 0xFF, "White")]
    [TestCase(0xFF, 0x00, 0x00, "Red")]
    [TestCase(0x00, 0xFF, 0x00, "Green")]
    [TestCase(0x00, 0x00, 0xFF, "Blue")]
    [TestCase(0xFF, 0xFF, 0x00, "Yellow")]
    public void PureColorsHaveNames(byte r, byte g, byte b, string name)
    {
        Assert.That(ColorName.Of(Color.FromRgb(r, g, b)), Is.EqualTo(name));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ColorJustInsideThresholdIsApproximate()
    {
        // Gray 500 is #8C8C8C, #929292 is about 0.0199 away in Oklab
        Assert.That(ColorName.Of(Color.FromRgb(0x92, 0x92, 0x92)), Is.EqualTo("≈ Gray 500"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ColorJustOutsideThresholdIsHex()
    {
        // Gray 500 is #8C8C8C, #939393 is about 0.0232 away in Oklab
        Assert.That(ColorName.Of(Color.FromRgb(0x93, 0x93, 0x93)), Is.EqualTo("#939393"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExactPaletteColorCanBeFound()
    {
        var blue = Palette.Colors.First(c => c.Hue == "Blue" && c.Shade == 600);

        Assert.That(Palette.Find(blue.Color), Is.SameAs(blue));
        Assert.That(Palette.Find(Color.FromRgb(0x93, 0x93, 0x93)), Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase("#1A2B3C", 0x1A, 0x2B, 0x3C)]
    [TestCase("1a2b3c", 0x1A, 0x2B, 0x3C)]
    [TestCase(" #FFFFFF ", 0xFF, 0xFF, 0xFF)]
    public void HexInputIsParsed(string text, byte r, byte g, byte b)
    {
        Assert.That(ColorPickerPanel.TryParseHex(text, out var color), Is.True);
        Assert.That(color, Is.EqualTo(Color.FromRgb(r, g, b)));
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase("")]
    [TestCase("#ABC")]
    [TestCase("#12345G")]
    [TestCase("Red")]
    [TestCase("#FF112233")]
    public void InvalidHexInputIsRejected(string text)
    {
        Assert.That(ColorPickerPanel.TryParseHex(text, out _), Is.False);
    }
}
