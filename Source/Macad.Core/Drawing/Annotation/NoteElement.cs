using System;
using System.Collections.Generic;
using System.Linq;
using Macad.Core.Annotations;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// The text of a Note, left-aligned, with or without a rectangular box.
/// </summary>
public sealed class NoteElement : AnnotationTextElement
{
    #region Properties

    /// <summary>
    /// The distance between two lines, in mm on paper for the default text size.
    /// </summary>
    public const double LineHeight = 4.0;

    /// <summary>
    /// The lines of the text, from top to bottom.
    /// </summary>
    public IReadOnlyList<string> Lines { get; }

    public override IReadOnlyList<Pnt2d> Outline { get; }

    protected override IReadOnlyList<AnnotationStroke> BorderStrokes { get; }

    protected override string GroupName
    {
        get { return "Note"; }
    }

    #endregion

    #region Members

    // Between the text and the box, in mm on paper for the default text size
    const double _BoxMarginX = 1.6;
    const double _BoxMarginY = 0.9;

    // How far the leader ends from a text without a box, likewise
    const double _Margin = 0.6;

    readonly double _TextWidth;

    #endregion

    #region Creation

    /// <summary>
    /// Creates the element.
    /// </summary>
    /// <param name="position">The centre.</param>
    /// <param name="lines">The lines of the text, from top to bottom. Some can be empty.</param>
    /// <param name="hasBox">Whether there is a box around the text.</param>
    public NoteElement(Pnt2d position, IReadOnlyList<string> lines, bool hasBox)
        : base(position)
    {
        Lines = lines;
        _TextWidth = lines.Max(MeasureWidth);
        var (marginX, marginY) = hasBox ? (_BoxMarginX, _BoxMarginY) : (_Margin, _Margin);
        var corners = CreateRectangle(_TextWidth + 2 * marginX * TextScale, (lines.Count * LineHeight + 2 * marginY) * TextScale);
        Outline = corners;
        BorderStrokes = hasBox ? [new LineStroke([.. corners, corners[0]])] : null;
    }

    #endregion

    #region Leader

    /// <summary>
    /// The leader ends at the middle of the nearest side that faces the point, as in the viewport. Towards the
    /// centre, it would meet a wide block of text at a random place.
    /// </summary>
    protected override Vec2d? FindLeaderEnd(Vec2d toPoint)
    {
        var corner = Outline[2]; // The upper right one
        bool isBeside = Math.Abs(toPoint.X) > corner.X;
        bool isAboveOrBelow = Math.Abs(toPoint.Y) > corner.Y;
        if (!isBeside && !isAboveOrBelow)
            return null;

        var beside = new Vec2d(Math.CopySign(corner.X, toPoint.X), 0);
        var aboveOrBelow = new Vec2d(0, Math.CopySign(corner.Y, toPoint.Y));
        bool endsBeside = !isAboveOrBelow
                          || (isBeside && toPoint.Subtracted(beside).Magnitude() <= toPoint.Subtracted(aboveOrBelow).Magnitude());
        return endsBeside ? beside : aboveOrBelow;
    }

    #endregion

    #region Rendering

    protected override void RenderContent(IDrawingRenderer renderer)
    {
        for (int i = 0; i < Lines.Count; i++)
        {
            RenderText(renderer, Lines[i], -_TextWidth * 0.5, ((Lines.Count - 1) * 0.5 - i) * LineHeight * TextScale);
        }
    }

    #endregion
}
