using System;
using Macad.Common;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// An <see cref="AnnotationElement"/> that shows text, in the default font and size of drawings, like the
/// dimensions. What surrounds the text grows and shrinks with its size.
/// </summary>
public abstract class AnnotationTextElement : AnnotationElement
{
    protected FontStyle Font { get; }

    /// <summary>
    /// The size of the text compared to the one the sizes on paper are given for.
    /// </summary>
    protected double TextScale
    {
        get { return Font.Size / _BasicTextSize; }
    }

    //--------------------------------------------------------------------------------------------------

    const double _BasicTextSize = 3.0;

    //--------------------------------------------------------------------------------------------------

    protected AnnotationTextElement(Pnt2d position)
        : base(position)
    {
        Font = DrawingRenderHelper.GetDefaultFontStyle();
    }

    //--------------------------------------------------------------------------------------------------

    protected double MeasureWidth(string text)
    {
        return text.IsNullOrWhiteSpace() ? 0.0 : DrawingRenderHelper.MeasureText(text, Font).X;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Renders one line of text.
    /// </summary>
    /// <param name="renderer">The renderer to draw with.</param>
    /// <param name="text">The text. Nothing is drawn if it is blank.</param>
    /// <param name="left">The left end, from the centre of the element.</param>
    /// <param name="middle">The middle of the digits and capital letters, from the centre of the element.</param>
    protected void RenderText(IDrawingRenderer renderer, string text, double left, double middle)
    {
        if (text.IsNullOrWhiteSpace())
            return;

        renderer.SetStyle(null, new FillStyle(Color.Black), Font);
        renderer.Text(text, ToDrawing(new Pnt2d(left, middle - DrawingRenderHelper.GetCapitalHeight(Font) * 0.5)), 0);
    }
}
