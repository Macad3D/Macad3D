using System;
using System.Collections.Generic;
using System.Linq;
using Macad.Occt;

namespace Macad.Core.Annotations;

/// <summary>
/// The pictogram of a Symbol for a work step or property, such as cut or glue. This is the table of all
/// built-in ones; <see cref="Find"/> looks one up by the name stored in files.
/// </summary>
/// <remarks>
/// A pictogram is a list of strokes on a square grid <see cref="GridSize"/> units wide. It keeps its size, a
/// border goes around it.
/// </remarks>
public sealed class AnnotationSymbol
{
    /// <summary>
    /// The width and height of the grid the strokes are defined on.
    /// </summary>
    public const double GridSize = 24.0;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The name stored in files. It must not be changed after a release.
    /// </summary>
    public string Name { get; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The name shown to the user.
    /// </summary>
    public string Title { get; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The border shape a new Symbol starts with, until the user chooses another one.
    /// </summary>
    public BorderShape DefaultBorder { get; }

    //--------------------------------------------------------------------------------------------------

    readonly IReadOnlyList<AnnotationStroke> _Strokes; // On the grid, around its centre
    readonly double _Width; // Of the narrowest box on the grid that has the grid's centre in its middle

    //--------------------------------------------------------------------------------------------------

    AnnotationSymbol(string name, string title, BorderShape defaultBorder, params AnnotationStroke[] strokes)
    {
        Name = name;
        Title = title;
        DefaultBorder = defaultBorder;
        _Strokes = strokes;
        _Width = 2.0 * strokes.SelectMany(stroke => stroke.Flatten()).Max(point => Math.Abs(point.X));
    }

    //--------------------------------------------------------------------------------------------------

    #region Table

    public static AnnotationSymbol Glue { get; } = new("Glue", "Glue", BorderShape.Circle, _CreateTube());

    public static AnnotationSymbol NoGlue { get; } = new("NoGlue", "Do not glue", BorderShape.Circle,
        [.. _CreateTube(), _Line(2.5, 2.5, 21.5, 21.5)]);

    public static AnnotationSymbol Cut { get; } = new("Cut", "Cut", BorderShape.Circle,
        _Line(10, 10, 3, 21, 14, 14, 10, 10),
        _Line(10, 10, 17.5, 2.5, 21.5, 6.5, 14, 14));

    public static AnnotationSymbol Score { get; } = new("Score", "Score", BorderShape.Circle,
        _Line(8, 2, 8, 8, 14, 16, 14, 2),
        _Line(8, 8, 14, 8),
        _Line(2, 20.5, 6, 20.5),
        _Line(10, 20.5, 14, 20.5),
        _Line(18, 20.5, 22, 20.5));

    public static AnnotationSymbol Drill { get; } = new("Drill", "Drill", BorderShape.Circle,
        _Line(9, 17, 9, 2, 15, 2, 15, 17, 12, 22, 9, 17),
        _Line(9, 9, 15, 5),
        _Line(9, 13, 15, 9),
        _Line(9, 17, 15, 13));

    public static AnnotationSymbol Sand { get; } = new("Sand", "Sand", BorderShape.Circle,
        _Line(5, 4, 19, 4, 19, 11, 5, 11, 5, 4),
        _Line(2, 14.5, 22, 14.5),
        _Line(7, 14.5, 4, 20),
        _Line(12, 14.5, 9, 20),
        _Line(17, 14.5, 14, 20),
        _Line(22, 14.5, 19, 20));

    public static AnnotationSymbol Paint { get; } = new("Paint", "Paint", BorderShape.Circle,
        _Line(10.5, 10, 10.5, 3.5),
        _Arc(12, 3.5, 1.5, 180, 360),
        _Line(13.5, 3.5, 13.5, 10),
        _Line(8, 10, 16, 10, 16, 14, 8, 14, 8, 10),
        _Line(8, 14, 8, 22, 16, 18.5, 16, 14),
        _Line(12, 14, 12, 17));

    public static AnnotationSymbol MountainFold { get; } = new("MountainFold", "Mountain fold", BorderShape.Circle,
        _Line(2, 12, 12, 4, 22, 12),
        _Line(5.5, 13, 5.5, 21),
        _Line(3, 18.5, 5.5, 21, 8, 18.5),
        _Line(18.5, 13, 18.5, 21),
        _Line(16, 18.5, 18.5, 21, 21, 18.5));

    public static AnnotationSymbol ValleyFold { get; } = new("ValleyFold", "Valley fold", BorderShape.Circle,
        _Line(2, 12, 12, 20, 22, 12),
        _Line(5.5, 11, 5.5, 3),
        _Line(3, 5.5, 5.5, 3, 8, 5.5),
        _Line(18.5, 11, 18.5, 3),
        _Line(16, 5.5, 18.5, 3, 21, 5.5));

    public static AnnotationSymbol BothSides { get; } = new("BothSides", "Both sides", BorderShape.Circle,
        _Line(12, 2, 12, 8),
        _Line(12, 11, 12, 13),
        _Line(12, 16, 12, 22),
        _Line(9, 12, 2, 12),
        _Line(5, 9, 2, 12, 5, 15),
        _Line(15, 12, 22, 12),
        _Line(19, 9, 22, 12, 19, 15));

    public static AnnotationSymbol TurnOver { get; } = new("TurnOver", "Turn over", BorderShape.Circle,
        _Line(2, 16.5, 22, 16.5),
        _Circle(10.5, 11, 5.5),
        _Line(18.5, 13, 22, 16.5, 18.5, 20));

    public static AnnotationSymbol Optional { get; } = new("Optional", "Optional", BorderShape.Circle,
        _Arc(12, 7.5, 5, 180, 405),
        _Line(15.54, 11.04, 12, 14.5, 12, 17),
        _Circle(12, 21, 0.9));

    public static AnnotationSymbol Attention { get; } = new("Attention", "Attention", BorderShape.Triangle,
        _Line(12, 3, 12, 16),
        _Circle(12, 20.5, 1));

    /// <summary>
    /// All symbols, in the order they are offered.
    /// </summary>
    public static IReadOnlyList<AnnotationSymbol> All { get; } =
        [Glue, NoGlue, Cut, Score, Drill, Sand, Paint, MountainFold, ValleyFold, BothSides, TurnOver, Optional, Attention];

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Drawn in place of a symbol this version does not know: a dashed square with a cross through it. It is
    /// not offered and its name is never stored.
    /// </summary>
    public static AnnotationSymbol Unknown { get; } = new("", "Unknown", BorderShape.Circle, _CreateUnknown());

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Finds a symbol by its stored name.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <returns>The symbol, or null if this version does not know the name.</returns>
    public static AnnotationSymbol Find(string name)
    {
        return All.FirstOrDefault(symbol => symbol.Name == name);
    }

    #endregion

    #region Strokes

    /// <summary>
    /// The strokes of the pictogram, centred on the origin.
    /// </summary>
    /// <param name="size">The width and height of the whole grid. The pictogram does not fill all of it.</param>
    public IReadOnlyList<AnnotationStroke> GetStrokes(double size)
    {
        double scale = size / GridSize;
        return _Strokes.Select(stroke => stroke.Scaled(scale)).ToArray();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// What a border shape has to go around, so that every symbol fits into it. These are the arguments of
    /// <see cref="BorderShape.GetStrokes"/> and <see cref="BorderShape.GetOutline"/>. The pictograms leave
    /// the corners of their grid free, so each shape can be tighter than one around the whole grid.
    /// </summary>
    /// <param name="border">The border shape.</param>
    /// <param name="size">The size of the grid, as for <see cref="GetStrokes"/>.</param>
    public (double Width, double Height, double Size) GetBorderSize(BorderShape border, double size)
    {
        if (border == BorderShape.Square)
            return (size * 0.8, size, size * 1.4);
        if (border == BorderShape.Triangle)
            return (size * _Width / GridSize, size * 0.85, size * 1.35);
        if (border == BorderShape.Diamond)
            return (size, size * 0.8, size * 1.5);
        return (size * 0.6, size * 0.8, size * 1.5);
    }

    //--------------------------------------------------------------------------------------------------

    static AnnotationStroke[] _CreateTube()
    {
        return
        [
            _Line(5, 2, 19, 2),
            _Line(6, 2, 8, 11, 16, 11, 18, 2),
            _Line(10, 11, 11, 14.5, 13, 14.5, 14, 11),
            _Line(10.08, 18.94, 12, 16, 13.92, 18.94),
            _Arc(12, 20.2, 2.3, -33.3, 213.3)
        ];
    }

    //--------------------------------------------------------------------------------------------------

    static AnnotationStroke[] _CreateUnknown()
    {
        // Three dashes per side, half of one on each side of a corner. The cross has a dash in its middle.
        const double dash = 3.6, period = 6.0, near = 3.0, far = 21.0;
        var strokes = new List<AnnotationStroke>
        {
            _Line(near, near + dash / 2, near, near, near + dash / 2, near),
            _Line(far - dash / 2, near, far, near, far, near + dash / 2),
            _Line(far, far - dash / 2, far, far, far - dash / 2, far),
            _Line(near + dash / 2, far, near, far, near, far - dash / 2)
        };
        for (int i = 1; i < 3; i++)
        {
            double start = near + i * period - dash / 2, end = start + dash;
            strokes.Add(_Line(start, near, end, near));
            strokes.Add(_Line(far, start, far, end));
            strokes.Add(_Line(start, far, end, far));
            strokes.Add(_Line(near, start, near, end));
        }

        const double center = GridSize / 2;
        double corner = far - center;
        for (int i = -2; i <= 2; i++)
        {
            double start = Math.Max((i * period - dash / 2) * Math.Sqrt(0.5), -corner);
            double end = Math.Min((i * period + dash / 2) * Math.Sqrt(0.5), corner);
            strokes.Add(_Line(center + start, center + start, center + end, center + end));
            strokes.Add(_Line(center + start, center - start, center + end, center - end));
        }
        return strokes.ToArray();
    }

    //--------------------------------------------------------------------------------------------------

    // The table is written with the origin at the upper left corner of the grid and y down. The strokes have
    // it in the centre and y up.

    static Pnt2d _Point(double x, double y)
    {
        return new Pnt2d(x - GridSize / 2, GridSize / 2 - y);
    }

    //--------------------------------------------------------------------------------------------------

    static LineStroke _Line(params double[] coordinates)
    {
        return new LineStroke(coordinates.Chunk(2).Select(point => _Point(point[0], point[1])).ToArray());
    }

    //--------------------------------------------------------------------------------------------------

    static CircleStroke _Circle(double x, double y, double radius)
    {
        return new CircleStroke(_Point(x, y), radius);
    }

    //--------------------------------------------------------------------------------------------------

    /// <param name="x">The centre of the arc.</param>
    /// <param name="y">The centre of the arc.</param>
    /// <param name="radius">The radius.</param>
    /// <param name="start">Where the arc starts, in degrees, clockwise from the x-axis as seen on the grid.</param>
    /// <param name="end">Where the arc ends, greater than the start.</param>
    static ArcStroke _Arc(double x, double y, double radius, double start, double end)
    {
        return new ArcStroke(_Point(x, y), radius, -end * Math.PI / 180.0, -start * Math.PI / 180.0);
    }

    #endregion
}
