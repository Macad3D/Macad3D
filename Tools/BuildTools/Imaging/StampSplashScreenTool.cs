using System;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Macad.Build.Imaging;

/// <summary>
/// Stamps the version, and a warning for development versions, into a splash screen image.
/// </summary>
public class StampSplashScreenTool : BuildTool
{
    // All positions and sizes refer to the 96 dpi image and are scaled to the actual size.
    const double _DesignWidth = 600.0;

    const string _DevelopTerm = "develop";
    const string _WarningText = "Preliminary development version";

    static readonly FontFamily _FontFamily = new("Bahnschrift, Segoe UI");
    static readonly Brush _VersionBrush = _CreateBrush(0xBC, 0xD6, 0xF5);
    static readonly Brush _WarningBackBrush = _CreateBrush(0xFE, 0xCA, 0x34);
    static readonly Brush _WarningTextBrush = _CreateBrush(0x10, 0x2A, 0x58);

    // The version continues the product name, which is part of the image
    static readonly Point _VersionBaseline = new(250, 323);
    const double _VersionFontSize = 46;

    static readonly Point _WarningPosition = new(36, 36);
    static readonly Size _WarningPadding = new(10, 6);
    const double _WarningFontSize = 14;
    const double _WarningCornerRadius = 4;

    //--------------------------------------------------------------------------------------------------

    public override bool Execute(Parameters parameters)
    {
        // Input image
        string inputFileName = parameters.GetValueOrDefault("In");
        if (string.IsNullOrEmpty(inputFileName))
        {
            LogError("No input image specified.");
            return false;
        }
        if (!File.Exists(inputFileName))
        {
            LogError($"Input image does not exist: {inputFileName}.");
            return false;
        }

        // Output image
        string outputFileName = parameters.GetValueOrDefault("Out");
        if (string.IsNullOrEmpty(outputFileName))
        {
            LogError("Output for stamped image not specified.");
            return false;
        }

        // Version
        string version = parameters.GetValueOrDefault("Version");
        var match = Regex.Match(version ?? "", @"^(\d+)\.(\d+)");
        if (!match.Success)
        {
            LogError($"No valid version specified: {version}.");
            return false;
        }
        string versionText = $"{match.Groups[1].Value}.{match.Groups[2].Value}";
        bool isDevelop = version.Contains(_DevelopTerm, StringComparison.OrdinalIgnoreCase);

        // Stamp
        BitmapSource image = BitmapFrame.Create(new Uri(Path.GetFullPath(inputFileName)), 
                                                BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
        var visual = new DrawingVisual();
        using (var context = visual.RenderOpen())
        {
            context.DrawImage(image, new Rect(0, 0, image.PixelWidth, image.PixelHeight));

            double scale = image.PixelWidth / _DesignWidth;
            _DrawVersion(context, versionText, scale);
            if (isDevelop)
            {
                _DrawWarning(context, scale);
            }
        }

        var target = new RenderTargetBitmap(image.PixelWidth, image.PixelHeight, 96, 96, PixelFormats.Pbgra32);
        target.Render(visual);

        // Write
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(target));
        using (var stream = File.Create(outputFileName))
        {
            encoder.Save(stream);
        }

        LogInfo($"{Path.GetFileName(outputFileName)} stamped with version {versionText}{(isDevelop ? " and development warning" : "")}.");
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    static void _DrawVersion(DrawingContext context, string versionText, double scale)
    {
        var text = _CreateText(versionText, FontWeights.Light, _VersionFontSize * scale, _VersionBrush);
        context.DrawText(text, new Point(_VersionBaseline.X * scale, _VersionBaseline.Y * scale - text.Baseline));
    }

    //--------------------------------------------------------------------------------------------------

    static void _DrawWarning(DrawingContext context, double scale)
    {
        var text = _CreateText(_WarningText, FontWeights.SemiBold, _WarningFontSize * scale, _WarningTextBrush);

        // Align to whole pixels to keep the edges sharp
        var rect = new Rect(Math.Round(_WarningPosition.X * scale), 
                            Math.Round(_WarningPosition.Y * scale),
                            Math.Ceiling(text.Width + 2 * _WarningPadding.Width * scale), 
                            Math.Ceiling(text.Height + 2 * _WarningPadding.Height * scale));
        double radius = _WarningCornerRadius * scale;

        context.DrawRoundedRectangle(_WarningBackBrush, null, rect, radius, radius);
        context.DrawText(text, new Point(rect.X + _WarningPadding.Width * scale, rect.Y + _WarningPadding.Height * scale));
    }

    //--------------------------------------------------------------------------------------------------

    static FormattedText _CreateText(string text, FontWeight weight, double size, Brush brush)
    {
        var typeface = new Typeface(_FontFamily, FontStyles.Normal, weight, FontStretches.Normal);
        return new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, size, brush, 1.0);
    }

    //--------------------------------------------------------------------------------------------------

    static Brush _CreateBrush(byte r, byte g, byte b)
    {
        var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
        brush.Freeze();
        return brush;
    }

    //--------------------------------------------------------------------------------------------------

}
