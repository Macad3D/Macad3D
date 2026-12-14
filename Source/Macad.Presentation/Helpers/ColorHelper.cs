using System.Windows.Media;

namespace Macad.Presentation;

public static class ColorHelper 
{
    #region Color Conversion

    public static Color ToWpfColor(this Common.Color color)
    {
        return Color.FromRgb((byte)(color.Red * 255.0f), (byte)(color.Green * 255.0f), (byte)(color.Blue * 255.0f));
    }

    //--------------------------------------------------------------------------------------------------

    public static Common.Color ToMacadColor(this Color color)
    {
        return new (color.R / 255.0f, color.G / 255.0f, color.B / 255.0f);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

}