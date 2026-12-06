using System.IO;
using Macad.Core;
using Macad.Test.Utils;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using NUnit.Framework;

namespace Macad.Test.Core.Modeling.Modify;

[TestFixture]
public class ChamferTests
{
    const string _BasePath = @"Modeling\Modify\Chamfer";

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Box()
    {
        var baseshape = new Box()
        {
            DimensionX = 10,
            DimensionY = 10,
            DimensionZ = 10,
        };
        var body = Body.Create(baseshape);

        var shape = Chamfer.Create(body);
        shape.AddAllEdges();
        shape.Mode = Chamfer.ChamferModes.Symmetric;
        shape.Distance = 3;

        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "Box")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Cylinder()
    {
        var baseshape = new Cylinder()
        {
            Radius = 10,
            Height = 10,
        };
        var body = Body.Create(baseshape);

        var shape = Chamfer.Create(body);
        shape.AddAllEdges();
        shape.Mode = Chamfer.ChamferModes.Symmetric;
        shape.Distance = 3;

        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "Cylinder")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DistanceAngle()
    {
        var baseshape = new Box()
        {
            DimensionX = 10,
            DimensionY = 10,
            DimensionZ = 10,
        };
        var body = Body.Create(baseshape);

        var shape = Chamfer.Create(body);
        shape.AddAllEdges();
        shape.Mode = Chamfer.ChamferModes.DistanceAngle;
        shape.Distance = 3;
        shape.Angle = 20;

        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "DistanceAngle")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DistanceAngleSwapped()
    {
        var baseshape = new Box()
        {
            DimensionX = 10,
            DimensionY = 10,
            DimensionZ = 10,
        };
        var body = Body.Create(baseshape);

        var shape = Chamfer.Create(body);
        shape.AddAllEdges();
        shape.Mode = Chamfer.ChamferModes.DistanceAngle;
        shape.Distance = 3;
        shape.Angle = 20;
        shape.ReverseOrientation = true;

        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "DistanceAngleSwapped")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TwoDistances()
    {
        var baseshape = new Box()
        {
            DimensionX = 10,
            DimensionY = 10,
            DimensionZ = 10,
        };
        var body = Body.Create(baseshape);

        var shape = Chamfer.Create(body);
        shape.AddAllEdges();
        shape.Mode = Chamfer.ChamferModes.TwoDistances;
        shape.Distance = 3;
        shape.SecondDistance = 1;

        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "TwoDistances")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FaceSelection()
    {
        var imprint = TestGeomGenerator.CreateImprint(TestSketchGenerator.SketchType.Circle);
        Assert.That(imprint, Is.Not.Null);
        imprint.Depth = 5.0;

        var shape = Chamfer.Create(imprint.Body);
        shape.AddAllEdges();
        shape.Mode = Chamfer.ChamferModes.TwoDistances;
        shape.Distance = 0.2;
        shape.SecondDistance = 1;

        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "FaceSelection")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FaceSelectionSwapped()
    {
        var imprint = TestGeomGenerator.CreateImprint(TestSketchGenerator.SketchType.Circle);
        Assert.That(imprint, Is.Not.Null);
        imprint.Depth = 5.0;

        var shape = Chamfer.Create(imprint.Body);
        shape.AddAllEdges();
        shape.Mode = Chamfer.ChamferModes.TwoDistances;
        shape.Distance = 0.2;
        shape.SecondDistance = 1;
        shape.ReverseOrientation = true;

        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(shape, Path.Combine(_BasePath, "FaceSelectionSwapped")), Is.True);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LostEdge()
    {
        var extrude = TestGeomGenerator.CreateExtrude(TestSketchGenerator.SketchType.Rectangle);
        var fillet = Fillet.Create(extrude.Body);
        fillet.AddEdge(extrude.GetSubshapeReference(SubshapeType.Edge, 11));
        Assert.That(fillet.Make(Shape.MakeFlags.None), Is.True);

        // Remove segment by merging points
        var sketch = extrude.Predecessor as Macad.Core.Shapes.Sketch;
        sketch.Constraints.Clear();
        sketch.DeleteSegment(sketch.Segments[1]);
        sketch.MergePoints(1, 2);

        // It is ok to fail, it just should not crash
        Assert.That(fillet.Make(Shape.MakeFlags.None), Is.False); 
    }

     //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReviveAfterError()
    {
        var baseshape = new Box()
        {
            DimensionX = 10,
            DimensionY = 10,
            DimensionZ = 10,
        };
        var body = Body.Create(baseshape);

        var shape = Chamfer.Create(body);
        shape.AddAllEdges();
        shape.Mode = Chamfer.ChamferModes.Symmetric;
        shape.Distance = 6;
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.False);

        shape.Distance = 4.5;
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

}