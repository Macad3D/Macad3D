using System.Collections.Generic;
using Macad.Common;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// Marks where two lines meet outside the drawn edges, as in ISO 129: thin solid projection lines from
/// the edges through the point, and a dot on it. An angle measured between such lines is dimensioned
/// around that point.
/// </summary>
public sealed class IntersectionMarks : DrawingElement
{
    #region Properties

    /// <summary>
    /// Where the lines meet.
    /// </summary>
    public Pnt2d Point { get; }

    /// <summary>
    /// The projection lines, each from an edge through <see cref="Point"/> and on past it.
    /// </summary>
    public IReadOnlyList<(Pnt2d Start, Pnt2d End)> Lines { get; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// How far the projection lines run on past the point, in mm on paper.
    /// </summary>
    public const double Overshoot = 2.0;

    /// <summary>
    /// The diameter of the dot, in mm on paper.
    /// </summary>
    public const double DotDiameter = 0.5;

    #endregion

    #region Initialization

    /// <summary>
    /// Creates the marks of a point.
    /// </summary>
    /// <param name="point">Where the lines meet.</param>
    /// <param name="edgeEnds">The ends of the edges nearest to the point; a line is drawn from each through
    /// the point, unless it lies (nearly) on it.</param>
    public IntersectionMarks(Pnt2d point, IEnumerable<Pnt2d> edgeEnds)
    {
        Point = point;
        var lines = new List<(Pnt2d, Pnt2d)>();
        foreach (var end in edgeEnds)
        {
            var toPoint = new Vec2d(end, point);
            if (toPoint.Magnitude() < 0.01)
                continue;

            lines.Add((end, point.Translated(toPoint.Normalized().Multiplied(Overshoot))));
        }
        Lines = lines;
    }

    #endregion

    #region Rendering

    protected override void CalculateExtents()
    {
        var box = new Bnd_Box2d();
        foreach (var (start, end) in Lines)
        {
            box.Add(start);
            box.Add(end);
        }

        var radius = DotDiameter / 2;
        box.Add(Point.Translated(new Vec2d(-radius, -radius)));
        box.Add(Point.Translated(new Vec2d(radius, radius)));
        Extents = box;
    }

    //--------------------------------------------------------------------------------------------------

    public override bool Render(IDrawingRenderer renderer)
    {
        if (renderer.RenderElement(this))
            return true;

        renderer.SetStyle(new StrokeStyle(Color.Black, 0.1f, LineStyle.Solid), null, null);
        foreach (var (start, end) in Lines)
        {
            renderer.Line(start, end);
        }

        renderer.SetStyle(null, new FillStyle(Color.Black), null);
        renderer.BeginPath();
        renderer.BeginPathSegment();
        BrepRenderHelper.RenderCircle(renderer, new Geom2d_Circle(new Ax2d(Point, Dir2d.DX), DotDiameter / 2), 0, Maths.DoublePI, false);
        renderer.EndPathSegment();
        renderer.EndPath();
        return true;
    }

    #endregion
}
