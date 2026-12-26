using System.Collections.Generic;
using Macad.Core.Annotations;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// The cross of a Point reference. It lies flat on the paper: in the face, as in the viewport, it would shrink
/// to a line when the face is seen edge-on.
/// </summary>
public sealed class PointReferenceElement : AnnotationElement
{
    /// <summary>
    /// The length of the lines, in mm on paper.
    /// </summary>
    public const double Size = 4.0;

    public override IReadOnlyList<Pnt2d> Outline { get; } = CreateRectangle(Size, Size);

    protected override string GroupName
    {
        get { return "Point reference"; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the element.
    /// </summary>
    /// <param name="position">The point.</param>
    public PointReferenceElement(Pnt2d position)
        : base(position)
    {
    }

    //--------------------------------------------------------------------------------------------------

    protected override void RenderContent(IDrawingRenderer renderer)
    {
        const double half = Size * 0.5;
        RenderStrokes(renderer,
        [
            new LineStroke([new(-half, 0), new(half, 0)]),
            new LineStroke([new(0, -half), new(0, half)])
        ]);
    }
}
