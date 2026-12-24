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
public class RadialDimensionTests
{
    const double _Precision = 1e-6;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitEmpty();
    }

    //--------------------------------------------------------------------------------------------------

    static void _AssertContainsPoint(TestDrawingRenderer recorder, Pnt2d point, string message)
    {
        Assert.That(recorder.Points.Any(p => p.IsEqual(point, _Precision)), message + $": {point}");
    }

    //--------------------------------------------------------------------------------------------------

    static void _AssertArrowDrawn(TestDrawingRenderer recorder, Pnt2d tip, Dir2d direction)
    {
        // Full size, whatever the size of the circle
        var (_, right, left) = DrawingRenderHelper.GetArrowPoints(new Ax2d(tip, direction));
        _AssertContainsPoint(recorder, tip, "Arrow tip");
        _AssertContainsPoint(recorder, right, "Arrow corner");
        _AssertContainsPoint(recorder, left, "Arrow corner");
    }

    //--------------------------------------------------------------------------------------------------

    #region Radius

    [Test]
    public void RadiusTextHasPrefix()
    {
        var dim = new RadiusDimension
        {
            CenterPoint = new Pnt2d(0, 0),
            CurvePoint = new Pnt2d(10, 0),
            Position = new Pnt2d(20, 0)
        };

        Assert.That(dim.ComputeParameters(), Is.Not.Null);
        Assert.That(dim.Text, Is.EqualTo("R10.00 mm"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusShowsMeasuredValue()
    {
        // A circle seen at an angle: the drawn radius is shorter than the true one
        var dim = new RadiusDimension
        {
            CenterPoint = new Pnt2d(0, 0),
            CurvePoint = new Pnt2d(3, 4),
            Position = new Pnt2d(6, 8),
            MeasuredValue = 12.5
        };

        Assert.That(dim.ComputeParameters(), Is.Not.Null);
        Assert.That(dim.Text, Is.EqualTo("R12.50 mm"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusTextFormatComesFromDrawing()
    {
        var dim = new RadiusDimension
        {
            CenterPoint = new Pnt2d(0, 0),
            CurvePoint = new Pnt2d(10, 0),
            Position = new Pnt2d(20, 0)
        };
        var drawing = new Drawing();
        drawing.Add(dim);

        drawing.DimensionTextFormat = DimensionTextFormat.Classic;
        Assert.That(dim.ComputeParameters(), Is.Not.Null);
        Assert.That(dim.Text, Is.EqualTo("R10.0"));

        // The own format wins
        dim.TextFormat = DimensionTextFormat.Default;
        Assert.That(dim.ComputeParameters(), Is.Not.Null);
        Assert.That(dim.Text, Is.EqualTo("R10.00 mm"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusCustomTextIsKept()
    {
        var dim = new RadiusDimension
        {
            CenterPoint = new Pnt2d(0, 0),
            CurvePoint = new Pnt2d(10, 0),
            Position = new Pnt2d(20, 0),
            AutoText = false,
            Text = "R1/2\""
        };

        Assert.That(dim.ComputeParameters(), Is.Not.Null);
        Assert.That(dim.Text, Is.EqualTo("R1/2\""));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(10.0)]
    [TestCase(0.5)]
    public void RadiusArrowSitsOnTheCurveAtFullSize(double radius)
    {
        var direction = new Dir2d(1, 1);
        var curve = Pnt2d.Origin.Translated(direction.ToVec(radius));
        var dim = new RadiusDimension
        {
            CenterPoint = Pnt2d.Origin,
            CurvePoint = curve,
            Position = Pnt2d.Origin.Translated(direction.ToVec(radius + 10))
        };

        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder));

        // Pointing from the centre outwards
        _AssertArrowDrawn(recorder, curve, direction);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusLineRunsFromTheCentreToTheTextOutside()
    {
        var dim = new RadiusDimension
        {
            CenterPoint = new Pnt2d(0, 0),
            CurvePoint = new Pnt2d(10, 0),
            Position = new Pnt2d(30, 0)
        };

        var p = dim.ComputeParameters();
        Assert.That(p, Is.Not.Null);
        Assert.That(p.LineStart.IsEqual(new Pnt2d(0, 0), _Precision));
        Assert.That(p.LineEnd.Y, Is.EqualTo(0).Within(_Precision));

        // The text sits above the line, centred on the position, and the line reaches under all of it
        Assert.That(p.TextRotation, Is.EqualTo(0).Within(_Precision));
        Assert.That(p.TextOrigin.X + p.TextWidth / 2, Is.EqualTo(30).Within(_Precision));
        Assert.That(p.TextOrigin.Y, Is.GreaterThan(0));
        Assert.That(p.LineEnd.X, Is.GreaterThanOrEqualTo(p.TextOrigin.X + p.TextWidth - _Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusLineReachesTheCurveWithTextInside()
    {
        var dim = new RadiusDimension
        {
            CenterPoint = new Pnt2d(0, 0),
            CurvePoint = new Pnt2d(0, 50),
            Position = new Pnt2d(0, 25)
        };

        var p = dim.ComputeParameters();
        Assert.That(p, Is.Not.Null);
        Assert.That(p.LineStart.IsEqual(new Pnt2d(0, 0), _Precision));
        Assert.That(p.LineEnd.IsEqual(new Pnt2d(0, 50), _Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusTextReadsLeftToRight()
    {
        var dim = new RadiusDimension
        {
            CenterPoint = new Pnt2d(0, 0),
            CurvePoint = new Pnt2d(-10, 0),
            Position = new Pnt2d(-20, 0)
        };

        var p = dim.ComputeParameters();
        Assert.That(p, Is.Not.Null);
        Assert.That(p.TextRotation, Is.EqualTo(0).Within(_Precision));
        Assert.That(p.TextOrigin.X, Is.EqualTo(-20 - p.TextWidth / 2).Within(_Precision));
        Assert.That(p.TextOrigin.Y, Is.GreaterThan(0), "Above the line");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusPositionOffTheLineIsProjectedOntoIt()
    {
        var dim = new RadiusDimension
        {
            CenterPoint = new Pnt2d(0, 0),
            CurvePoint = new Pnt2d(10, 0),
            Position = new Pnt2d(30, 7)
        };

        var p = dim.ComputeParameters();
        Assert.That(p, Is.Not.Null);
        Assert.That(p.TextOrigin.X + p.TextWidth / 2, Is.EqualTo(30).Within(_Precision));
        Assert.That(p.LineEnd.Y, Is.EqualTo(0).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusAtTheCentreDrawsNothing()
    {
        var dim = new RadiusDimension
        {
            CenterPoint = new Pnt2d(5, 5),
            CurvePoint = new Pnt2d(5, 5),
            Position = new Pnt2d(20, 0)
        };

        Assert.That(dim.ComputeParameters(), Is.Null);
        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder), Is.False);
        Assert.That(recorder.Points, Is.Empty);
        Assert.DoesNotThrow(() => _ = dim.Extents);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusChangedPositionMovesTheText()
    {
        var dim = new RadiusDimension
        {
            CenterPoint = new Pnt2d(0, 0),
            CurvePoint = new Pnt2d(10, 0),
            Position = new Pnt2d(30, 0)
        };
        var before = dim.Extents.MinMax().maxX;

        dim.Position = new Pnt2d(60, 0);
        var p = dim.ComputeParameters();
        Assert.That(p.TextOrigin.X + p.TextWidth / 2, Is.EqualTo(60).Within(_Precision));
        Assert.That(dim.Extents.MinMax().maxX, Is.EqualTo(before + 30).Within(_Precision));
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Diameter

    [Test]
    public void DiameterTextHasPrefix()
    {
        var dim = new DiameterDimension
        {
            FirstPoint = new Pnt2d(10, 0),
            SecondPoint = new Pnt2d(-10, 0),
            Position = new Pnt2d(20, 0)
        };

        Assert.That(dim.ComputeParameters(), Is.Not.Null);
        Assert.That(dim.Text, Is.EqualTo("Ø20.00 mm"));
        Assert.That(dim.CenterPoint.IsEqual(Pnt2d.Origin, _Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DiameterShowsMeasuredValue()
    {
        var dim = new DiameterDimension
        {
            FirstPoint = new Pnt2d(3, 4),
            SecondPoint = new Pnt2d(-3, -4),
            Position = new Pnt2d(6, 8),
            MeasuredValue = 25
        };

        Assert.That(dim.ComputeParameters(), Is.Not.Null);
        Assert.That(dim.Text, Is.EqualTo("Ø25.00 mm"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(10.0)]
    [TestCase(0.5)]
    public void DiameterArrowsSitOnBothSidesAtFullSize(double radius)
    {
        var direction = new Dir2d(2, 1);
        var first = Pnt2d.Origin.Translated(direction.ToVec(radius));
        var second = Pnt2d.Origin.Translated(direction.ToVec(-radius));
        var dim = new DiameterDimension
        {
            FirstPoint = first,
            SecondPoint = second,
            Position = Pnt2d.Origin.Translated(direction.ToVec(radius + 10))
        };

        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder));

        // Pointing outwards, onto the curve; on a small circle from outside, inwards
        var isOutside = radius < 1;
        _AssertArrowDrawn(recorder, first, isOutside ? direction.Reversed() : direction);
        _AssertArrowDrawn(recorder, second, isOutside ? direction : direction.Reversed());
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DiameterLineRunsAcrossTheCircleToTheText()
    {
        var dim = new DiameterDimension
        {
            FirstPoint = new Pnt2d(10, 0),
            SecondPoint = new Pnt2d(-10, 0),
            Position = new Pnt2d(30, 0)
        };

        var p = dim.ComputeParameters();
        Assert.That(p, Is.Not.Null);
        Assert.That(p.LineStart.IsEqual(new Pnt2d(-10, 0), _Precision));
        Assert.That(p.LineEnd.X, Is.GreaterThanOrEqualTo(p.TextOrigin.X + p.TextWidth - _Precision));
        Assert.That(p.LineEnd.Y, Is.EqualTo(0).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DiameterWithTextInsideEndsOnTheCurve()
    {
        var dim = new DiameterDimension
        {
            FirstPoint = new Pnt2d(0, 50),
            SecondPoint = new Pnt2d(0, -50),
            Position = new Pnt2d(0, 0)
        };

        var p = dim.ComputeParameters();
        Assert.That(p, Is.Not.Null);
        Assert.That(p.LineStart.IsEqual(new Pnt2d(0, -50), _Precision));
        Assert.That(p.LineEnd.IsEqual(new Pnt2d(0, 50), _Precision));

        // Vertical text reads bottom to top
        Assert.That(p.TextRotation, Is.EqualTo(-Math.PI / 2).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DiameterOfCoincidentPointsDrawsNothing()
    {
        var dim = new DiameterDimension
        {
            FirstPoint = new Pnt2d(5, 5),
            SecondPoint = new Pnt2d(5, 5),
            Position = new Pnt2d(20, 0)
        };

        Assert.That(dim.ComputeParameters(), Is.Null);
        Assert.That(dim.Render(new TestDrawingRenderer()), Is.False);
    }

    #endregion
}
