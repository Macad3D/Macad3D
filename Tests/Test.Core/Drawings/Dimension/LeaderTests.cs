using System.Linq;
using Macad.Core;
using Macad.Core.Drawing;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Drawings.Dimension;

[TestFixture]
public class LeaderTests
{
    const double _Precision = 1e-6;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitEmpty();
    }

    //--------------------------------------------------------------------------------------------------

    static Leader _CreateLeader(Pnt2d tip, Pnt2d knee)
    {
        return new Leader
        {
            TipPoint = tip,
            Position = knee,
            MeasuredValue = 125.66
        };
    }

    //--------------------------------------------------------------------------------------------------

    static bool _HasArcSymbol(TestDrawingRenderer recorder, Leader.Parameters p)
    {
        var symbol = DrawingRenderHelper.GetArcSymbolPoints(p.TextOrigin, p.TextRotation, DrawingRenderHelper.GetDefaultFontStyle());
        return symbol.All(point => recorder.Points.Any(drawn => drawn.IsEqual(point, _Precision)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShowsMeasuredValue()
    {
        var leader = _CreateLeader(new Pnt2d(0, 0), new Pnt2d(10, 10));
        leader.ComputeParameters();
        Assert.That(leader.Text, Is.EqualTo("125.66 mm"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TextFormatComesFromDrawing()
    {
        var leader = _CreateLeader(new Pnt2d(0, 0), new Pnt2d(10, 10));
        var drawing = new Drawing();
        drawing.Add(leader);
        drawing.DimensionTextFormat = DimensionTextFormat.Classic;
        leader.ComputeParameters();
        Assert.That(leader.Text, Is.EqualTo("125.7"));

        leader.TextFormat = DimensionTextFormat.Default;
        leader.ComputeParameters();
        Assert.That(leader.Text, Is.EqualTo("125.66 mm"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WithoutAValueTheTextIsKept()
    {
        // A leader has no drawn length of its own to show
        var leader = _CreateLeader(new Pnt2d(0, 0), new Pnt2d(10, 10));
        leader.MeasuredValue = null;
        leader.Text = "Weld here";
        Assert.That(leader.ComputeParameters(), Is.Not.Null);
        Assert.That(leader.Text, Is.EqualTo("Weld here"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(10, 10, 1)]
    [TestCase(10, -10, 1)]
    [TestCase(-10, 10, -1)]
    [TestCase(-10, 0, -1)]
    [TestCase(0, 10, 1)]
    public void ShoulderIsHorizontalAndLeadsAway(double kneeX, double kneeY, int side)
    {
        var tip = new Pnt2d(3, 4);
        var knee = tip.Translated(new Vec2d(kneeX, kneeY));
        var leader = _CreateLeader(tip, knee);
        var p = leader.ComputeParameters();

        Assert.That(p.ShoulderEnd.Y, Is.EqualTo(knee.Y).Within(_Precision));
        Assert.That((p.ShoulderEnd.X - knee.X) * side, Is.GreaterThan(p.TextWidth));

        // The value stands on the shoulder and reads left to right
        Assert.That(p.TextRotation, Is.Zero);
        Assert.That(p.TextOrigin.Y, Is.GreaterThan(knee.Y));
        Assert.That(p.TextOrigin.X, Is.GreaterThan(System.Math.Min(knee.X, p.ShoulderEnd.X)));
        Assert.That(p.TextOrigin.X + p.TextWidth, Is.LessThan(System.Math.Max(knee.X, p.ShoulderEnd.X)));

        var recorder = new TestDrawingRenderer();
        Assert.That(leader.Render(recorder));
        Assert.That(recorder.Points.Take(4), Is.EqualTo(new[] { tip, knee, knee, p.ShoulderEnd }));
        Assert.That(recorder.Groups, Is.EqualTo(new[] { "Begin Dimension", "End" }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(10.0)]
    [TestCase(0.5)]
    public void ArrowPointsAtTheTipAtFullSize(double length)
    {
        var direction = new Dir2d(1, 1);
        var tip = new Pnt2d(3, 4);
        var leader = _CreateLeader(tip, tip.Translated(direction.ToVec(length)));
        var recorder = new TestDrawingRenderer();
        Assert.That(leader.Render(recorder));

        var corners = DrawingRenderHelper.GetArrowPoints(new Ax2d(tip, direction.Reversed()));
        foreach (var corner in new[] { corners.Tip, corners.Right, corners.Left })
        {
            Assert.That(recorder.Points.Any(point => point.IsEqual(corner, _Precision)));
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ArcSymbolIsOptional()
    {
        var leader = _CreateLeader(new Pnt2d(0, 0), new Pnt2d(10, 10));
        var recorder = new TestDrawingRenderer();
        leader.Render(recorder);
        var plain = leader.ComputeParameters();
        Assert.That(_HasArcSymbol(recorder, plain), Is.False);
        Assert.That(recorder.TextOrigins.Single().IsEqual(plain.TextOrigin, _Precision));

        leader.ArcSymbol = true;
        recorder = new TestDrawingRenderer();
        leader.Render(recorder);
        var withSymbol = leader.ComputeParameters();
        Assert.That(_HasArcSymbol(recorder, withSymbol));
        Assert.That(recorder.Texts, Is.EqualTo(new[] { "125.66 mm" }), "Drawn as lines, not as a glyph");
        Assert.That(recorder.TextOrigins.Single().X, Is.GreaterThan(withSymbol.TextOrigin.X));
        Assert.That(withSymbol.ShoulderEnd.X, Is.GreaterThan(plain.ShoulderEnd.X), "The shoulder reaches under the symbol");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void KneeAtTheTipDrawsNothing()
    {
        var leader = _CreateLeader(new Pnt2d(5, 5), new Pnt2d(5, 5));
        Assert.That(leader.ComputeParameters(), Is.Null);
        var recorder = new TestDrawingRenderer();
        Assert.That(leader.Render(recorder), Is.False);
        Assert.That(recorder.Points, Is.Empty);
        Assert.DoesNotThrow(() => _ = leader.Extents);
    }
}
