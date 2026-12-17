using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using Macad.Common;

namespace Macad.Presentation;

/// <summary>
/// Shows a formatted quantity in a <see cref="TextBlock"/>: the number, then the unit, with an original
/// size dot-underlined. Formats again whenever <see cref="UnitSettings.Current"/> changes.
/// </summary>
/// <example>
/// <code>&lt;TextBlock mmp:QuantityText.Value="{Binding Length}" mmp:QuantityText.Quantity="ScalableLength" /&gt;</code>
/// </example>
public static class QuantityText
{
    #region Attached Properties

    public static readonly DependencyProperty ValueProperty = DependencyProperty.RegisterAttached(
        "Value", typeof(double), typeof(QuantityText), new PropertyMetadata(0.0, _OnPropertyChanged));

    public static double GetValue(DependencyObject element) => (double)element.GetValue(ValueProperty);
    public static void SetValue(DependencyObject element, double value) => element.SetValue(ValueProperty, value);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// What the value means. If null, the text block is left empty.
    /// </summary>
    public static readonly DependencyProperty QuantityProperty = DependencyProperty.RegisterAttached(
        "Quantity", typeof(QuantityKind?), typeof(QuantityText), new PropertyMetadata(null, _OnPropertyChanged));

    public static QuantityKind? GetQuantity(DependencyObject element) => (QuantityKind?)element.GetValue(QuantityProperty);
    public static void SetQuantity(DependencyObject element, QuantityKind? value) => element.SetValue(QuantityProperty, value);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// If true (default), the tooltip shows the size that is not displayed. HUDs set it to false.
    /// </summary>
    public static readonly DependencyProperty ShowOtherSizeProperty = DependencyProperty.RegisterAttached(
        "ShowOtherSize", typeof(bool), typeof(QuantityText), new PropertyMetadata(true, _OnPropertyChanged));

    public static bool GetShowOtherSize(DependencyObject element) => (bool)element.GetValue(ShowOtherSizeProperty);
    public static void SetShowOtherSize(DependencyObject element, bool value) => element.SetValue(ShowOtherSizeProperty, value);

    //--------------------------------------------------------------------------------------------------

    // The handler subscribed to UnitSettings.CurrentChanged while the element is loaded
    static readonly DependencyProperty _SubscriptionProperty = DependencyProperty.RegisterAttached(
        "_Subscription", typeof(EventHandler), typeof(QuantityText), new PropertyMetadata(null));

    #endregion

    #region Updating

    static void _OnPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not TextBlock textBlock)
            return;

        if (e.Property == QuantityProperty && e.OldValue == null)
        {
            // Attach once, when the element starts showing a quantity
            textBlock.Loaded -= _TextBlock_Loaded;
            textBlock.Loaded += _TextBlock_Loaded;
            textBlock.Unloaded -= _TextBlock_Unloaded;
            textBlock.Unloaded += _TextBlock_Unloaded;
            if (textBlock.IsLoaded)
                _Subscribe(textBlock);
        }

        Update(textBlock);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Formats the value of the text block with the current unit settings.
    /// </summary>
    public static void Update(TextBlock textBlock)
    {
        textBlock.Inlines.Clear();
        if (GetQuantity(textBlock) is not { } kind)
        {
            textBlock.ClearValue(FrameworkElement.ToolTipProperty);
            return;
        }

        double value = GetValue(textBlock);
        textBlock.Inlines.AddRange(CreateInlines(QuantityFormatter.Format(value, kind)));

        string otherSize = GetShowOtherSize(textBlock) ? QuantityFormatter.FormatOtherSize(value, kind) : null;
        if (otherSize != null)
            textBlock.ToolTip = otherSize;
        else
            textBlock.ClearValue(FrameworkElement.ToolTipProperty);
    }

    //--------------------------------------------------------------------------------------------------

    static void _TextBlock_Loaded(object sender, RoutedEventArgs e)
    {
        var textBlock = (TextBlock)sender;
        _Subscribe(textBlock);
        Update(textBlock); // Settings may have changed while the element was unloaded
    }

    //--------------------------------------------------------------------------------------------------

    static void _TextBlock_Unloaded(object sender, RoutedEventArgs e)
    {
        _Unsubscribe((TextBlock)sender);
    }

    //--------------------------------------------------------------------------------------------------

    static void _Subscribe(TextBlock textBlock)
    {
        if (textBlock.GetValue(_SubscriptionProperty) != null)
            return;

        EventHandler handler = (_, _) => Update(textBlock);
        textBlock.SetValue(_SubscriptionProperty, handler);
        UnitSettings.CurrentChanged += handler;
    }

    //--------------------------------------------------------------------------------------------------

    static void _Unsubscribe(TextBlock textBlock)
    {
        if (textBlock.GetValue(_SubscriptionProperty) is EventHandler handler)
        {
            UnitSettings.CurrentChanged -= handler;
            textBlock.ClearValue(_SubscriptionProperty);
        }
    }

    #endregion

    #region Inlines

    /// <summary>
    /// Creates the runs of a formatted quantity: number, separator and unit. An original size is one run,
    /// marked as a whole with <see cref="IsOriginalSizeProperty"/>.
    /// </summary>
    public static IEnumerable<Inline> CreateInlines(FormattedQuantity formatted)
    {
        if (formatted.Unit.Length == 0)
        {
            yield return new Run(formatted.Number);
            yield break;
        }

        if (formatted.DisplayMode == DisplayMode.Original)
        {
            // One run, so that the dots run on without a break under number and unit
            var valueRun = new Run(formatted.Number + formatted.Separator + formatted.Unit);
            SetIsOriginalSize(valueRun, true);
            yield return valueRun;
            yield break;
        }

        yield return new Run(formatted.Number + formatted.Separator);
        yield return new Run(formatted.Unit);
    }

    #endregion

    #region Original size marker

    /// <summary>
    /// Marks a value shown at original size, see "Original size" in CONTEXT.md: a dotted underline under the
    /// whole value, in the color of the text. A solid underline marks a dimension not to scale on technical
    /// drawings, the dotted one is meant to be close to it without the same meaning.
    /// Can be set on a <see cref="TextBlock"/>, a <see cref="TextBox"/> or an <see cref="Inline"/> like a <see cref="Run"/>.
    /// Its thickness follows the font size, so it scales with the font and the screen resolution.
    /// </summary>
    public static readonly DependencyProperty IsOriginalSizeProperty = DependencyProperty.RegisterAttached(
        "IsOriginalSize", typeof(bool), typeof(QuantityText), new PropertyMetadata(false, _IsOriginalSize_Changed));

    public static bool GetIsOriginalSize(DependencyObject element)
    {
        return (bool)element.GetValue(IsOriginalSizeProperty);
    }

    public static void SetIsOriginalSize(DependencyObject element, bool value)
    {
        element.SetValue(IsOriginalSizeProperty, value);
    }

    //--------------------------------------------------------------------------------------------------

    // Follows the foreground of the marked element, so that the underline always has the color of the text
    static readonly DependencyProperty _MarkerBrushProperty = DependencyProperty.RegisterAttached(
        "MarkerBrush", typeof(Brush), typeof(QuantityText), new PropertyMetadata(null, _MarkerBrush_Changed));

    //--------------------------------------------------------------------------------------------------

    static void _IsOriginalSize_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if ((bool)e.NewValue)
        {
            BindingOperations.SetBinding(d, _MarkerBrushProperty, new Binding
            {
                Path = new PropertyPath(TextElement.ForegroundProperty),
                RelativeSource = RelativeSource.Self
            });
            _UpdateMarker(d);
        }
        else
        {
            BindingOperations.ClearBinding(d, _MarkerBrushProperty);
            d.ClearValue(_TextDecorationsProperty(d));
        }
    }

    //--------------------------------------------------------------------------------------------------

    static void _MarkerBrush_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (GetIsOriginalSize(d))
        {
            _UpdateMarker(d);
        }
    }

    //--------------------------------------------------------------------------------------------------

    static void _UpdateMarker(DependencyObject d)
    {
        var brush = d.GetValue(_MarkerBrushProperty) as Brush ?? Brushes.Black;
        d.SetValue(_TextDecorationsProperty(d), CreateOriginalSizeMarker(brush));
    }

    //--------------------------------------------------------------------------------------------------

    static DependencyProperty _TextDecorationsProperty(DependencyObject d)
    {
        return d switch
        {
            TextBlock => TextBlock.TextDecorationsProperty,
            TextBox => TextBox.TextDecorationsProperty,
            _ => Inline.TextDecorationsProperty
        };
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>Thickness of the original size marker, in em: about the stroke width of a regular font.</summary>
    public const double OriginalSizeMarkerThickness = 0.09;

    /// <summary>Distance of the original size marker below the underline position of the font, in em.</summary>
    public const double OriginalSizeMarkerOffset = 0.06;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The dotted underline of an original size, drawn with <paramref name="brush"/>. The pen is about as
    /// thick as the strokes of a regular font, and dots and gaps are as long as the pen is thick.
    /// </summary>
    public static TextDecorationCollection CreateOriginalSizeMarker(Brush brush)
    {
        var pen = new Pen(brush, OriginalSizeMarkerThickness)
        {
            DashStyle = new DashStyle(new[] { 1.0, 1.0 }, 0),
            DashCap = PenLineCap.Flat
        };
        var decorations = new TextDecorationCollection
        {
            new TextDecoration(TextDecorationLocation.Underline, pen, OriginalSizeMarkerOffset, TextDecorationUnit.FontRenderingEmSize, TextDecorationUnit.FontRenderingEmSize)
        };
        if (decorations.CanFreeze)
        {
            decorations.Freeze();
        }
        return decorations;
    }

    #endregion

    #region Rich text

    /// <summary>
    /// The rich text tag of a quantity for <see cref="RichTextBlock"/>, like <c>`q:30;ScalableLength`</c>.
    /// The value is formatted when shown, and again whenever the unit settings change.
    /// </summary>
    public static string ToRichText(double value, QuantityKind kind)
    {
        return $"`q:{value.ToString("R", CultureInfo.InvariantCulture)};{kind}`";
    }

    //--------------------------------------------------------------------------------------------------

    internal static bool TryParseRichText(string tagContent, out double value, out QuantityKind kind)
    {
        value = 0;
        kind = default;
        var parts = tagContent.Split(';');
        return parts.Length == 2
               && double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out value)
               && Enum.TryParse(parts[1], out kind);
    }

    #endregion
}
