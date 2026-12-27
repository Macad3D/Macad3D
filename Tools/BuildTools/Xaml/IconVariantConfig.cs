using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Enumeration;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Media;
using Macad.Build.Imaging;

namespace Macad.Build.Xaml;

/// <summary>
/// Maps a range of lightness linearly to another one. Values outside the source range are clamped to it.
/// </summary>
record IconLightnessRange(double[] From, double[] To)
{
    public bool IsValid => From?.Length == 2 && To?.Length == 2 && From[0] < From[1];

    public double Map(double lightness)
    {
        double t = Math.Clamp((lightness - From[0]) / (From[1] - From[0]), 0.0, 1.0);
        return To[0] + t * (To[1] - To[0]);
    }
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Describes how the colors of all icons matching a name pattern are translated.
/// Everything not specified is taken from the preceding matching patterns.
/// </summary>
record IconVariantRule
{
    /// <summary>Take over the icon without any changes.</summary>
    public bool? Unchanged { get; init; }

    /// <summary>Colors with less chroma are neutral, and are either ink or face.</summary>
    public double? NeutralChroma { get; init; }

    /// <summary>Neutral colors with at least this lightness are faces, all others are ink.</summary>
    public double? FaceLightness { get; init; }

    /// <summary>Dark neutral colors directly on the background: lines, glyphs.</summary>
    public IconLightnessRange Ink { get; init; }

    /// <summary>Dark neutral colors on a face: contours of filled shapes, lines and glyphs inside of them.</summary>
    public IconLightnessRange Contour { get; init; }

    /// <summary>Light neutral colors: faces, paper.</summary>
    public IconLightnessRange Face { get; init; }

    /// <summary>All other colors. They are never darkened.</summary>
    public IconLightnessRange Chromatic { get; init; }

    /// <summary>
    /// Factor for the opacity of translucent faces. If specified, they are glass: lines on it are drawn as if they
    /// were directly on the background. Otherwise, translucent faces are treated like all other faces.
    /// </summary>
    public double? GlassOpacity { get; init; }

    /// <summary>Exact replacements for fills without outline, precedes <see cref="Fill"/>.</summary>
    public Dictionary<string, string> PlainFill { get; init; } = new();

    /// <summary>Exact replacements for fills.</summary>
    public Dictionary<string, string> Fill { get; init; } = new();

    /// <summary>Exact replacements for strokes.</summary>
    public Dictionary<string, string> Stroke { get; init; } = new();

    //--------------------------------------------------------------------------------------------------

    public bool IsComplete => Unchanged == true
                              || (NeutralChroma.HasValue && FaceLightness.HasValue 
                                  && Ink?.IsValid == true && Contour?.IsValid == true && Face?.IsValid == true && Chromatic?.IsValid == true);

    //--------------------------------------------------------------------------------------------------

    public IconVariantRule Override(IconVariantRule other)
    {
        return new IconVariantRule
        {
            Unchanged = other.Unchanged ?? Unchanged,
            NeutralChroma = other.NeutralChroma ?? NeutralChroma,
            FaceLightness = other.FaceLightness ?? FaceLightness,
            Ink = other.Ink ?? Ink,
            Contour = other.Contour ?? Contour,
            Face = other.Face ?? Face,
            Chromatic = other.Chromatic ?? Chromatic,
            GlassOpacity = other.GlassOpacity ?? GlassOpacity,
            PlainFill = _Merge(PlainFill, other.PlainFill),
            Fill = _Merge(Fill, other.Fill),
            Stroke = _Merge(Stroke, other.Stroke)
        };
    }

    //--------------------------------------------------------------------------------------------------

    public bool IsInk(Color color)
    {
        var source = OklchColor.FromColor(color);
        return source.Chroma < NeutralChroma && source.Lightness < FaceLightness;
    }

    //--------------------------------------------------------------------------------------------------

    /// <param name="color">Original color.</param>
    /// <param name="onFace">The color is drawn on a face, and not directly on the background.</param>
    public Color Translate(Color color, bool onFace)
    {
        var source = OklchColor.FromColor(color);
        double lightness;
        if (source.Chroma >= NeutralChroma)
        {
            lightness = Math.Max(source.Lightness, Chromatic.Map(source.Lightness));
        }
        else
        {
            var range = source.Lightness >= FaceLightness ? Face : onFace ? Contour : Ink;
            lightness = range.Map(source.Lightness);
        }

        return (source with { Lightness = lightness }).ToColor(color.A);
    }

    //--------------------------------------------------------------------------------------------------

    static Dictionary<string, string> _Merge(Dictionary<string, string> first, Dictionary<string, string> second)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var (key, value) in first.Concat(second))
        {
            result[key] = value;
        }
        return result;
    }

    //--------------------------------------------------------------------------------------------------

}

//--------------------------------------------------------------------------------------------------
//--------------------------------------------------------------------------------------------------

/// <summary>
/// Rules by icon name pattern. All patterns matching an icon are applied in the order of the file.
/// </summary>
class IconVariantConfig
{
    static readonly JsonSerializerOptions _SerializerOptions = new()
    {
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    readonly Dictionary<string, IconVariantRule> _Rules;

    //--------------------------------------------------------------------------------------------------

    IconVariantConfig(Dictionary<string, IconVariantRule> rules)
    {
        _Rules = rules;
    }

    //--------------------------------------------------------------------------------------------------

    /// <exception cref="JsonException">The file is not a valid configuration.</exception>
    public static IconVariantConfig Load(string fileName)
    {
        var rules = JsonSerializer.Deserialize<Dictionary<string, IconVariantRule>>(File.ReadAllText(fileName), _SerializerOptions);
        if (rules == null || rules.Values.Any(rule => rule == null))
        {
            throw new JsonException("The file does not contain a map of rules.");
        }
        return new IconVariantConfig(rules);
    }

    //--------------------------------------------------------------------------------------------------

    public IconVariantRule GetRule(string iconName)
    {
        return _Rules.Where(kvp => FileSystemName.MatchesSimpleExpression(kvp.Key, iconName))
                     .Aggregate(new IconVariantRule(), (rule, kvp) => rule.Override(kvp.Value));
    }

    //--------------------------------------------------------------------------------------------------

}