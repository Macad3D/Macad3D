using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Macad.Presentation;

/// <summary>
/// The popup panel of the <see cref="ColorPicker"/>, with the tabs Palette and Custom, and the recent colors below.
/// </summary>
public partial class ColorPickerPanel : UserControl
{
    public static readonly DependencyProperty SelectedColorProperty =
        DependencyProperty.Register("SelectedColor", typeof(Color), typeof(ColorPickerPanel),
                                    new FrameworkPropertyMetadata(default(Color), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                                                                  (d, _) => ((ColorPickerPanel)d)._OnSelectedColorChanged()));

    public Color SelectedColor
    {
        get { return (Color) GetValue(SelectedColorProperty); }
        set { SetValue(SelectedColorProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The color at the start of the picker session, shown next to the new color.
    /// </summary>
    public static readonly DependencyProperty StartColorProperty =
        DependencyProperty.Register("StartColor", typeof(Color), typeof(ColorPickerPanel));

    public Color StartColor
    {
        get { return (Color)GetValue(StartColorProperty); }
        set { SetValue(StartColorProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly DependencyProperty RecentColorsProperty =
        DependencyProperty.Register("RecentColors", typeof(IList<ColorPickerItem>), typeof(ColorPickerPanel));

    public IList<ColorPickerItem> RecentColors
    {
        get { return (IList<ColorPickerItem>)GetValue(RecentColorsProperty); }
        set { SetValue(RecentColorsProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    // The custom tab works in HSV. The values are kept here, so that hue and saturation
    // don't get lost when the color is black or gray.
    double _Hue;        // 0..360
    double _Saturation; // 0..1
    double _Value;      // 0..1
    bool _IsUpdatingFromHsv;

    //--------------------------------------------------------------------------------------------------

    public ColorPickerPanel()
    {
        InitializeComponent();

        foreach (var input in new[] { HexInput, RedInput, GreenInput, BlueInput, HueInput, SaturationInput, ValueInput })
        {
            input.KeyDown += _Input_KeyDown;
            input.LostKeyboardFocus += (_, _) => _CommitInput(input);
        }

        SaturationValueArea.SizeChanged += (_, _) => _UpdateMarkers();
        HueArea.SizeChanged += (_, _) => _UpdateMarkers();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Opens the tab matching the color: Palette for a palette color, Custom otherwise.
    /// </summary>
    public void SelectTabForColor()
    {
        Tabs.SelectedItem = Palette.Find(SelectedColor) != null ? PaletteTab : CustomTab;
    }

    //--------------------------------------------------------------------------------------------------

    void _OnSelectedColorChanged()
    {
        if (!_IsUpdatingFromHsv)
        {
            _SetHsvFromColor(SelectedColor);
        }
        _UpdateMarkers();
        _UpdateInputs();
    }

    //--------------------------------------------------------------------------------------------------

    #region Custom

    void _SetHsvFromColor(Color color)
    {
        double r = color.R / 255.0, g = color.G / 255.0, b = color.B / 255.0;
        double max = Math.Max(r, Math.Max(g, b));
        double min = Math.Min(r, Math.Min(g, b));
        double delta = max - min;

        _Value = max;
        if (max <= 0)
            return; // Black, keep hue and saturation

        _Saturation = delta / max;
        if (delta <= 0)
            return; // Gray, keep hue

        double hue;
        if (max == r)
            hue = (g - b) / delta;
        else if (max == g)
            hue = 2 + (b - r) / delta;
        else
            hue = 4 + (r - g) / delta;

        hue *= 60;
        if (hue < 0)
            hue += 360;
        _Hue = hue;
    }

    //--------------------------------------------------------------------------------------------------

    static Color _HsvToColor(double hue, double saturation, double value)
    {
        hue = (hue % 360 + 360) % 360 / 60.0;
        int sector = (int)Math.Floor(hue);
        double f = hue - sector;
        double p = value * (1 - saturation);
        double q = value * (1 - saturation * f);
        double t = value * (1 - saturation * (1 - f));

        (double r, double g, double b) = sector switch
        {
            0 => (value, t, p),
            1 => (q, value, p),
            2 => (p, value, t),
            3 => (p, q, value),
            4 => (t, p, value),
            _ => (value, p, q)
        };

        return Color.FromRgb(_ToByte(r), _ToByte(g), _ToByte(b));
    }

    //--------------------------------------------------------------------------------------------------

    static byte _ToByte(double value)
    {
        return (byte)Math.Round(Math.Clamp(value, 0.0, 1.0) * 255.0);
    }

    //--------------------------------------------------------------------------------------------------

    void _SetHsv(double hue, double saturation, double value)
    {
        _Hue = Math.Clamp(hue, 0, 360);
        _Saturation = Math.Clamp(saturation, 0, 1);
        _Value = Math.Clamp(value, 0, 1);

        _IsUpdatingFromHsv = true;
        try
        {
            SelectedColor = _HsvToColor(_Hue, _Saturation, _Value);
        }
        finally
        {
            _IsUpdatingFromHsv = false;
        }

        // The color may not have changed when rounded to RGB
        _UpdateMarkers();
        _UpdateInputs();
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateMarkers()
    {
        HueStop.Color = _HsvToColor(_Hue, 1, 1);

        var width = SaturationValueArea.ActualWidth;
        var height = SaturationValueArea.ActualHeight;
        Canvas.SetLeft(SaturationValueMarker, _Saturation * width - SaturationValueMarker.Width / 2);
        Canvas.SetTop(SaturationValueMarker, (1 - _Value) * height - SaturationValueMarker.Height / 2);

        Canvas.SetTop(HueMarker, _Hue / 360.0 * HueArea.ActualHeight - HueMarker.Height / 2);
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateInputs()
    {
        var color = SelectedColor;
        _SetText(HexInput, ColorName.ToHex(color));
        _SetText(RedInput, color.R.ToString(CultureInfo.InvariantCulture));
        _SetText(GreenInput, color.G.ToString(CultureInfo.InvariantCulture));
        _SetText(BlueInput, color.B.ToString(CultureInfo.InvariantCulture));
        _SetText(HueInput, ((int)Math.Round(_Hue) % 360).ToString(CultureInfo.InvariantCulture));
        _SetText(SaturationInput, Math.Round(_Saturation * 100).ToString(CultureInfo.InvariantCulture));
        _SetText(ValueInput, Math.Round(_Value * 100).ToString(CultureInfo.InvariantCulture));
    }

    //--------------------------------------------------------------------------------------------------

    static void _SetText(TextBox textBox, string text)
    {
        if (textBox.Text != text)
            textBox.Text = text;
    }

    //--------------------------------------------------------------------------------------------------

    void _Input_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            // Commit the input, but keep the picker open
            _CommitInput((TextBox)sender);
            ((TextBox)sender).SelectAll();
            e.Handled = true;
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _CommitInput(TextBox input)
    {
        var text = input.Text.Trim();
        var color = SelectedColor;

        if (input == HexInput)
        {
            if (TryParseHex(text, out var hexColor))
                SelectedColor = hexColor;
        }
        else if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number))
        {
            if (input == RedInput)
                SelectedColor = Color.FromRgb(_ClampByte(number), color.G, color.B);
            else if (input == GreenInput)
                SelectedColor = Color.FromRgb(color.R, _ClampByte(number), color.B);
            else if (input == BlueInput)
                SelectedColor = Color.FromRgb(color.R, color.G, _ClampByte(number));
            else if (input == HueInput)
                _SetHsv(Math.Clamp(number, 0, 359), _Saturation, _Value);
            else if (input == SaturationInput)
                _SetHsv(_Hue, Math.Clamp(number, 0, 100) / 100.0, _Value);
            else if (input == ValueInput)
                _SetHsv(_Hue, _Saturation, Math.Clamp(number, 0, 100) / 100.0);
        }

        // Show the valid value again, if the input was invalid or clamped
        _UpdateInputs();
    }

    //--------------------------------------------------------------------------------------------------

    static byte _ClampByte(int value)
    {
        return (byte)Math.Clamp(value, 0, 255);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Parses a hex color as #RRGGBB or RRGGBB. Color names are not accepted.
    /// </summary>
    public static bool TryParseHex(string text, out Color color)
    {
        color = default;
        text = text.Trim().TrimStart('#');
        if (text.Length != 6
            || !uint.TryParse(text, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var value))
        {
            return false;
        }

        color = Color.FromRgb((byte)(value >> 16), (byte)(value >> 8), (byte)value);
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    void SaturationValueArea_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        SaturationValueArea.CaptureMouse();
        _SetSaturationValueFromMouse(e.GetPosition(SaturationValueArea));
        e.Handled = true;
    }

    //--------------------------------------------------------------------------------------------------

    void SaturationValueArea_MouseMove(object sender, MouseEventArgs e)
    {
        if (SaturationValueArea.IsMouseCaptured)
            _SetSaturationValueFromMouse(e.GetPosition(SaturationValueArea));
    }

    //--------------------------------------------------------------------------------------------------

    void _SetSaturationValueFromMouse(Point position)
    {
        var width = Math.Max(1, SaturationValueArea.ActualWidth);
        var height = Math.Max(1, SaturationValueArea.ActualHeight);
        _SetHsv(_Hue, position.X / width, 1 - position.Y / height);
    }

    //--------------------------------------------------------------------------------------------------

    void HueArea_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        HueArea.CaptureMouse();
        _SetHueFromMouse(e.GetPosition(HueArea));
        e.Handled = true;
    }

    //--------------------------------------------------------------------------------------------------

    void HueArea_MouseMove(object sender, MouseEventArgs e)
    {
        if (HueArea.IsMouseCaptured)
            _SetHueFromMouse(e.GetPosition(HueArea));
    }

    //--------------------------------------------------------------------------------------------------

    void _SetHueFromMouse(Point position)
    {
        var height = Math.Max(1, HueArea.ActualHeight);
        _SetHsv(Math.Clamp(position.Y / height, 0, 1) * 359, _Saturation, _Value);
    }

    //--------------------------------------------------------------------------------------------------

    void Area_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        ((UIElement)sender).ReleaseMouseCapture();
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}
