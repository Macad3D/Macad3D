using System;
using System.Windows.Media;

namespace Macad.Build.Imaging;

/// <summary>
/// Color in the perceptual OKLCH color space. Changing the lightness keeps the visual impression of the hue.
/// See https://bottosson.github.io/posts/oklab
/// </summary>
readonly record struct OklchColor(double Lightness, double Chroma, double Hue)
{
    const double _GamutTolerance = 0.001;
    const double _GamutChromaStep = 0.97;

    //--------------------------------------------------------------------------------------------------

    public static OklchColor FromColor(Color color)
    {
        double r = _ToLinear(color.R / 255.0);
        double g = _ToLinear(color.G / 255.0);
        double b = _ToLinear(color.B / 255.0);

        double l = Math.Cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b);
        double m = Math.Cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b);
        double s = Math.Cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b);

        double labL = 0.2104542553 * l + 0.7936177850 * m - 0.0040720468 * s;
        double labA = 1.9779984951 * l - 2.4285922050 * m + 0.4505937099 * s;
        double labB = 0.0259040371 * l + 0.7827717662 * m - 0.8086757660 * s;

        return new OklchColor(labL, Math.Sqrt(labA * labA + labB * labB), Math.Atan2(labB, labA));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Converts to sRGB. The chroma is reduced if the color cannot be displayed otherwise.
    /// </summary>
    public Color ToColor(byte alpha)
    {
        double chroma = Chroma;
        var (r, g, b) = _ToLinearRgb(chroma);
        while (chroma > _GamutTolerance && !(_IsInGamut(r) && _IsInGamut(g) && _IsInGamut(b)))
        {
            chroma *= _GamutChromaStep;
            (r, g, b) = _ToLinearRgb(chroma);
        }

        return Color.FromArgb(alpha, _ToByte(r), _ToByte(g), _ToByte(b));
    }

    //--------------------------------------------------------------------------------------------------

    (double r, double g, double b) _ToLinearRgb(double chroma)
    {
        double labA = chroma * Math.Cos(Hue);
        double labB = chroma * Math.Sin(Hue);

        double l = Math.Pow(Lightness + 0.3963377774 * labA + 0.2158037573 * labB, 3);
        double m = Math.Pow(Lightness - 0.1055613458 * labA - 0.0638541728 * labB, 3);
        double s = Math.Pow(Lightness - 0.0894841775 * labA - 1.2914855480 * labB, 3);

        return (+4.0767416621 * l - 3.3077115913 * m + 0.2309699292 * s,
                -1.2684380046 * l + 2.6097574011 * m - 0.3413193965 * s,
                -0.0041960863 * l - 0.7034186147 * m + 1.7076147010 * s);
    }

    //--------------------------------------------------------------------------------------------------

    static bool _IsInGamut(double value)
    {
        return value is >= -_GamutTolerance and <= 1.0 + _GamutTolerance;
    }

    //--------------------------------------------------------------------------------------------------

    static double _ToLinear(double value)
    {
        return value <= 0.04045 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4);
    }

    //--------------------------------------------------------------------------------------------------

    static byte _ToByte(double linear)
    {
        linear = Math.Clamp(linear, 0.0, 1.0);
        double value = linear <= 0.0031308 ? linear * 12.92 : 1.055 * Math.Pow(linear, 1.0 / 2.4) - 0.055;
        return (byte)Math.Round(value * 255.0);
    }

    //--------------------------------------------------------------------------------------------------

}