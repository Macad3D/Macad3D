using Macad.Common;
using Macad.Common.Serialization;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// A leader: an arrow at a point, a line from it to a knee, and the value on a horizontal shoulder. The
/// knee is the <see cref="DrawingElement.Position"/>. The automatic text shows the
/// <see cref="DimensionElement.MeasuredValue"/>; without one, the text is kept, since a leader has no drawn
/// length of its own.
/// </summary>
public sealed class Leader : DimensionElement
{
    #region Properties

    /// <summary>
    /// The point the arrow points to.
    /// </summary>
    [SerializeMember]
    public Pnt2d TipPoint
    {
        get { return _TipPoint; }
        set
        {
            if (_TipPoint != value)
            {
                SaveUndo();
                _TipPoint = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether the arc symbol is drawn before the text, for the length of a curve.
    /// </summary>
    [SerializeMember]
    public bool ArcSymbol
    {
        get { return _ArcSymbol; }
        set
        {
            if (_ArcSymbol != value)
            {
                SaveUndo();
                _ArcSymbol = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    Pnt2d _TipPoint;
    bool _ArcSymbol;

    // Below this distance, in mm, the tip and the knee coincide
    const double _MinLineLength = 0.01;

    // How far the shoulder runs on past the text on both sides, in mm
    const double _ShoulderOverlength = 0.5;

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Rendering

    protected override bool HasArcSymbol
    {
        get { return _ArcSymbol; }
    }

    //--------------------------------------------------------------------------------------------------

    protected override void CalculateExtents()
    {
        Bnd_Box2d bb = new();
        bb.Add(_TipPoint);
        bb.Add(Position);

        var p = ComputeParameters();
        if (p == null)
        {
            Extents = bb;
            return;
        }

        bb.Add(p.ShoulderEnd);
        DrawingRenderHelper.AddArrowToBox(bb, p.Arrow);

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

        renderer.Line(_TipPoint, Position);
        renderer.Line(Position, p.ShoulderEnd);
        DrawingRenderHelper.RenderArrow(renderer, p.Arrow);

        RenderText(renderer, p.TextOrigin, p.TextRotation, p.TextWidth);

        renderer.EndGroup();

        return true;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Helper

    public record Parameters
    {
        /// <summary>The arrow, its tip at the tip point.</summary>
        public Ax2d Arrow;
        /// <summary>Where the shoulder ends; it starts at the knee and leads away from the tip.</summary>
        public Pnt2d ShoulderEnd;
        /// <summary>The left end of the baseline, where the arc symbol or the text starts.</summary>
        public Pnt2d TextOrigin;
        /// <summary>Always zero, the text is horizontal.</summary>
        public double TextRotation;
        /// <summary>The width of the arc symbol and the text.</summary>
        public double TextWidth;
        public double TextHeight;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Computes how the leader is drawn.
    /// </summary>
    /// <returns>The parameters, or null if the knee is at the tip.</returns>
    public Parameters ComputeParameters()
    {
        var line = new Vec2d(Position, _TipPoint);
        if (line.Magnitude() < _MinLineLength)
            return null;

        if (AutoText && MeasuredValue.HasValue)
        {
            Text = EffectiveTextFormat.FormatLength(MeasuredValue.Value);
        }

        var (textWidth, textHeight) = MeasureText();
        var shoulderLength = textWidth + 2 * _ShoulderOverlength;
        var isLeft = line.X > Precision.Confusion();
        var shoulderEnd = Position.Translated(new Vec2d(isLeft ? -shoulderLength : shoulderLength, 0));
        var textStart = isLeft ? shoulderEnd : Position;

        return new Parameters
        {
            Arrow = new Ax2d(_TipPoint, line.ToDir()),
            ShoulderEnd = shoulderEnd,
            TextOrigin = textStart.Translated(new Vec2d(_ShoulderOverlength, TextGap)),
            TextWidth = textWidth,
            TextHeight = textHeight,
        };
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}
