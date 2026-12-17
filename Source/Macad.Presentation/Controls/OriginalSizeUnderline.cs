using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Macad.Presentation;

/// <summary>
/// Draws the dotted underline of an original size as one continuous line, from the first character of
/// <see cref="Target"/> to the end of <see cref="TrailingElement"/>, like the unit label of a <see cref="ValueEditBox"/>.
/// Two separate text decorations would each start their own dot pattern, and overlap where they meet.
/// It looks like <see cref="QuantityText.CreateOriginalSizeMarker"/>, and has to lie above both elements.
/// </summary>
public class OriginalSizeUnderline : FrameworkElement
{
    public static readonly DependencyProperty TargetProperty = DependencyProperty.Register(
        nameof(Target), typeof(TextBox), typeof(OriginalSizeUnderline), new PropertyMetadata(null, _Target_Changed));

    public TextBox Target
    {
        get { return (TextBox)GetValue(TargetProperty); }
        set { SetValue(TargetProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly DependencyProperty TrailingElementProperty = DependencyProperty.Register(
        nameof(TrailingElement), typeof(FrameworkElement), typeof(OriginalSizeUnderline), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    public FrameworkElement TrailingElement
    {
        get { return (FrameworkElement)GetValue(TrailingElementProperty); }
        set { SetValue(TrailingElementProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    (double Start, double End, double Y, double FontSize, Brush Brush) _Line;

    //--------------------------------------------------------------------------------------------------

    public OriginalSizeUnderline()
    {
        IsHitTestVisible = false;
        LayoutUpdated += (_, _) => _UpdateLine();
        IsVisibleChanged += (_, _) => _UpdateLine();
    }

    //--------------------------------------------------------------------------------------------------

    static void _Target_Changed(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var underline = (OriginalSizeUnderline)d;
        if (e.OldValue is TextBox oldTarget)
            oldTarget.TextChanged -= underline._Target_TextChanged;
        if (e.NewValue is TextBox newTarget)
            newTarget.TextChanged += underline._Target_TextChanged;
        underline._UpdateLine();
    }

    //--------------------------------------------------------------------------------------------------

    void _Target_TextChanged(object sender, TextChangedEventArgs e)
    {
        _UpdateLine();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The text can move without a layout pass of this element, e.g. when typing, so the line is checked
    /// after every layout and redrawn only when it has changed.
    /// </summary>
    void _UpdateLine()
    {
        var line = _ComputeLine();
        if (line == _Line)
            return;

        _Line = line;
        InvalidateVisual();
    }

    //--------------------------------------------------------------------------------------------------

    (double, double, double, double, Brush) _ComputeLine()
    {
        var target = Target;
        if (!IsVisible || target == null || string.IsNullOrEmpty(target.Text))
            return default;

        Rect first = target.GetRectFromCharacterIndex(0);
        Rect last = target.GetRectFromCharacterIndex(target.Text.Length - 1, true);
        if (first.IsEmpty || last.IsEmpty)
            return default;

        var start = target.TranslatePoint(first.TopLeft, this);
        var end = target.TranslatePoint(last.TopRight, this);

        var trailing = TrailingElement;
        if (trailing is { IsVisible: true, ActualWidth: > 0 } && (trailing is not TextBlock textBlock || !string.IsNullOrEmpty(textBlock.Text)))
        {
            end.X = Math.Max(end.X, trailing.TranslatePoint(new Point(trailing.ActualWidth, 0), this).X);
        }

        // Below the baseline, at the place of a text decoration with the same offset
        double fontSize = target.FontSize;
        var typeface = new Typeface(target.FontFamily, target.FontStyle, target.FontWeight, target.FontStretch);
        double underlinePosition = typeface.TryGetGlyphTypeface(out var glyphTypeface) ? glyphTypeface.UnderlinePosition : -0.1;
        double baseline = target.FontFamily.Baseline * fontSize;
        double y = start.Y + baseline - underlinePosition * fontSize + QuantityText.OriginalSizeMarkerOffset * fontSize;

        return (start.X, end.X, y, fontSize, target.Foreground);
    }

    //--------------------------------------------------------------------------------------------------

    protected override void OnRender(DrawingContext drawingContext)
    {
        var (start, end, y, fontSize, brush) = _Line;
        if (brush == null || end <= start)
            return;

        var pen = new Pen(brush, QuantityText.OriginalSizeMarkerThickness * fontSize)
        {
            DashStyle = new DashStyle(new[] { 1.0, 1.0 }, 0),
            DashCap = PenLineCap.Flat
        };
        drawingContext.DrawLine(pen, new Point(start, y), new Point(end, y));
    }
}
