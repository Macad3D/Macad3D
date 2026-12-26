using System;
using System.Collections.Generic;
using System.Linq;
using Macad.Occt;

namespace Macad.Core.Annotations;

/// <summary>
/// The outline around the content of an annotation, like the label of a Number. The shapes have no meaning of
/// their own. This is the table of all shapes; <see cref="Find"/> looks one up by the name stored in files.
/// </summary>
/// <remarks>
/// A shape is a function from the size of its content to strokes. The content is never scaled: with wide
/// content, circle, square and hexagon stretch sideways at a fixed height, triangle and diamond grow evenly.
/// All shapes are convex and contain the centre of the content, so they can be filled with a triangle fan.
/// </remarks>
public sealed class BorderShape
{
    /// <summary>
    /// The function of a shape. Two characters of a label fit the basic size of every shape.
    /// </summary>
    /// <param name="width">The width of the content.</param>
    /// <param name="height">The height of the content.</param>
    /// <param name="size">The basic size: the diameter of the circle around narrow content.</param>
    delegate IReadOnlyList<AnnotationStroke> StrokeFunction(double width, double height, double size);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The name stored in files. It must not be changed after a release.
    /// </summary>
    public string Name { get; }

    readonly StrokeFunction _CreateStrokes;

    //--------------------------------------------------------------------------------------------------

    BorderShape(string name, StrokeFunction createStrokes)
    {
        Name = name;
        _CreateStrokes = createStrokes;
    }

    //--------------------------------------------------------------------------------------------------

    #region Table

    public static BorderShape Circle { get; } = new("Circle", _CreateCircle);

    public static BorderShape Square { get; } = new("Square", _CreateSquare);

    public static BorderShape Triangle { get; } = new("Triangle", _CreateTriangle);

    public static BorderShape Diamond { get; } = new("Diamond", _CreateDiamond);

    public static BorderShape Hexagon { get; } = new("Hexagon", _CreateHexagon);

    /// <summary>
    /// All shapes, in the order they are offered.
    /// </summary>
    public static IReadOnlyList<BorderShape> All { get; } = [Circle, Square, Triangle, Diamond, Hexagon];

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Finds a shape by its stored name.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <returns>The shape, or null if this version does not know the name.</returns>
    public static BorderShape Find(string name)
    {
        return All.FirstOrDefault(shape => shape.Name == name);
    }

    #endregion

    #region Strokes

    /// <summary>
    /// The strokes of the shape around content of a given size, centred on it. They follow each other
    /// counterclockwise and close the outline.
    /// </summary>
    /// <param name="width">The width of the content.</param>
    /// <param name="height">The height of the content.</param>
    /// <param name="size">The basic size: the diameter of the circle around narrow content.</param>
    public IReadOnlyList<AnnotationStroke> GetStrokes(double width, double height, double size)
    {
        return _CreateStrokes(width, height, size);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The corners of the closed, convex outline, with curves flattened. The first corner is not repeated.
    /// </summary>
    /// <inheritdoc cref="GetStrokes"/>
    public IReadOnlyList<Pnt2d> GetOutline(double width, double height, double size)
    {
        var points = new List<Pnt2d>();
        foreach (var point in GetStrokes(width, height, size).SelectMany(stroke => stroke.Flatten()))
        {
            if (points.Count == 0 || points[^1].Distance(point) > size * 1e-6)
            {
                points.Add(point);
            }
        }
        if (points[^1].Distance(points[0]) <= size * 1e-6)
        {
            points.RemoveAt(points.Count - 1);
        }
        return points;
    }

    //--------------------------------------------------------------------------------------------------

    static IReadOnlyList<AnnotationStroke> _CreateCircle(double width, double height, double size)
    {
        double radius = size * 0.5;
        double straight = width * 0.5 + size * 0.17 - radius; // Half the length of the straight parts
        if (straight <= 0)
            return [new CircleStroke(new Pnt2d(0, 0), radius)];

        return
        [
            new ArcStroke(new Pnt2d(straight, 0), radius, -Math.PI * 0.5, Math.PI * 0.5),
            new LineStroke([new Pnt2d(straight, radius), new Pnt2d(-straight, radius)]),
            new ArcStroke(new Pnt2d(-straight, 0), radius, Math.PI * 0.5, Math.PI * 1.5),
            new LineStroke([new Pnt2d(-straight, -radius), new Pnt2d(straight, -radius)])
        ];
    }

    //--------------------------------------------------------------------------------------------------

    static IReadOnlyList<AnnotationStroke> _CreateSquare(double width, double height, double size)
    {
        double y = size * 0.46;
        double x = Math.Max(y, width * 0.5 + size * 0.14);
        return _Polygon(new(-x, -y), new(x, -y), new(x, y), new(-x, y));
    }

    //--------------------------------------------------------------------------------------------------

    static IReadOnlyList<AnnotationStroke> _CreateTriangle(double width, double height, double size)
    {
        // Equilateral and pointing up, around the corners of the content
        double padding = size * 0.08;
        double side = Math.Max(size * 1.42, width + 2.0 * padding + 2.0 * (height + padding) / Math.Sqrt(3.0));
        double bottom = -height * 0.5 - padding;
        return _Polygon(new(-side * 0.5, bottom), new(side * 0.5, bottom), new(0, bottom + side * Math.Sqrt(3.0) * 0.5));
    }

    //--------------------------------------------------------------------------------------------------

    static IReadOnlyList<AnnotationStroke> _CreateDiamond(double width, double height, double size)
    {
        double corner = Math.Max(size * 0.66, (width + height) * 0.5 + size * 0.11);
        return _Polygon(new(0, -corner), new(corner, 0), new(0, corner), new(-corner, 0));
    }

    //--------------------------------------------------------------------------------------------------

    static IReadOnlyList<AnnotationStroke> _CreateHexagon(double width, double height, double size)
    {
        double y = size * 0.49;
        double x = Math.Max(size * 0.29, width * 0.5 - size * 0.03);
        double tip = x + size * 0.28;
        return _Polygon(new(-x, -y), new(x, -y), new(tip, 0), new(x, y), new(-x, y), new(-tip, 0));
    }

    //--------------------------------------------------------------------------------------------------

    static IReadOnlyList<AnnotationStroke> _Polygon(params Pnt2d[] corners)
    {
        return [new LineStroke([.. corners, corners[0]])];
    }

    #endregion
}
