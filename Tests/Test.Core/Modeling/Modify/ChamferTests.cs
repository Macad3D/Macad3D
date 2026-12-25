using System;
using System.IO;
using Macad.Occt;
using System.Linq;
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
        // Use an edge which is created from the segment removed later
        var segmentReference = new SubshapeReference(SubshapeType.Edge, ((Shape)extrude.Predecessor).Guid, "seg", 1);
        fillet.AddEdge(new SubshapeReference(SubshapeType.Edge, extrude.Guid, "Last", 1, [segmentReference]));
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

    static Chamfer _CreateOnBox(params int[] edgeIndices)
    {
        var box = TestGeomGenerator.CreateBox();
        box.Guid = TestData.CreateGuid(1);

        var shape = Chamfer.Create(box.Body);
        shape.Guid = TestData.CreateGuid(10);
        if (edgeIndices.Length == 0)
        {
            shape.AddAllEdges();
        }
        else
        {
            shape.Edges = edgeIndices.Select(index => box.GetSubshapeReference(SubshapeType.Edge, index)).ToArray();
        }
        shape.Distance = 2;
        Assert.That(shape.Make(Shape.MakeFlags.None));
        return shape;
    }

    //--------------------------------------------------------------------------------------------------

    static Chamfer _CreateOnCylinder()
    {
        var cylinder = TestGeomGenerator.CreateCylinder();
        cylinder.Guid = TestData.CreateGuid(1);

        var shape = Chamfer.Create(cylinder.Body);
        shape.Guid = TestData.CreateGuid(10);
        shape.AddAllEdges();
        shape.Distance = 0.5;
        Assert.That(shape.Make(Shape.MakeFlags.None));
        return shape;
    }

    //--------------------------------------------------------------------------------------------------

    static Chamfer _CreateOnImprint()
    {
        var imprint = TestGeomGenerator.CreateImprint(startGuid: 1);
        Assert.That(imprint.Make(Shape.MakeFlags.None));

        var shape = Chamfer.Create(imprint.Body);
        shape.Guid = TestData.CreateGuid(10);
        shape.AddAllEdges();
        shape.Distance = 0.2;
        Assert.That(shape.Make(Shape.MakeFlags.None));
        return shape;
    }

    //--------------------------------------------------------------------------------------------------

    static Chamfer _CreateOnTangentContour()
    {
        // All four edges in Z direction are rounded, so that the edges of the top face are a tangent contour
        var box = TestGeomGenerator.CreateBox();
        box.Guid = TestData.CreateGuid(1);
        Assert.That(box.Make(Shape.MakeFlags.None));
        var verticalEdges = box.GetBRep().Edges().Where(edge => _IsAlongZ(edge)).ToList();
        Assert.That(verticalEdges, Has.Count.EqualTo(4));

        var baseFillet = Fillet.Create(box.Body);
        baseFillet.Guid = TestData.CreateGuid(2);
        baseFillet.Edges = verticalEdges.Select(edge => box.GetSubshapeReference(box.GetBRep(), edge)).ToArray();
        baseFillet.Radius = 3;
        Assert.That(baseFillet.Make(Shape.MakeFlags.None));

        // Only one of the edges is selected, the others are added by the algorithm
        var topEdge = baseFillet.GetBRep().Edges().First(edge => edge.CenterOfMass().Z > 9.99);
        var shape = Chamfer.Create(box.Body);
        shape.Guid = TestData.CreateGuid(10);
        shape.AddEdge(baseFillet.GetSubshapeReference(baseFillet.GetBRep(), topEdge));
        shape.Distance = 1;
        Assert.That(shape.Make(Shape.MakeFlags.None));
        return shape;

        static bool _IsAlongZ(TopoDS_Edge edge)
        {
            var vertices = edge.Vertices();
            return vertices.Count == 2 && vertices[0].Pnt().Distance(vertices[1].Pnt()) > 1
                   && Math.Abs(vertices[0].Pnt().Z - vertices[1].Pnt().Z) > 9.99;
        }
    }

    //--------------------------------------------------------------------------------------------------

    static Chamfer _CreateForSubshapeReferences(string source)
    {
        return source switch
        {
            "BoxAll" => _CreateOnBox(),
            "BoxSingle" => _CreateOnBox(0),
            "BoxCorner" => _CreateOnBox(0, 1, 4),
            "Cylinder" => _CreateOnCylinder(),
            "Imprint" => _CreateOnImprint(),
            "TangentContour" => _CreateOnTangentContour(),
            _ => throw new ArgumentException(source)
        };
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences([Values("BoxAll", "BoxSingle", "BoxCorner", "Cylinder", "Imprint", "TangentContour")] string source)
    {
        var shape = _CreateForSubshapeReferences(source);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(shape, allowedIndexBased: 0);
            AssertHelper.IsSameSubshapeReferences(shape, Path.Combine(_BasePath, $"SubshapeReferences_{source}"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_SurviveChange([Values("BoxAll", "BoxSingle", "BoxCorner", "Cylinder", "Imprint", "TangentContour")] string source)
    {
        var shape = _CreateForSubshapeReferences(source);

        AssertHelper.AreSubshapeReferencesStableAfterChange(shape, () => shape.Distance *= 1.05);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_SurviveChange_Asymmetric([Values(Chamfer.ChamferModes.TwoDistances, Chamfer.ChamferModes.DistanceAngle)] Chamfer.ChamferModes mode)
    {
        var shape = _CreateOnBox();
        shape.Mode = mode;
        shape.SecondDistance = 1;
        shape.Angle = 30;
        Assert.That(shape.Make(Shape.MakeFlags.None));

        // Keep the ratio, so that the faces keep their direction
        AssertHelper.AreSubshapeReferencesStableAfterChange(shape, () =>
        {
            shape.Distance *= 1.05;
            shape.SecondDistance *= 1.05;
        });
        AssertHelper.HasValidSubshapeReferences(shape, allowedIndexBased: 0);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_SurviveAddingEdge()
    {
        var shape = _CreateOnBox(0);
        var sourceEdge = shape.Operands[0].FindSubshape(shape.Edges[0], null)[0].ToEdge();
        var face = shape.GetCreatedFaces(sourceEdge).Single();
        var reference = shape.GetSubshapeReference(shape.GetBRep(), face);

        // The new edge shares a vertex with the first one
        shape.AddEdge(((Box)shape.Predecessor).GetSubshapeReference(SubshapeType.Edge, 1));
        Assert.That(shape.Make(Shape.MakeFlags.None));

        var found = shape.FindSubshape(reference, null);
        Assert.That(found, Has.Count.EqualTo(1));
        sourceEdge = shape.Operands[0].FindSubshape(shape.Edges[0], null)[0].ToEdge();
        Assert.That(found[0].IsSame(shape.GetCreatedFaces(sourceEdge).Single()));
    }

    //--------------------------------------------------------------------------------------------------

}