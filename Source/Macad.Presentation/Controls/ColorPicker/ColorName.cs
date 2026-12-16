using System;
using System.Linq;
using System.Windows.Media;

namespace Macad.Presentation;

/// <summary>
/// The color name shown for a color: the name of the palette color or pure color (e.g. "Red"),
/// "≈" plus the name of the nearest palette color if it is close, or otherwise the hex value.
/// </summary>
public static class ColorName
{
    /// <summary>
    /// Maximum perceptual distance (Oklab ΔE) to the nearest palette color, for which the
    /// color is named after it.
    /// </summary>
    public const double ApproximateThreshold = 0.02;

    //--------------------------------------------------------------------------------------------------

    static (double L, double A, double B)[] _PaletteOklab;

    // Pure colors, which are not part of the palette
    static readonly (Color Color, string Name)[] _PureColors =
    [
        (Color.FromRgb(0x00, 0x00, 0x00), "Black"),
        (Color.FromRgb(0xFF, 0xFF, 0xFF), "White"),
        (Color.FromRgb(0xFF, 0x00, 0x00), "Red"),
        (Color.FromRgb(0x00, 0xFF, 0x00), "Green"),
        (Color.FromRgb(0x00, 0x00, 0xFF), "Blue"),
        (Color.FromRgb(0xFF, 0xFF, 0x00), "Yellow"),
    ];

    //--------------------------------------------------------------------------------------------------

    public static string Of(Color color)
    {
        var paletteColor = Palette.Find(color);
        if (paletteColor != null)
            return paletteColor.Name;

        foreach (var pureColor in _PureColors)
        {
            if (pureColor.Color.R == color.R && pureColor.Color.G == color.G && pureColor.Color.B == color.B)
                return pureColor.Name;
        }

        _PaletteOklab ??= Palette.Colors.Select(c => _ToOklab(c.Color)).ToArray();

        var oklab = _ToOklab(color);
        int nearestIndex = -1;
        double nearestDistance = ApproximateThreshold;
        for (int i = 0; i < _PaletteOklab.Length; i++)
        {
            var other = _PaletteOklab[i];
            var dl = oklab.L - other.L;
            var da = oklab.A - other.A;
            var db = oklab.B - other.B;
            var distance = Math.Sqrt(dl * dl + da * da + db * db);
            if (distance <= nearestDistance)
            {
                nearestDistance = distance;
                nearestIndex = i;
            }
        }

        if (nearestIndex >= 0)
            return "≈ " + Palette.Colors[nearestIndex].Name;

        return ToHex(color);
    }

    //--------------------------------------------------------------------------------------------------

    public static string ToHex(Color color)
    {
        return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }

    //--------------------------------------------------------------------------------------------------

    // sRGB -> Oklab, see https://bottosson.github.io/posts/oklab/
    static (double L, double A, double B) _ToOklab(Color color)
    {
        var r = _ToLinear(color.R);
        var g = _ToLinear(color.G);
        var b = _ToLinear(color.B);

        var l = Math.Cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b);
        var m = Math.Cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b);
        var s = Math.Cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b);

        return (0.2104542553 * l + 0.7936177850 * m - 0.0040720468 * s,
                1.9779984951 * l - 2.4285922050 * m + 0.4505937099 * s,
                0.0259040371 * l + 0.7827717662 * m - 0.8086757660 * s);
    }

    //--------------------------------------------------------------------------------------------------

    static double _ToLinear(byte value)
    {
        var c = value / 255.0;
        return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
    }
}
