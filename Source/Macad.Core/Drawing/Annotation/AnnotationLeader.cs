using Macad.Common;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// The line from the point an annotation belongs to, marked with a dot, to its <see cref="AnnotationElement"/>.
/// The <see cref="Leader"/> of a dimension has an arrow and carries the value itself.
/// </summary>
public sealed class AnnotationLeader : DrawingElement
{
    /// <summary>
    /// The diameter of the dot, in mm on paper.
    /// </summary>
    public const double DotDiameter = 1.0;

    /// <summary>
    /// The point the annotation belongs to.
    /// </summary>
    public Pnt2d Point { get; }

    /// <summary>
    /// Where the line ends, at the outline of the element.
    /// </summary>
    public Pnt2d End { get; }

    //--------------------------------------------------------------------------------------------------

    public AnnotationLeader(Pnt2d point, Pnt2d end)
    {
        Point = point;
        End = end;
    }

    //--------------------------------------------------------------------------------------------------

    protected override void CalculateExtents()
    {
        var box = new Bnd_Box2d();
        box.Add(End);
        DrawingRenderHelper.AddDotToBox(box, Point, DotDiameter);
        Extents = box;
    }

    //--------------------------------------------------------------------------------------------------

    public override bool Render(IDrawingRenderer renderer)
    {
        if (renderer.RenderElement(this))
            return true;

        renderer.SetStyle(new StrokeStyle(Color.Black, 0.1f, LineStyle.Solid), null, null);
        renderer.BeginGroup("Leader");
        renderer.Line(Point, End);
        DrawingRenderHelper.RenderDot(renderer, Point, DotDiameter);
        renderer.EndGroup();
        return true;
    }
}
