using Macad.Core;
using System.Linq;
using System;
using System.IO;
using Macad.Test.Utils;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Modeling.Form;

[TestFixture]
public class RevolveTests
{
    const string _BasePath = @"Modeling\Form\Revolve";

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CurveWorldX()
    {
        var shape = CreateRevolve(SketchType.Curve);
        Assert.That(shape, Is.Not.Null);

        shape.Axis = Revolve.RevolveAxis.WorldX;
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.False);

        shape.Offset = new Vec(0, 0, 10);
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "CurveWorldX")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CurveWorldY()
    {
        var shape = CreateRevolve(SketchType.Curve);
        Assert.That(shape, Is.Not.Null);

        shape.Axis = Revolve.RevolveAxis.WorldY;
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.False);

        shape.Offset = new Vec(0, 0, 10);
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "CurveWorldY")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CurveWorldZ()
    {
        var shape = CreateRevolve(SketchType.Curve);
        Assert.That(shape, Is.Not.Null);

        shape.Axis = Revolve.RevolveAxis.WorldZ;
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.False);

        shape.Offset = new Vec(10, 0, 0);
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "CurveWorldZ")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CurveLocalX()
    {
        var shape = CreateRevolve(SketchType.Curve);
        Assert.That(shape, Is.Not.Null);

        shape.Axis = Revolve.RevolveAxis.LocalX;
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.False);

        shape.Offset = new Vec(0, 0, 10);
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "CurveLocalX")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CurveLocalY()
    {
        var shape = CreateRevolve(SketchType.Curve);
        Assert.That(shape, Is.Not.Null);

        shape.Axis = Revolve.RevolveAxis.LocalY;

        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "CurveLocalY")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CurveLocalZ()
    {
        var shape = CreateRevolve(SketchType.Curve);
        Assert.That(shape, Is.Not.Null);

        shape.Axis = Revolve.RevolveAxis.LocalZ;
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.False);

        shape.Offset = new Vec(10, 0, 0);
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "CurveLocalZ")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Offset()
    {
        var shape = CreateRevolve(SketchType.Curve);
        Assert.That(shape, Is.Not.Null);

        shape.Axis = Revolve.RevolveAxis.LocalY;
        shape.Offset = new Vec(-10, 0, 0);

        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "Offset")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Segment()
    {
        var shape = CreateRevolve(SketchType.Curve);
        Assert.That(shape, Is.Not.Null);

        shape.Axis = Revolve.RevolveAxis.LocalY;
        shape.SegmentAngle = 120;

        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "Segment")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void NegativeSegment()
    {
        var shape = CreateRevolve(SketchType.Curve);
        Assert.That(shape, Is.Not.Null);

        shape.Axis = Revolve.RevolveAxis.LocalY;
        shape.SegmentAngle = -120;

        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "NegativeSegment")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------
                
    [Test]
    public void NullSegment()
    {
        var shape = CreateRevolve(SketchType.Curve);
        Assert.That(shape, Is.Not.Null);

        shape.Axis = Revolve.RevolveAxis.LocalY;
        shape.SegmentAngle = 0;

        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "NullSegment")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SegmentOffset()
    {
        var shape = CreateRevolve(SketchType.Curve);
        Assert.That(shape, Is.Not.Null);

        shape.Axis = Revolve.RevolveAxis.LocalY;
        shape.SegmentAngle = 120;
        shape.Offset = new Vec(-10, 0, 0);

        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "SegmentOffset")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MultiCurve()
    {
        var shape = CreateRevolve(SketchType.MultiCurve);
        Assert.That(shape, Is.Not.Null);

        shape.Axis = Revolve.RevolveAxis.LocalY;
        shape.SegmentAngle = 120;

        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "MultiCurve")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("Bug: After switching between axes, the shape gets degenerated.")]
    public void AxisChange()
    {
        var sketch = new Macad.Core.Shapes.Sketch();
        sketch.Points.Add(0, new Pnt2d(-20, 20));
        sketch.Points.Add(1, new Pnt2d(20, 20));
        sketch.Points.Add(2, new Pnt2d(20, 10));
        sketch.Points.Add(3, new Pnt2d(-20, 10));
        sketch.Segments.Add(0, new SketchSegmentLine(0, 1));
        sketch.Segments.Add(1, new SketchSegmentLine(1, 2));
        sketch.Segments.Add(2, new SketchSegmentLine(2, 3));
        sketch.Segments.Add(3, new SketchSegmentLine(3, 0));

        var shape = Revolve.Create(Body.Create(sketch));
        Assert.That(shape, Is.Not.Null);

        shape.Axis = Revolve.RevolveAxis.WorldX;
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(shape, Path.Combine(_BasePath, "AxisChange"));

        shape.Axis = Revolve.RevolveAxis.WorldY;
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.False);
        shape.Axis = Revolve.RevolveAxis.WorldX;
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(shape, Path.Combine(_BasePath, "AxisChange"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OpenContour()
    {
        var sketch = new Macad.Core.Shapes.Sketch();
        sketch.Points.Add(0, new Pnt2d(-20, 20));
        sketch.Points.Add(1, new Pnt2d(20, 20));
        sketch.Points.Add(2, new Pnt2d(20, 10));
        sketch.Points.Add(3, new Pnt2d(-20, 10));
        sketch.Segments.Add(0, new SketchSegmentLine(0, 1));
        sketch.Segments.Add(1, new SketchSegmentLine(1, 2));
        sketch.Segments.Add(2, new SketchSegmentLine(2, 3));

        var shape = Revolve.Create(Body.Create(sketch));
        shape.Axis = Revolve.RevolveAxis.WorldX;

        Assert.That(shape.Make(Shape.MakeFlags.None), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences()
    {
        var shape = CreateRevolve(SketchType.Curve, startGuid: 1);
        Assert.That(shape, Is.Not.Null);

        shape.Axis = Revolve.RevolveAxis.LocalY;
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(shape, allowedIndexBased: 0);
            AssertHelper.IsSameSubshapeReferences(shape, Path.Combine(_BasePath, "SubshapeReferences"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_Offset()
    {
        var shape = CreateRevolve(SketchType.Curve, startGuid: 1);
        Assert.That(shape, Is.Not.Null);

        shape.Axis = Revolve.RevolveAxis.LocalY;
        shape.Offset = new Vec(-10, 0, 0);
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(shape, allowedIndexBased: 0);
            AssertHelper.IsSameSubshapeReferences(shape, Path.Combine(_BasePath, "SubshapeReferences_Offset"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_Segment()
    {
        var shape = CreateRevolve(SketchType.Curve, startGuid: 1);
        Assert.That(shape, Is.Not.Null);

        shape.Axis = Revolve.RevolveAxis.LocalY;
        shape.Offset = new Vec(-10, 0, 0);
        shape.SegmentAngle = 270;
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(shape, allowedIndexBased: 0);
            AssertHelper.IsSameSubshapeReferences(shape, Path.Combine(_BasePath, "SubshapeReferences_Segment"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("The faces at start and end do not exist in a full revolve and must not be found by their old name")]
    public void SubshapeReferences_RemovedFaces()
    {
        var shape = CreateRevolve(SketchType.Curve, startGuid: 1);
        shape.Axis = Revolve.RevolveAxis.LocalY;
        shape.Offset = new Vec(-10, 0, 0);
        shape.SegmentAngle = 270;
        Assert.That(shape.Make(Shape.MakeFlags.None));

        var brep = shape.GetBRep();
        var references = brep.Faces().Select(face => shape.GetSubshapeReference(brep, face))
                             .Where(reference => reference.Name is "First" or "Last").ToList();
        Assert.That(references, Has.Count.EqualTo(2));

        shape.SegmentAngle = 360;
        Assert.That(shape.Make(Shape.MakeFlags.None));
        foreach (var reference in references)
        {
            Assert.That(shape.FindSubshape(reference, null), Is.Null.Or.Empty, reference.ToString());
        }
    }

    //--------------------------------------------------------------------------------------------------

    #region Support Functions

    enum SketchType
    {
        Curve,
        MultiCurve,
    }

    Revolve CreateRevolve(SketchType sketchType, int startGuid=0)
    {
        var sketch = new Macad.Core.Shapes.Sketch();
        var body = TestGeomGenerator.CreateBody(sketch, new Pnt(10, 0, 0), new XYZ(45, 0, 0));

        sketch.Points.Add(0, new Pnt2d(0, 30));
        sketch.Points.Add(1, new Pnt2d(20, 30));
        sketch.Segments.Add(0, new SketchSegmentLine(0, 1));

        sketch.Points.Add(2, new Pnt2d(30, 0));
        sketch.Points.Add(3, new Pnt2d(30, 20));
        sketch.Segments.Add(1, new SketchSegmentArc(1, 2, 3));

        sketch.Points.Add(4, new Pnt2d(10, 0));
        sketch.Points.Add(5, new Pnt2d(0, -20));
        sketch.Segments.Add(2, new SketchSegmentBezier(2, 4, 5));

        sketch.Segments.Add(3, new SketchSegmentLine(5, 0));

        if (sketchType == SketchType.MultiCurve)
        {
            sketch.Points.Add(6, new Pnt2d(5, 10));
            sketch.Points.Add(7, new Pnt2d(10, 0));
            sketch.Points.Add(8, new Pnt2d(5, -10));
            sketch.Segments.Add(4, new SketchSegmentLine(6, 7));
            sketch.Segments.Add(5, new SketchSegmentLine(7, 8));
            sketch.Segments.Add(6, new SketchSegmentLine(8, 6));
            AssertHelper.IsSameModel2D(sketch, Path.Combine(_BasePath, "SketchMultiCurve"));
        }
        else
        {
            AssertHelper.IsSameModel2D(sketch, Path.Combine(_BasePath, "Sketch"));
        }

        var revolve = Revolve.Create(body);

        if (startGuid > 0)
        {
            sketch.Guid = TestData.CreateGuid(startGuid++);
            revolve.Guid = TestData.CreateGuid(startGuid++);
            body.Guid = TestData.CreateGuid(startGuid++);
        }

        return revolve;
    }

    #endregion
}