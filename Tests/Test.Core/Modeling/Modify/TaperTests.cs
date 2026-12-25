using System;
using System.IO;
using Macad.Test.Utils;
using Macad.Core;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Modeling.Modify;

[TestFixture]
public class TaperTests
{
    const string _BasePath = @"Modeling\Modify\Taper";

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BoxByEdge()
    {
        var box = TestGeomGenerator.CreateBox();
        var face = box.GetSubshapeReference(SubshapeType.Face, 1);
        var edge = box.GetSubshapeReference(SubshapeType.Edge, 4);
        var taper = Taper.Create(box.Body, face, edge, 22.5);

        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "BoxByEdge"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BoxByReversedEdge()
    {
        var box = TestGeomGenerator.CreateBox();
        var face = box.GetSubshapeReference(SubshapeType.Face, 0);
        var edge = box.GetSubshapeReference(SubshapeType.Edge, 2);
        var taper = Taper.Create(box.Body, face, edge, 22.5);

        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "BoxByReversedEdge"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BoxByVertex()
    {
        var box = TestGeomGenerator.CreateBox();
        var face = box.GetSubshapeReference(SubshapeType.Face, 1);
        var vertex = box.GetSubshapeReference(SubshapeType.Vertex, 5);
        var taper = Taper.Create(box.Body, face, vertex, 22.5);

        // Edge orientation is Rev, Fwd
        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "BoxByVertex1"));

        // Edge orientation is Rev, Rev
        taper.BaseEdgeOrVertex = box.GetSubshapeReference(SubshapeType.Vertex, 4);
        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "BoxByVertex2"));

        // Edge orientation is Rev, Fwd
        taper.BaseEdgeOrVertex = box.GetSubshapeReference(SubshapeType.Vertex, 6);
        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "BoxByVertex3"));

        // Edge orientation is Fwd, Fwd
        taper.BaseEdgeOrVertex = box.GetSubshapeReference(SubshapeType.Vertex, 7);
        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "BoxByVertex4"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BoxByEdgeAdd()
    {
        var box = TestGeomGenerator.CreateBox();
        var face = box.GetSubshapeReference(SubshapeType.Face, 1);
        var edge = box.GetSubshapeReference(SubshapeType.Edge, 4);
        var taper = Taper.Create(box.Body, face, edge, -22.5);

        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "BoxByEdgeAdd"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CurvedEdges()
    {
        var cylinder = Cylinder.Create(10, 10);
        cylinder.SegmentAngle = 270;
        Body.Create(cylinder);

        var face = cylinder.GetSubshapeReference(SubshapeType.Face, 1);
        var edge = cylinder.GetSubshapeReference(SubshapeType.Edge, 0);
        var taper = Taper.Create(cylinder.Body, face, edge, 22.5);
        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "CurvedEdges1"));

        edge = cylinder.GetSubshapeReference(SubshapeType.Edge, 4);
        taper.BaseEdgeOrVertex = edge;
        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "CurvedEdges2"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CylinderCap()
    {
        var cylinder = Cylinder.Create(10, 10);
        Body.Create(cylinder);

        var face = cylinder.GetSubshapeReference(SubshapeType.Face, 1);
        var edge = cylinder.GetSubshapeReference(SubshapeType.Edge, 0);
        var taper = Taper.Create(cylinder.Body, face, edge, 22.5);

        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "CylinderCap"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CylinderSurface()
    {
        var cylinder = Cylinder.Create(10, 10);
        Body.Create(cylinder);

        var face = cylinder.GetSubshapeReference(SubshapeType.Face, 0);
        var edge = cylinder.GetSubshapeReference(SubshapeType.Edge, 2);
        var taper = Taper.Create(cylinder.Body, face, edge, 22.5);

        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "CylinderSurface"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CylinderSurfaceOffset()
    {
        var cylinder = Cylinder.Create(10, 10);
        Body.Create(cylinder);

        var face = cylinder.GetSubshapeReference(SubshapeType.Face, 0);
        var edge = cylinder.GetSubshapeReference(SubshapeType.Edge, 2);
        var taper = Taper.Create(cylinder.Body, face, edge, 22.5);
        taper.Offset = 2;

        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "CylinderSurfaceOffset"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BoxByEdgeOffset()
    {
        var box = TestGeomGenerator.CreateBox();
        var face = box.GetSubshapeReference(SubshapeType.Face, 1);
        var edge = box.GetSubshapeReference(SubshapeType.Edge, 4);
        var taper = Taper.Create(box.Body, face, edge, 22.5);
        taper.Offset = 2;

        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "BoxByEdgeOffset"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void BoxByEdgeOffsetReversed()
    {
        var box = TestGeomGenerator.CreateBox();
        var face = box.GetSubshapeReference(SubshapeType.Face, 5);
        var edge = box.GetSubshapeReference(SubshapeType.Edge, 9);
        var taper = Taper.Create(box.Body, face, edge, 22.5);
        taper.Offset = 2;

        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "BoxByEdgeOffsetReversed"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BoxByVertexOffset()
    {
        var box = TestGeomGenerator.CreateBox();
        var face = box.GetSubshapeReference(SubshapeType.Face, 1);
        var vertex = box.GetSubshapeReference(SubshapeType.Vertex, 5);
        var taper = Taper.Create(box.Body, face, vertex, 22.5);
        taper.Offset = 2;

        // Edge orientation is Rev, Fwd
        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "BoxByVertexOffset1"));

        // Edge orientation is Rev, Rev
        taper.BaseEdgeOrVertex = box.GetSubshapeReference(SubshapeType.Vertex, 4);
        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "BoxByVertexOffset2"));

        // Edge orientation is Rev, Fwd
        taper.BaseEdgeOrVertex = box.GetSubshapeReference(SubshapeType.Vertex, 6);
        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "BoxByVertexOffset3"));

        // Edge orientation is Fwd, Fwd
        taper.BaseEdgeOrVertex = box.GetSubshapeReference(SubshapeType.Vertex, 7);
        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "BoxByVertexOffset4"));

        // Face orientation is Rev
        taper.Face = box.GetSubshapeReference(SubshapeType.Face, 2);
        taper.BaseEdgeOrVertex = box.GetSubshapeReference(SubshapeType.Vertex, 0);
        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "BoxByVertexOffset5"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeParameter()
    {
        var cylinder = Cylinder.Create(10, 10);
        Body.Create(cylinder);

        var face = cylinder.GetSubshapeReference(SubshapeType.Face, 1);
        var edge = cylinder.GetSubshapeReference(SubshapeType.Edge, 0);
        var taper = Taper.Create(cylinder.Body, face, edge, 22.5);
        taper.BaseParameter = 0.0;

        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "EdgeParameter"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void ConcaveVertex()
    {
        var body = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "BoxJointShape_Source.brep"));

        var face = body.Shape.GetSubshapeReference(SubshapeType.Face, 13);
        var vertex = body.Shape.GetSubshapeReference(SubshapeType.Vertex, 16);
        var taper = Taper.Create(body, face, vertex, 3.0);

        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "ConcaveVertex"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BoxByEdgeOffsetTwice()
    {
        var box = TestGeomGenerator.CreateBox();
        var face = box.GetSubshapeReference(SubshapeType.Face, 1);
        var edge = box.GetSubshapeReference(SubshapeType.Edge, 4);
        var taper = Taper.Create(box.Body, face, edge, 22.5);
        taper.Offset = 2;

        face = taper.GetSubshapeReference(SubshapeType.Face, 6);
        Assert.That(face, Is.Not.Null);
        edge = taper.GetSubshapeReference(SubshapeType.Edge, 12);
        Assert.That(edge, Is.Not.Null);
        var taper2 = Taper.Create(box.Body, face, edge, 22.5);
        taper2.Offset = 3;

        Assert.That(taper2.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper2, Path.Combine(_BasePath, "BoxByEdgeOffsetTwice"));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Propagate()
    {
        var body = TestGeomGenerator.CreateBox().Body;
        var extrude = Extrude.Create(body, body.Shape.GetSubshapeReference(SubshapeType.Face, 1));
        extrude.MergeFaces = false;
        var face = extrude.GetSubshapeReference(SubshapeType.Face, 1);
        var edge = extrude.GetSubshapeReference(SubshapeType.Edge, 4);
        var taper = Taper.Create(body, face, edge, 22.5);

        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "Propagate"));   
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void PropagateWithOffset()
    {
        var body = TestGeomGenerator.CreateBox().Body;
        var extrude = Extrude.Create(body, body.Shape.GetSubshapeReference(SubshapeType.Face, 1));
        extrude.MergeFaces = false;
        var face = extrude.GetSubshapeReference(SubshapeType.Face, 1);
        var edge = extrude.GetSubshapeReference(SubshapeType.Edge, 4);
        var taper = Taper.Create(body, face, edge, 22.5);
        taper.Offset = 1.0;

        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "PropagateWithOffset"));   
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PropagateComplex()
    {
        var body = TestGeomGenerator.CreateBox().Body;
        var cyl= TestGeomGenerator.CreateCylinder();
        cyl.Radius = 5.0;
        cyl.Body.Position = new Pnt(5.0, 0, 0);
        var fuse = BooleanFuse.Create(body, cyl);
        var face = fuse.GetSubshapeReference(SubshapeType.Face, 2);
        var edge = fuse.GetSubshapeReference(SubshapeType.Edge, 7);
        var taper = Taper.Create(body, face, edge, 22.5);
        taper.Offset = 1.0;

        Assert.That(taper.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(taper, Path.Combine(_BasePath, "PropagateComplex"));   
    }

    //--------------------------------------------------------------------------------------------------

    static Taper _CreateForSubshapeReferences(string source)
    {
        Shape shape;
        int face, baseIndex;
        double offset = source.EndsWith("Offset") ? 2.0 : 0.0;
        var baseType = SubshapeType.Edge;

        var box = TestGeomGenerator.CreateBox();
        box.Guid = TestData.CreateGuid(1);

        switch (source)
        {
            case "Box":
            case "BoxOffset":
                (shape, face, baseIndex) = (box, 1, 4);
                break;

            case "BoxVertexOffset":
                (shape, face, baseIndex) = (box, 1, 5);
                baseType = SubshapeType.Vertex;
                break;

            case "Cylinder":
            case "CylinderOffset":
                var cylinder = Cylinder.Create(10, 10);
                cylinder.Guid = TestData.CreateGuid(1);
                Body.Create(cylinder);
                (shape, face, baseIndex) = (cylinder, 0, 2);
                break;

            case "PropagateOffset":
                var extrude = Extrude.Create(box.Body, box.GetSubshapeReference(SubshapeType.Face, 1));
                extrude.Guid = TestData.CreateGuid(2);
                extrude.MergeFaces = false;
                (shape, face, baseIndex) = (extrude, 1, 4);
                break;

            case "PropagateComplexOffset":
                var tool = TestGeomGenerator.CreateCylinder();
                tool.Guid = TestData.CreateGuid(3);
                tool.Radius = 5.0;
                tool.Body.Position = new Pnt(5.0, 0, 0);
                var fuse = BooleanFuse.Create(box.Body, tool);
                fuse.Guid = TestData.CreateGuid(2);
                (shape, face, baseIndex) = (fuse, 2, 7);
                break;

            default:
                throw new ArgumentException(source);
        }

        var taper = Taper.Create(shape.Body, shape.GetSubshapeReference(SubshapeType.Face, face), shape.GetSubshapeReference(baseType, baseIndex), 10.0);
        taper.Guid = TestData.CreateGuid(10);
        taper.Offset = offset;
        Assert.That(taper.Make(Shape.MakeFlags.None));
        return taper;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences([Values("Box", "BoxOffset", "BoxVertexOffset", "Cylinder", "CylinderOffset", "PropagateOffset", "PropagateComplexOffset")] string source)
    {
        var taper = _CreateForSubshapeReferences(source);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(taper, allowedIndexBased: 0);
            AssertHelper.IsSameSubshapeReferences(taper, Path.Combine(_BasePath, $"SubshapeReferences_{source}"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_SurviveChange([Values("Box", "BoxOffset", "BoxVertexOffset", "Cylinder", "CylinderOffset", "PropagateOffset", "PropagateComplexOffset")] string source)
    {
        var taper = _CreateForSubshapeReferences(source);

        AssertHelper.AreSubshapeReferencesStableAfterChange(taper, () =>
        {
            taper.Angle *= 1.02;
            taper.Offset *= 1.05;
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("Without offset, nothing is split and all subshapes of the source must be found in the result")]
    public void SubshapeReferences_SourceSurvives([Values("Box", "Cylinder")] string source)
    {
        var taper = _CreateForSubshapeReferences(source);
        AssertHelper.HasSameSubshapeReferencesAsSource(taper);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("The tapered faces keep their direction, so that they are included in the check")]
    public void SubshapeReferences_SurviveOffsetChange([Values("BoxOffset", "BoxVertexOffset", "CylinderOffset", "PropagateOffset", "PropagateComplexOffset")] string source)
    {
        var taper = _CreateForSubshapeReferences(source);

        AssertHelper.AreSubshapeReferencesStableAfterChange(taper, () => taper.Offset *= 1.1);
    }

    //--------------------------------------------------------------------------------------------------

}