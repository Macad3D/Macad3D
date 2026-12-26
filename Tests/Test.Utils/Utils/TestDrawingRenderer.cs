using System;
using System.Collections.Generic;
using Macad.Common;
using Macad.Core.Drawing;
using Macad.Occt;

namespace Macad.Test.Utils;

/// <summary>
/// Records the points of the lines, circles and ellipses drawn, where texts start, and the groups.
/// </summary>
public sealed class TestDrawingRenderer : IDrawingRenderer
{
    public List<Pnt2d> Points { get; } = new();
    public List<Pnt2d> TextOrigins { get; } = new();

    /// <summary>
    /// The texts drawn, in the order they were drawn.
    /// </summary>
    public List<string> Texts { get; } = new();

    /// <summary>
    /// The corners of the boxes of the texts drawn, measured with the font set last, see
    /// <see cref="DrawingRenderHelper.GetTextCorners"/>.
    /// </summary>
    public List<Pnt2d> TextCorners { get; } = new();

    /// <summary>
    /// The points of the circles and ellipses drawn, also found in <see cref="Points"/>.
    /// </summary>
    public List<Pnt2d> CurvePoints { get; } = new();

    /// <summary>
    /// The corners of each closed path of lines drawn, like the arrows, in the order they were drawn. The
    /// points are also found in <see cref="Points"/>.
    /// </summary>
    public List<List<Pnt2d>> Paths { get; } = new();

    /// <summary>
    /// The ends of the lines drawn outside of a path.
    /// </summary>
    public List<(Pnt2d Start, Pnt2d End)> Lines { get; } = new();

    /// <summary>
    /// The font sizes of the texts drawn, in the order they were drawn.
    /// </summary>
    public List<float> TextSizes { get; } = new();

    /// <summary>
    /// The colours of the fills set, in the order they were set.
    /// </summary>
    public List<Color> Fills { get; } = new();

    /// <summary>
    /// "Begin &lt;name&gt;" and "End" for each group, in the order they were opened and closed.
    /// </summary>
    public List<string> Groups { get; } = new();

    public IRendererCapabilities Capabilities { get; } = new DefaultCapabilities();

    //--------------------------------------------------------------------------------------------------

    public void Line(Pnt2d start, Pnt2d end)
    {
        Points.Add(start);
        Points.Add(end);
        if (_Path != null)
        {
            _Path.Add(start);
        }
        else
        {
            Lines.Add((start, end));
        }
    }

    //--------------------------------------------------------------------------------------------------

    public void BeginPath()
    {
        _Path = new();
        Paths.Add(_Path);
    }

    //--------------------------------------------------------------------------------------------------

    public void EndPath()
    {
        _Path = null;
    }

    //--------------------------------------------------------------------------------------------------

    public void Circle(Pnt2d center, double radius, double startAngle, double endAngle)
    {
        // Counter-clockwise from the X axis, as the DXF exporter reads them
        const int steps = 360;
        for (int i = 0; i <= steps; i++)
        {
            var angle = startAngle + (endAngle - startAngle) * i / steps;
            _AddCurvePoint(new Pnt2d(center.X + radius * Math.Cos(angle), center.Y + radius * Math.Sin(angle)));
        }
    }

    //--------------------------------------------------------------------------------------------------

    public void Ellipse(Pnt2d center, double majorRadius, double minorRadius, double rotation, double startAngle, double endAngle)
    {
        // Counter-clockwise from the major axis, which is turned counter-clockwise by the rotation
        var major = Dir2d.DX.Rotated(rotation);
        var minor = major.Rotated(Math.PI / 2);
        const int steps = 360;
        for (int i = 0; i <= steps; i++)
        {
            var angle = startAngle + (endAngle - startAngle) * i / steps;
            _AddCurvePoint(center.Translated(major.ToVec(majorRadius * Math.Cos(angle)))
                                 .Translated(minor.ToVec(minorRadius * Math.Sin(angle))));
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _AddCurvePoint(Pnt2d point)
    {
        Points.Add(point);
        CurvePoints.Add(point);
    }

    //--------------------------------------------------------------------------------------------------

    public void Text(string text, Pnt2d position, double rotation)
    {
        TextOrigins.Add(position);
        Texts.Add(text);
        var font = _Font ?? DrawingRenderHelper.GetDefaultFontStyle();
        TextSizes.Add(font.Size);
        var size = DrawingRenderHelper.MeasureText(text, font);
        TextCorners.AddRange(DrawingRenderHelper.GetTextCorners(position, rotation, size.X, size.Y));
    }

    //--------------------------------------------------------------------------------------------------

    public void SetStyle(StrokeStyle stroke, FillStyle fill, FontStyle font)
    {
        if (font != null)
        {
            _Font = font;
        }
        if (fill?.Color is { } color)
        {
            Fills.Add(color);
        }
    }

    FontStyle _Font;
    List<Pnt2d> _Path;

    //--------------------------------------------------------------------------------------------------

    public void BeginGroup(string name)
    {
        Groups.Add($"Begin {name}");
    }

    //--------------------------------------------------------------------------------------------------

    public void EndGroup()
    {
        Groups.Add("End");
    }

    //--------------------------------------------------------------------------------------------------

    sealed class DefaultCapabilities : IRendererCapabilities
    {
    }
}
