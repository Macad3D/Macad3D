using Macad.Core.Shapes;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Modeling.Sketch;

[TestFixture]
public class SketchConvertTests
{
    [Test]
    public void ConvertToLine()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        int p1 = sketch.AddPoint(new Pnt2d(0, 0));
        int p2 = sketch.AddPoint(new Pnt2d(5, 3));
        int pr = sketch.AddPoint(new Pnt2d(2, 3));
        var s1 = new SketchSegmentArc(p1, p2, pr);
        sketch.AddSegment(s1);

        Assert.That(SketchUtils.CanConvertSegment(sketch, s1, typeof(SketchSegmentLine)), Is.True);
        var s2 = SketchUtils.ConvertSegment(sketch, s1, typeof(SketchSegmentLine));
        Assert.That(s2, Is.Not.EqualTo(SketchUtils.ConvertSegmentFailed));

        Assert.That(sketch.Segments.Count, Is.EqualTo(1));
        Assert.That(sketch.Segments[1], Is.InstanceOf<SketchSegmentLine>());
        Assert.That(sketch.Segments[s2].StartPoint, Is.EqualTo(p1));
        Assert.That(sketch.Segments[s2].EndPoint, Is.EqualTo(p2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ConvertArcToEllipticalArc()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        int p1 = sketch.AddPoint(new Pnt2d(0, 0));
        int p2 = sketch.AddPoint(new Pnt2d(5, 3));
        int pr = sketch.AddPoint(new Pnt2d(2, 3));
        var s1 = new SketchSegmentArc(p1, p2, pr);
        sketch.AddSegment(s1);

        Assert.That(SketchUtils.CanConvertSegment(sketch, s1, typeof(SketchSegmentEllipticalArc)), Is.True);
        var s2 = SketchUtils.ConvertSegment(sketch, s1, typeof(SketchSegmentEllipticalArc));
        Assert.That(s2, Is.Not.EqualTo(SketchUtils.ConvertSegmentFailed));

        Assert.That(sketch.Segments.Count, Is.EqualTo(1));
        Assert.That(sketch.Segments[1], Is.InstanceOf<SketchSegmentEllipticalArc>());
        Assert.That(sketch.Segments[s2].StartPoint, Is.EqualTo(p1));
        Assert.That(sketch.Segments[s2].EndPoint, Is.EqualTo(p2));
        Assert.That(sketch.Segments[s2].Points[2], Is.EqualTo(pr + 1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ConvertEllipticalArcToArc()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        int p1 = sketch.AddPoint(new Pnt2d(2, 1));
        int p2 = sketch.AddPoint(new Pnt2d(-2, 5));
        int pc = sketch.AddPoint(new Pnt2d(0, 0));
        var s1 = new SketchSegmentEllipticalArc(p1, p2, pc);
        sketch.AddSegment(s1);

        Assert.That(SketchUtils.CanConvertSegment(sketch, s1, typeof(SketchSegmentArc)), Is.True);
        var s2 = SketchUtils.ConvertSegment(sketch, s1, typeof(SketchSegmentArc));
        Assert.That(s2, Is.Not.EqualTo(SketchUtils.ConvertSegmentFailed));

        Assert.That(sketch.Segments.Count, Is.EqualTo(1));
        Assert.That(sketch.Segments[1], Is.InstanceOf<SketchSegmentArc>());
        Assert.That(sketch.Segments[s2].StartPoint, Is.EqualTo(p1));
        Assert.That(sketch.Segments[s2].EndPoint, Is.EqualTo(p2));
        Assert.That(sketch.Segments[s2].Points[2], Is.EqualTo(pc + 1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ConvertBezierToArc()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        int p1 = sketch.AddPoint(new Pnt2d(-2, 0));
        int p2 = sketch.AddPoint(new Pnt2d(0.5, 5));
        int p3 = sketch.AddPoint(new Pnt2d(3, 2));
        var s1 = new SketchSegmentBezier(p1, p2, p3);
        sketch.AddSegment(s1);

        Assert.That(SketchUtils.CanConvertSegment(sketch, s1, typeof(SketchSegmentArc)), Is.True);
        var s2 = SketchUtils.ConvertSegment(sketch, s1, typeof(SketchSegmentArc));
        Assert.That(s2, Is.Not.EqualTo(SketchUtils.ConvertSegmentFailed));

        Assert.That(sketch.Segments.Count, Is.EqualTo(1));
        Assert.That(sketch.Segments[1], Is.InstanceOf<SketchSegmentArc>());
        Assert.That(sketch.Segments[s2].StartPoint, Is.EqualTo(p1));
        Assert.That(sketch.Segments[s2].EndPoint, Is.EqualTo(p3));
        Assert.That(sketch.Segments[s2].Points[2], Is.EqualTo(p3 + 1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ConvertLineToBezier()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        int p1 = sketch.AddPoint(new Pnt2d(0, 0));
        int p2 = sketch.AddPoint(new Pnt2d(10, 0));
        var s1 = new SketchSegmentLine(p1, p2);
        sketch.AddSegment(s1);

        Assert.That(SketchUtils.CanConvertSegment(sketch, s1, typeof(SketchSegmentBezier)), Is.True);
        var s2 = SketchUtils.ConvertSegment(sketch, s1, typeof(SketchSegmentBezier));
        Assert.That(s2, Is.Not.EqualTo(SketchUtils.ConvertSegmentFailed));

        Assert.That(sketch.Segments.Count, Is.EqualTo(1));
        Assert.That(sketch.Segments[1], Is.InstanceOf<SketchSegmentBezier>());
        Assert.That(sketch.Segments[s2].StartPoint, Is.EqualTo(p1));
        Assert.That(sketch.Segments[s2].EndPoint, Is.EqualTo(p2));
        Assert.That(sketch.Segments[s2].Points[1], Is.EqualTo(p2 + 1));
        Assert.That(sketch.Segments[s2].Points[2], Is.EqualTo(p2 + 2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ConvertBezier2ToBezier()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        int p1 = sketch.AddPoint(new Pnt2d(-2, 0));
        int p2 = sketch.AddPoint(new Pnt2d(0.5, 5));
        int p3 = sketch.AddPoint(new Pnt2d(3, 2));
        var s1 = new SketchSegmentBezier(p1, p2, p3);
        sketch.AddSegment(s1);

        Assert.That(SketchUtils.CanConvertSegment(sketch, s1, typeof(SketchSegmentBezier)), Is.True);
        var s2 = SketchUtils.ConvertSegment(sketch, s1, typeof(SketchSegmentBezier));
        Assert.That(s2, Is.Not.EqualTo(SketchUtils.ConvertSegmentFailed));

        Assert.That(sketch.Segments.Count, Is.EqualTo(1));
        Assert.That(sketch.Segments[1], Is.InstanceOf<SketchSegmentBezier>());
        Assert.That(sketch.Segments[s2].StartPoint, Is.EqualTo(p1));
        Assert.That(sketch.Segments[s2].EndPoint, Is.EqualTo(p3));
        Assert.That(sketch.Segments[s2].Points[1], Is.EqualTo(p2));
        Assert.That(sketch.Segments[s2].Points[2], Is.EqualTo(p3 + 1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ConvertBezier3ToBezier()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        int p1 = sketch.AddPoint(new Pnt2d(-2, 0));
        int p2 = sketch.AddPoint(new Pnt2d(0.5, 5));
        int p3 = sketch.AddPoint(new Pnt2d(2, 3));
        int p4 = sketch.AddPoint(new Pnt2d(3, 2));
        var s1 = new SketchSegmentBezier(p1, p2, p3, p4);
        sketch.AddSegment(s1);

        Assert.That(SketchUtils.CanConvertSegment(sketch, s1, typeof(SketchSegmentBezier)), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ConvertArcToBezier()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        int p1 = sketch.AddPoint(new Pnt2d(0, 0));
        int p2 = sketch.AddPoint(new Pnt2d(5, 3));
        int pr = sketch.AddPoint(new Pnt2d(2, 3));
        var s1 = new SketchSegmentArc(p1, p2, pr);
        sketch.AddSegment(s1);

        Assert.That(SketchUtils.CanConvertSegment(sketch, s1, typeof(SketchSegmentBezier)), Is.True);
        var s2 = SketchUtils.ConvertSegment(sketch, s1, typeof(SketchSegmentBezier));
        Assert.That(s2, Is.Not.EqualTo(SketchUtils.ConvertSegmentFailed));

        Assert.That(sketch.Segments.Count, Is.EqualTo(1));
        Assert.That(sketch.Segments[1], Is.InstanceOf<SketchSegmentBezier>());
        Assert.That(sketch.Segments[s2].StartPoint, Is.EqualTo(p1));
        Assert.That(sketch.Segments[s2].EndPoint, Is.EqualTo(p2));
        Assert.That(sketch.Segments[s2].Points[1], Is.EqualTo(pr + 1));
        Assert.That(sketch.Segments[s2].Points[2], Is.EqualTo(pr + 2));
    }

    //--------------------------------------------------------------------------------------------------

}