using System.Collections.Generic;
using Macad.Core.Annotations;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// The pictogram of a Symbol, with or without a border.
/// </summary>
public sealed class SymbolElement : AnnotationElement
{
    #region Properties

    /// <summary>
    /// The width and height of the pictogram, in mm on paper. The border goes around it.
    /// </summary>
    public const double Size = 5.0;

    public AnnotationSymbol Symbol { get; }

    public override IReadOnlyList<Pnt2d> Outline { get; }

    protected override IReadOnlyList<AnnotationStroke> BorderStrokes { get; }

    protected override string GroupName
    {
        get { return "Symbol"; }
    }

    #endregion

    #region Members

    // How far the leader ends from a pictogram without a border, in mm on paper
    const double _Margin = 0.6;

    #endregion

    #region Creation

    /// <summary>
    /// Creates the element.
    /// </summary>
    /// <param name="position">The centre.</param>
    /// <param name="symbol">The pictogram.</param>
    /// <param name="border">The border shape, or null for none.</param>
    public SymbolElement(Pnt2d position, AnnotationSymbol symbol, BorderShape border)
        : base(position)
    {
        Symbol = symbol;
        if (border != null)
        {
            var (width, height, size) = symbol.GetBorderSize(border, Size);
            BorderStrokes = border.GetStrokes(width, height, size);
            Outline = border.GetOutline(width, height, size);
        }
        else
        {
            Outline = CreateRectangle(Size + 2 * _Margin, Size + 2 * _Margin);
        }
    }

    #endregion

    #region Rendering

    protected override void RenderContent(IDrawingRenderer renderer)
    {
        RenderStrokes(renderer, Symbol.GetStrokes(Size));
    }

    #endregion
}
