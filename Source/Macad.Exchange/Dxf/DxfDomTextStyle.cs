using System;
using System.IO;
using System.Linq;
using System.Windows.Media;

namespace Macad.Exchange.Dxf;

internal sealed class DxfDomTextStyle
{
    /// <summary>
    /// The style of all texts that name none, also of the texts of dimensions.
    /// </summary>
    public const string StandardName = "Standard";

    //--------------------------------------------------------------------------------------------------

    public string Name { get; }

    /// <summary>
    /// The family of the TrueType font, or null for the line font that is part of every CAD program.
    /// </summary>
    public string FontFamily { get; set; }

    //--------------------------------------------------------------------------------------------------

    public DxfDomTextStyle(string name, string fontFamily = null)
    {
        Name = name;
        FontFamily = fontFamily;
    }

    //--------------------------------------------------------------------------------------------------

    internal void Write(DxfWriter writer)
    {
        writer.Write(0, "STYLE");
        writer.WriteHandle();
        writer.WriteSubclass("AcDbSymbolTableRecord");
        writer.WriteSubclass("AcDbTextStyleTableRecord");
        writer.Write(2, Name);
        writer.Write(70, 0);
        writer.Write(40, 0.0);
        writer.Write(41, 1.0);
        writer.Write(50, 0.0);
        writer.Write(71, 0);
        writer.Write(42, 2.5);
        writer.Write(3, FontFamily == null ? "TXT.SHX" : DxfUtils.EscapeString(_GetFontFile(FontFamily)));
        writer.Write(4, "");

        if (FontFamily != null && writer.Version >= DxfVersion.AC1012)
        {
            // A font file can contain several families. AC1009 has no extended data in tables.
            writer.Write(1001, "ACAD");
            writer.Write(1000, DxfUtils.EscapeString(FontFamily));
            writer.Write(1071, 0); // Neither bold nor italic
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The name for the style of a font. Up to AC1012, Autodesk rejects names with spaces or more than 31
    /// characters; this leaves room for a number.
    /// </summary>
    public static string GetNameForFont(string fontFamily)
    {
        var name = string.Concat(fontFamily.Select(character => char.IsAsciiLetterOrDigit(character) ? character.ToString()
                                                                : char.IsAscii(character) ? "_"
                                                                : ((int)character).ToString("X4")));
        return name[..Math.Min(name.Length, 28)];
    }

    //--------------------------------------------------------------------------------------------------

    static string _GetFontFile(string fontFamily)
    {
        return new Typeface(fontFamily).TryGetGlyphTypeface(out var glyphTypeface)
                   ? Path.GetFileName(glyphTypeface.FontUri.LocalPath).ToLowerInvariant()
                   : fontFamily;
    }
}
