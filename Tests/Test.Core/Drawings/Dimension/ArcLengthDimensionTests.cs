using System;
using System.Linq;
using Macad.Common;
using Macad.Core;
using Macad.Core.Drawing;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Drawings.Dimension;

[TestFixture]
public class ArcLengthDimensionTests
{
    const double _Precision = 1e-6;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitEmpty();
    }

    //--------------------------------------------------------------------------------------------------

    static Pnt2d _At(double radius, double angleDeg)
    {
        return new Pnt2d(radius * Math.Cos(angleDeg.ToRad()), radius * Math.Sin(angleDeg.ToRad()));
    }

    //--------------------------------------------------------------------------------------------------

    // An arc around the origin, counter-clockwise, with its dimension arc on the given radius
    static ArcLengthDimension _CreateArc(double radius, double startDeg, double endDeg, double dimensionRadius)
    {
        return new ArcLengthDimension
        {
            CenterPoint = Pnt2d.Origin,
            FirstPoint = _At(radius, startDeg),
            SecondPoint = _At(radius, endDeg),
            Position = _At(dimensionRadius, (startDeg + endDeg) / 2)
        };
    }

    //--------------------------------------------------------------------------------------------------

    #region Value

    [Test]
    public void ShowsTheDrawnLengthOfTheMeasuredArc()
    {
        var dim = _CreateArc(30, 0, 90, 38);
        Assert.That(dim.ComputeParameters(), Is.Not.Null);
        Assert.That(dim.Text, Is.EqualTo("47.12 mm"), "Of the arc, not of the dimension line");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShowsMeasuredValue()
    {
        var dim = _CreateArc(30, 0, 90, 38);
        dim.MeasuredValue = 12.5;
        Assert.That(dim.ComputeParameters(), Is.Not.Null);
        Assert.That(dim.Text, Is.EqualTo("12.50 mm"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TextFormatComesFromDrawing()
    {
        var dim = _CreateArc(30, 0, 90, 38);
        var drawing = new Drawing();
        drawing.Add(dim);
        drawing.DimensionTextFormat = DimensionTextFormat.Classic;
        dim.ComputeParameters();
        Assert.That(dim.Text, Is.EqualTo("47.1"));

        // The own format wins
        dim.TextFormat = DimensionTextFormat.Default;
        dim.ComputeParameters();
        Assert.That(dim.Text, Is.EqualTo("47.12 mm"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CustomTextIsKept()
    {
        var dim = _CreateArc(30, 0, 90, 38);
        dim.AutoText = false;
        dim.Text = "about 47";
        dim.ComputeParameters();
        Assert.That(dim.Text, Is.EqualTo("about 47"));
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Lines

    [Test]
    public void ArcIsConcentric()
    {
        var dim = _CreateArc(30, 0, 90, 38);
        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder));

        Assert.That(recorder.CurvePoints.Select(p => p.Distance(Pnt2d.Origin)), Is.All.EqualTo(38).Within(_Precision));
        Assert.That(recorder.CurvePoints.First().IsEqual(new Pnt2d(38, 0), _Precision));
        Assert.That(recorder.CurvePoints.Last().IsEqual(new Pnt2d(0, 38), _Precision));
        Assert.That(recorder.Groups, Is.EqualTo(new[] { "Begin Dimension", "End" }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExtensionLinesAreRadialAndRunPastTheArc()
    {
        var dim = _CreateArc(30, 0, 90, 38);
        var p = dim.ComputeParameters();
        Assert.That(p.FirstExtensionEnd.IsEqual(new Pnt2d(40, 0), _Precision));
        Assert.That(p.SecondExtensionEnd.IsEqual(new Pnt2d(0, 40), _Precision));

        var recorder = new TestDrawingRenderer();
        dim.Render(recorder);
        Assert.That(recorder.Points.Take(4), Is.EqualTo(new[] { dim.FirstPoint, p.FirstExtensionEnd, dim.SecondPoint, p.SecondExtensionEnd }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExtensionLinesRunPastAnArcInside()
    {
        var p = _CreateArc(30, 0, 90, 20).ComputeParameters();
        Assert.That(p.FirstExtensionEnd.IsEqual(new Pnt2d(18, 0), _Precision));
        Assert.That(p.SecondExtensionEnd.IsEqual(new Pnt2d(0, 18), _Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(30, 90)]
    [TestCase(30, 2)]
    [TestCase(30, 300)]
    [TestCase(0.5, 90)]
    public void ArrowsSitOnTheEndsAtFullSize(double radius, double sweep)
    {
        var dim = _CreateArc(radius, 10, 10 + sweep, radius + 1);
        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder));

        var p = dim.ComputeParameters();
        Assert.That(p.FirstArrow.Location.IsEqual(_At(radius + 1, 10), _Precision));
        Assert.That(p.SecondArrow.Location.IsEqual(_At(radius + 1, 10 + sweep), _Precision));
        foreach (var arrow in new[] { p.FirstArrow, p.SecondArrow })
        {
            var (tip, right, left) = DrawingRenderHelper.GetArrowPoints(arrow);
            Assert.That(new[] { tip, right, left }.All(corner => recorder.Points.Any(point => point.IsEqual(corner, _Precision))));
        }

        // Pointing out of the arc: clockwise at its start, counter-clockwise at its end. The short arcs have
        // them outside, pointing inward.
        var outwards = sweep.ToRad() * (radius + 1) < 9 ? -1 : 1;
        double __Turn(Ax2d arrow) => new Vec2d(Pnt2d.Origin, arrow.Location).Crossed(arrow.Direction.ToVec());
        Assert.That(__Turn(p.FirstArrow) * outwards, Is.LessThan(0));
        Assert.That(__Turn(p.SecondArrow) * outwards, Is.GreaterThan(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ArrowsFollowAFlatArcAcrossItsVertex()
    {
        // The ends are closer to each other than an arrow is long, but the arc reaches far beyond them
        var xAxis = new Vec2d(1, 0);
        var yAxis = new Vec2d(0, 0.052);
        Pnt2d __On(double radius, double degrees) => Pnt2d.Origin
            .Translated(xAxis.Multiplied(radius * Math.Cos(degrees.ToRad())))
            .Translated(yAxis.Multiplied(radius * Math.Sin(degrees.ToRad())));
        var p = new ArcLengthDimension
        {
            CenterPoint = Pnt2d.Origin,
            FirstPoint = __On(30, -45),
            SecondPoint = __On(30, 45),
            Position = __On(38, 0),
            ArcXAxis = xAxis,
            ArcYAxis = yAxis,
        }.ComputeParameters();

        Assert.That(p.FirstArrow.Location.Distance(p.SecondArrow.Location), Is.LessThan(DrawingRenderHelper.GetArrowSize().Length));
        Assert.That(p.FirstArrow.Direction.X, Is.LessThan(-0.9));
        Assert.That(p.SecondArrow.Direction.X, Is.LessThan(-0.9));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ArrowsLieOnTheArc()
    {
        var p = _CreateArc(30, 0, 90, 38).ComputeParameters();
        var length = DrawingRenderHelper.GetArrowSize().Length;
        foreach (var arrow in new[] { p.FirstArrow, p.SecondArrow })
        {
            var back = arrow.Location.Translated(arrow.Direction.ToVec(-length));
            Assert.That(back.Distance(Pnt2d.Origin), Is.EqualTo(38).Within(1e-4));
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EllipticalArcFollowsTheAxes()
    {
        // The arc runs from 0° to 90° of a circle of radius 30, seen as an ellipse
        var xAxis = new Vec2d(1, 0);
        var yAxis = new Vec2d(0.3, 0.4);
        Pnt2d __At(double deg, double r) => Pnt2d.Origin.Translated(xAxis.Multiplied(r * Math.Cos(deg.ToRad())))
                                                        .Translated(yAxis.Multiplied(r * Math.Sin(deg.ToRad())));
        var dim = new ArcLengthDimension
        {
            CenterPoint = Pnt2d.Origin,
            FirstPoint = __At(0, 30),
            SecondPoint = __At(90, 30),
            Position = __At(45, 38),
            ArcXAxis = xAxis,
            ArcYAxis = yAxis
        };

        var p = dim.ComputeParameters();
        Assert.That(p.ArcMiddle.IsEqual(__At(45, 38), _Precision));
        Assert.That(p.FirstArrow.Location.IsEqual(__At(0, 38), _Precision));
        Assert.That(p.SecondArrow.Location.IsEqual(__At(90, 38), _Precision));
        Assert.That(p.SecondExtensionEnd.IsEqual(__At(90, 38).Translated(yAxis.Normalized().Multiplied(2)), _Precision), "2 mm on paper");

        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder));
        Assert.That(recorder.CurvePoints, Is.Not.Empty);
        foreach (var point in recorder.CurvePoints)
        {
            // Back on the circle
            var v = point.Y / 0.4;
            var u = point.X - 0.3 * v;
            Assert.That(Math.Sqrt(u * u + v * v), Is.EqualTo(38).Within(_Precision));
            Assert.That(u, Is.GreaterThan(-_Precision));
            Assert.That(v, Is.GreaterThan(-_Precision));
        }

        // The sense of the axes does not matter
        dim.ArcYAxis = yAxis.Reversed();
        Assert.That(dim.ComputeParameters().ArcMiddle.IsEqual(__At(45, 38), _Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DegenerateArcsDrawNothing()
    {
        var coincident = _CreateArc(30, 0, 90, 38);
        coincident.SecondPoint = coincident.FirstPoint;
        var atCenter = _CreateArc(30, 0, 90, 38);
        atCenter.FirstPoint = Pnt2d.Origin;
        var positionAtCenter = _CreateArc(30, 0, 90, 0);
        var edgeOn = _CreateArc(30, 0, 90, 38);
        edgeOn.ArcXAxis = new Vec2d(1, 0);
        edgeOn.ArcYAxis = new Vec2d(0.5, 0);

        foreach (var dim in new[] { coincident, atCenter, positionAtCenter, edgeOn })
        {
            Assert.That(dim.ComputeParameters(), Is.Null);
            var recorder = new TestDrawingRenderer();
            Assert.That(dim.Render(recorder), Is.False);
            Assert.That(recorder.Points, Is.Empty);
            Assert.DoesNotThrow(() => _ = dim.Extents);
        }
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Text

    [Test]
    [TestCase(90, 0)] // On top, reads left to right
    [TestCase(270, 0)] // At the bottom, still left to right
    [TestCase(180, 90)] // On the left, reads bottom to top
    [TestCase(0, 90)]
    [TestCase(45, -45)]
    [TestCase(225, -45)]
    public void TextIsReadableAndOutsideTheArc(double middleDeg, double textAngleDeg)
    {
        var dim = _CreateArc(30, middleDeg - 45, middleDeg + 45, 38);
        var p = dim.ComputeParameters();
        Assert.That(p.ArcMiddle.IsEqual(_At(38, middleDeg), _Precision));
        Assert.That((-p.TextRotation).ToDeg(), Is.EqualTo(textAngleDeg).Within(1e-4), "Along the tangent");

        // All of the text is beyond the tangent, and centred on the middle
        var outwards = new Vec2d(Pnt2d.Origin, p.ArcMiddle).Normalized();
        var corners = DrawingRenderHelper.GetTextCorners(p.TextOrigin, p.TextRotation, p.TextWidth, p.TextHeight);
        foreach (var corner in corners)
        {
            Assert.That(new Vec2d(p.ArcMiddle, corner).Dot(outwards), Is.GreaterThan(0));
        }
        var along = Dir2d.DX.Rotated(-p.TextRotation).ToVec();
        Assert.That(corners.Sum(corner => new Vec2d(p.ArcMiddle, corner).Dot(along)), Is.EqualTo(0).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ArcSymbolIsDrawnAsLinesBeforeTheValue()
    {
        var dim = _CreateArc(30, 45, 135, 38);
        var recorder = new TestDrawingRenderer();
        dim.Render(recorder);

        var p = dim.ComputeParameters();
        var font = DrawingRenderHelper.GetDefaultFontStyle();
        var symbol = DrawingRenderHelper.GetArcSymbolPoints(p.TextOrigin, p.TextRotation, font);
        Assert.That(symbol.All(point => recorder.Points.Any(drawn => drawn.IsEqual(point, _Precision))));

        // The value follows it, without the glyph
        Assert.That(recorder.Texts, Is.EqualTo(new[] { "47.12 mm" }));
        Assert.That(recorder.TextOrigins.Single().X, Is.GreaterThan(symbol.Max(point => point.X)));
        Assert.That(recorder.TextOrigins.Single().Y, Is.EqualTo(p.TextOrigin.Y).Within(_Precision));

        // It bulges upwards and stands on the height of the digits
        Assert.That(symbol[symbol.Length / 2].Y, Is.GreaterThan(symbol[0].Y));
        Assert.That(symbol.Min(point => point.Y), Is.GreaterThan(p.TextOrigin.Y));
        Assert.That(symbol.Max(point => point.Y), Is.LessThan(p.TextOrigin.Y + font.Size));
    }

    #endregion
}
