using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Macad.Build.Xaml;

/// <summary>
/// Renders all icons of a dictionary next to their variant into an image, to review them at a glance.
/// This tool is not part of the build, run it manually after building Macad.Resources:
///   dotnet Bin\Debug\BuildTools.dll CreateIconsContactSheet
///          In=.intermediate\Macad.Resources\XamlIcons\Icon.xaml
///          Variant=.intermediate\Macad.Resources\XamlIcons\IconDark.xaml
///          Out=IconSheet.png
/// Optional: Filter=Sketch-*, Background=#F0F0F0, VariantBackground=#3E3E3A
/// </summary>
public class CreateIconsContactSheetTool : BuildTool
{
    const double _Scale = 2.0;
    const int _Columns = 8;
    const double _Padding = 6;
    const double _LabelHeight = 14;
    const double _LabelFontSize = 8;
    static readonly double[] _IconSizes = [32, 16];

    static readonly double _PanelWidth = _IconSizes.Sum() + (_IconSizes.Length + 1) * _Padding;
    static readonly double _PanelHeight = _IconSizes.Max() + 2 * _Padding;
    static readonly double _CellWidth = 2 * _PanelWidth + _Padding;
    static readonly double _CellHeight = _PanelHeight + _LabelHeight + _Padding;

    //--------------------------------------------------------------------------------------------------

    public override bool Execute(Parameters parameters)
    {
        // Input dictionaries
        string inputFileName = parameters.GetValueOrDefault("In");
        string variantFileName = parameters.GetValueOrDefault("Variant");
        foreach (var fileName in new[] { inputFileName, variantFileName })
        {
            if (string.IsNullOrEmpty(fileName))
            {
                LogError("The icon dictionaries must be specified with 'In' and 'Variant'.");
                return false;
            }
            if (!File.Exists(fileName))
            {
                LogError($"Icon dictionary does not exist: {fileName}.");
                return false;
            }
        }

        // Output image
        string outputFileName = parameters.GetValueOrDefault("Out");
        if (string.IsNullOrEmpty(outputFileName))
        {
            LogError("Output for contact sheet not specified.");
            return false;
        }

        // Defaults are the ribbon backgrounds of the light and the dark theme
        var background = _CreateBrush(parameters.GetValueOrDefault("Background", "#F0F0F0"));
        var variantBackground = _CreateBrush(parameters.GetValueOrDefault("VariantBackground", "#3E3E3A"));

        var icons = _LoadDictionary(inputFileName);
        var variants = _LoadDictionary(variantFileName);
        string filter = parameters.GetValueOrDefault("Filter", "*");
        var names = icons.Keys.Cast<string>()
                         .Where(name => System.IO.Enumeration.FileSystemName.MatchesSimpleExpression(filter, name))
                         .OrderBy(name => name, StringComparer.Ordinal)
                         .ToArray();
        if (names.Length == 0)
        {
            LogError($"No icon matches the filter {filter}.");
            return false;
        }

        // Draw
        int columns = Math.Min(_Columns, names.Length);
        int rows = (names.Length + columns - 1) / columns;
        var size = new Size(columns * _CellWidth + _Padding, rows * _CellHeight + _Padding);

        var visual = new DrawingVisual();
        using (var context = visual.RenderOpen())
        {
            context.DrawRectangle(Brushes.White, null, new Rect(size));
            for (int i = 0; i < names.Length; i++)
            {
                var position = new Point(_Padding + i % columns * _CellWidth, _Padding + i / columns * _CellHeight);
                _DrawPanel(context, icons[names[i]] as Drawing, background, position);
                _DrawPanel(context, variants[names[i]] as Drawing, variantBackground, position + new Vector(_PanelWidth, 0));
                _DrawLabel(context, names[i], position + new Vector(0, _PanelHeight));
            }
        }

        var target = new RenderTargetBitmap((int)Math.Ceiling(size.Width * _Scale), (int)Math.Ceiling(size.Height * _Scale), 
                                            96 * _Scale, 96 * _Scale, PixelFormats.Pbgra32);
        target.Render(visual);

        // Write
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(target));
        using (var stream = File.Create(outputFileName))
        {
            encoder.Save(stream);
        }

        LogInfo($"{Path.GetFileName(outputFileName)} generated with {names.Length} icons.");
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    static ResourceDictionary _LoadDictionary(string fileName)
    {
        using var stream = File.OpenRead(fileName);
        return (ResourceDictionary)XamlReader.Load(stream);
    }

    //--------------------------------------------------------------------------------------------------

    static void _DrawPanel(DrawingContext context, Drawing icon, Brush background, Point position)
    {
        context.DrawRectangle(background, null, new Rect(position, new Size(_PanelWidth, _PanelHeight)));
        if (icon == null)
            return;

        var image = new DrawingImage(icon);
        double x = position.X + _Padding;
        foreach (var iconSize in _IconSizes)
        {
            double scale = iconSize / Math.Max(image.Width, image.Height);
            var size = new Size(image.Width * scale, image.Height * scale);
            context.DrawImage(image, new Rect(new Point(x + (iconSize - size.Width) / 2, 
                                                        position.Y + (_PanelHeight - size.Height) / 2), size));
            x += iconSize + _Padding;
        }
    }

    //--------------------------------------------------------------------------------------------------

    static void _DrawLabel(DrawingContext context, string name, Point position)
    {
        var text = new FormattedText(name, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, 
                                     new Typeface("Segoe UI"), _LabelFontSize, Brushes.Black, _Scale)
        {
            MaxTextWidth = 2 * _PanelWidth,
            MaxLineCount = 1,
            Trimming = TextTrimming.CharacterEllipsis
        };
        context.DrawText(text, position);
    }

    //--------------------------------------------------------------------------------------------------

    static Brush _CreateBrush(string color)
    {
        var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));
        brush.Freeze();
        return brush;
    }

    //--------------------------------------------------------------------------------------------------

}