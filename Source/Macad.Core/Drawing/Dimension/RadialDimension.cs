using System;
using System.Collections.Generic;
using Macad.Common;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// The base of the radius and the diameter dimension: a dimension line through the centre of a circle
/// with ISO arrows on the curve, and the text on the line, centred on <see cref="DrawingElement.Position"/>.
/// The line reaches from its defining points to the text, also where the text sits outside the circle.
/// The points may be projected from a circle seen at an angle; the text then shows the
/// <see cref="DimensionElement.MeasuredValue"/>.
/// </summary>
public abstract class RadialDimension : DimensionElement
{
    #region Members

    // Below this distance, in mm, the defining points of the line coincide
    const double _MinLineLength = 0.01;

    static bool _Debug_DrawPoints = false;

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Definition

    /// <summary>
    /// The symbol the automatic text starts with, like "R" or "Ø".
    /// </summary>
    protected abstract string ValuePrefix { get; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The segment the dimension line is drawn along at least; its length is the drawn value. The text
    /// may lengthen the line on either side.
    /// </summary>
    protected abstract (Pnt2d Start, Pnt2d End) GetDefiningSegment();

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether the arrows go outside the ends of the defining segment. The dimension line then runs past both
    /// ends to carry them.
    /// </summary>
    /// <param name="length">The length of the defining segment.</param>
    protected virtual bool AreArrowsOutside(double length)
    {
        return false;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The arrows, each with its tip on the curve.
    /// </summary>
    /// <param name="direction">The direction of the dimension line, from the start of the defining segment to its end.</param>
    /// <param name="areOutside">Whether they are outside the ends of the segment, see <see cref="AreArrowsOutside"/>.</param>
    protected abstract IEnumerable<Ax2d> GetArrows(Dir2d direction, bool areOutside);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The points drawn as crosses for debugging.
    /// </summary>
    protected abstract IEnumerable<Pnt2d> GetDefiningPoints();

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Rendering

    protected override void CalculateExtents()
    {
        Bnd_Box2d bb = new();
        foreach (var point in GetDefiningPoints())
        {
            bb.Add(point);
        }

        var p = ComputeParameters();
        if (p == null)
        {
            Extents = bb;
            return;
        }

        bb.Add(p.LineStart);
        bb.Add(p.LineEnd);
        foreach (var arrow in p.Arrows)
        {
            DrawingRenderHelper.AddArrowToBox(bb, arrow);
        }

        if (!Text.IsNullOrWhiteSpace())
        {
            DrawingRenderHelper.AddTextToBox(bb, p.TextOrigin, p.TextRotation, p.TextWidth, p.TextHeight);
        }

        Extents = bb;
    }

    //--------------------------------------------------------------------------------------------------

    public override bool Render(IDrawingRenderer renderer)
    {
        var p = ComputeParameters();
        if (p == null)
            return false;

        if (renderer.RenderElement(this))
            return true;

        // Render each element separately
        renderer.SetStyle(new StrokeStyle(Color.Black, 0.1f, LineStyle.Solid), null, null);
        renderer.BeginGroup(DrawingRenderHelper.DimensionGroupName);

        if (_Debug_DrawPoints)
        {
            foreach (var point in GetDefiningPoints())
            {
                DrawingRenderHelper.RenderCross(renderer, point);
            }
            DrawingRenderHelper.RenderCross(renderer, Position);
        }

        // Dimension line, the arrows at full size
        renderer.Line(p.LineStart, p.LineEnd);
        foreach (var arrow in p.Arrows)
        {
            DrawingRenderHelper.RenderArrow(renderer, arrow);
        }

        // Dimension text
        RenderText(renderer, p.TextOrigin, p.TextRotation, p.TextWidth);

        renderer.EndGroup();

        return true;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Helper

    public record Parameters
    {
        /// <summary>Where the dimension line starts.</summary>
        public Pnt2d LineStart;
        /// <summary>Where the dimension line ends, at the end of the defining segment, of an arrow outside or of the text.</summary>
        public Pnt2d LineEnd;
        /// <summary>The direction of the defining segment, from its start to its end.</summary>
        public Dir2d Direction;
        /// <summary>The arrows: each tip lies on the curve, pointing along its direction.</summary>
        public IReadOnlyList<Ax2d> Arrows;
        /// <summary>The point of the dimension line the text is centred on: the position, moved onto the line.</summary>
        public Pnt2d TextAnchor;
        public Pnt2d TextOrigin;
        public double TextRotation;
        public double TextWidth;
        public double TextHeight;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Computes how the dimension is drawn.
    /// </summary>
    /// <returns>The parameters, or null if the defining points of the line coincide.</returns>
    public Parameters ComputeParameters()
    {
        var (start, end) = GetDefiningSegment();
        var length = start.Distance(end);
        if (length < _MinLineLength)
            return null;

        if (AutoText)
        {
            // Drawings always show model sizes, whatever the display mode
            Text = ValuePrefix + EffectiveTextFormat.FormatLength(MeasuredValue ?? length);
        }

        var direction = new Vec2d(start, end).ToDir();

        // The text is centred on the position, moved onto the line, and reads from left to right or
        // from bottom to top
        var textAt = new Vec2d(start, Position).Dot(direction.ToVec());
        var textAnchor = start.Translated(direction.ToVec(textAt));
        var textDirection = DimensionPlacement.GetReadingDirection(direction);
        var textRotation = textDirection.Angle(Dir2d.DX);

        // Above the line, the text keeps its full size
        var (textWidth, textHeight) = MeasureText();
        var textOrigin = textAnchor.Translated(textDirection.ToVec(-textWidth / 2))
                                   .Translated(textDirection.Rotated(Maths.HalfPI).ToVec(TextGap));

        // The line covers the defining segment and arrows outside of it, and runs on under the text
        var areArrowsOutside = AreArrowsOutside(length);
        var overrun = areArrowsOutside ? DrawingRenderHelper.GetArrowSize().Length : 0;
        var lineFrom = Math.Min(-overrun, textAt - textWidth / 2);
        var lineTo = Math.Max(length + overrun, textAt + textWidth / 2);

        return new Parameters
        {
            LineStart = start.Translated(direction.ToVec(lineFrom)),
            LineEnd = start.Translated(direction.ToVec(lineTo)),
            Direction = direction,
            Arrows = [..GetArrows(direction, areArrowsOutside)],
            TextAnchor = textAnchor,
            TextOrigin = textOrigin,
            TextRotation = textRotation,
            TextWidth = textWidth,
            TextHeight = textHeight,
        };
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}
