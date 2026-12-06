using Macad.Core.Shapes;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Modeling.Sketch;

[TestFixture]
public class SketchUtilsTests
{
    [Test]
    public void DeletePointLineLine()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        int p1 = sketch.AddPoint(new Pnt2d(0, 0));
        int p2 = sketch.AddPoint(new Pnt2d(10, 0));
        int p3 = sketch.AddPoint(new Pnt2d(20, 0));
        int s1 = sketch.AddSegment(new SketchSegmentLine(p1, p2));
        int s2 = sketch.AddSegment(new SketchSegmentLine(p2, p3));

        SketchUtils.DeletePointsTrySubstituteSegments(sketch, [p2]);
        Assert.That(sketch.Points.Count, Is.EqualTo(2));
        Assert.That(sketch.Segments.Count, Is.EqualTo(1));
        Assert.That(sketch.Segments[s2+1].StartPoint, Is.EqualTo(p1));
        Assert.That(sketch.Segments[s2+1].EndPoint, Is.EqualTo(p3));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DeletePointArcArc()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        int p1 = sketch.AddPoint(new Pnt2d(0, 5));
        int p2 = sketch.AddPoint(new Pnt2d(4, 3));
        int p3 = sketch.AddPoint(new Pnt2d(3, 4));
        var arc1 = new SketchSegmentArc(p1, p2, p3);
        int s1 = sketch.AddSegment(arc1);
        int p4 = sketch.AddPoint(new Pnt2d(4, -3));
        int p5 = sketch.AddPoint(new Pnt2d(5, 0));
        var arc2 = new SketchSegmentArc(p2, p4, p5);
        int s2 = sketch.AddSegment(arc2);

        Assert.That(arc1.Center(sketch.Points).IsEqual(arc2.Center(sketch.Points), 0.001));

        SketchUtils.DeletePointsTrySubstituteSegments(sketch, [p2]);
        Assert.That(sketch.Points.Count, Is.EqualTo(3));
        Assert.That(sketch.Segments.Count, Is.EqualTo(1));
        Assert.That(sketch.Segments[s2+1].StartPoint, Is.EqualTo(p1));
        Assert.That(sketch.Segments[s2+1].EndPoint, Is.EqualTo(p4));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DeletePointBezierBezier()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        int p1 = sketch.AddPoint(new Pnt2d(-2, 0));
        int p2 = sketch.AddPoint(new Pnt2d(0.5, 5));
        int p3 = sketch.AddPoint(new Pnt2d(3, 2));
        int s1 = sketch.AddSegment(new SketchSegmentBezier(p1, p2, p3));
        int p4 = sketch.AddPoint(new Pnt2d(5.5, 5));
        int p5 = sketch.AddPoint(new Pnt2d(8, 0));
        int s2 = sketch.AddSegment(new SketchSegmentBezier(p3, p4, p5));

        SketchUtils.DeletePointsTrySubstituteSegments(sketch, [p3]);
        Assert.That(sketch.Points.Count, Is.EqualTo(3));
        Assert.That(sketch.Segments.Count, Is.EqualTo(1));
        Assert.That(sketch.Segments[s2+1].StartPoint, Is.EqualTo(p1));
        Assert.That(sketch.Segments[s2+1].EndPoint, Is.EqualTo(p5));
    }

    //--------------------------------------------------------------------------------------------------

}