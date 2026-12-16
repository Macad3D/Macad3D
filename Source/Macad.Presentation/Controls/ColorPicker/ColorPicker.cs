using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using Color = System.Windows.Media.Color;

namespace Macad.Presentation;

/// <summary>
/// Event arguments for the end of a picker session.
/// </summary>
public sealed class PickerSessionEndedEventArgs : RoutedEventArgs
{
    /// <summary>
    /// True if the session was cancelled with Escape and the color was set back to the start color.
    /// </summary>
    public bool IsReverted { get; }

    /// <summary>
    /// True if the session was applied with a color different from the start color.
    /// </summary>
    public bool IsChanged { get; }

    public PickerSessionEndedEventArgs(RoutedEvent routedEvent, bool isReverted, bool isChanged)
        : base(routedEvent)
    {
        IsReverted = isReverted;
        IsChanged = isChanged;
    }
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Lets the user pick a color in a popup. A picker session runs from opening to closing the popup.
/// The selected color is written live to <see cref="SelectedColor"/>, Escape reverts it to the color
/// the session started with.
/// </summary>
[TemplatePart(Name = _PartColorPickerGrid, Type = typeof(Grid))]
public class ColorPicker : ComboBox
{
    /// <summary>
    /// The maximum number of recent colors, shown as two rows of 13.
    /// </summary>
    public const int MaxRecentColors = 26;

    //--------------------------------------------------------------------------------------------------

    public static readonly DependencyProperty SelectedColorProperty =
        DependencyProperty.Register( "SelectedColor", typeof(Color), typeof(ColorPicker),
                                     new FrameworkPropertyMetadata( Color.FromArgb(0, 0, 0, 0), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    public Color SelectedColor
    {
        get { return (Color)GetValue(SelectedColorProperty); }
        set { SetValue(SelectedColorProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly DependencyProperty RecentUsedColorsProperty = DependencyProperty.Register(
        "RecentUsedColors", typeof(IList<Common.Color>), typeof(ColorPicker), new PropertyMetadata(default(IList<Common.Color>)));

    public IList<Common.Color> RecentUsedColors
    {
        get { return (IList<Common.Color>) GetValue(RecentUsedColorsProperty); }
        set { SetValue(RecentUsedColorsProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly RoutedEvent PickerSessionEndedEvent = EventManager.RegisterRoutedEvent(
        "PickerSessionEnded", RoutingStrategy.Bubble, typeof(EventHandler<PickerSessionEndedEventArgs>), typeof(ColorPicker));

    /// <summary>
    /// Raised when the popup closes, after the color was applied or reverted.
    /// </summary>
    public event EventHandler<PickerSessionEndedEventArgs> PickerSessionEnded
    {
        add { AddHandler(PickerSessionEndedEvent, value); }
        remove { RemoveHandler(PickerSessionEndedEvent, value); }
    }

    //--------------------------------------------------------------------------------------------------

    const string _PartColorPickerGrid = "PART_ColorPickerGrid";
    Grid _ColorPickerGrid;
    ColorPickerPanel _Panel;
    Color _StartColor;
    bool _IsReverting;

    //--------------------------------------------------------------------------------------------------

    static ColorPicker()
    {
        DefaultStyleKeyProperty.OverrideMetadata(
            typeof(ColorPicker), new FrameworkPropertyMetadata(typeof(ColorPicker)));
    }

    //--------------------------------------------------------------------------------------------------

    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _ColorPickerGrid = GetTemplateChild(_PartColorPickerGrid) as Grid;
    }

    //--------------------------------------------------------------------------------------------------

    protected override void OnDropDownOpened(EventArgs e)
    {
        _StartColor = SelectedColor;
        _IsReverting = false;

        if (_ColorPickerGrid == null)
        {
            // Without the template part there is no place for the panel
            base.OnDropDownOpened(e);
            return;
        }

        _Panel = new ColorPickerPanel
        {
            StartColor = _StartColor,
            RecentColors = RecentUsedColors?.Select(c => new ColorPickerItem(c.ToWpfColor())).ToList()
        };

        var binding = new Binding("SelectedColor")
        {
            Source = this
        };
        BindingOperations.SetBinding(_Panel, ColorPickerPanel.SelectedColorProperty, binding);
        _Panel.SelectTabForColor();
        _Panel.PreviewKeyDown += _Panel_PreviewKeyDown;

        _ColorPickerGrid.Children.Add(_Panel);

        base.OnDropDownOpened(e);

        _Panel.Focus();
    }

    //--------------------------------------------------------------------------------------------------

    protected override void OnPreviewKeyDown(KeyEventArgs e)
    {
        // The combo box closes the popup on Escape itself, mark it as reverting before
        if (e.Key == Key.Escape && IsDropDownOpen)
        {
            _IsReverting = true;
        }
        base.OnPreviewKeyDown(e);
    }

    //--------------------------------------------------------------------------------------------------

    void _Panel_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            _IsReverting = true;
            IsDropDownOpen = false;
            e.Handled = true;
        }
    }

    //--------------------------------------------------------------------------------------------------

    protected override void OnDropDownClosed(EventArgs e)
    {
        base.OnDropDownClosed(e);

        if (_Panel != null)
        {
            BindingOperations.ClearBinding(_Panel, ColorPickerPanel.SelectedColorProperty);
            _Panel.PreviewKeyDown -= _Panel_PreviewKeyDown;
            // The template may have been replaced while the popup was open
            (_Panel.Parent as Panel)?.Children.Remove(_Panel);
            _Panel = null;
        }

        bool isReverted = _IsReverting;
        _IsReverting = false;
        if (isReverted)
        {
            SelectedColor = _StartColor;
        }

        bool isChanged = !isReverted && SelectedColor != _StartColor;
        if (isChanged)
        {
            _AddRecentColor(SelectedColor.ToMacadColor());
        }

        RaiseEvent(new PickerSessionEndedEventArgs(PickerSessionEndedEvent, isReverted, isChanged));
    }

    //--------------------------------------------------------------------------------------------------

    void _AddRecentColor(Common.Color color)
    {
        var list = RecentUsedColors;
        if (list == null)
            return;

        list.Remove(color);
        list.Insert(0, color);
        while (list.Count > MaxRecentColors)
            list.RemoveAt(list.Count - 1);
    }
}
