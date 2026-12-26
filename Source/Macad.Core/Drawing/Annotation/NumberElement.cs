using System.Collections.Generic;
using Macad.Core.Annotations;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// The label of a Number in its border.
/// </summary>
public sealed class NumberElement : AnnotationTextElement
{
    #region Properties

    /// <summary>
    /// The diameter of the circle around a short label, in mm on paper for the default text size.
    /// </summary>
    public const double Size = 6.0;

    public string Label { get; }

    public override IReadOnlyList<Pnt2d> Outline { get; }

    protected override IReadOnlyList<AnnotationStroke> BorderStrokes { get; }

    protected override string GroupName
    {
        get { return "Number"; }
    }

    #endregion

    #region Members

    // The height the border shape goes around, in mm on paper for the default text size. More than the digits
    // have, in the same proportion to the size as in the viewport.
    const double _ContentHeight = 2.7;

    readonly double _LabelWidth;

    #endregion

    #region Creation

    /// <summary>
    /// Creates the element.
    /// </summary>
    /// <param name="position">The centre.</param>
    /// <param name="label">The label.</param>
    /// <param name="border">The border shape.</param>
    public NumberElement(Pnt2d position, string label, BorderShape border)
        : base(position)
    {
        Label = label;
        _LabelWidth = MeasureWidth(label);
        BorderStrokes = border.GetStrokes(_LabelWidth, _ContentHeight * TextScale, Size * TextScale);
        Outline = border.GetOutline(_LabelWidth, _ContentHeight * TextScale, Size * TextScale);
    }

    #endregion

    #region Rendering

    protected override void RenderContent(IDrawingRenderer renderer)
    {
        RenderText(renderer, Label, -_LabelWidth * 0.5, 0);
    }

    #endregion
}
