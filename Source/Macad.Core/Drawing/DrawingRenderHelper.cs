using System;
using System.Drawing;
using Macad.Common;
using Macad.Occt;
using Color = Macad.Common.Color;

namespace Macad.Core.Drawing;

public static class DrawingRenderHelper
{
    /// <summary>
    /// The group every dimension draws itself in.
    /// </summary>
    public const string DimensionGroupName = "Dimension";

    //--------------------------------------------------------------------------------------------------

    public static FontStyle GetDefaultFontStyle()
    {
        var parameterSet = CoreContext.Current.Parameters.Get<DrawingParameterSet>();
        return new(parameterSet.DefaultFontFamily, parameterSet.DefaultFontSize);
    }

    //--------------------------------------------------------------------------------------------------

    public static (double Length, double Width) GetArrowSize()
    {
        var parameterSet = CoreContext.Current.Parameters.Get<DrawingParameterSet>();
        return (parameterSet.DimensionArrowLength, parameterSet.DimensionArrowWidth);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The corners of the arrow triangle: the tip at the location, pointing along its direction, and the
    /// two back corners.
    /// </summary>
    public static (Pnt2d Tip, Pnt2d Right, Pnt2d Left) GetArrowPoints(Ax2d location)
    {
        var arrowSize = GetArrowSize();
        var tip = location.Location;
        var backpoint = tip.Translated(location.Direction.Reversed().ToVec(arrowSize.Length));
        var rightVec = new Vec2d(location.Direction.Y, -location.Direction.X).Scaled(arrowSize.Width * 0.5);
        return (tip, backpoint.Translated(rightVec), backpoint.Translated(rightVec.Reversed()));
    }

    //--------------------------------------------------------------------------------------------------

    public static void RenderArrow(IDrawingRenderer renderer, Ax2d location)
    {
        var (p1, p2, p3) = GetArrowPoints(location);

        renderer.SetStyle(null, new FillStyle(Color.Black), null);
        renderer.BeginPath();
        renderer.BeginPathSegment();
        renderer.Line(p1, p2);
        renderer.Line(p2, p3);
        renderer.Line(p3, p1);
        renderer.EndPathSegment();
        renderer.EndPath();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Renders a filled dot. Formats without fills show a circle.
    /// </summary>
    public static void RenderDot(IDrawingRenderer renderer, Pnt2d point, double diameter)
    {
        renderer.SetStyle(null, new FillStyle(Color.Black), null);
        renderer.BeginPath();
        renderer.BeginPathSegment();
        BrepRenderHelper.RenderCircle(renderer, new Geom2d_Circle(new Ax2d(point, Dir2d.DX), diameter / 2), 0, Maths.DoublePI, false);
        renderer.EndPathSegment();
        renderer.EndPath();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adds the dot RenderDot draws to a box.
    /// </summary>
    public static void AddDotToBox(Bnd_Box2d box, Pnt2d point, double diameter)
    {
        var radius = diameter / 2;
        box.Add(point.Translated(new Vec2d(-radius, -radius)));
        box.Add(point.Translated(new Vec2d(radius, radius)));
    }

    //--------------------------------------------------------------------------------------------------

    public static void RenderCross(IDrawingRenderer renderer, Pnt2d point)
    {
        renderer.Line(point.Translated(new Vec2d(-1, -1)), point.Translated(new Vec2d(1, 1)));
        renderer.Line(point.Translated(new Vec2d(-1, 1)), point.Translated(new Vec2d(1, -1)));
    }

    //--------------------------------------------------------------------------------------------------

    // How far below the baseline a text reaches, for descenders and underlines, as part of its height
    const double _TextDescentFactor = 0.25;

    /// <summary>
    /// The corners of the box a text takes when rendered with IDrawingRenderer.Text. The origin is the
    /// left end of the baseline; the rotation turns clockwise, as in IDrawingRenderer.Text. The box
    /// reaches a quarter of the height below the baseline for descenders and underlines.
    /// </summary>
    public static Pnt2d[] GetTextCorners(Pnt2d origin, double rotation, double width, double height)
    {
        var along = Dir2d.DX.Rotated(-rotation);
        var up = along.Rotated(Maths.HalfPI);
        var bottomLeft = origin.Translated(up.ToVec(-height * _TextDescentFactor));
        var topLeft = origin.Translated(up.ToVec(height));
        var toRight = along.ToVec(width);
        return [bottomLeft, bottomLeft.Translated(toRight), topLeft, topLeft.Translated(toRight)];
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adds the corners of a rendered text to a box, see GetTextCorners.
    /// </summary>
    public static void AddTextToBox(Bnd_Box2d box, Pnt2d origin, double rotation, double width, double height)
    {
        foreach (var corner in GetTextCorners(origin, rotation, width, height))
        {
            box.Add(corner);
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adds the triangle RenderArrow draws to a box.
    /// </summary>
    public static void AddArrowToBox(Bnd_Box2d box, Ax2d location)
    {
        var (tip, right, left) = GetArrowPoints(location);
        box.Add(tip);
        box.Add(right);
        box.Add(left);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adds a circular arc to a box: its ends and the points where it is farthest along X or Y.
    /// The arc runs counter-clockwise from startAngle to endAngle (radians, from the X axis).
    /// </summary>
    public static void AddArcToBox(Bnd_Box2d box, Pnt2d center, double radius, double startAngle, double endAngle)
    {
        if (endAngle < startAngle)
        {
            (startAngle, endAngle) = (endAngle, startAngle);
        }

        Pnt2d PointAt(double angle) => new(center.X + radius * Math.Cos(angle), center.Y + radius * Math.Sin(angle));

        box.Add(PointAt(startAngle));
        box.Add(PointAt(endAngle));
        var extreme = Math.Ceiling(startAngle / Maths.HalfPI) * Maths.HalfPI;
        for (; extreme < endAngle; extreme += Maths.HalfPI)
        {
            box.Add(PointAt(extreme));
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adds an elliptical arc to a box: its ends and the points where it is farthest along X or Y. The
    /// point at the parameter t is the centre plus cos(t)·xRadius + sin(t)·yRadius, so the two radii need
    /// not be the principal axes of the ellipse; the arc runs from startAngle to endAngle.
    /// </summary>
    public static void AddEllipticalArcToBox(Bnd_Box2d box, Pnt2d center, Vec2d xRadius, Vec2d yRadius, double startAngle, double endAngle)
    {
        if (endAngle < startAngle)
        {
            (startAngle, endAngle) = (endAngle, startAngle);
        }

        Pnt2d PointAt(double t) => center.Translated(xRadius.Multiplied(Math.Cos(t))).Translated(yRadius.Multiplied(Math.Sin(t)));

        box.Add(PointAt(startAngle));
        box.Add(PointAt(endAngle));

        // Farthest along X where -sin(t)·xRadius.X + cos(t)·yRadius.X = 0, likewise for Y; each repeats every PI
        foreach (var first in new[] { Math.Atan2(yRadius.X, xRadius.X), Math.Atan2(yRadius.Y, xRadius.Y) })
        {
            var extreme = first + Math.Ceiling((startAngle - first) / Maths.PI) * Maths.PI;
            for (; extreme < endAngle; extreme += Maths.PI)
            {
                box.Add(PointAt(extreme));
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Renders an elliptical arc given like in <see cref="AddEllipticalArcToBox"/>, with the style set
    /// before.
    /// </summary>
    public static void RenderEllipticalArc(IDrawingRenderer renderer, Pnt2d center, Vec2d xRadius, Vec2d yRadius, double startAngle, double endAngle)
    {
        // As an ellipse of its principal axes; their parameter is shifted from the one of the given radii
        var (major, minor, shift) = _GetPrincipalAxes(xRadius, yRadius);
        var direct = major.Crossed(minor) > 0;
        var ellipse = new Geom2d_Ellipse(new Ax2d(center, major.ToDir()), major.Magnitude(), minor.Magnitude(), direct);
        BrepRenderHelper.RenderEllipse(renderer, ellipse, startAngle - shift, endAngle - shift, false);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The principal axes of the ellipse given by two conjugate radii: the point at parameter t is
    /// cos(t)·x + sin(t)·y. It is cos(t - shift)·major + sin(t - shift)·minor.
    /// </summary>
    static (Vec2d Major, Vec2d Minor, double Shift) _GetPrincipalAxes(Vec2d x, Vec2d y)
    {
        // Where the distance from the centre is extreme: tan(2t) = 2x·y / (|x|² - |y|²)
        var shift = 0.5 * Math.Atan2(2 * x.Dot(y), x.SquareMagnitude() - y.SquareMagnitude());
        var major = x.Multiplied(Math.Cos(shift)).Added(y.Multiplied(Math.Sin(shift)));
        var minor = x.Multiplied(-Math.Sin(shift)).Added(y.Multiplied(Math.Cos(shift)));
        if (major.SquareMagnitude() < minor.SquareMagnitude())
        {
            shift += Maths.HalfPI;
            (major, minor) = (minor, major.Reversed());
        }
        return (major, minor, shift);
    }

    //--------------------------------------------------------------------------------------------------

    // The segments the length of an elliptical arc is measured with
    const int _ArcLengthSegments = 64;

    /// <summary>
    /// The length of an elliptical arc given like in <see cref="AddEllipticalArcToBox"/>.
    /// </summary>
    public static double GetEllipticalArcLength(Vec2d xRadius, Vec2d yRadius, double startAngle, double endAngle)
    {
        Pnt2d PointAt(double t) => Pnt2d.Origin.Translated(xRadius.Multiplied(Math.Cos(t))).Translated(yRadius.Multiplied(Math.Sin(t)));

        double length = 0;
        var previous = PointAt(startAngle);
        for (int i = 1; i <= _ArcLengthSegments; i++)
        {
            var point = PointAt(startAngle + (endAngle - startAngle) * i / _ArcLengthSegments);
            length += previous.Distance(point);
            previous = point;
        }
        return length;
    }

    //--------------------------------------------------------------------------------------------------

    // The arc symbol, as parts of the font size: the radius, the height of its ends above the baseline
    // and the gap to the text. It is an arc of 140 degrees, drawn with this many lines.
    const double _ArcSymbolRadius = 0.45;
    const double _ArcSymbolElevation = 0.3;
    const double _ArcSymbolGap = 0.25;
    const double _ArcSymbolStartAngle = 20.0;
    const int _ArcSymbolSegments = 12;

    // The line width of the arc symbol as part of the font size, like the strokes of the letters
    const double _ArcSymbolStroke = 0.08;

    /// <summary>
    /// How far the text is moved along by the arc symbol before it.
    /// </summary>
    public static double GetArcSymbolAdvance(FontStyle font)
    {
        return (2 * _ArcSymbolRadius * Math.Cos(_ArcSymbolStartAngle.ToRad()) + _ArcSymbolGap) * font.Size;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The points of the arc symbol of ISO 129, a small arc before the length of an arc.
    /// </summary>
    /// <param name="origin">The left end of the baseline of the symbol and the text after it.</param>
    /// <param name="rotation">The rotation of the text, clockwise as in <see cref="IDrawingRenderer.Text"/>.</param>
    /// <param name="font">The font of the text; the symbol is sized to it.</param>
    public static Pnt2d[] GetArcSymbolPoints(Pnt2d origin, double rotation, FontStyle font)
    {
        var along = Dir2d.DX.Rotated(-rotation);
        var up = along.Rotated(Maths.HalfPI);
        var radius = _ArcSymbolRadius * font.Size;
        var startAngle = _ArcSymbolStartAngle.ToRad();
        var points = new Pnt2d[_ArcSymbolSegments + 1];
        for (int i = 0; i < points.Length; i++)
        {
            // From left to right
            var angle = Maths.PI - startAngle - (Maths.PI - 2 * startAngle) * i / _ArcSymbolSegments;
            points[i] = origin.Translated(along.ToVec(radius * (Math.Cos(startAngle) + Math.Cos(angle))))
                              .Translated(up.ToVec(_ArcSymbolElevation * font.Size + radius * (Math.Sin(angle) - Math.Sin(startAngle))));
        }
        return points;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Underlines a rendered text, which marks its value as not to scale. The origin and the rotation are
    /// those of the text, see IDrawingRenderer.Text. Changes the style of the renderer.
    /// </summary>
    public static void RenderTextUnderline(IDrawingRenderer renderer, Pnt2d origin, double rotation, double width)
    {
        var along = Dir2d.DX.Rotated(-rotation);
        var start = origin.Translated(along.Rotated(Maths.HalfPI).ToVec(-0.5));
        renderer.SetStyle(new StrokeStyle(Color.Black, 0.1f, LineStyle.Solid), null, null);
        renderer.Line(start, start.Translated(along.ToVec(width)));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Renders the arc symbol as lines, see <see cref="GetArcSymbolPoints"/>. The glyph of a font would look
    /// different in each export format.
    /// </summary>
    public static void RenderArcSymbol(IDrawingRenderer renderer, Pnt2d origin, double rotation, FontStyle font)
    {
        renderer.SetStyle(new StrokeStyle(Color.Black, (float)(_ArcSymbolStroke * font.Size), LineStyle.Solid), null, null);
        var points = GetArcSymbolPoints(origin, rotation, font);
        for (int i = 1; i < points.Length; i++)
        {
            renderer.Line(points[i - 1], points[i]);
        }
    }

    //--------------------------------------------------------------------------------------------------

    public static XY MeasureText(string text, FontStyle style)
    {
        Font font = new Font(new FontFamily(style.Family), style.Size, System.Drawing.FontStyle.Regular, GraphicsUnit.Millimeter);

        using var g = Graphics.FromHwnd(IntPtr.Zero);
        g.PageUnit = GraphicsUnit.Millimeter;

        var size = g.MeasureString(text, font, new SizeF(), StringFormat.GenericTypographic);
        return new XY(size.Width, size.Height);
    }

    //--------------------------------------------------------------------------------------------------

    // The height of a capital letter as part of the font size, for fonts without a letter A. It is the one of Arial.
    const double _DefaultCapitalHeightFactor = 0.716;

    /// <summary>
    /// The height of a capital letter: how far the letter A reaches above the baseline.
    /// </summary>
    public static double GetCapitalHeight(FontStyle style)
    {
        const double unitsPerEm = 1000.0;

        var typeface = new System.Windows.Media.Typeface(style.Family);
        if (typeface.TryGetGlyphTypeface(out var glyphTypeface)
            && glyphTypeface.CharacterToGlyphMap.TryGetValue('A', out var glyph))
        {
            // The outline, since the height that fonts declare for capitals is not always the one of their letters
            var bounds = glyphTypeface.GetGlyphOutline(glyph, unitsPerEm, unitsPerEm).Bounds;
            if (!bounds.IsEmpty)
                return Math.Round(-bounds.Top) / unitsPerEm * style.Size;
        }
        return _DefaultCapitalHeightFactor * style.Size;
    }

}