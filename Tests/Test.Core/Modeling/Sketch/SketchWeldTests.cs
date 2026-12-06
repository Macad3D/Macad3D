using Macad.Core.Shapes;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Modeling.Sketch;

public class SketchWeldTests
{
    [Test]
    public void WeldPoints()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var sb = new SketchBuilder(sketch);
        sb.Line(1.0, 1.0, 2.0, 2.0); // 0, 1
        sb.Line(1.0, 1.0, -2.0, -2.0); // 2, 3
        sb.Line(1.2, 1.2, -2.0, 2.0); // 4, 5

        Assert.That(SketchUtils.WeldPoints(sketch, new[] { 0, 2, 4 }), Is.True);

        Assert.That(sketch.Points.Count, Is.EqualTo(4));
        Assert.That(sketch.Segments.Count, Is.EqualTo(3));
        Assert.That(sketch.Segments[0].StartPoint, Is.EqualTo(6));
        Assert.That(sketch.Segments[0].EndPoint, Is.EqualTo(1));
        Assert.That(sketch.Segments[1].StartPoint, Is.EqualTo(6));
        Assert.That(sketch.Segments[1].EndPoint, Is.EqualTo(3));
        Assert.That(sketch.Segments[2].StartPoint, Is.EqualTo(6));
        Assert.That(sketch.Segments[2].EndPoint, Is.EqualTo(5));
        Assert.That(new Pnt2d(3.2 / 3, 3.2 / 3).IsEqual(sketch.Points[6], 0.001));
    }
                
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WeldPointsRemoveSegments()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var sb = new SketchBuilder(sketch);
        sb.Line(0.0, 0.0, 0.0, 1.0); // 0, 1
        sb.Line(1.0, 0.0, 1.0, 1.0); // 2, 3
        sketch.AddSegment(new SketchSegmentLine(0, 2));
        sketch.AddSegment(new SketchSegmentLine(3, 1));

        Assert.That(SketchUtils.WeldPoints(sketch, new[] { 0, 1 }), Is.True);

        Assert.That(sketch.Points.Count, Is.EqualTo(3));
        Assert.That(sketch.Segments.Count, Is.EqualTo(3));
    }
                                
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WeldPointsRemoveCircleSegment()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var sb = new SketchBuilder(sketch);
        sb.Circle(0.0, 0.0, 0.0, 1.0); // 0, 1

        Assert.That(SketchUtils.WeldPoints(sketch, new[] { 1, 0 }), Is.True);

        Assert.That(sketch.Points.Count, Is.EqualTo(0));
        Assert.That(sketch.Segments.Count, Is.EqualTo(0));
    }                     
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WeldPointsRemoveEllipseSegment()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var sb = new SketchBuilder(sketch);
        sb.Ellipse(0.0, 0.0, 1.0, 1.0, 0.0); // 0, 1, 2

        Assert.That(SketchUtils.WeldPoints(sketch, new[] { 2, 1, 0 }), Is.True);

        Assert.That(sketch.Points.Count, Is.EqualTo(0));
        Assert.That(sketch.Segments.Count, Is.EqualTo(0));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WeldPoints_IncorrectParameters()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var sb = new SketchBuilder(sketch);
        sb.Line(1.0, 1.0, 2.0, 2.0); // 0, 1
        sb.Line(1.0, 1.0, -2.0, -2.0); // 2, 3
        sb.Line(1.2, 1.2, -2.0, 2.0); // 4, 5

        Assert.That(SketchUtils.WeldPoints(sketch, new[] { 0 }), Is.False);
        Assert.That(sketch.Points.Count, Is.EqualTo(6));

        Assert.That(SketchUtils.WeldPoints(sketch, new[] { 0, 2, 0 }), Is.True);
        Assert.That(sketch.Points.Count, Is.EqualTo(5));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WeldPointWithLineSegment()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var sb = new SketchBuilder(sketch);
        sb.Line(0.0, 0.0, 10.0, 0.0); // 0, 1, s0
        sb.Line(5.0, 0.0, 5.0, 5.0); // 2, 3, s1

        Assert.That(SketchUtils.WeldPointsWithSegments(sketch, new[] { sketch.Segments[0] }, new[] { 2 }), Is.True);

        Assert.That(sketch.Points.Count, Is.EqualTo(4));
        Assert.That(sketch.Segments.Count, Is.EqualTo(3));
        Assert.That(sketch.Segments[2].StartPoint, Is.EqualTo(0));
        Assert.That(sketch.Segments[2].EndPoint, Is.EqualTo(4));
        Assert.That(sketch.Segments[3].StartPoint, Is.EqualTo(4));
        Assert.That(sketch.Segments[3].EndPoint, Is.EqualTo(1));
        Assert.That(sketch.Segments[1].StartPoint, Is.EqualTo(4));
        Assert.That(sketch.Segments[1].EndPoint, Is.EqualTo(3));
        Assert.That(sketch.Points[4].IsEqual(new Pnt2d(5.0, 0.0), 0.01), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WeldPointsWithLineSegment()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var sb = new SketchBuilder(sketch);
        sb.Line(0.0, 0.0, 10.0, 0.0); // 0, 1, s0
        sb.Line(5.0, 0.0, 5.0, 5.0); // 2, 3, s1
        sb.Line(6.0, 0.0, 5.0, 5.0); // 4, 5, s2

        Assert.That(SketchUtils.WeldPointsWithSegments(sketch, new[] { sketch.Segments[0] }, new[] { 2, 4 }), Is.True);

        Assert.That(sketch.Points.Count, Is.EqualTo(6));
        Assert.That(sketch.Segments.Count, Is.EqualTo(5));
        Assert.That(sketch.Segments[1].StartPoint, Is.EqualTo(6));
        Assert.That(sketch.Segments[1].EndPoint, Is.EqualTo(3));
        Assert.That(sketch.Segments[2].StartPoint, Is.EqualTo(7));
        Assert.That(sketch.Segments[2].EndPoint, Is.EqualTo(5));
        Assert.That(sketch.Segments[3].StartPoint, Is.EqualTo(0));
        Assert.That(sketch.Segments[3].EndPoint, Is.EqualTo(6));
        Assert.That(sketch.Segments[5].StartPoint, Is.EqualTo(6));
        Assert.That(sketch.Segments[5].EndPoint, Is.EqualTo(7));
        Assert.That(sketch.Segments[6].StartPoint, Is.EqualTo(7));
        Assert.That(sketch.Segments[6].EndPoint, Is.EqualTo(1));
        Assert.That(sketch.Points[6].IsEqual(new Pnt2d(5.0, 0.0), 0.01), Is.True);
        Assert.That(sketch.Points[7].IsEqual(new Pnt2d(6.0, 0.0), 0.01), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WeldPointWithLineSegments()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var sb = new SketchBuilder(sketch);
        sb.Line(0.0, 0.0, 10.0, 0.0); // 0, 1, s0
        sb.Line(5.0, 0.0, 5.0, 5.0); // 2, 3, s1
        sb.Line(0.0, 0.1, 10.0, 0.1); // 4, 5, s2 - Parallel line segment

        Assert.That(SketchUtils.WeldPointsWithSegments(sketch, new[] { sketch.Segments[0], sketch.Segments[2] }, new[] { 2 }), Is.True);

        Assert.That(sketch.Points.Count, Is.EqualTo(6));
        Assert.That(sketch.Segments.Count, Is.EqualTo(4));
        Assert.That(sketch.Segments.ContainsKey(0), Is.False);
        Assert.That(sketch.Segments.ContainsKey(1), Is.True);

        Assert.That(sketch.Points[6].IsEqual(new Pnt2d(5.0, 0.0), 0.01), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WeldPointWithSegment_IncorrectParameters()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var sb = new SketchBuilder(sketch);
        sb.Line(0.0, 0.0, 10.0, 0.0); // 0, 1, s0

        Assert.That(SketchUtils.WeldPointsWithSegments(sketch, new[] { sketch.Segments[0] }, new[] { 0 }), Is.False);
        Assert.That(sketch.Points.Count, Is.EqualTo(2));
        Assert.That(sketch.Segments.Count, Is.EqualTo(1));

        Assert.That(SketchUtils.WeldPointsWithSegments(sketch, new SketchSegment[] { }, new[] { 0 }), Is.False);
        Assert.That(sketch.Points.Count, Is.EqualTo(2));
        Assert.That(sketch.Segments.Count, Is.EqualTo(1));

        Assert.That(SketchUtils.WeldPointsWithSegments(sketch, new[] { sketch.Segments[0] }, new int[] { }), Is.False);
        Assert.That(sketch.Points.Count, Is.EqualTo(2));
        Assert.That(sketch.Segments.Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WeldLineSegments()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var sb = new SketchBuilder(sketch);
        sb.Line(0.0, 0.0, 10.0, 0.0); // 0, 1, s0
        sb.Line(5.0, -5.0, 5.0, 5.0); // 2, 3, s1

        Assert.That(SketchUtils.WeldSegments(sketch, new[] { sketch.Segments[0], sketch.Segments[1] }), Is.True);

        Assert.That(sketch.Points.Count, Is.EqualTo(5));
        Assert.That(sketch.Segments.Count, Is.EqualTo(4));
        Assert.That(sketch.Segments[2].StartPoint, Is.EqualTo(0));
        Assert.That(sketch.Segments[2].EndPoint, Is.EqualTo(4));
        Assert.That(sketch.Segments[3].StartPoint, Is.EqualTo(4));
        Assert.That(sketch.Segments[3].EndPoint, Is.EqualTo(1));
        Assert.That(sketch.Segments[4].StartPoint, Is.EqualTo(2));
        Assert.That(sketch.Segments[4].EndPoint, Is.EqualTo(4));
        Assert.That(sketch.Segments[5].StartPoint, Is.EqualTo(4));
        Assert.That(sketch.Segments[5].EndPoint, Is.EqualTo(3));
        Assert.That(sketch.Points[4].IsEqual(new Pnt2d(5.0, 0.0), 0.01), Is.True);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WeldCurvedSegments()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var sb = new SketchBuilder(sketch);
        sb.Arc(0.0, 0.0, 10.0, 0.0, 5.0, 5.0); // 0, 1, 2 s0
        sb.Arc(0.0, 5.0, 10.0, 5.0, 5.0, 0.0); // 2, 3, 4 s1

        Assert.That(SketchUtils.WeldSegments(sketch, new[] { sketch.Segments[0], sketch.Segments[1] }), Is.True);

        Assert.That(sketch.Points.Count, Is.EqualTo(12));
        Assert.That(sketch.Segments.Count, Is.EqualTo(6));
    }
              
    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(0, TestName = "WeldLineSegmentsInOnePoint_Forward")]
    [TestCase(1, TestName = "WeldLineSegmentsInOnePoint_Reverse")]
    public void WeldLineSegmentsInOnePoint(int segOrder)
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var sb = new SketchBuilder(sketch);
        sb.Line(0.0, 0.0, 10.0, 0.0); // 0, 1, s0
        sb.Line(5.0, 0.0, 5.0, 5.0); // 2, 3, s1

        Assert.That(SketchUtils.WeldSegments(sketch, new[] { sketch.Segments[0 + segOrder], sketch.Segments[1 - segOrder] }), Is.True);

        Assert.That(sketch.Points.Count, Is.EqualTo(4));
        Assert.That(sketch.Segments.Count, Is.EqualTo(3));
        Assert.That(sketch.Segments[2].StartPoint, Is.EqualTo(0));
        Assert.That(sketch.Segments[2].EndPoint, Is.EqualTo(4));
        Assert.That(sketch.Segments[3].StartPoint, Is.EqualTo(4));
        Assert.That(sketch.Segments[3].EndPoint, Is.EqualTo(1));
        Assert.That(sketch.Segments[1].StartPoint, Is.EqualTo(4));
        Assert.That(sketch.Segments[1].EndPoint, Is.EqualTo(3));
        Assert.That(sketch.Points[4].IsEqual(new Pnt2d(5.0, 0.0), 0.01), Is.True);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(0, TestName = "WeldOverlapSegments_LineLine_Forward")]
    [TestCase(1, TestName = "WeldOverlapSegments_LineLine_Reverse")]
    public void WeldOverlapSegments_LineLine(int segOrder)
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var sb = new SketchBuilder(sketch);
        sb.Line(0.0, 0.0, 10.0, 0.0); // 0, 1, s0
        sb.Line(2.5, 0.0, 7.5, 0.0); // 2, 3, s1

        Assert.That(SketchUtils.WeldSegments(sketch, new[] { sketch.Segments[0 + segOrder], sketch.Segments[1 - segOrder] }), Is.True);

        Assert.That(sketch.Points.Count, Is.EqualTo(4));
        Assert.That(sketch.Segments.Count, Is.EqualTo(3));
        Assert.That(sketch.Segments[2].StartPoint, Is.EqualTo(0));
        Assert.That(sketch.Segments[2].EndPoint, Is.EqualTo(4));
        Assert.That(sketch.Segments[4].StartPoint, Is.EqualTo(4));
        Assert.That(sketch.Segments[4].EndPoint, Is.EqualTo(5));
        Assert.That(sketch.Segments[5].StartPoint, Is.EqualTo(5));
        Assert.That(sketch.Segments[5].EndPoint, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    [TestCase(0, TestName = "WeldOverlapSegments_LineCircle_Forward")]
    [TestCase(1, TestName = "WeldOverlapSegments_LineCircle_Reverse")]
    public void WeldOverlapSegments_LineCircle(int segOrder)
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var sb = new SketchBuilder(sketch);
        sb.Line(-10.0, 0.0, 0.0, 10.0); 
        sb.Circle(0.0, 0.0, 7.5, 0.0);

        Assert.That(SketchUtils.WeldSegments(sketch, new[] { sketch.Segments[0 + segOrder], sketch.Segments[1 - segOrder] }), Is.True);

        Assert.That(sketch.Points.Count, Is.EqualTo(8));
        Assert.That(sketch.Segments.Count, Is.EqualTo(6));
    }

    //--------------------------------------------------------------------------------------------------
                
    [Test]
    [TestCase(0, TestName = "WeldOverlapSegments_CircleCircle_Forward")]
    [TestCase(1, TestName = "WeldOverlapSegments_CircleCircle_Reverse")]
    public void WeldOverlapSegments_CircleCircle(int segOrder)
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var sb = new SketchBuilder(sketch);
        sb.Circle(5.0, 5.0, 5.0, 15.0);
        sb.Circle(0.0, 0.0, 0.0, 10.0);

        Assert.That(SketchUtils.WeldSegments(sketch, new[] { sketch.Segments[0 + segOrder], sketch.Segments[1 - segOrder] }), Is.True);

        Assert.That(sketch.Points.Count, Is.EqualTo(10));
        Assert.That(sketch.Segments.Count, Is.EqualTo(6));
    }

    //--------------------------------------------------------------------------------------------------
}