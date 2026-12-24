using System;
using System.Collections.Generic;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// The length of a circular arc: the arc moved off along its radii, with radial extension lines, ISO
/// arrows at both ends, and the arc symbol and the value outside its middle. The arc may be seen at an
/// angle, as an elliptical arc; the text then shows the <see cref="DimensionElement.MeasuredValue"/>.
/// The <see cref="DrawingElement.Position"/> sets the size of the dimension arc: the arc lies on the circle
/// around the centre that goes through the position.
/// </summary>
public sealed class ArcLengthDimension : DimensionElement
{
    #region Properties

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
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The start of the measured arc. The arc runs counter-clockwise from here, as it is drawn.
    /// </summary>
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
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The end of the measured arc.
    /// </summary>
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
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The first axis of the circle the arc lies on, as it is seen, or null for a circular arc. With
    /// <see cref="ArcYAxis"/>, it shows a circle seen at an angle as an ellipse: they are the images of two
    /// perpendicular radii of the circle, from the centre. Only their directions and the ratio of their
    /// lengths count.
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
                Invalidate();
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
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    Pnt2d _CenterPoint;
    Pnt2d _FirstPoint;
    Pnt2d _SecondPoint;
    Vec2d? _ArcXAxis;
    Vec2d? _ArcYAxis;

    // How far the extension lines run on past the dimension arc, in mm
    const double _ExtensionOverlength = 2.0;

    // Below this, a length or an angle counts as zero
    const double _Tolerance = 1e-7;

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Rendering

    protected override bool HasArcSymbol
    {
        get { return true; }
    }

    //--------------------------------------------------------------------------------------------------

    protected override void CalculateExtents()
    {
        Bnd_Box2d bb = new();
        bb.Add(_FirstPoint);
        bb.Add(_SecondPoint);

        var p = ComputeParameters();
        if (p == null)
        {
            Extents = bb;
            return;
        }

        bb.Add(p.FirstExtensionEnd);
        bb.Add(p.SecondExtensionEnd);
        DrawingRenderHelper.AddEllipticalArcToBox(bb, _CenterPoint, p.ArcXVector, p.ArcYVector, p.StartAngle, p.EndAngle);
        DrawingRenderHelper.AddArrowToBox(bb, p.FirstArrow);
        DrawingRenderHelper.AddArrowToBox(bb, p.SecondArrow);

        foreach (var (_, lineEnd) in p.OutsideLines)
        {
            bb.Add(lineEnd);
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

        // Extension lines
        renderer.Line(_FirstPoint, p.FirstExtensionEnd);
        renderer.Line(_SecondPoint, p.SecondExtensionEnd);

        // Dimension line, the arrows at full size
        if (_IsElliptical)
        {
            DrawingRenderHelper.RenderEllipticalArc(renderer, _CenterPoint, p.ArcXVector, p.ArcYVector, p.StartAngle, p.EndAngle);
        }
        else
        {
            BrepRenderHelper.RenderCircle(renderer, new Geom2d_Circle(new Ax2d(_CenterPoint, Dir2d.DX), p.ArcXVector.Magnitude()), p.StartAngle, p.EndAngle, false);
        }
        foreach (var (lineStart, lineEnd) in p.OutsideLines)
        {
            renderer.Line(lineStart, lineEnd);
        }
        DrawingRenderHelper.RenderArrow(renderer, p.FirstArrow);
        DrawingRenderHelper.RenderArrow(renderer, p.SecondArrow);

        RenderText(renderer, p.TextOrigin, p.TextRotation, p.TextWidth);

        renderer.EndGroup();

        return true;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Helper

    public record Parameters
    {
        /// <summary>Where the extension line from the first point ends, past the dimension arc.</summary>
        public Pnt2d FirstExtensionEnd;
        /// <summary>Where the extension line from the second point ends, past the dimension arc.</summary>
        public Pnt2d SecondExtensionEnd;
        /// <summary>The arrow with its tip at the start of the dimension arc, inside it or, if it is short, outside.</summary>
        public Ax2d FirstArrow;
        /// <summary>The arrow with its tip at the end of the dimension arc, like the first one.</summary>
        public Ax2d SecondArrow;
        /// <summary>
        /// The dimension arc runs counter-clockwise from the start to the end angle, in radians. The point at
        /// the angle t is the centre plus cos(t)·ArcXVector + sin(t)·ArcYVector.
        /// </summary>
        public double StartAngle;
        public double EndAngle;
        /// <summary>The first radius of the dimension arc, from the centre to the point at the angle 0.</summary>
        public Vec2d ArcXVector;
        /// <summary>The second radius of the dimension arc, from the centre to the point at the angle PI/2.</summary>
        public Vec2d ArcYVector;
        /// <summary>The point of the dimension arc halfway between its ends.</summary>
        public Pnt2d ArcMiddle;
        /// <summary>The left end of the baseline, where the arc symbol starts.</summary>
        public Pnt2d TextOrigin;
        public double TextRotation;
        /// <summary>The width of the arc symbol and the text.</summary>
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
    /// Computes how the dimension is drawn.
    /// </summary>
    /// <returns>The parameters, or null if the arc cannot be drawn: its ends coincide, an end or the position
    /// is at the centre, or the arc axes are along one line.</returns>
    public Parameters ComputeParameters()
    {
        // The arc is computed on the circle it shows, where the arc axes are the X and Y axis
        var (xAxis, yAxis) = _IsElliptical ? (_ArcXAxis.Value, _ArcYAxis.Value) : (new Vec2d(1, 0), new Vec2d(0, 1));
        var determinant = xAxis.Crossed(yAxis);
        if (Math.Abs(determinant) < _Tolerance * Math.Max(1.0, xAxis.Magnitude() * yAxis.Magnitude()))
            return null;

        if (determinant < 0)
        {
            // The same ellipse, turning counter-clockwise
            yAxis = yAxis.Reversed();
            determinant = -determinant;
        }

        Vec2d __ToCircle(Pnt2d point)
        {
            var v = new Vec2d(_CenterPoint, point);
            return new Vec2d(yAxis.Y * v.X - yAxis.X * v.Y, -xAxis.Y * v.X + xAxis.X * v.Y).Divided(determinant);
        }

        var first = __ToCircle(_FirstPoint);
        var second = __ToCircle(_SecondPoint);
        var radius = __ToCircle(Position).Magnitude();
        if (first.Magnitude() < _Tolerance || second.Magnitude() < _Tolerance || radius < _Tolerance)
            return null;

        var startAngle = Math.Atan2(first.Y, first.X);
        var sweep = Maths.NormalizeAngleRad(Math.Atan2(second.Y, second.X) - startAngle);
        if (sweep < _Tolerance || sweep > Maths.DoublePI - _Tolerance)
            return null;
        var endAngle = startAngle + sweep;

        if (AutoText)
        {
            // Without a true value, the length of the measured arc as it is drawn
            Text = EffectiveTextFormat.FormatLength(
                MeasuredValue
                ?? (_IsElliptical
                        ? DrawingRenderHelper.GetEllipticalArcLength(xAxis.Multiplied(first.Magnitude()), yAxis.Multiplied(first.Magnitude()), startAngle, endAngle)
                        : first.Magnitude() * sweep));
        }

        // Dimension line
        var arcX = xAxis.Multiplied(radius);
        var arcY = yAxis.Multiplied(radius);
        var arc = new DimensionArc(_CenterPoint, arcX, arcY, startAngle, endAngle);

        // Extension lines, along the radii
        Pnt2d __ExtensionEnd(Pnt2d from, Pnt2d onArc)
        {
            var outwards = new Vec2d(_CenterPoint, onArc).Normalized();
            var isOutside = _CenterPoint.Distance(onArc) >= _CenterPoint.Distance(from);
            return onArc.Translated(outwards.Multiplied(isOutside ? _ExtensionOverlength : -_ExtensionOverlength));
        }

        // Text along the tangent at the middle, on the outer side of the arc
        var middleAngle = startAngle + sweep / 2;
        var arcMiddle = arc.PointAt(middleAngle);
        var tangent = arc.TangentAt(middleAngle);
        var textDirection = DimensionPlacement.GetReadingDirection(tangent.ToDir());
        var textUp = textDirection.Rotated(Maths.HalfPI);
        var (textWidth, textHeight) = MeasureText();
        var isAbove = new Vec2d(_CenterPoint, arcMiddle).Dot(textUp.ToVec()) >= 0;
        var textOrigin = arcMiddle.Translated(textDirection.ToVec(-textWidth / 2))
                                  .Translated(textUp.ToVec(isAbove ? TextGap : -TextGap - textHeight));
        var textRotation = textDirection.Angle(Dir2d.DX);
        var outside = arc.PlaceOutside(textWidth);
        if (outside.Text is var (outsideOrigin, outsideRotation))
        {
            textOrigin = outsideOrigin;
            textRotation = outsideRotation;
        }

        return new Parameters
        {
            FirstExtensionEnd = __ExtensionEnd(_FirstPoint, arc.PointAt(startAngle)),
            SecondExtensionEnd = __ExtensionEnd(_SecondPoint, arc.PointAt(endAngle)),
            FirstArrow = outside.HasArrows ? outside.FirstArrow : arc.GetStartArrowInside(out _),
            SecondArrow = outside.HasArrows ? outside.SecondArrow : arc.GetEndArrowInside(out _),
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

    #endregion
}
