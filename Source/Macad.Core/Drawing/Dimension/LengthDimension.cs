using System;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Occt;

namespace Macad.Core.Drawing;

public class LengthDimension : DrawingElement
{
    #region Properties

    [SerializeMember]
    public Pnt2d FirstPoint
    {
        get { return _FirstPoint; }
        set
        {
            if (_FirstPoint != value)
            {
                SaveUndo();
                _FirstPoint = value;
                _Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public Pnt2d SecondPoint
    {
        get { return _SecondPoint; }
        set
        {
            if (_SecondPoint != value)
            {
                SaveUndo();
                _SecondPoint = value;
                _Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public string Text
    {
        get { return _Text; }
        set
        {
            if (_Text != value)
            {
                SaveUndo();
                _Text = value;
                _Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public bool AutoText
    {
        get { return _AutoText; }
        set
        {
            if (_AutoText != value)
            {
                SaveUndo();
                _AutoText = value;
                _Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// How the automatic text is formatted, or null to use the format of the drawing.
    /// </summary>
    [SerializeMember]
    public DimensionTextFormat TextFormat
    {
        get { return _TextFormat; }
        set
        {
            if (_TextFormat != value)
            {
                SaveUndo();
                _TextFormat = value;
                _Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public bool IsNotToScale
    {
        get { return _IsNotToScale; }
        set
        {
            if (_IsNotToScale != value)
            {
                SaveUndo();
                _IsNotToScale = value;
                _Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The direction of the extension lines, or null to draw them square to the span. Oblique extension
    /// lines show a length that is seen at an angle, like a projected measurement. The sign does not matter:
    /// the extension lines always run from the span to the dimension line. A direction along the span is
    /// ignored.
    /// </summary>
    [SerializeMember]
    public Dir2d? ExtensionDirection
    {
        get { return _ExtensionDirection; }
        set
        {
            if (_ExtensionDirection != value)
            {
                SaveUndo();
                _ExtensionDirection = value;
                _Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The true length the automatic text shows, at model size, or null to show the drawn length.
    /// A projected measurement shows its 3D value, even where the view shortens it.
    /// </summary>
    [SerializeMember]
    public double? MeasuredValue
    {
        get { return _MeasuredValue; }
        set
        {
            if (_MeasuredValue != value)
            {
                SaveUndo();
                _MeasuredValue = value;
                _Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    Pnt2d _SecondPoint;
    Pnt2d _FirstPoint;
    string _Text;
    bool _AutoText = true;
    bool _IsNotToScale;
    DimensionTextFormat _TextFormat;
    Dir2d? _ExtensionDirection;
    double? _MeasuredValue;

    const double _ExtensionOverlength = 2.0;

    /// <summary>
    /// The smallest sine of the angle between oblique extension lines and the span; below it they are drawn square.
    /// </summary>
    internal const double MinObliqueSine = 0.05;

    static bool _Debug_DrawPoints = false;

    //--------------------------------------------------------------------------------------------------

    #endregion
        
    #region Rendering

    /// <summary>
    /// The format the automatic text uses: the own one, else the one of the drawing, else the default.
    /// </summary>
    public DimensionTextFormat EffectiveTextFormat
    {
        get { return _TextFormat ?? Drawing?.DimensionTextFormat ?? DimensionTextFormat.Default; }
    }

    //--------------------------------------------------------------------------------------------------

    protected internal override void OnDrawingSettingsChanged()
    {
        _Invalidate();
    }

    //--------------------------------------------------------------------------------------------------

    void _Invalidate()
    {
        Extents = null;
    }

    //--------------------------------------------------------------------------------------------------

    protected override void CalculateExtents()
    {
        Bnd_Box2d bb = new();
        bb.Add(FirstPoint);
        bb.Add(SecondPoint);

        if (!ComputeParameters(out var parameters))
            return;

        bb.Add(_FirstPoint.Translated(parameters.ExtensionVector));
        bb.Add(SecondPoint.Translated(parameters.ExtensionVector));

        bb.Add(parameters.LineStart);
        bb.Add(parameters.LineEnd);
        DrawingRenderHelper.AddArrowToBox(bb, parameters.FirstArrow);
        DrawingRenderHelper.AddArrowToBox(bb, parameters.SecondArrow);

        if (!Text.IsNullOrWhiteSpace())
        {
            DrawingRenderHelper.AddTextToBox(bb, parameters.TextOrigin, parameters.DimensionRotation, parameters.TextWidth, parameters.TextHeight);
        }

        Extents = bb;
    }

    //--------------------------------------------------------------------------------------------------

    public override bool Render(IDrawingRenderer renderer)
    {
        if (!ComputeParameters(out var p))
            return false;

        if (renderer.RenderElement(this))
            return true;

        // Render each element separately
        renderer.SetStyle(new StrokeStyle(Color.Black, 0.1f, LineStyle.Solid), null, null);
        renderer.BeginGroup(DrawingRenderHelper.DimensionGroupName);

        if (_Debug_DrawPoints)
        {
            DrawingRenderHelper.RenderCross(renderer, _FirstPoint);
            DrawingRenderHelper.RenderCross(renderer, _SecondPoint);
            DrawingRenderHelper.RenderCross(renderer, Position);
        }

        // Extension lines
        renderer.Line(_FirstPoint, _FirstPoint.Translated(p.ExtensionVector));
        renderer.Line(_SecondPoint, _SecondPoint.Translated(p.ExtensionVector));

        // Dimension line
        renderer.Line(p.LineStart, p.LineEnd);
        DrawingRenderHelper.RenderArrow(renderer, p.FirstArrow);
        DrawingRenderHelper.RenderArrow(renderer, p.SecondArrow);

        // Dimension text
        if (!Text.IsNullOrWhiteSpace())
        {
            renderer.SetStyle(null, new FillStyle(Color.Black), DrawingRenderHelper.GetDefaultFontStyle());
            renderer.Text(Text, p.TextOrigin, p.DimensionRotation);
            if (_IsNotToScale)
            {
                DrawingRenderHelper.RenderTextUnderline(renderer, p.TextOrigin, p.DimensionRotation, p.TextWidth);
            }
        }

        renderer.EndGroup();

        return true;
    }

    //--------------------------------------------------------------------------------------------------
        
    #endregion

    #region Helper

    public struct Parameters
    {
        /// <summary>From a point of the span to the end of its extension line.</summary>
        public Vec2d ExtensionVector;
        /// <summary>The normal of the dimension line, from the span towards the dimension line.</summary>
        public Dir2d Normal;
        public Dir2d DimensionDirection;
        public Vec2d DimensionOffset;
        public double DimensionRotation;
        public Pnt2d TextOrigin;
        public double TextWidth;
        public double TextHeight;
        /// <summary>The arrow with its tip at the first point's end of the dimension line.</summary>
        public Ax2d FirstArrow;
        /// <summary>The arrow with its tip at the second point's end of the dimension line.</summary>
        public Ax2d SecondArrow;
        /// <summary>Where the dimension line starts, at the back of the first arrow.</summary>
        public Pnt2d LineStart;
        /// <summary>Where the dimension line ends, at the back of the second arrow or below a text outside.</summary>
        public Pnt2d LineEnd;
    }

    //--------------------------------------------------------------------------------------------------

    public bool ComputeParameters(out Parameters parameters)
    {
        if (FirstPoint.IsEqual(SecondPoint, 0.01))
        {
            parameters = new();
            return false;
        }

        // Dimension line direction
        var dimDir = new Vec2d(_FirstPoint, _SecondPoint).ToDir();
        var dimMid = _FirstPoint.Lerped(_SecondPoint, 0.5);
        var dimWidth = _FirstPoint.Distance(_SecondPoint);
        if (_AutoText)
        {
            // Drawings always show model sizes, whatever the display mode
            Text = EffectiveTextFormat.FormatLength(_MeasuredValue ?? dimWidth);
        }

        var rotation = dimDir.Angle(Dir2d.DX);
        bool dimRightToLeft = false;
        if (rotation < -Maths.HalfPI)
        {
            rotation += Maths.PI;
            dimRightToLeft = true;
        }
        else if (rotation > Maths.HalfPI)
        {
            rotation -= Maths.PI;
            dimRightToLeft = true;
        }

        // Normal of the dimension line, towards the position
        var normal = new Dir2d(dimDir.Y, -dimDir.X);
        var obliqueDir = _GetObliqueDirection(dimDir);
        var side = dimDir.ToVec().Crossed(new Vec2d(_FirstPoint, Position));
        if (Math.Abs(side) > Precision.Confusion())
        {
            if (side > 0)
            {
                normal.Reverse();
            }
        }
        else if (obliqueDir is { } towards && normal.ToVec().Dot(towards.ToVec()) < 0)
        {
            // The position lies on the span: the oblique direction decides the side
            normal.Reverse();
        }

        // Extension line, square or oblique
        var dimToPos = new gp_Lin2d(_FirstPoint, dimDir).Distance(Position);
        var extDir = normal;
        var extLength = dimToPos;
        if (obliqueDir is { } oblique)
        {
            extDir = normal.ToVec().Dot(oblique.ToVec()) < 0 ? oblique.Reversed() : oblique;
            extLength = dimToPos / Math.Abs(dimDir.ToVec().Crossed(extDir.ToVec()));
        }
        var extVector = extDir.ToVec(extLength + _ExtensionOverlength);
        var dimOffset = extDir.ToVec(extLength);

        // Arrows, the dimension line reaches to their backs
        var firstEnd = _FirstPoint.Translated(dimOffset);
        var secondEnd = _SecondPoint.Translated(dimOffset);
        var areArrowsOutside = DimensionPlacement.AreArrowsOutside(dimWidth);
        var firstArrow = DimensionPlacement.GetArrow(firstEnd, dimDir.Reversed(), areArrowsOutside, out var lineStart);
        var secondArrow = DimensionPlacement.GetArrow(secondEnd, dimDir, areArrowsOutside, out var lineEnd);

        // Text
        var textOrigin = _FirstPoint.Lerped(_SecondPoint, 0.5)
                                    .Translated(dimOffset);
        var textWidth = 1.0;
        var textHeight = 1.0;
        if (!Text.IsNullOrWhiteSpace())
        {
            var textSize = DrawingRenderHelper.MeasureText(Text, DrawingRenderHelper.GetDefaultFontStyle());
            textWidth = textSize.X;
            textHeight = textSize.Y;

            var textDir = dimRightToLeft ? dimDir.Reversed() : dimDir;
            if (DimensionPlacement.IsTextOutside(dimWidth, textWidth))
            {
                DimensionPlacement.GetArrow(secondEnd, dimDir, true, out var secondBackOutside);
                textOrigin = DimensionPlacement.PlaceTextOutside(secondBackOutside, dimDir, textDir, textWidth, out lineEnd);
            }
            else
            {
                // Centred above the dimension line
                textOrigin.Translate(textDir.Rotated(Maths.HalfPI).ToVec(DimensionPlacement.TextGap));
                textOrigin.Translate(textDir.ToVec(-textWidth / 2));
            }
        }

        parameters = new Parameters()
        {
            ExtensionVector = extVector,
            Normal = normal,
            DimensionDirection = dimDir,
            DimensionOffset = dimOffset,
            DimensionRotation = rotation,
            TextOrigin = textOrigin,
            TextWidth = textWidth,
            TextHeight = textHeight,
            FirstArrow = firstArrow,
            SecondArrow = secondArrow,
            LineStart = lineStart,
            LineEnd = lineEnd
        };

        return true;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The oblique direction of the extension lines, or null if they are square to the span, also if the
    /// direction runs (nearly) along the span.
    /// </summary>
    Dir2d? _GetObliqueDirection(Dir2d dimDir)
    {
        if (_ExtensionDirection is not { } direction)
            return null;

        var sine = Math.Abs(dimDir.ToVec().Crossed(direction.ToVec()));
        if (sine < MinObliqueSine || sine > 1.0 - 1e-12)
            return null;

        return direction;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The angle from the span to the extension lines, in radians from 0 to PI; PI/2 if they are square.
    /// </summary>
    public double GetObliqueAngle()
    {
        if (FirstPoint.IsEqual(SecondPoint, 0.01))
            return Maths.HalfPI;

        var dimDir = new Vec2d(_FirstPoint, _SecondPoint).ToDir();
        if (_GetObliqueDirection(dimDir) is not { } oblique)
            return Maths.HalfPI;

        var angle = dimDir.Angle(oblique); // -PI..PI
        return angle < 0 ? angle + Maths.PI : angle;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}