using System.Text;
using System.Xml;

namespace Macad.Core.Annotations;

/// <summary>
/// Cleans text the user enters or that is read from a file. Control characters cannot be drawn, and not all file
/// formats can contain them.
/// </summary>
static class AnnotationText
{
    /// <summary>
    /// The text with <c>\n</c> for every kind of line break. Tabs are kept, other control characters are removed.
    /// </summary>
    public static string CleanLines(string text)
    {
        return _Clean(text?.Replace('\v', '\n').ReplaceLineEndings("\n"), true);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The text in a single line: line breaks and tabs become spaces, other control characters are removed.
    /// </summary>
    public static string CleanLine(string text)
    {
        return _Clean(CleanLines(text)?.Replace('\n', ' ').Replace('\t', ' '), false);
    }

    //--------------------------------------------------------------------------------------------------

    static string _Clean(string text, bool keepsLinesAndTabs)
    {
        if (text == null)
            return null;

        var cleaned = new StringBuilder(text.Length);
        for (var i = 0; i < text.Length; i++)
        {
            var character = text[i];
            if (char.IsControl(character))
            {
                if (keepsLinesAndTabs && character is ('\n' or '\t'))
                    cleaned.Append(character);
            }
            else if (i + 1 < text.Length && char.IsSurrogatePair(character, text[i + 1]))
            {
                cleaned.Append(character).Append(text[++i]);
            }
            else if (XmlConvert.IsXmlChar(character)) // Neither half a character nor none at all
            {
                cleaned.Append(character);
            }
        }
        return cleaned.ToString();
    }
}
