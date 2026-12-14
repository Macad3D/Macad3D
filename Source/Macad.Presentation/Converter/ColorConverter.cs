
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media;

namespace Macad.Presentation;

[ContentProperty("Converter")]
[ValueConversion(typeof(Common.Color), typeof(Color))]
public sealed class ColorConverter : ConverterMarkupExtension<ColorConverter>
{
    public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Common.Color)
        {
            var color = (Common.Color) value;
            return color.ToWpfColor();
        }
        return new Color();
    }

    public override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Color)
        {
            var color = (Color)value;
            return color.ToMacadColor();
        }
        return new Common.Color();
    }
}

[ContentProperty("Converter")]
[ValueConversion(typeof(Color), typeof(SolidColorBrush))]
public sealed class ColorToBrushConverter : ConverterMarkupExtension<ColorToBrushConverter>
{
    public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var underlyingType = Nullable.GetUnderlyingType(targetType);
        if (value == null)
        {
            if (underlyingType != null)
            {
                return null;
            }

            return DependencyProperty.UnsetValue;
        }

        if (typeof(Brush).IsAssignableFrom(targetType))
        {
            switch (value)
            {
                case Color wpfColor:
                    return new SolidColorBrush(wpfColor);
                case Common.Color mmColor:
                    return new SolidColorBrush(mmColor.ToWpfColor());
            }
        }

        if (targetType == typeof(Color) || underlyingType == typeof(Color))
        {
            if (value is SolidColorBrush)
            {
                return ((SolidColorBrush)value).Color;
            }
        }

        if (targetType == typeof(Common.Color) || underlyingType == typeof(Common.Color))
        {
            if (value is SolidColorBrush)
            {
                return ((SolidColorBrush)value).Color.ToMacadColor();
            }
        }

        return DependencyProperty.UnsetValue;
    }

    public override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return Convert(value, targetType, parameter, culture);
    }
}


[ContentProperty("Converter")]
[ValueConversion(typeof(Color), typeof(string))]
public sealed class ColorToStringConverter : ConverterMarkupExtension<ColorToStringConverter>
{
    /// <summary>
    /// Converts a color to its color name, see <see cref="ColorName"/>.
    /// </summary>
    public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            Color wpfColor => ColorName.Of(wpfColor),
            Common.Color mmColor => ColorName.Of(mmColor.ToWpfColor()),
            null => null,
            _ => ""
        };
    }
}
