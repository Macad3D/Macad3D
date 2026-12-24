using System;
using System.Collections.Generic;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Occt;

namespace Macad.Core.Drawing;

public class AngleDimension : DrawingElement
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
    public Pnt2d CenterPoint
    {
        get { return _CenterPoint; }
        set
        {
            if (_CenterPoint != value)
            {
                SaveUndo();
                _CenterPoint = value;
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
    /// Whether the reflex angle is drawn and shown, the outer arc between the arms, instead of the inner one.
    /// </summary>
    [SerializeMember]
    public bool Reflex
    {
        get { return _Reflex; }
        set
        {
            if (_Reflex != value)
            {
                SaveUndo();
                _Reflex = value;
                _Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The first axis of the circle the arc lies on, as it is seen, or null for a circular arc. With
    /// <see cref="ArcYAxis"/>, it shows a circle seen at an angle as an ellipse: they are the images of two
    /// perpendicular radii of the circle, from the centre. Only their directions and the ratio of their
    /// lengths count; the size of the arc comes from <see cref="DrawingElement.Position"/>, which lies on it.
    /// </summary>
    [SerializeMember]
    public Vec2d? ArcXAxis
    {
        get { return _ArcXAxis; }
        set
        {
            if (_ArcXAxis != value)
            {
                SaveUndo();
                _ArcXAxis = value;
                _Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The second axis of the circle the arc lies on, as it is seen, or null for a circular arc; see
    /// <see cref="ArcXAxis"/>.
    /// </summary>
    [SerializeMember]
    public Vec2d? ArcYAxis
    {
        get { return _ArcYAxis; }
        set
        {
            if (_ArcYAxis != value)
            {
                SaveUndo();
                _ArcYAxis = value;
                _Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The true angle the automatic text shows, in degrees, or null to show the drawn angle.
    /// A projected measurement shows its 3D value, even where the view distorts it.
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

    /// <summary>
    /// A text the automatic text ends with, like " skew", or null.
    /// </summary>
    [SerializeMember]
    public string ValueSuffix
    {
        get { return _ValueSuffix; }
        set
        {
            if (_ValueSuffix != value)
            {
                SaveUndo();
                _ValueSuffix = value;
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
    Pnt2d _CenterPoint;
    string _Text;
    bool _AutoText = true;
    bool _IsNotToScale;
    DimensionTextFormat _TextFormat;
    bool _Reflex;
    Vec2d? _ArcXAxis;
    Vec2d? _ArcYAxis;
    double? _MeasuredValue;
    string _ValueSuffix;
    Parameters _Parameters; // _NoParameters if the angle cannot be drawn

    static readonly Parameters _NoParameters = new();

    const double _ExtensionOverlength = 2.0;

    // Below this, a length or an angle counts as zero
    const double _Tolerance = 1e-7;

    // Closer than this to 180°, in radians, the position tells which half circle is drawn
    const double _HalfCircleTolerance = 1e-6;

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
        _Parameters = null;
    }

    //--------------------------------------------------------------------------------------------------

    protected override void CalculateExtents()
    {
        Bnd_Box2d bb = new();
        bb.Add(FirstPoint);
        bb.Add(SecondPoint);

        var parameters = ComputeParameters();
        if (parameters == null)
        {
            Extents = bb;
            return;
        }

        bb.Add(_FirstPoint.Translated(parameters.FirstExtensionVector));
        bb.Add(SecondPoint.Translated(parameters.SecondExtensionVector));

        if (_IsElliptical)
        {
            DrawingRenderHelper.AddEllipticalArcToBox(bb, _CenterPoint, parameters.ArcXVector, parameters.ArcYVector, parameters.StartAngle, parameters.EndAngle);
        }
        else
        {
            DrawingRenderHelper.AddArcToBox(bb, _CenterPoint, parameters.Radius, parameters.StartAngle, parameters.EndAngle);
        }
        DrawingRenderHelper.AddArrowToBox(bb, new Ax2d(parameters.FirstArrowPoint, parameters.FirstArrowTangent));
        DrawingRenderHelper.AddArrowToBox(bb, new Ax2d(parameters.SecondArrowPoint, parameters.SecondArrowTangent));

        foreach (var (_, lineEnd) in parameters.OutsideLines)
        {
            bb.Add(lineEnd);
        }

        if (!Text.IsNullOrWhiteSpace())
        {
            DrawingRenderHelper.AddTextToBox(bb, parameters.TextOrigin, parameters.TextRotation, parameters.TextWidth, parameters.TextHeight);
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
            DrawingRenderHelper.RenderCross(renderer, _FirstPoint);
            DrawingRenderHelper.RenderCross(renderer, _SecondPoint);
            DrawingRenderHelper.RenderCross(renderer, _CenterPoint);
            DrawingRenderHelper.RenderCross(renderer, Position);
        }

        // Extension lines
        renderer.Line(_FirstPoint, _FirstPoint.Translated(p.FirstExtensionVector));
        renderer.Line(_SecondPoint, _SecondPoint.Translated(p.SecondExtensionVector));

        // Dimension line
        if (_IsElliptical)
        {
            DrawingRenderHelper.RenderEllipticalArc(renderer, _CenterPoint, p.ArcXVector, p.ArcYVector, p.StartAngle, p.EndAngle);
        }
        else
        {
            BrepRenderHelper.RenderCircle(renderer, new Geom2d_Circle(new Ax2d(_CenterPoint, Dir2d.DX), p.Radius), p.StartAngle, p.EndAngle, false);
        }
        foreach (var (lineStart, lineEnd) in p.OutsideLines)
        {
            renderer.Line(lineStart, lineEnd);
        }
        DrawingRenderHelper.RenderArrow(renderer, new Ax2d(p.FirstArrowPoint, p.FirstArrowTangent));
        DrawingRenderHelper.RenderArrow(renderer, new Ax2d(p.SecondArrowPoint, p.SecondArrowTangent));

        // Dimension text
        if (!Text.IsNullOrWhiteSpace())
        {
            renderer.SetStyle(null, new FillStyle(Color.Black), DrawingRenderHelper.GetDefaultFontStyle());
            renderer.Text(Text, p.TextOrigin, p.TextRotation);
            if (_IsNotToScale)
            {
                DrawingRenderHelper.RenderTextUnderline(renderer, p.TextOrigin, p.TextRotation, p.TextWidth);
            }
        }

        renderer.EndGroup();

        return true;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Helper

    public record Parameters
    {
        public Vec2d FirstExtensionVector;
        public Pnt2d FirstArrowPoint;
        public Dir2d FirstArrowTangent;
        public Vec2d SecondExtensionVector;
        public Pnt2d SecondArrowPoint;
        public Dir2d SecondArrowTangent;
        /// <summary>The radius of a circular arc; for an elliptical one, the radius of the circle it shows.</summary>
        public double Radius;
        /// <summary>
        /// The arc is drawn counter-clockwise from the start to the end angle, in radians: between the backs of
        /// arrows inside, or the tips of arrows outside. The point at the angle t is the centre plus
        /// cos(t)·ArcXVector + sin(t)·ArcYVector.
        /// </summary>
        public double StartAngle;
        public double EndAngle;
        /// <summary>The first radius of the arc, from the centre to the point at the angle 0.</summary>
        public Vec2d ArcXVector;
        /// <summary>The second radius of the arc, from the centre to the point at the angle PI/2.</summary>
        public Vec2d ArcYVector;
        /// <summary>The point of the arc halfway between the arms.</summary>
        public Pnt2d ArcMiddle;
        public Pnt2d TextOrigin;
        public double TextRotation;
        public double TextWidth;
        public double TextHeight;
        /// <summary>The straight lines past the ends of the arc, to the arrows and below a text outside.</summary>
        public IReadOnlyList<(Pnt2d Start, Pnt2d End)> OutsideLines;
    }

    //--------------------------------------------------------------------------------------------------

    bool _IsElliptical
    {
        get { return _ArcXAxis.HasValue && _ArcYAxis.HasValue; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The axes of the arc as given, or the X and Y axis for a circular arc.
    /// </summary>
    (Vec2d X, Vec2d Y) _GetArcAxes()
    {
        return _IsElliptical ? (_ArcXAxis.Value, _ArcYAxis.Value) : (new Vec2d(1, 0), new Vec2d(0, 1));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Computes how the dimension is drawn.
    /// </summary>
    /// <returns>The parameters, or null if the angle cannot be drawn: an arm or the position at the
    /// centre, no angle between the arms, or arc axes along one line.</returns>
    public Parameters ComputeParameters()
    {
        if(_Parameters != null)
        {
            return ReferenceEquals(_Parameters, _NoParameters) ? null : _Parameters;
        }

        _Parameters = _ComputeParameters() ?? _NoParameters;
        return ReferenceEquals(_Parameters, _NoParameters) ? null : _Parameters;
    }

    //--------------------------------------------------------------------------------------------------

    Parameters _ComputeParameters()
    {
        if (FirstPoint.IsEqual(SecondPoint, 0.01))
            return null;

        // The arc is computed on the circle it shows, where the arc axes are the X and Y axis
        var (xAxis, yAxis) = _GetArcAxes();
        var determinant = xAxis.Crossed(yAxis);
        if (Math.Abs(determinant) < _Tolerance * xAxis.Magnitude() * yAxis.Magnitude() || Math.Abs(determinant) < _Tolerance)
            return null;

        Vec2d __ToCircle(Pnt2d point)
        {
            var v = new Vec2d(_CenterPoint, point);
            return _IsElliptical
                       ? new Vec2d(yAxis.Y * v.X - yAxis.X * v.Y, -xAxis.Y * v.X + xAxis.X * v.Y).Divided(determinant)
                       : v;
        }

        var first = __ToCircle(_FirstPoint);
        var second = __ToCircle(_SecondPoint);
        var position = __ToCircle(Position);
        if (first.Magnitude() < _Tolerance || second.Magnitude() < _Tolerance || position.Magnitude() < _Tolerance)
            return null;

        // Dimension line
        var radius = position.Magnitude();
        var arcX = xAxis.Multiplied(radius);
        var arcY = yAxis.Multiplied(radius);

        // Angles of the arms
        var angle1 = Maths.NormalizeAngleRad(-first.ToDir().Angle(Dir2d.DX));
        var angle2 = Maths.NormalizeAngleRad(-second.ToDir().Angle(Dir2d.DX));

        // The sense check may swap them
        var (firstArmAngle, secondArmAngle) = (angle1, angle2);

        // Check sense: the inner arc, counter-clockwise from angle1 to angle2
        var posAngle = Maths.NormalizeAngleRad(-position.ToDir().Angle(Dir2d.DX));
        if (posAngle < angle1 || posAngle > angle2)
        {
            angle1.Swap(ref angle2);
            if (angle2 < angle1)
                angle1 -= Maths.DoublePI;
        }

        if (Maths.NormalizeAngleRad(angle2 - angle1) > Math.PI)
        {
            angle1.Swap(ref angle2);
            angle1 -= Maths.DoublePI;
        }

        if (Math.Abs(Maths.NormalizeAngleRad(angle2 - angle1) - Math.PI) < _HalfCircleTolerance)
        {
            // Neither side is the inner one: the arc is on the side of the position
            if (Maths.NormalizeAngleRad(posAngle - angle1) > Math.PI)
            {
                (angle1, angle2) = (angle2, angle1 + Maths.DoublePI);
            }
        }
        else if (_Reflex)
        {
            // The outer arc
            (angle1, angle2) = (angle2, angle1 + Maths.DoublePI);
        }

        var angle = angle2 - angle1;
        if (angle < _Tolerance || angle > Maths.DoublePI - _Tolerance)
            return null;

        if (_AutoText)
        {
            Text = EffectiveTextFormat.FormatAngle(_MeasuredValue ?? angle.ToDeg()) + _ValueSuffix;
        }

        var arc = new DimensionArc(_CenterPoint, arcX, arcY, angle1, angle2);

        // Extension lines
        Vec2d __ExtensionVector(Pnt2d point, double armAngle)
        {
            return new Vec2d(_CenterPoint, point).ToDir()
                                                 .ToVec(_CenterPoint.Distance(arc.PointAt(armAngle)) - _CenterPoint.Distance(point) + _ExtensionOverlength);
        }

        // Text
        var middleAngle = angle1.Lerp(angle2, 0.5);
        var arcMiddle = arc.PointAt(middleAngle);
        var textOrigin = arcMiddle;
        var textTangent = arc.TangentAt(middleAngle);
        if (textTangent.X < 0.0)
        {
            textTangent.Reverse();
        }
        var textDirection = textTangent.ToDir();
        var textNormal = new Vec2d(_CenterPoint, textOrigin).ToDir();
        if (_IsElliptical)
        {
            // Square to the arc, away from the centre
            textNormal = new Dir2d(-textDirection.Y, textDirection.X);
            if (textNormal.ToVec().Dot(new Vec2d(_CenterPoint, textOrigin)) < 0)
            {
                textNormal.Reverse();
            }
        }
        var textWidth = 1.0;
        var textHeight = 1.0;
        var textRotation = textDirection.Angle(Dir2d.DX);
        if (!Text.IsNullOrWhiteSpace())
        {
            var textSize = DrawingRenderHelper.MeasureText(Text, DrawingRenderHelper.GetDefaultFontStyle());
            textWidth = textSize.X;
            textHeight = textSize.Y;

            // Centred above the dimension line
            var textOffset = textNormal.Y < 0 ? -DimensionPlacement.TextGap : DimensionPlacement.TextGap;
            textOrigin.Translate(textNormal.ToVec(textOffset));
            textOrigin.Translate(textDirection.ToVec(-textWidth / 2));
        }

        var outside = arc.PlaceOutside(Text.IsNullOrWhiteSpace() ? 0 : textWidth);
        if (outside.Text is var (outsideOrigin, outsideRotation))
        {
            textOrigin = outsideOrigin;
            textRotation = outsideRotation;
        }

        // Arrows, the arc reaches to their backs if they are inside, else from end to end
        var (firstArrow, secondArrow, startAngle, endAngle) = outside.HasArrows
                                                                  ? (outside.FirstArrow, outside.SecondArrow, angle1, angle2)
                                                                  : _GetInsideArrows(arc, angle1, angle2);

        return new Parameters
        {
            FirstExtensionVector = __ExtensionVector(_FirstPoint, firstArmAngle),
            FirstArrowPoint = firstArrow.Location,
            FirstArrowTangent = firstArrow.Direction,
            SecondExtensionVector = __ExtensionVector(_SecondPoint, secondArmAngle),
            SecondArrowPoint = secondArrow.Location,
            SecondArrowTangent = secondArrow.Direction,
            Radius = radius,
            StartAngle = startAngle,
            EndAngle = endAngle,
            ArcXVector = arcX,
            ArcYVector = arcY,
            ArcMiddle = arcMiddle,
            TextOrigin = textOrigin,
            TextRotation = textRotation,
            TextWidth = textWidth,
            TextHeight = textHeight,
            OutsideLines = outside.Lines
        };
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The arrows inside the arc from angle1 to angle2, and the angles of the arc where their backs are. They
    /// are placed by the tangents at their middles on a circular arc. On an elliptical one, where the tangent
    /// and its length change along the arrow, they are placed by the chord, like those of an arc length.
    /// </summary>
    (Ax2d First, Ax2d Second, double StartAngle, double EndAngle) _GetInsideArrows(DimensionArc arc, double angle1, double angle2)
    {
        if (_IsElliptical)
        {
            var first = arc.GetStartArrowInside(out var firstBack);
            var second = arc.GetEndArrowInside(out var secondBack);
            return firstBack < secondBack
                       ? (first, second, firstBack, secondBack)
                       : (first, second, angle1, angle2);
        }

        // Their middle is half an arrow length inside the ends of the arc
        var halfArrow = DrawingRenderHelper.GetArrowSize().Length * 0.5;
        var arrowAngle1 = halfArrow / arc.TangentAt(angle1).Magnitude();
        var arrowAngle2 = halfArrow / arc.TangentAt(angle2).Magnitude();
        var arrowMiddle1 = angle1 + arrowAngle1;
        var arrowMiddle2 = angle2 - arrowAngle2;

        var arrowT1 = arc.TangentAt(arrowMiddle1).Reversed().ToDir();
        var arrowT2 = arc.TangentAt(arrowMiddle2).ToDir();
        var arrowP1 = arc.PointAt(arrowMiddle1).Translated(arrowT1.ToVec(halfArrow));
        var arrowP2 = arc.PointAt(arrowMiddle2).Translated(arrowT2.ToVec(halfArrow));

        // Move arrows slightly outwards along the arm each one ends at, to compensate that the tangent is
        // taken from the middle of the arrow. The sense check may have swapped the arms, so the arm is
        // the one through the end of the arc.
        arrowP1.Translate(new Vec2d(_CenterPoint, arc.PointAt(angle1)).ToDir().ToVec(_CenterPoint.Distance(arc.PointAt(arrowMiddle1)) - _CenterPoint.Distance(arrowP1)));
        arrowP2.Translate(new Vec2d(_CenterPoint, arc.PointAt(angle2)).ToDir().ToVec(_CenterPoint.Distance(arc.PointAt(arrowMiddle2)) - _CenterPoint.Distance(arrowP2)));

        // Overlapping arrows, on a tiny arc of more than a half circle, leave no arc between them
        var startAngle = arrowMiddle1 + arrowAngle1;
        var endAngle = arrowMiddle2 - arrowAngle2;
        if (startAngle >= endAngle)
        {
            (startAngle, endAngle) = (angle1, angle2);
        }
        return (new Ax2d(arrowP1, arrowT1), new Ax2d(arrowP2, arrowT2), startAngle, endAngle);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}
