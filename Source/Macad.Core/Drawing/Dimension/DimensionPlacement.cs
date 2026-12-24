using System;
using Macad.Common;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// Where the arrows and the text of a dimension with two arrows go, after ISO 129-1. Both always keep their
/// full size. Arrows that find too little room between the ends of the dimension line go outside of them,
/// pointing inward; a text that does not fit goes outside too, beyond the second arrow.
/// </summary>
internal static class DimensionPlacement
{
    // Shorter than this, in arrow lengths, a dimension line has its arrows outside
    const double _MinArrowLengths = 3.0;

    // The part of the dimension line a text may take
    const double _MaxTextRatio = 0.9;

    /// <summary>
    /// The gap between a dimension line and the text above it, in mm.
    /// </summary>
    internal const double TextGap = 1.0;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether the arrows go outside the ends of a dimension line or arc of this length.
    /// </summary>
    internal static bool AreArrowsOutside(double length)
    {
        return length < DrawingRenderHelper.GetArrowSize().Length * _MinArrowLengths - Precision.Confusion();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether a text of this width goes outside the ends of a dimension line or arc of this length.
    /// </summary>
    internal static bool IsTextOutside(double length, double textWidth)
    {
        return textWidth > length * _MaxTextRatio;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The arrow at an end of a straight dimension line, with its tip on the end: inside the line pointing
    /// outwards, or outside of it pointing inward.
    /// </summary>
    /// <param name="end">The end of the line.</param>
    /// <param name="outwards">The direction from the line past its end.</param>
    /// <param name="isOutside">Whether the arrow lies outside.</param>
    /// <param name="back">The middle of the back of the arrow, up to where the line is drawn.</param>
    internal static Ax2d GetArrow(Pnt2d end, Dir2d outwards, bool isOutside, out Pnt2d back)
    {
        var direction = isOutside ? outwards.Reversed() : outwards;
        back = end.Translated(direction.ToVec(-DrawingRenderHelper.GetArrowSize().Length));
        return new Ax2d(end, direction);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The place of a text outside: above a line that runs on from the back of the second arrow.
    /// </summary>
    /// <param name="arrowBack">The middle of the back of the second arrow, if it is outside; the text goes
    /// to the same place if it is inside.</param>
    /// <param name="outwards">The direction the line runs on in.</param>
    /// <param name="readingDirection">The direction the text is read in, along the line.</param>
    /// <param name="textWidth">The width of the text.</param>
    /// <param name="lineEnd">Where the line ends, below the far end of the text.</param>
    /// <returns>The left end of the baseline.</returns>
    internal static Pnt2d PlaceTextOutside(Pnt2d arrowBack, Dir2d outwards, Dir2d readingDirection, double textWidth, out Pnt2d lineEnd)
    {
        var textStart = arrowBack.Translated(outwards.ToVec(TextGap));
        lineEnd = textStart.Translated(outwards.ToVec(textWidth));
        var origin = outwards.ToVec().Dot(readingDirection.ToVec()) > 0 ? textStart : lineEnd;
        return origin.Translated(readingDirection.Rotated(Maths.HalfPI).ToVec(TextGap));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The direction a text along a line is read in: from left to right, or from bottom to top.
    /// </summary>
    internal static Dir2d GetReadingDirection(Dir2d direction)
    {
        return direction.X < -Precision.Confusion() || (Math.Abs(direction.X) <= Precision.Confusion() && direction.Y < 0)
                   ? direction.Reversed()
                   : direction;
    }
}
