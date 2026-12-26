using System;
using System.Collections.Generic;
using System.Linq;
using Macad.Core.Annotations;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Annotations;

[TestFixture]
public class BorderShapeTests
{
    const double _Precision = 1e-9;

    // A Number in the viewport: 10 high, about 7 per character, in a circle of 22
    const double _Height = 10;
    const double _CharacterWidth = 7;
    const double _Size = 22;

    //--------------------------------------------------------------------------------------------------

    static IReadOnlyList<AnnotationStroke> _Strokes(string name, int characters)
    {
        return BorderShape.Find(name).GetStrokes(characters * _CharacterWidth, _Height, _Size);
    }

    //--------------------------------------------------------------------------------------------------

    static (double Width, double Height) _Extent(string name, int characters)
    {
        var outline = BorderShape.Find(name).GetOutline(characters * _CharacterWidth, _Height, _Size);
        return (outline.Max(p => p.X) - outline.Min(p => p.X), outline.Max(p => p.Y) - outline.Min(p => p.Y));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NamesAreStable()
    {
        // Stored in files, must not change after a release
        Assert.That(BorderShape.All.Select(shape => shape.Name), Is.EqualTo(new[] { "Circle", "Square", "Triangle", "Diamond", "Hexagon" }));
        Assert.That(BorderShape.Find("Circle"), Is.SameAs(BorderShape.Circle));
        Assert.That(BorderShape.Find("Star"), Is.Null);
        Assert.That(BorderShape.Find(null), Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CircleIsAFullCircleUntilItStretches()
    {
        var expected = new CircleStroke(new Pnt2d(0, 0), 11);
        Assert.That(_Strokes("Circle", 1), Is.EqualTo(new[] { expected }));
        Assert.That(_Strokes("Circle", 2), Is.EqualTo(new[] { expected }));

        // Two half circles joined by straight lines
        var strokes = _Strokes("Circle", 5);
        Assert.That(strokes.Select(stroke => stroke.GetType()), Is.EqualTo(new[] { typeof(ArcStroke), typeof(LineStroke), typeof(ArcStroke), typeof(LineStroke) }));
        var right = (ArcStroke)strokes[0];
        var left = (ArcStroke)strokes[2];
        Assert.That(right.Radius, Is.EqualTo(11));
        Assert.That(right.EndAngle - right.StartAngle, Is.EqualTo(Math.PI).Within(_Precision));
        Assert.That(right.Center.X, Is.GreaterThan(0));
        Assert.That(left.Center.X, Is.EqualTo(-right.Center.X).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase("Square", 5)]
    [TestCase("Triangle", 4)]
    [TestCase("Diamond", 5)]
    [TestCase("Hexagon", 7)]
    public void OthersAreOneClosedLine(string name, int points)
    {
        foreach (int characters in new[] { 1, 2, 5 })
        {
            var line = (LineStroke)_Strokes(name, characters).Single();
            Assert.That(line.Points.Count, Is.EqualTo(points));
            Assert.That(line.Points[^1].Distance(line.Points[0]), Is.LessThan(_Precision));
        }
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase("Circle", true)]
    [TestCase("Square", true)]
    [TestCase("Hexagon", true)]
    [TestCase("Triangle", false)]
    [TestCase("Diamond", false)]
    public void TwoCharactersFitTheBasicSizeLongerTextGrows(string name, bool keepsHeight)
    {
        var one = _Extent(name, 1);
        var two = _Extent(name, 2);
        var five = _Extent(name, 5);
        Assert.That(two.Width, Is.EqualTo(one.Width).Within(_Precision));
        Assert.That(two.Height, Is.EqualTo(one.Height).Within(_Precision));

        Assert.That(five.Width, Is.GreaterThan(one.Width));
        if (keepsHeight)
        {
            Assert.That(five.Height, Is.EqualTo(one.Height).Within(_Precision), "Only stretched sideways");
        }
        else
        {
            Assert.That(five.Height / five.Width, Is.EqualTo(one.Height / one.Width).Within(_Precision), "Scaled evenly");
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OutlineIsConvexAndSurroundsTheContent([Values("Circle", "Square", "Triangle", "Diamond", "Hexagon")] string name,
                                                      [Values(1, 2, 5)] int characters)
    {
        double halfWidth = characters * _CharacterWidth * 0.5;
        var outline = BorderShape.Find(name).GetOutline(characters * _CharacterWidth, _Height, _Size);
        for (int i = 0; i < outline.Count; i++)
        {
            var start = outline[i];
            var end = outline[(i + 1) % outline.Count];
            var edge = new Vec2d(start, end);
            Assert.That(edge.Magnitude(), Is.GreaterThan(1e-3), "No repeated points");
            Assert.That(edge.Crossed(new Vec2d(end, outline[(i + 2) % outline.Count])), Is.GreaterThan(-1e-6), "Convex, counterclockwise");
            foreach (var corner in new Pnt2d[] { new(-halfWidth, -5), new(halfWidth, -5), new(halfWidth, 5), new(-halfWidth, 5) })
            {
                Assert.That(edge.Crossed(new Vec2d(start, corner)) / edge.Magnitude(), Is.GreaterThan(1), "Leaves a gap around the content");
            }
        }
    }
}
