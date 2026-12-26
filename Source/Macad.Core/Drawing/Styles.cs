using Macad.Common;

namespace Macad.Core.Drawing;

public class StrokeStyle
{
    public Color? Color { get; }
    public float Width  { get; }
    public LineStyle LineStyle  { get; }

    public StrokeStyle(Color? color, float width, LineStyle lineStyle)
    {
        Color = color;
        Width = width;
        LineStyle = lineStyle;
    }
}

//--------------------------------------------------------------------------------------------------

public class FillStyle
{
    /// <summary>
    /// Covers what is behind with the colour of the paper: white in a file, the background in a preview.
    /// </summary>
    public static FillStyle Paper { get; } = new(Common.Color.White) { IsPaper = true };

    //--------------------------------------------------------------------------------------------------

    public Color? Color { get; }

    /// <summary>
    /// Whether the fill stands for the paper, see <see cref="Paper"/>. <see cref="Color"/> is the one to use on
    /// white paper.
    /// </summary>
    public bool IsPaper { get; private init; }

    //--------------------------------------------------------------------------------------------------

    public FillStyle(Color? color)
    {
        Color = color;
    }
}

//--------------------------------------------------------------------------------------------------

public class FontStyle
{
    public string Family { get; }
    public float Size { get; }

    //--------------------------------------------------------------------------------------------------

    public FontStyle(string family, float size)
    {
        Family = family;
        Size = size;
    }

    //--------------------------------------------------------------------------------------------------

    public bool IsEqual(FontStyle other)
    {
        return Family == other.Family
               && Size == other.Size;
    }
}