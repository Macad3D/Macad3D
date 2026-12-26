using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using Macad.Core.Annotations;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// A choice in a <see cref="BorderShapeSelector"/>.
/// </summary>
/// <param name="Shape">The border shape, or null for none.</param>
public sealed record BorderShapeOption(BorderShape Shape)
{
    /// <summary>
    /// The stored name of the shape, an empty string for none.
    /// </summary>
    public string Name => Shape?.Name ?? string.Empty;

    /// <summary>
    /// The name shown to the user.
    /// </summary>
    public string Title => Shape?.Name ?? "None";
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Selects one of the border shapes or none, shown as icons.
/// </summary>
public partial class BorderShapeSelector : UserControl
{
    public static readonly DependencyProperty SelectedNameProperty = DependencyProperty.Register(
        nameof(SelectedName), typeof(string), typeof(BorderShapeSelector),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                                      (d, _) => ((BorderShapeSelector)d)._UpdateSelection()));

    /// <summary>
    /// The stored name of the selected shape, or an empty string for no border. With any other name nothing is
    /// selected, and it stays until the user selects something.
    /// </summary>
    public string SelectedName
    {
        get { return (string)GetValue(SelectedNameProperty); }
        set { SetValue(SelectedNameProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly DependencyProperty AllowsNoneProperty = DependencyProperty.Register(
        nameof(AllowsNone), typeof(bool), typeof(BorderShapeSelector),
        new PropertyMetadata(false, (d, _) => ((BorderShapeSelector)d)._UpdateOptions()));

    /// <summary>
    /// Whether no border can be selected too.
    /// </summary>
    public bool AllowsNone
    {
        get { return (bool)GetValue(AllowsNoneProperty); }
        set { SetValue(AllowsNoneProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public BorderShapeSelector()
    {
        InitializeComponent();
        _UpdateOptions();
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateOptions()
    {
        var options = BorderShape.All.Select(shape => new BorderShapeOption(shape));
        ShapeList.ItemsSource = (AllowsNone ? options.Prepend(new BorderShapeOption(null)) : options).ToArray();
        _UpdateSelection();
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateSelection()
    {
        ShapeList.SelectedItem = ShapeList.Items.OfType<BorderShapeOption>().FirstOrDefault(option => option.Name == SelectedName);
    }

    //--------------------------------------------------------------------------------------------------

    void _ShapeList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ShapeList.SelectedItem is BorderShapeOption option && option.Name != SelectedName)
        {
            SetCurrentValue(SelectedNameProperty, option.Name);
        }
    }
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Makes the icon of a <see cref="BorderShape"/> from its strokes, 18 units wide and high. Without a shape it
/// is a diagonal line.
/// </summary>
public sealed class BorderShapeToGeometryConverter : IValueConverter
{
    public static BorderShapeToGeometryConverter Instance { get; } = new();

    const double _IconSize = 18.0;
    static readonly Geometry _None = Geometry.Parse("M 3,15 L 15,3"); // Frozen

    //--------------------------------------------------------------------------------------------------

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not BorderShape shape)
            return _None;

        // All shapes as large as possible, although around a label the triangle is much larger than the circle
        var outline = shape.GetOutline(0, 0, 1.0);
        double left = outline.Min(point => point.X), right = outline.Max(point => point.X);
        double bottom = outline.Min(point => point.Y), top = outline.Max(point => point.Y);
        double scale = (_IconSize - 2.0) / Math.Max(right - left, top - bottom);

        var points = outline.Select(point => new Point(_IconSize * 0.5 + (point.X - (left + right) * 0.5) * scale,
                                                       _IconSize * 0.5 - (point.Y - (bottom + top) * 0.5) * scale)).ToList();
        var geometry = new StreamGeometry();
        using (var context = geometry.Open())
        {
            context.BeginFigure(points[0], false, true);
            context.PolyLineTo(points.Skip(1).ToList(), true, true);
        }
        geometry.Freeze();
        return geometry;
    }

    //--------------------------------------------------------------------------------------------------

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
