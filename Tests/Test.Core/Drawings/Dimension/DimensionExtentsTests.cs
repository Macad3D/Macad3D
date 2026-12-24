using System;
using System.Collections.Generic;
using System.Linq;
using Macad.Common;
using Macad.Core;
using Macad.Core.Drawing;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Drawings.Dimension;

[TestFixture]
public class DimensionExtentsTests
{
    [SetUp]
    public void SetUp()
    {
        Context.InitEmpty();
    }

    //--------------------------------------------------------------------------------------------------

    static IEnumerable<double> _Rotations => new[] { 0.0, 30.0, 90.0, 135.0, 200.0, 290.0 };

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCaseSource(nameof(_Rotations))]
    public void LengthDimensionCoversWhatItDraws(double rotationDeg)
    {
        var rotation = rotationDeg.ToRad();
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(-10, 0).Rotated(Pnt2d.Origin, rotation),
            SecondPoint = new Pnt2d(10, 0).Rotated(Pnt2d.Origin, rotation),
            Position = new Pnt2d(0, 3).Rotated(Pnt2d.Origin, rotation),
            AutoText = false,
            Text = "Long label 12345"
        };

        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder));
        Assert.That(recorder.Points.Count, Is.GreaterThan(10));
        var extents = dim.Extents;
        foreach (var point in recorder.Points)
        {
            _AssertContains(extents, point);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCaseSource(nameof(_Rotations))]
    public void ObliqueLengthDimensionCoversWhatItDraws(double rotationDeg)
    {
        var rotation = rotationDeg.ToRad();
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(-10, 0).Rotated(Pnt2d.Origin, rotation),
            SecondPoint = new Pnt2d(10, 0).Rotated(Pnt2d.Origin, rotation),
            Position = new Pnt2d(0, 8).Rotated(Pnt2d.Origin, rotation),
            ExtensionDirection = new Dir2d(2, 1).Rotated(rotation),
            AutoText = false,
            Text = "Long label 12345"
        };

        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder));
        var extents = dim.Extents;
        foreach (var point in recorder.Points)
        {
            _AssertContains(extents, point);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LengthDimensionCoversHorizontalText()
    {
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(-10, 0),
            SecondPoint = new Pnt2d(10, 0),
            Position = new Pnt2d(0, 3),
            AutoText = false,
            Text = "Long label 12345"
        };

        Assert.That(dim.ComputeParameters(out var p));
        var recorder = new TestDrawingRenderer();
        dim.Render(recorder);
        var origin = recorder.TextOrigins.Single();

        // Reads left to right, stands above its baseline
        _AssertContains(dim.Extents, origin.Translated(new Vec2d(p.TextWidth, p.TextHeight)));
        _AssertContains(dim.Extents, origin.Translated(new Vec2d(0, p.TextHeight)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LengthDimensionCoversVerticalText()
    {
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(0, -10),
            SecondPoint = new Pnt2d(0, 10),
            Position = new Pnt2d(-3, 0),
            AutoText = false,
            Text = "Long label 12345"
        };

        Assert.That(dim.ComputeParameters(out var p));
        var recorder = new TestDrawingRenderer();
        dim.Render(recorder);
        var origin = recorder.TextOrigins.Single();

        // Reads bottom to top, stands left of its baseline
        _AssertContains(dim.Extents, origin.Translated(new Vec2d(-p.TextHeight, p.TextWidth)));
        _AssertContains(dim.Extents, origin.Translated(new Vec2d(-p.TextHeight, 0)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCaseSource(nameof(_Rotations))]
    public void AngleDimensionCoversWhatItDraws(double rotationDeg)
    {
        var rotation = rotationDeg.ToRad();
        var dim = new AngleDimension()
        {
            CenterPoint = Pnt2d.Origin,
            FirstPoint = new Pnt2d(10, 0).Rotated(Pnt2d.Origin, rotation),
            SecondPoint = new Pnt2d(-10, 1).Rotated(Pnt2d.Origin, rotation),
            Position = new Pnt2d(0, 20).Rotated(Pnt2d.Origin, rotation),
        };

        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder));
        Assert.That(recorder.Points.Count, Is.GreaterThan(10));
        var extents = dim.Extents;
        foreach (var point in recorder.Points)
        {
            _AssertContains(extents, point);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCaseSource(nameof(_Rotations))]
    public void AngleDimensionCoversArcBulge(double rotationDeg)
    {
        // The arc runs from 0° to 120° with radius 60, so it bulges out to 60 in Y at 90°, away from
        // the text in its middle at 60°
        var rotation = rotationDeg.ToRad();
        var dim = new AngleDimension()
        {
            CenterPoint = Pnt2d.Origin,
            FirstPoint = new Pnt2d(10, 0).Rotated(Pnt2d.Origin, rotation),
            SecondPoint = new Pnt2d(10, 0).Rotated(Pnt2d.Origin, 120.0.ToRad() + rotation),
            Position = new Pnt2d(60, 0).Rotated(Pnt2d.Origin, 60.0.ToRad() + rotation),
        };

        _AssertContains(dim.Extents, new Pnt2d(0, 60).Rotated(Pnt2d.Origin, rotation));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCaseSource(nameof(_Rotations))]
    public void EllipticalAngleDimensionCoversWhatItDraws(double rotationDeg)
    {
        // A projected circle, squashed and turned; the arc runs from 0° to 150° of the circle, bulging out
        var rotation = rotationDeg.ToRad();
        var xAxis = new Vec2d(1, 0).Rotated(rotation);
        var yAxis = new Vec2d(0.3, 0.4).Rotated(rotation);
        Pnt2d __At(double deg, double r) => Pnt2d.Origin.Translated(xAxis.Multiplied(r * Math.Cos(deg.ToRad())))
                                                        .Translated(yAxis.Multiplied(r * Math.Sin(deg.ToRad())));
        var dim = new AngleDimension()
        {
            CenterPoint = Pnt2d.Origin,
            FirstPoint = __At(0, 10),
            SecondPoint = __At(150, 10),
            Position = __At(75, 40),
            ArcXAxis = xAxis,
            ArcYAxis = yAxis,
            AutoText = false,
            Text = "Long label 12345"
        };

        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder));
        Assert.That(recorder.CurvePoints, Is.Not.Empty);
        var extents = dim.Extents;
        foreach (var point in recorder.Points)
        {
            _AssertContains(extents, point);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCaseSource(nameof(_Rotations))]
    public void RadiusDimensionCoversWhatItDraws(double rotationDeg)
    {
        var rotation = rotationDeg.ToRad();
        foreach (var position in new[] { new Pnt2d(30, 2), new Pnt2d(3, -1), new Pnt2d(-12, 0) })
        {
            var dim = new RadiusDimension()
            {
                CenterPoint = new Pnt2d(5, 5),
                CurvePoint = new Pnt2d(15, 5).Rotated(new Pnt2d(5, 5), rotation),
                Position = position.Translated(new Vec2d(5, 5)).Rotated(new Pnt2d(5, 5), rotation),
                AutoText = false,
                Text = "Long label 12345"
            };

            _AssertCoversWhatItDraws(dim);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCaseSource(nameof(_Rotations))]
    public void DiameterDimensionCoversWhatItDraws(double rotationDeg)
    {
        var rotation = rotationDeg.ToRad();
        foreach (var position in new[] { new Pnt2d(30, 2), new Pnt2d(3, -1), new Pnt2d(-25, 0) })
        {
            // Points of a projected circle need not be square to anything
            var dim = new DiameterDimension()
            {
                FirstPoint = new Pnt2d(8, 3).Rotated(Pnt2d.Origin, rotation),
                SecondPoint = new Pnt2d(-8, -3).Rotated(Pnt2d.Origin, rotation),
                Position = position.Rotated(Pnt2d.Origin, rotation),
                AutoText = false,
                Text = "Long label 12345"
            };

            _AssertCoversWhatItDraws(dim);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SmallRadiusDimensionCoversItsArrow()
    {
        // The arrow keeps its full size and reaches past the centre
        var dim = new RadiusDimension()
        {
            CenterPoint = new Pnt2d(0, 0),
            CurvePoint = new Pnt2d(0.5, 0),
            Position = new Pnt2d(0.2, 0),
            AutoText = false,
            Text = "R"
        };

        _AssertCoversWhatItDraws(dim);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCaseSource(nameof(_Rotations))]
    public void ArcLengthDimensionCoversWhatItDraws(double rotationDeg)
    {
        // As circle and as ellipse, short, bulging out and nearly closed; dimension arc outside and inside
        var rotation = rotationDeg.ToRad();
        foreach (var yAxis in new[] { new Vec2d(0, 1), new Vec2d(0.3, 0.4), new Vec2d(0.3, -0.4) })
        foreach (var sweep in new[] { 5.0, 150.0, 330.0 })
        foreach (var radius in new[] { 20.0, 40.0 })
        {
            var x = new Vec2d(1, 0).Rotated(rotation);
            var y = yAxis.Rotated(rotation);
            Pnt2d __At(double deg, double r) => new Pnt2d(5, 5).Translated(x.Multiplied(r * Math.Cos(deg.ToRad())))
                                                               .Translated(y.Multiplied(r * Math.Sin(deg.ToRad())));
            var dim = new ArcLengthDimension()
            {
                CenterPoint = new Pnt2d(5, 5),
                FirstPoint = __At(0, 30),
                SecondPoint = __At(sweep, 30),
                Position = __At(sweep / 2, radius),
                ArcXAxis = x,
                ArcYAxis = y,
                AutoText = false,
                Text = "Long label 12345"
            };

            _AssertCoversWhatItDraws(dim);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCaseSource(nameof(_Rotations))]
    public void LeaderCoversWhatItDraws(double rotationDeg)
    {
        foreach (var arcSymbol in new[] { false, true })
        foreach (var length in new[] { 0.5, 20.0 })
        {
            var leader = new Leader()
            {
                TipPoint = new Pnt2d(5, 5),
                Position = new Pnt2d(5 + length, 5).Rotated(new Pnt2d(5, 5), rotationDeg.ToRad()),
                ArcSymbol = arcSymbol,
                Text = "Long label 12345"
            };

            _AssertCoversWhatItDraws(leader);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ChangedPositionMovesTheExtentsOfALeader()
    {
        var leader = new Leader() { TipPoint = new Pnt2d(0, 0), Position = new Pnt2d(10, 10), Text = "Label" };
        var before = leader.Extents.MinMax().maxX;
        leader.Position = new Pnt2d(30, 10);
        Assert.That(leader.Extents.MinMax().maxX, Is.EqualTo(before + 20).Within(1e-6));
    }

    //--------------------------------------------------------------------------------------------------

    static void _AssertCoversWhatItDraws(DrawingElement dim)
    {
        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder));
        Assert.That(recorder.Points.Count, Is.GreaterThan(5));
        var extents = dim.Extents;
        foreach (var point in recorder.Points.Concat(recorder.TextCorners))
        {
            _AssertContains(extents, point);
        }
    }

    //--------------------------------------------------------------------------------------------------

    static void _AssertContains(Bnd_Box2d box, Pnt2d point)
    {
        Assert.That(box.IsVoid(), Is.False);
        var (minX, minY, maxX, maxY) = box.MinMax();
        const double tol = 1e-6;
        Assert.That(point.X, Is.InRange(minX - tol, maxX + tol), $"X of {point}");
        Assert.That(point.Y, Is.InRange(minY - tol, maxY + tol), $"Y of {point}");
    }
}
