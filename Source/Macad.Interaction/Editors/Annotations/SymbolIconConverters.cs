using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using Macad.Core.Annotations;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// Makes the icon of an <see cref="AnnotationSymbol"/> from its strokes, on its grid with the origin at the
/// upper left corner. It is to be drawn as lines without a fill.
/// </summary>
public sealed class SymbolToGeometryConverter : IValueConverter
{
    public static SymbolToGeometryConverter Instance { get; } = new();

    //--------------------------------------------------------------------------------------------------

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not AnnotationSymbol symbol)
            return null;

        const double center = AnnotationSymbol.GridSize * 0.5;
        var geometry = new StreamGeometry();
        using (var context = geometry.Open())
        {
            foreach (var stroke in symbol.GetStrokes(AnnotationSymbol.GridSize))
            {
                var points = stroke.Flatten().Select(point => new Point(center + point.X, center - point.Y)).ToList();
                context.BeginFigure(points[0], false, false);
                context.PolyLineTo(points.Skip(1).ToList(), true, true);
            }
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

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Makes an image of an <see cref="AnnotationSymbol"/> from its strokes in the text colour of the theme, for
/// controls that take an image instead of a geometry.
/// </summary>
public sealed class SymbolToImageConverter : IValueConverter
{
    public static SymbolToImageConverter Instance { get; } = new();

    //--------------------------------------------------------------------------------------------------

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (SymbolToGeometryConverter.Instance.Convert(value, typeof(Geometry), parameter, culture) is not Geometry geometry)
            return null;

        var brush = Application.Current?.TryFindResource("Macad.Brushes.Text") as Brush ?? Brushes.Black;
        var pen = new Pen(brush, 1.3) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
        var drawing = new DrawingGroup();
        // Keeps the size of the grid, so all symbols are drawn in the same scale
        drawing.Children.Add(new GeometryDrawing(Brushes.Transparent, null, new RectangleGeometry(new Rect(0, 0, AnnotationSymbol.GridSize, AnnotationSymbol.GridSize))));
        drawing.Children.Add(new GeometryDrawing(null, pen, geometry));
        var image = new DrawingImage(drawing);
        image.Freeze();
        return image;
    }

    //--------------------------------------------------------------------------------------------------

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
