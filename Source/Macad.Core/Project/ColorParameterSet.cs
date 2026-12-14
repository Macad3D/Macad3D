using Macad.Common;

namespace Macad.Core;

[ParameterSet]
public sealed partial class ColorParameterSet
{
    // Gray 300 of the palette of the color picker, which is the palette color nearest to #C0C0C0.
    static readonly Color _PaletteGray300 = new("#BEBEBE");

    //--------------------------------------------------------------------------------------------------

    readonly Parameter<Color> _DefaultColor = new()
    {
        Name = "DefaultColor",
        DefaultValue = _PaletteGray300,
        Description = "Color of new layers."
    };

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The default color of the current context, or the default value of the parameter without a context.
    /// </summary>
    public static Color CurrentDefaultColor
    {
        get
        {
            return CoreContext.Current?.Parameters.Get<ColorParameterSet>().DefaultColor ?? _PaletteGray300;
        }
    }
}
