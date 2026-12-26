using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Macad.Common;
using Macad.Core;
using Macad.Core.Drawing;
using Macad.Core.Geom;
using Macad.Occt;

namespace Macad.Exchange.Dxf;

internal sealed class DxfDrawingExporter: IDrawingRenderer, IRendererCapabilities
{ 
    public static MemoryStream Export(Drawing drawing, 
                                      DxfVersion version, DxfFlags flags = DxfFlags.None, double precision = 0.01)
    {
        var exporter = new DxfDrawingExporter();
        return exporter._Export(drawing, version, flags, precision);
    }

    //--------------------------------------------------------------------------------------------------

    DxfDomDocument _Document;
    DxfDomLayer _CurrentLayer;
    readonly List<string> _Groups = new(); // The open groups, the outermost first
    DxfDomBlock _CurrentBlock;
    string _CurrentLayerName => _CurrentLayer?.Name ?? "0";
    StrokeStyle _CurrentStrokeStyle;
    FontStyle _CurrentFontStyle;
    double _Precision;
    int _DimensionCount = 0;

    //--------------------------------------------------------------------------------------------------

    DxfDrawingExporter()
    {
    }

    //--------------------------------------------------------------------------------------------------
        
    MemoryStream _Export(Drawing drawing, DxfVersion version, DxfFlags flags, double precision)
    {
        _Precision = precision;
        _Document = new DxfDomDocument(version, flags);

        // Export
        drawing.Render(this);

        var stream = _Document.WriteToStream();
        _Document = null;
        return stream;
    }

    //--------------------------------------------------------------------------------------------------

    void _AddEntity(DxfDomEntity entity)
    {
        if (_CurrentBlock != null)
        {
            _CurrentBlock.Entities.Add(entity);
        }
        else
        {
            _Document.Entities.Add(entity);
        }
    }

    //--------------------------------------------------------------------------------------------------
        
    void _AddPolygonCurve(Geom2d_Curve curve)
    {
        var converter = new Geom2dConvert_ApproxCurve(curve, _Precision, GeomAbs_Shape.C0, 500, 1);
        if (!(converter.IsDone() && converter.HasResult()))
        {
            Messages.Error($"Cannot tesselate curve to polyline.");
            return;
        }

        var approx = converter.Curve();
        var points = new Pnt2d[approx.NbPoles()];
        for (int i = 0; i < points.Length; i++)
        {
            points[i] = approx.Pole(i + 1);
        }

        var entity = new DxfDomLwPolyline(_CurrentLayerName, points);
        _AddEntity(entity);
    }

    //--------------------------------------------------------------------------------------------------

    #region IRendererCapabilities

    int IRendererCapabilities.BSplineCurveMaxDegree => 3;
        
    //--------------------------------------------------------------------------------------------------

    #endregion

    #region IDrawingRenderer

    IRendererCapabilities IDrawingRenderer.Capabilities => this;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Groups can be nested, like the dimensions in the group of an annotation set. The outermost group
    /// decides the layer, so everything in a group lands on its layer.
    /// </summary>
    void IDrawingRenderer.BeginGroup(string name)
    {
        _Groups.Add(name);
        if (_Groups.Count == 1)
        {
            _CurrentLayer = _GetOrAddLayer(name);
        }
    }

    //--------------------------------------------------------------------------------------------------

    void IDrawingRenderer.EndGroup()
    {
        _CurrentBlock = null;
        if (_Groups.Count == 0)
            return;

        _Groups.RemoveAt(_Groups.Count - 1);
        if (_Groups.Count == 0)
        {
            _CurrentLayer = null;
        }
    }

    //--------------------------------------------------------------------------------------------------

    DxfDomLayer _GetOrAddLayer(string name)
    {
        var layer = _Document.Layers.FirstOrDefault(layer => layer.Name == name);
        if (layer != null)
            return layer;

        layer = new DxfDomLayer(name)
        {
            Lineweight = _CurrentStrokeStyle?.Width ?? 0.1,
            LinetypeName = _CurrentStrokeStyle?.LineStyle.ToString() ?? "CONTINUOUS"
        };
        _Document.Layers.Add(layer);
        return layer;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The layer of a DIMENSION entity: the layer of the enclosing group, or the dimension's own layer.
    /// The entity is added before the dimension opens its own group.
    /// </summary>
    string _DimensionLayerName
    {
        get { return _Groups.Count > 0 ? _CurrentLayerName : DrawingRenderHelper.DimensionGroupName; }
    }

    //--------------------------------------------------------------------------------------------------

    void IDrawingRenderer.SetStyle(StrokeStyle stroke, FillStyle fill, FontStyle font)
    {
        void __AddLinetype(LineStyle style, double length, double[] pattern)
        {
            var linetype = new DxfDomLinetype(style.ToString(), "", length, pattern);
            _Document.Linetypes.Add(linetype);
        }

        //--------------------------------------------------------------------------------------------------

        _CurrentFontStyle = font;
        _CurrentStrokeStyle = stroke;

        if (stroke != null && !_Document.Linetypes.Exists(lt => lt.Name == stroke.LineStyle.ToString()))
        {
            switch (stroke.LineStyle)
            {
                case LineStyle.Solid:
                    __AddLinetype(LineStyle.Solid, 0.0, new double[0]);
                    break;
                case LineStyle.Dash:
                    __AddLinetype(LineStyle.Dash, 0.6, new[] {0.4, -0.2});
                    break;
                case LineStyle.ShortDash:
                    __AddLinetype(LineStyle.ShortDash, 0.4, new[] {0.2, -0.2});
                    break;
                case LineStyle.Dot:
                    __AddLinetype(LineStyle.Dot, 0.2, new[] {0.1, -0.1});
                    break;
                case LineStyle.DotDash:
                    __AddLinetype(LineStyle.DotDash, 0.9, new[] {0.4, -0.2, 0.1, -0.2});
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    void IDrawingRenderer.EndPathSegment()
    {
    }

    //--------------------------------------------------------------------------------------------------

    void IDrawingRenderer.EndPath()
    {
    }

    //--------------------------------------------------------------------------------------------------

    void IDrawingRenderer.Line(Pnt2d start, Pnt2d end)
    {
        var entity = new DxfDomLine(_CurrentLayerName, start, end);
        _AddEntity(entity);
    }

    //--------------------------------------------------------------------------------------------------
        
    void IDrawingRenderer.Circle(Pnt2d center, double radius, double startAngle, double endAngle)
    {
        if (startAngle.Distance(endAngle).IsEqual(Maths.DoublePI, 0.00001))
        {
            // Full circle
            var entity = new DxfDomCircle(_CurrentLayerName, center, radius);
            _AddEntity(entity);
        }
        else
        {
            // Circle arc
            if(startAngle > endAngle)
                startAngle.Swap(ref endAngle);

            var entity = new DxfDomCircle(_CurrentLayerName, center, radius, startAngle.ToDeg(), endAngle.ToDeg());
            _AddEntity(entity);
        }
    }

    //--------------------------------------------------------------------------------------------------

    void IDrawingRenderer.Ellipse(Pnt2d center, double majorRadius, double minorRadius, double rotation, double startAngle, double endAngle)
    {
        if(startAngle > endAngle)
            startAngle.Swap(ref endAngle);

        if (_Document.Flags.HasFlag(DxfFlags.ExportEllipseAsPolygon))
        {
            Geom2d_Ellipse geom2DEllipse = new(new Ax2d(center, Dir2d.DX.Rotated(rotation)), majorRadius, minorRadius);
            if (startAngle.Distance(endAngle).IsEqual(Maths.DoublePI, 0.00001))
            {
                // Full ellipse
                _AddPolygonCurve(geom2DEllipse);
            }
            else
            {
                // Elliptical arc
                _AddPolygonCurve(new Geom2d_TrimmedCurve(geom2DEllipse, startAngle, endAngle));
            }
            return;
        }

        var majorAxisPointOffset = Dir2d.DX.ToVec().Rotated(rotation).Multiplied(majorRadius);
        var ratio = minorRadius / majorRadius;

        if (startAngle.Distance(endAngle).IsEqual(Maths.DoublePI, 0.00001))
        {
            // Full ellipse
            var entity = new DxfDomEllipse(_CurrentLayerName, center, majorAxisPointOffset.ToPnt(), ratio);
            _AddEntity(entity);
        }
        else
        {
            // Elliptical arc
            var entity = new DxfDomEllipse(_CurrentLayerName, center, majorAxisPointOffset.ToPnt(), ratio, startAngle, endAngle);
            _AddEntity(entity);
        }
    }

    //--------------------------------------------------------------------------------------------------

    void IDrawingRenderer.BSplineCurve(int degree, double[] knots, Pnt2d[] controlPoints, double[] weights, bool isRational)
    {
        if (_Document.Flags.HasFlag(DxfFlags.ExportSplineAsPolygon))
        {
            var spline = Geom2dUtils.MakeBSplineCurve(degree, knots, controlPoints, weights, false);
            _AddPolygonCurve(spline);
            return;
        }
            
        var flags = isRational ? DxfDomSpline.SplineFlags.IsRational : DxfDomSpline.SplineFlags.None;
        var entity = new DxfDomSpline(_CurrentLayerName, degree, knots, controlPoints, weights, flags);
        _AddEntity(entity);
    }

    //--------------------------------------------------------------------------------------------------

    void IDrawingRenderer.Text(string text, Pnt2d position, double rotation)
    {
        var font = _CurrentFontStyle ?? DrawingRenderHelper.GetDefaultFontStyle();
        var entity = new DxfDomText(_CurrentLayerName, position, DrawingRenderHelper.GetCapitalHeight(font), -rotation, text)
        {
            StyleName = _GetOrAddTextStyle(font.Family).Name
        };
        _AddEntity(entity);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// There is one style per font. The standard one has the default font of drawings, since that is the font
    /// of dimensions, and readers which draw a dimension themselves take the standard style.
    /// </summary>
    DxfDomTextStyle _GetOrAddTextStyle(string fontFamily)
    {
        var style = _Document.TextStyles.Find(style => style.FontFamily == fontFamily);
        if (style != null)
            return style;

        if (fontFamily == DrawingRenderHelper.GetDefaultFontStyle().Family)
        {
            style = _Document.TextStyles.Find(style => style.Name == DxfDomTextStyle.StandardName);
            style.FontFamily = fontFamily;
            return style;
        }

        var name = DxfDomTextStyle.GetNameForFont(fontFamily);
        if (_Document.TextStyles.Exists(style => style.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            name += _Document.TextStyles.Count;
        }
        style = new DxfDomTextStyle(name, fontFamily);
        _Document.TextStyles.Add(style);
        return style;
    }

    //--------------------------------------------------------------------------------------------------

    bool IDrawingRenderer.RenderElement(DrawingElement element)
    {
        switch (element)
        {
            case LengthDimension lengthDim:
                _AddLengthDimension(lengthDim);
                break;

            case AngleDimension angleDim:
                _AddAngleDimension(angleDim);
                break;

            case RadialDimension radialDim:
                _AddRadialDimension(radialDim);
                break;

            case ArcLengthDimension arcLengthDim:
                _AddArcLengthDimension(arcLengthDim);
                break;

            case Leader leader:
                _AddLeader(leader);
                break;
        }

        return false;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Dimensions

    void _InitDimensionBlock()
    {
        _DimensionCount++;
        _CurrentBlock = new DxfDomBlock($"*D{_DimensionCount}", true);
        _Document.Blocks.Add(_CurrentBlock);

        // For readers which draw the dimension themselves, the same text as in the block
        var font = DrawingRenderHelper.GetDefaultFontStyle();
        _GetOrAddTextStyle(font.Family);
        _Document.DimensionTextHeight = DrawingRenderHelper.GetCapitalHeight(font);
    }

    //--------------------------------------------------------------------------------------------------

    void _AddLengthDimension(LengthDimension dim)
    {
        _InitDimensionBlock();

        dim.ComputeParameters(out var p);

        var textMidPos = _GetTextMiddle(p.TextOrigin, p.DimensionRotation, p.TextWidth, p.TextHeight);
        var dimLinePoint = dim.SecondPoint.Translated(p.DimensionOffset);

        var entity = new DxfDomDimension(_DimensionLayerName, _CurrentBlock.Name, textMidPos, -Maths.NormalizeAngleRad(p.DimensionRotation).ToDeg());
        var obliqueAngle = dim.GetObliqueAngle();
        if (obliqueAngle.IsEqual(Maths.HalfPI, 1e-9))
        {
            entity.SetAlignedDimension(dimLinePoint, dim.FirstPoint, dim.SecondPoint);
        }
        else
        {
            // Oblique: a linear dimension rotated to the span, whose extension lines are at the
            // oblique angle to its dimension line
            var spanAngle = Maths.NormalizeAngleRad(Dir2d.DX.Angle(p.DimensionDirection)).ToDeg();
            entity.SetLinearDimension(dimLinePoint, dim.FirstPoint, dim.SecondPoint, spanAngle);
            entity.ObliqueAngle = obliqueAngle.ToDeg();
        }
        if (!dim.AutoText)
        {
            entity.Text = dim.Text;
        }

        _Document.Entities.Add(entity); // Add to document, not to block
    }

    //--------------------------------------------------------------------------------------------------
        
    void _AddAngleDimension(AngleDimension dim)
    {
        _InitDimensionBlock();

        var p = dim.ComputeParameters();

        var textMidPos = _GetTextMiddle(p.TextOrigin, p.TextRotation, p.TextWidth, p.TextHeight);

        // The point on the arc tells the sector, also for a reflex arc. A reader that draws the dimension
        // itself makes an elliptical arc circular; ours in the block keeps the projected shape.
        var entity = new DxfDomDimension(_DimensionLayerName, _CurrentBlock.Name, textMidPos, -Maths.NormalizeAngleRad(p.TextRotation).ToDeg());
        entity.SetAngularDimension(p.ArcMiddle, dim.FirstPoint, dim.SecondPoint, dim.CenterPoint);
        if (!dim.AutoText || dim.MeasuredValue.HasValue || !dim.ValueSuffix.IsNullOrEmpty())
        {
            // A reader measuring the drawn angle would not show the true value
            entity.Text = dim.Text;
        }

        _Document.Entities.Add(entity); // Add to document, not to block
    }

    //--------------------------------------------------------------------------------------------------

    void _AddRadialDimension(RadialDimension dim)
    {
        _InitDimensionBlock();

        var p = dim.ComputeParameters();

        var textMidPos = _GetTextMiddle(p.TextOrigin, p.TextRotation, p.TextWidth, p.TextHeight);

        var entity = new DxfDomDimension(_DimensionLayerName, _CurrentBlock.Name, textMidPos, -Maths.NormalizeAngleRad(p.TextRotation).ToDeg());
        switch (dim)
        {
            case RadiusDimension radius:
                entity.SetRadiusDimension(radius.CenterPoint, radius.CurvePoint, _GetLeaderLength(radius.CurvePoint, p, radius.CenterPoint));
                break;

            case DiameterDimension diameter:
                // The point next to the text is the one the leader starts at
                var (near, far) = _GetLeaderLength(diameter.FirstPoint, p, diameter.CenterPoint) >= _GetLeaderLength(diameter.SecondPoint, p, diameter.CenterPoint)
                                      ? (diameter.FirstPoint, diameter.SecondPoint)
                                      : (diameter.SecondPoint, diameter.FirstPoint);
                entity.SetDiameterDimension(far, near, _GetLeaderLength(near, p, diameter.CenterPoint));
                break;

            default:
                throw new NotSupportedException($"Unknown radial dimension {dim.GetType().Name}.");
        }
        if (!dim.AutoText || dim.MeasuredValue.HasValue)
        {
            // A reader measuring the drawn points would not show the true value
            entity.Text = dim.Text;
        }

        _Document.Entities.Add(entity); // Add to document, not to block
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// How far the text lies beyond a point of the curve, outwards from the centre along the dimension
    /// line; zero if it is inside.
    /// </summary>
    static double _GetLeaderLength(Pnt2d curvePoint, RadialDimension.Parameters p, Pnt2d center)
    {
        var outwards = new Vec2d(center, curvePoint);
        if (outwards.Magnitude() < Precision.Confusion())
            return 0.0;
        return Math.Max(0.0, new Vec2d(curvePoint, p.TextAnchor).Dot(outwards.Normalized()));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The arc length dimension goes out as a 3-point angular dimension, which has the same points and lines,
    /// with the length as its text. The native arc length dimension is not used: it is circular only.
    /// </summary>
    void _AddArcLengthDimension(ArcLengthDimension dim)
    {
        _InitDimensionBlock();

        var p = dim.ComputeParameters();

        var textMidPos = _GetTextMiddle(p.TextOrigin, p.TextRotation, p.TextWidth, p.TextHeight);
        var entity = new DxfDomDimension(_DimensionLayerName, _CurrentBlock.Name, textMidPos, -Maths.NormalizeAngleRad(p.TextRotation).ToDeg());
        entity.SetAngularDimension(p.ArcMiddle, dim.FirstPoint, dim.SecondPoint, dim.CenterPoint);
        entity.Text = dim.Text; // A reader measuring the points would show an angle

        _Document.Entities.Add(entity); // Add to document, not to block
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The leader goes out as a radius dimension from its knee to its tip. A reader that draws the dimension
    /// itself then makes the same line, with the arrow at the tip.
    /// </summary>
    void _AddLeader(Leader leader)
    {
        _InitDimensionBlock();

        var p = leader.ComputeParameters();

        var textMidPos = _GetTextMiddle(p.TextOrigin, p.TextRotation, p.TextWidth, p.TextHeight);
        var entity = new DxfDomDimension(_DimensionLayerName, _CurrentBlock.Name, textMidPos, -Maths.NormalizeAngleRad(p.TextRotation).ToDeg());
        entity.SetRadiusDimension(leader.Position, leader.TipPoint, 0.0);
        entity.Text = leader.Text; // A reader measuring the points would show the length of the leader

        _Document.Entities.Add(entity); // Add to document, not to block
    }

    //--------------------------------------------------------------------------------------------------

    static Pnt2d _GetTextMiddle(Pnt2d origin, double rotation, double width, double height)
    {
        return origin.Translated(Dir2d.DX.Rotated(-rotation).ToVec(width * 0.5))
                     .Translated(Dir2d.DX.Rotated(-rotation + Maths.HalfPI).ToVec(height * 0.5));
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}