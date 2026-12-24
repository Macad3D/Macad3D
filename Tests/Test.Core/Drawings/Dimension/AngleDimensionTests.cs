using System;
using System.IO;
using System.Linq;
using Macad.Common;
using Macad.Core.Drawing;
using Macad.Core;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Exchange.Svg;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Drawings.Dimension;

public class AngleDimensionTests
{
    const string _BasePath = @"Drawing\Dimension\Angle";

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        // Without a document, the drawing keeps its default name (no numbered suffix in the SVG ids).
        Context.InitEmpty();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExtentToBottom()
    {
        var dim = new AngleDimension()
        {
            FirstPoint = new Pnt2d(-8, 5),
            SecondPoint = new Pnt2d(10, 10),
            CenterPoint = new Pnt2d(0, 30),
        };

        Drawing drawing = new();
        drawing.Add(dim);

        var svg = SvgDrawingExporter.Export(drawing);
        Assert.That(svg, Is.Not.Null);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "ExtentToBottom.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void ExtentToTop()
    {
        var dim = new AngleDimension()
        {
            FirstPoint = new Pnt2d(-8, -5),
            SecondPoint = new Pnt2d(10, -10),
            CenterPoint = new Pnt2d(0, -30),
        };

        Drawing drawing = new();
        drawing.Add(dim);

        var svg = SvgDrawingExporter.Export(drawing);
        Assert.That(svg, Is.Not.Null);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "ExtentToTop.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ScaleLabeling()
    {
        var dim = new AngleDimension()
        {
            FirstPoint = new Pnt2d(-1, -5),
            SecondPoint = new Pnt2d(1, -10),
            CenterPoint = new Pnt2d(0, -30),
        };

        Drawing drawing = new();
        drawing.Add(dim);

        var svg = SvgDrawingExporter.Export(drawing);
        Assert.That(svg, Is.Not.Null);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "ScaleLabeling.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IsNotToScale()
    {
        var dim = new AngleDimension()
        {
            FirstPoint = new Pnt2d(-8, -5),
            SecondPoint = new Pnt2d(10, -10),
            CenterPoint = new Pnt2d(0, -30),
            IsNotToScale = true
        };

        Drawing drawing = new();
        drawing.Add(dim);

        var svg = SvgDrawingExporter.Export(drawing);
        Assert.That(svg, Is.Not.Null);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "IsNotToScale.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void ReversedCoordinates()
    {
        var dim = new AngleDimension()
        {
            SecondPoint = new Pnt2d(-8, 5),
            FirstPoint = new Pnt2d(10, 10),
            CenterPoint = new Pnt2d(0, 30),
        };

        Drawing drawing = new();
        drawing.Add(dim);

        var svg = SvgDrawingExporter.Export(drawing);
        Assert.That(svg, Is.Not.Null);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "ReversedCoordinates.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Sense()
    {
        var sketch = Sketch.Create();
        SketchBuilder sb = new SketchBuilder(sketch);
        sb.StartPath(-3, 16);
        sb.LineTo(-4, -7.5);
        sb.LineTo(0, -7.5);
        var body = Body.Create(sketch);
        var pipe = Pipe.Create(body);
        Assert.That(pipe.Make(Shape.MakeFlags.None));

        var pipeDrawing = PipeDrawing.Create(pipe.Body);

        Drawing drawing = new()
        {
            DimensionTextFormat = DimensionTextFormat.Classic
        };
        drawing.Add(pipeDrawing);

        var svg = SvgDrawingExporter.Export(drawing);
        Assert.That(svg, Is.Not.Null);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Sense.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TextUsesAngleResolution()
    {
        var previous = UnitSettings.Current;
        try
        {
            Assert.That(_RenderedText(), Is.EqualTo("44.3°"));

            // The scale and display mode never change angles; the text is computed when the drawing is created
            UnitSettings.Current = new UnitSettings(new LengthSettings(LengthUnit.Millimeter, Resolution.Decimal(0.01)),
                                                    new LengthSettings(LengthUnit.Meter, Resolution.Auto),
                                                    1, 87, DisplayMode.Original);
            Assert.That(_RenderedText(), Is.EqualTo("44°"));
        }
        finally
        {
            UnitSettings.Current = previous;
        }

        static string _RenderedText()
        {
            var dim = new AngleDimension()
            {
                FirstPoint = new Pnt2d(-8, 5),
                SecondPoint = new Pnt2d(10, 10),
                CenterPoint = new Pnt2d(0, 30),
            };
            Drawing drawing = new();
            drawing.Add(dim);
            SvgDrawingExporter.Export(drawing);
            return dim.Text;
        }
    }

    //--------------------------------------------------------------------------------------------------

    #region Projected

    // A circle around the origin squashed to half its height: an ellipse with the radii 2 and 1 for each mm
    // of the circle's radius
    static AngleDimension _CreateElliptical(double startDeg, double endDeg, double radius)
    {
        var xAxis = new Vec2d(2, 0);
        var yAxis = new Vec2d(0, 1);
        Pnt2d __At(double deg, double r) => Pnt2d.Origin.Translated(xAxis.Multiplied(r * Math.Cos(deg.ToRad())))
                                                        .Translated(yAxis.Multiplied(r * Math.Sin(deg.ToRad())));
        return new AngleDimension()
        {
            CenterPoint = Pnt2d.Origin,
            FirstPoint = __At(startDeg, 3),
            SecondPoint = __At(endDeg, 3),
            Position = __At((startDeg + endDeg) / 2, radius),
            ArcXAxis = xAxis,
            ArcYAxis = yAxis,
        };
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EllipticalArcFollowsTheProjectedCircle()
    {
        var dim = _CreateElliptical(0, 90, 10);

        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder));
        Assert.That(recorder.CurvePoints, Is.Not.Empty);
        foreach (var point in recorder.CurvePoints)
        {
            // On the ellipse with the radii 20 and 10
            var onEllipse = Math.Pow(point.X / 20, 2) + Math.Pow(point.Y / 10, 2);
            Assert.That(onEllipse, Is.EqualTo(1).Within(1e-6), $"{point.X}, {point.Y} is not on the ellipse");
        }

        // The arc spans the quarter between the arms, short of the arrows
        Assert.That(recorder.CurvePoints.Min(point => point.X), Is.GreaterThan(0).And.LessThan(5));
        Assert.That(recorder.CurvePoints.Min(point => point.Y), Is.GreaterThan(0).And.LessThan(5));

        // The extension lines reach 2 mm past the arc, along the arms
        var p = dim.ComputeParameters();
        Assert.That(dim.FirstPoint.Translated(p.FirstExtensionVector).IsEqual(new Pnt2d(22, 0), 1e-6));
        Assert.That(dim.SecondPoint.Translated(p.SecondExtensionVector).IsEqual(new Pnt2d(0, 12), 1e-6));
        Assert.That(p.ArcMiddle.IsEqual(new Pnt2d(20 * Math.Cos(Math.PI / 4), 10 * Math.Sin(Math.PI / 4)), 1e-6));

        // The angle of the circle, not of the ellipse
        Assert.That(dim.Text, Is.EqualTo("90.0°"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CircularArcHasNoArcAxes()
    {
        var dim = new AngleDimension()
        {
            CenterPoint = Pnt2d.Origin,
            FirstPoint = new Pnt2d(3, 0),
            SecondPoint = new Pnt2d(0, 3),
            Position = new Pnt2d(7, 7),
        };

        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder));
        foreach (var point in recorder.CurvePoints)
        {
            Assert.That(point.Distance(Pnt2d.Origin), Is.EqualTo(Math.Sqrt(98)).Within(1e-6));
        }
        Assert.That(dim.ComputeParameters().ArcMiddle.IsEqual(new Pnt2d(7, 7), 1e-6));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MeasuredValueAndSuffixAreShown()
    {
        var dim = _CreateElliptical(0, 90, 10);
        dim.MeasuredValue = 42;
        dim.ValueSuffix = " skew";
        dim.ComputeParameters();
        Assert.That(dim.Text, Is.EqualTo("42.0° skew"));

        // Not without automatic text
        dim.AutoText = false;
        dim.Text = "Free";
        dim.ComputeParameters();
        Assert.That(dim.Text, Is.EqualTo("Free"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReflexDrawsTheOuterArc()
    {
        var dim = new AngleDimension()
        {
            CenterPoint = Pnt2d.Origin,
            FirstPoint = new Pnt2d(3, 0),
            SecondPoint = new Pnt2d(0, 3),
            Position = new Pnt2d(-10, 0),
            Reflex = true
        };

        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder));
        Assert.That(dim.Text, Is.EqualTo("270.0°"));
        Assert.That(recorder.CurvePoints.Any(point => point.IsEqual(new Pnt2d(-10, 0), 0.1)));
        Assert.That(recorder.CurvePoints.Any(point => point.IsEqual(new Pnt2d(0, -10), 0.1)));
        Assert.That(recorder.CurvePoints.Any(point => point.IsEqual(new Pnt2d(7.07, 7.07), 0.5)), Is.False);
        Assert.That(dim.ComputeParameters().ArcMiddle.IsEqual(new Pnt2d(-7.0711, -7.0711), 1e-3));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void InsideArrowsEndOnTheSkewedArc([Values(0, 40, 115, 200, 310)] double start, [Values(60, 90, 150, 240)] double sweep,
                                              [Values(0.3, -0.8)] double skew, [Values(1, -1)] int sense)
    {
        const double radius = 20;
        var xAxis = new Vec2d(1, 0.2);
        var yAxis = new Vec2d(skew, 0.5 * sense);
        Pnt2d __At(double deg, double r) => Pnt2d.Origin.Translated(xAxis.Multiplied(r * Math.Cos(deg.ToRad())))
                                                        .Translated(yAxis.Multiplied(r * Math.Sin(deg.ToRad())));
        var dim = new AngleDimension()
        {
            CenterPoint = Pnt2d.Origin,
            FirstPoint = __At(start, 5),
            SecondPoint = __At(start + sweep, 5),
            Position = __At(start + sweep / 2, radius),
            ArcXAxis = xAxis,
            ArcYAxis = yAxis,
            Reflex = sweep > 180,
            AutoText = false,
            Text = "1"
        };

        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder));
        Assert.That(recorder.Paths, Has.Count.EqualTo(2), "Arrows");
        foreach (var end in new[] { __At(start, radius), __At(start + sweep, radius) })
        {
            // The tip on the end of the arc, and the arc drawn up to the middle of the back
            var arrow = recorder.Paths.MinBy(path => path[0].Distance(end));
            Assert.That(arrow[0].Distance(end), Is.LessThan(1e-6), "Tip");
            var back = arrow[1].Lerped(arrow[2], 0.5);
            Assert.That(recorder.CurvePoints.Min(point => point.Distance(back)), Is.LessThan(1e-6), "Back");
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void HalfCircleIsOnTheSideOfThePosition([Values] bool swapped, [Values] bool otherSide, [Values] bool elliptical, [Values] bool reflex)
    {
        var xAxis = elliptical ? new Vec2d(1, 0.2) : new Vec2d(1, 0);
        var yAxis = elliptical ? new Vec2d(0.3, 0.5) : new Vec2d(0, 1);
        Pnt2d __At(double deg, double r) => new Pnt2d(7, -3).Translated(xAxis.Multiplied(r * Math.Cos(deg.ToRad())))
                                                            .Translated(yAxis.Multiplied(r * Math.Sin(deg.ToRad())));
        for (int deg = 0; deg < 360; deg += 5)
        {
            foreach (var offset in new[] { 90, 15, 170 })
            {
                var positionDeg = deg + (otherSide ? -offset : offset);
                var dim = new AngleDimension()
                {
                    CenterPoint = new Pnt2d(7, -3),
                    FirstPoint = __At(swapped ? deg + 180 : deg, 12.3),
                    SecondPoint = __At(swapped ? deg : deg + 180, 4.7),
                    Position = __At(positionDeg, 20),
                    ArcXAxis = elliptical ? xAxis : null,
                    ArcYAxis = elliptical ? yAxis : null,
                    Reflex = reflex
                };
                var middle = dim.ComputeParameters().ArcMiddle;
                Assert.That(middle.Distance(__At(deg + (otherSide ? -90 : 90), 20)), Is.LessThan(1e-4), $"Arm at {deg}°, position at {positionDeg}°");
                Assert.That(dim.Text, Is.EqualTo("180.0°"));
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    static object[] _DegenerateCases =
    {
        new object[] { "Same points", new Pnt2d(3, 0), new Pnt2d(3, 0), new Pnt2d(5, 5) },
        new object[] { "Zero angle", new Pnt2d(3, 0), new Pnt2d(6, 0), new Pnt2d(5, 0) },
        new object[] { "Arm at the centre", Pnt2d.Origin, new Pnt2d(0, 3), new Pnt2d(5, 5) },
        new object[] { "Position at the centre", new Pnt2d(3, 0), new Pnt2d(0, 3), Pnt2d.Origin },
    };

    [Test]
    [TestCaseSource(nameof(_DegenerateCases))]
    public void DegenerateAngleDrawsNothing(string name, Pnt2d first, Pnt2d second, Pnt2d position)
    {
        var dim = new AngleDimension()
        {
            CenterPoint = Pnt2d.Origin,
            FirstPoint = first,
            SecondPoint = second,
            Position = position,
        };

        Assert.That(dim.ComputeParameters(), Is.Null);
        Assert.That(dim.ComputeParameters(), Is.Null, "Also when asked again");
        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder), Is.False);
        Assert.That(recorder.Points, Is.Empty);
    }

    #endregion
}
