using System.Collections.Generic;
using System.Linq;
using System.IO;
using Macad.Test.Utils;
using Macad.Common;
using Macad.Core;
using Macad.Core.Geom;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Modeling.Form;

[TestFixture]
public class ExtrudeTests
{
    const string _BasePath = @"Modeling\Form\Extrude";

    //--------------------------------------------------------------------------------------------------

    #region Sketch

    [Test]
    public void Simple()
    {
        var shape = TestGeomGenerator.CreateExtrude();
        Assert.That(shape, Is.Not.Null);

        shape.Depth = 2.5;

        AssertHelper.IsMade(shape);
        AssertHelper.IsSameModel(shape, Path.Combine(_BasePath, "Simple"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoDepth()
    {
        var shape = TestGeomGenerator.CreateExtrude();
        Assert.That(shape, Is.Not.Null);

        shape.Depth = 0;

        AssertHelper.IsMade(shape);
        AssertHelper.IsSameModel(shape, Path.Combine(_BasePath, "NoDepth"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Ring()
    {
        var shape = TestGeomGenerator.CreateExtrude(TestSketchGenerator.SketchType.Ring);
        Assert.That(shape, Is.Not.Null);

        shape.Depth = 2.5;

        AssertHelper.IsMade(shape);
        AssertHelper.IsSameModel(shape, Path.Combine(_BasePath, "Ring"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MultiCircle()
    {
        var shape = TestGeomGenerator.CreateExtrude(TestSketchGenerator.SketchType.MultiCircle);
        Assert.That(shape, Is.Not.Null);

        shape.Depth = 2.5;

        AssertHelper.IsMade(shape);
        AssertHelper.IsSameModel(shape, Path.Combine(_BasePath, "MultiCircle"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TransformedSketch()
    {
        var shape = TestGeomGenerator.CreateExtrude();
        Assert.That(shape, Is.Not.Null);

        shape.Depth = 2.5;
        shape.Body.Position = new Pnt(10, 0, 0);
        shape.Body.Rotation = new Quaternion(0, 45.0.ToRad(), 0);

        AssertHelper.IsMade(shape);
        AssertHelper.IsSameModel(shape, Path.Combine(_BasePath, "TransformedSketch"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Symmetric()
    {
        var shape = TestGeomGenerator.CreateExtrude();
        Assert.That(shape, Is.Not.Null);

        shape.Depth = 2.5;
        shape.Symmetric = true;

        AssertHelper.IsMade(shape);
        AssertHelper.IsSameModel(shape, Path.Combine(_BasePath, "Symmetric"));
    }


    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TransformedSketchSymmetric()
    {
        var shape = TestGeomGenerator.CreateExtrude();
        Assert.That(shape, Is.Not.Null);

        shape.Depth = 2.5;
        shape.Body.Position = new Pnt(10, 0, 0);
        shape.Body.Rotation = new Quaternion(0, 45.0.ToRad(), 0);
        shape.Symmetric = true;

        AssertHelper.IsMade(shape);
        AssertHelper.IsSameModel(shape, Path.Combine(_BasePath, "TransformedSketchSymmetric"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DoNotModifyEdges()
    {
        var sketch = new Macad.Core.Shapes.Sketch();
        var body = Body.Create(sketch);
        SketchBuilder sb = new(sketch);
        sb.StartPath(0, 0);
        sb.LineTo(0, 14);
        sb.LineTo(14, 14);
        sb.LineTo(24, 0);
        sb.LineTo(0, 0);
        sb.ClosePath();
        var mirror = Mirror.Create(body, sketch.GetSubshapeReference(SubshapeType.Edge, 0));
        var extrude = Extrude.Create(body);
        extrude.Depth = 10.0;
        var imprint = Imprint.Create(body, body.Shape.GetSubshapeReference(SubshapeType.Face, 7));
        imprint.Depth = 5.0;
        imprint.Mode = Imprint.ImprintMode.Lower;
        sb = new SketchBuilder(imprint.Sketch);
        sb.StartPath(12.0, 4.5);
        sb.LineTo(15.4, 7.0);
        sb.LineTo(20.0, 0.5);
        sb.LineTo(16.6, -2.0);
        sb.LineTo(12.0, 4.5);
        sb.ClosePath();

        Assert.That(body.Shape.Make(Shape.MakeFlags.None), Is.True);
        mirror.Invalidate();
        Assert.That(body.Shape.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel2D(mirror, Path.Combine(_BasePath, $"DoNotModifyEdges"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TransformedPlane()
    {
        var section = TestGeomGenerator.CreateCrossSection();
        var extrude = Extrude.Create(section.Body);
        Assert.That(extrude.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(extrude, Path.Combine(_BasePath, "TransformedPlane"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MultipleUnorderedPCurves()
    {
        var body = TestData.GetBodyFromBRep(@"SourceData\BRep\WallWithWindows.brep");
        var crossSection = CrossSection.Create(body, new Pln(new Quaternion(0, 70.0.ToRad(), 0).ToAx3(new Pnt(-25, 0, 13.54))));
        var extrude = Extrude.Create(body);
        Assert.That(extrude.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(extrude, Path.Combine(_BasePath, "MultipleUnorderedPCurves"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_Sketch()
    {
        var shape = TestGeomGenerator.CreateExtrude(startGuid: 1);
        Assert.That(shape, Is.Not.Null);
        shape.Depth = 2.5;
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(shape, allowedIndexBased: 0);
            AssertHelper.IsSameSubshapeReferences(shape, Path.Combine(_BasePath, "SubshapeReferences_Sketch"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_Sketch_MultipleFaces()
    {
        var shape = TestGeomGenerator.CreateExtrude(startGuid: 1, sketchType: TestSketchGenerator.SketchType.RectAndCircle);
        Assert.That(shape, Is.Not.Null);
        shape.Depth = 2.5;
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(shape, allowedIndexBased: 0);
            AssertHelper.IsSameSubshapeReferences(shape, Path.Combine(_BasePath, "SubshapeReferences_Sketch_MultipleFaces"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("The two faces are connected by two edges, both of them must be named")]
    public void SubshapeReferences_Sketch_TwoArcs()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        sketch.Guid = TestData.CreateGuid(1);
        var body = Body.Create(sketch);
        sketch.Points.Add(0, new Pnt2d(-5, 0));
        sketch.Points.Add(1, new Pnt2d(5, 0));
        sketch.Points.Add(2, new Pnt2d(0, 5));
        sketch.Points.Add(3, new Pnt2d(0, -3));
        sketch.Segments.Add(0, new SketchSegmentArc(0, 1, 2));
        sketch.Segments.Add(1, new SketchSegmentArc(1, 0, 3));

        var shape = Extrude.Create(body);
        shape.Guid = TestData.CreateGuid(2);
        shape.Depth = 2.5;
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(shape, allowedIndexBased: 0);
            AssertHelper.IsSameSubshapeReferences(shape, Path.Combine(_BasePath, "SubshapeReferences_Sketch_TwoArcs"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_SketchSymmetric()
    {
        var shape = TestGeomGenerator.CreateExtrude(startGuid: 1);
        Assert.That(shape, Is.Not.Null);
        shape.Depth = 2.5;
        shape.Symmetric = true;
        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(shape, allowedIndexBased: 0);
            AssertHelper.IsSameSubshapeReferences(shape, Path.Combine(_BasePath, "SubshapeReferences_SketchSymmetric"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Solid

    [Test]
    public void SolidFace()
    {
        var shape = TestGeomGenerator.CreateImprint();
        Assert.That(shape != null);

        var subshapeRef = shape.GetSubshapeReference(SubshapeType.Face, 7);
        var extrude = Extrude.Create(shape.Body, subshapeRef);

        AssertHelper.IsMade(extrude);
        AssertHelper.IsSameModel(extrude, Path.Combine(_BasePath, "SolidFace"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void SolidFaceNoMergeFaces()
    {
        var shape = TestGeomGenerator.CreateImprint();
        Assert.That(shape != null);

        var subshapeRef = shape.GetSubshapeReference(SubshapeType.Face, 7);
        var extrude = Extrude.Create(shape.Body, subshapeRef);
        extrude.MergeFaces = false;

        AssertHelper.IsMade(extrude);
        AssertHelper.IsSameModel(extrude, Path.Combine(_BasePath, "SolidFaceNoMergeFaces"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SolidFaceCut()
    {
        var shape = TestGeomGenerator.CreateImprint();
        Assert.That(shape != null);

        var subshapeRef = shape.GetSubshapeReference(SubshapeType.Face, 7);
        var extrude = Extrude.Create(shape.Body, subshapeRef);
        extrude.Depth = -2;

        AssertHelper.IsMade(extrude);
        AssertHelper.IsSameModel(extrude, Path.Combine(_BasePath, "SolidFaceCut"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CheckForEmptyResult()
    {
        var cyl = TestGeomGenerator.CreateCylinder();
        var extrude = Extrude.Create(cyl.Body, cyl.GetSubshapeReference(SubshapeType.Face, 0));
        Assert.That(extrude.Make(Shape.MakeFlags.None), Is.False);

        cyl.SegmentAngle = 160.0;
        Assert.That(extrude.Make(Shape.MakeFlags.None), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    static Extrude _CreateSolidExtrude(bool useImprint, double depth, bool mergeFaces)
    {
        Shape shape = useImprint ? TestGeomGenerator.CreateImprint(startGuid: 1) : TestGeomGenerator.CreateBox();
        if (!useImprint)
        {
            shape.Guid = TestData.CreateGuid(1);
        }
        Assert.That(shape.Make(Shape.MakeFlags.None));

        var extrude = Extrude.Create(shape.Body, shape.GetSubshapeReference(SubshapeType.Face, useImprint ? 7 : 0));
        extrude.Guid = TestData.CreateGuid(10);
        extrude.Depth = depth;
        extrude.MergeFaces = mergeFaces;
        Assert.That(extrude.Make(Shape.MakeFlags.None));
        return extrude;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_Solid([Values] bool useImprint, [Values(2, -0.5)] double depth, [Values] bool mergeFaces)
    {
        var extrude = _CreateSolidExtrude(useImprint, depth, mergeFaces);
        var name = $"SubshapeReferences_Solid_{(useImprint ? "Imprint" : "Box")}_{(depth > 0 ? "Raise" : "Cut")}{(mergeFaces ? "_Merge" : "")}";

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(extrude, allowedIndexBased: 0);
            AssertHelper.IsSameSubshapeReferences(extrude, Path.Combine(_BasePath, name));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_Solid_SurvivesDepthChange([Values] bool useImprint, [Values(2, -0.5)] double depth, [Values] bool mergeFaces)
    {
        var extrude = _CreateSolidExtrude(useImprint, depth, mergeFaces);

        AssertHelper.AreSubshapeReferencesStableAfterChange(extrude, () => extrude.Depth = depth * 1.05);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_Solid_SourceFacesSurvive([Values(2, -0.5)] double depth, [Values] bool mergeFaces)
    {
        var extrude = _CreateSolidExtrude(false, depth, mergeFaces);
        var source = (Shape)extrude.Predecessor;

        // All faces adjacent to the extruded one, and the opposite one
        for (int i = 1; i < 6; i++)
        {
            var reference = source.GetSubshapeReference(SubshapeType.Face, i);
            var found = extrude.FindSubshape(reference, null);
            Assert.That(found, Has.Count.EqualTo(1), reference.ToString());

            var sourceAxis = FaceAlgo.GetFaceCenterNormal(source.GetBRep().Faces()[i]);
            var axis = FaceAlgo.GetFaceCenterNormal(found[0].ToFace());
            Assert.That(axis.Direction.IsEqual(sourceAxis.Direction, 0.0001), reference.ToString());
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("Both segments have the same bounding box")]
    public void SubshapeReferences_Sketch_SameBoundingBox([Values] bool secondIsArc, [Values] bool reverseOrder)
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var body = Body.Create(sketch);
        var c = System.Math.Sqrt(0.5);
        sketch.Points.Add(0, new Pnt2d(0, 0));
        sketch.Points.Add(1, new Pnt2d(10, 10));
        sketch.Points.Add(2, new Pnt2d(10 * (1 - c), 10 * c));
        sketch.Points.Add(3, new Pnt2d(10 * c, 10 * (1 - c)));
        SketchSegment second = secondIsArc ? new SketchSegmentArc(1, 0, 3) : new SketchSegmentLine(1, 0);
        sketch.Segments.Add(reverseOrder ? 1 : 0, new SketchSegmentArc(0, 1, 2));
        sketch.Segments.Add(reverseOrder ? 0 : 1, second);

        var extrude = Extrude.Create(body);
        extrude.Depth = 5;
        Assert.That(extrude.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.HasValidSubshapeReferences(extrude);

        // The edges of the start face are taken over from the sketch
        foreach (var edge in sketch.GetBRep().Edges())
        {
            var found = extrude.FindSubshape(sketch.GetSubshapeReference(edge), null);
            Assert.That(found, Has.Count.EqualTo(1));
            Assert.That(found[0].CenterOfMass().Distance(edge.CenterOfMass()), Is.LessThan(0.001));
        }

        AssertHelper.AreSubshapeReferencesStableAfterChange(extrude, () =>
        {
            sketch.Points[1] = new Pnt2d(10.2, 10);
            sketch.Invalidate();
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("The neighbors of the extruded face are modified by the extrusion before they are merged")]
    public void SubshapeReferences_Solid_MergeWithModifiedFaces()
    {
        var box = new Box { DimensionX = 20, DimensionY = 20, DimensionZ = 10 };
        var body = Body.Create(box);
        var slot = TestGeomGenerator.CreateBody(new Box { DimensionX = 6, DimensionY = 30, DimensionZ = 8 }, new Pnt(7, -5, 5));
        var cut = BooleanCut.Create(body, new BodyShapeOperand(slot));
        var slotWall = cut.GetBRep().Faces().Single(face => face.CenterOfMass().Distance(new Pnt(7, 10, 7.5)) < 0.001);

        var extrude = Extrude.Create(body, cut.GetSubshapeReference(cut.GetBRep(), slotWall));
        extrude.Depth = 2;
        extrude.MergeFaces = true;
        Assert.That(extrude.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.HasValidSubshapeReferences(extrude);

        // The merged side face must be usable by the next modifier
        var sideFace = extrude.GetBRep().Faces().Single(face => System.Math.Abs(face.CenterOfMass().Y) < 0.001);
        var nextExtrude = Extrude.Create(body, extrude.GetSubshapeReference(extrude.GetBRep(), sideFace));
        nextExtrude.Depth = 1;
        Assert.That(nextExtrude.Make(Shape.MakeFlags.None), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_Solid_OnlyFindsResultSubshapes([Values(2, -0.5)] double depth)
    {
        var extrude = _CreateSolidExtrude(false, depth, false);
        var brep = extrude.GetBRep();
        List<TopoDS_Shape> subshapes = [.. brep.Faces(), .. brep.Edges(), .. brep.Vertices()];
        var references = subshapes.Select(extrude.GetSubshapeReference).ToList();

        extrude.MergeFaces = true;
        Assert.That(extrude.Make(Shape.MakeFlags.None), Is.True);
        brep = extrude.GetBRep();
        List<TopoDS_Shape> resultSubshapes = [.. brep.Faces(), .. brep.Edges(), .. brep.Vertices()];

        Assert.Multiple(() =>
        {
            foreach (var reference in references)
            {
                var found = extrude.FindSubshape(reference, null) ?? [];
                Assert.That(found.All(resultSubshapes.ContainsSame), reference.ToString());
            }
        });
    }

    //--------------------------------------------------------------------------------------------------

    #endregion


}