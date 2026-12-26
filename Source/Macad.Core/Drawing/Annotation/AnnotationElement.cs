using System;
using System.Collections.Generic;
using Macad.Common;
using Macad.Core.Annotations;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// The part of an annotation that is no dimension and shown at its anchor, like a Symbol or a Number. It is
/// centred on its <see cref="DrawingElement.Position"/> and has a fixed size on paper. It is black; inside of
/// a border the background is white, so nothing behind it shows through.
/// </summary>
/// <remarks>
/// Like all elements an <see cref="AnnotationSetDrawing"/> generates, it is created again after a change
/// instead of being edited.
/// </remarks>
public abstract class AnnotationElement : DrawingElement
{
    #region Properties

    /// <summary>
    /// The line width of borders, symbols and Point references, in mm on paper.
    /// </summary>
    public const float StrokeWidth = 0.13f;

    /// <summary>
    /// The corners of the closed, convex outline, counterclockwise and from the position. The leader ends
    /// there. It is only drawn if the element has a border.
    /// </summary>
    public abstract IReadOnlyList<Pnt2d> Outline { get; }

    /// <summary>
    /// The strokes of the border, from the position, or null for none.
    /// </summary>
    protected virtual IReadOnlyList<AnnotationStroke> BorderStrokes
    {
        get { return null; }
    }

    /// <summary>
    /// The name of the group the element draws itself in.
    /// </summary>
    protected abstract string GroupName { get; }

    #endregion

    #region Members

    // A leader shorter than this, in mm on paper, is not drawn
    const double _MinLeaderLength = 0.01;

    #endregion

    #region Creation

    protected AnnotationElement(Pnt2d position)
    {
        Position = position;
    }

    #endregion

    #region Leader

    /// <summary>
    /// Where the leader from a point ends: on the outline, towards the centre of the element.
    /// </summary>
    /// <param name="point">The point the annotation belongs to.</param>
    /// <returns>The end of the leader, or null if the element covers the point and needs no leader.</returns>
    public Pnt2d? GetLeaderEnd(Pnt2d point)
    {
        var toPoint = new Vec2d(Position, point);
        if (FindLeaderEnd(toPoint) is not { } fromCenter)
            return null;

        var end = Position.Translated(fromCenter);
        return end.Distance(point) < _MinLeaderLength ? null : end;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Finds the end of the leader, see <see cref="GetLeaderEnd"/>.
    /// </summary>
    /// <param name="toPoint">The point, from the centre of the element.</param>
    /// <returns>The end, from the centre of the element, or null if the point is inside of the outline.</returns>
    protected virtual Vec2d? FindLeaderEnd(Vec2d toPoint)
    {
        // The nearest side the ray crosses on its way out of the convex outline
        double factor = 1.0;
        var outline = Outline;
        for (int i = 0; i < outline.Count; i++)
        {
            var start = outline[i];
            var end = outline[(i + 1) % outline.Count];
            var normal = new Vec2d(end.Y - start.Y, start.X - end.X); // Outwards
            var distance = normal.X * toPoint.X + normal.Y * toPoint.Y;
            if (distance > 0)
            {
                factor = Math.Min(factor, (normal.X * start.X + normal.Y * start.Y) / distance);
            }
        }
        return factor < 1.0 ? toPoint.Multiplied(factor) : null;
    }

    #endregion

    #region Rendering

    protected override void CalculateExtents()
    {
        var box = new Bnd_Box2d();
        foreach (var point in Outline)
        {
            box.Add(ToDrawing(point));
        }
        Extents = box;
    }

    //--------------------------------------------------------------------------------------------------

    public override bool Render(IDrawingRenderer renderer)
    {
        if (renderer.RenderElement(this))
            return true;

        // The group itself gets no style. In SVG, the text would inherit its stroke
        renderer.SetStyle(null, null, null);
        renderer.BeginGroup(GroupName);

        if (BorderStrokes is { } border)
        {
            // One closed path, so it can be filled
            renderer.SetStyle(new StrokeStyle(Color.Black, StrokeWidth, LineStyle.Solid), FillStyle.Paper, null);
            renderer.BeginPath();
            renderer.BeginPathSegment();
            foreach (var stroke in border)
            {
                _RenderStroke(renderer, stroke);
            }
            renderer.EndPathSegment();
            renderer.EndPath();
        }
        RenderContent(renderer);

        renderer.EndGroup();
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Renders what is inside of the border.
    /// </summary>
    protected abstract void RenderContent(IDrawingRenderer renderer);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Renders strokes as lines without a fill.
    /// </summary>
    protected void RenderStrokes(IDrawingRenderer renderer, IEnumerable<AnnotationStroke> strokes)
    {
        renderer.SetStyle(new StrokeStyle(Color.Black, StrokeWidth, LineStyle.Solid), null, null);
        renderer.BeginPath();
        foreach (var stroke in strokes)
        {
            renderer.BeginPathSegment();
            _RenderStroke(renderer, stroke);
            renderer.EndPathSegment();
        }
        renderer.EndPath();
    }

    //--------------------------------------------------------------------------------------------------

    void _RenderStroke(IDrawingRenderer renderer, AnnotationStroke stroke)
    {
        switch (stroke)
        {
            case LineStroke line:
                for (int i = 1; i < line.Points.Count; i++)
                {
                    renderer.Line(ToDrawing(line.Points[i - 1]), ToDrawing(line.Points[i]));
                }
                break;

            case ArcStroke arc:
                BrepRenderHelper.RenderCircle(renderer, new Geom2d_Circle(new Ax2d(ToDrawing(arc.Center), Dir2d.DX), arc.Radius),
                                              arc.StartAngle, arc.EndAngle, false);
                break;

            case CircleStroke circle:
                BrepRenderHelper.RenderCircle(renderer, new Geom2d_Circle(new Ax2d(ToDrawing(circle.Center), Dir2d.DX), circle.Radius),
                                              0, Maths.DoublePI, false);
                break;

            default:
                throw new NotSupportedException($"Unknown stroke {stroke.GetType().Name}.");
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Converts a point given from the centre of the element.
    /// </summary>
    protected Pnt2d ToDrawing(Pnt2d point)
    {
        return new Pnt2d(Position.X + point.X, Position.Y + point.Y);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The outline of a rectangle around the centre.
    /// </summary>
    protected static Pnt2d[] CreateRectangle(double width, double height)
    {
        double x = width * 0.5, y = height * 0.5;
        return [new(-x, -y), new(x, -y), new(x, y), new(-x, y)];
    }

    #endregion
}
