using System.IO;
using Macad.Common;
using Macad.Core;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;
using Macad.Core.Geom;
using System.Linq;

namespace Macad.Test.Core.Modeling.Form;

[TestFixture]
public class PipeTests
{
    const string _BasePath = @"Modeling\Form\Pipe";

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SingleLineSegment()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.Line(0, 0, 10, 0);

        var pipe = Pipe.Create(body);
        Assert.That(pipe, Is.Not.Null);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "SingleLineSegment")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Rectangle()
    {
        var sketch = TestSketchGenerator.CreateRectangle(10, 5);

        var pipe = Pipe.Create(sketch.Body);
        Assert.That(pipe, Is.Not.Null);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "Rectangle")), Is.True);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CircleOfArcs()
    {
        var sketch = TestSketchGenerator.CreateCircleWithArcs(10, 4);

        var pipe = Pipe.Create(sketch.Body);
        Assert.That(pipe, Is.Not.Null);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "CircleOfArcs")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MultipleSegments()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.Line(0, 0, 0, 10);
        sb.Arc(10, 0, 8, 10, 5, 3);
        sb.Circle(20, 0, 5);
        sb.EllipticalArc(30, 0, 25, 10, 30, 4);
        sb.Ellipse(45, 0, 48, 8, 42, 0);
        sb.Bezier(55, 0, 55, 10, 58, 6);

        var pipe = Pipe.Create(body);
        Assert.That(pipe, Is.Not.Null);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "MultipleSegments")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PolyPathG0()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.StartPath(0, 0);
        sb.LineTo(10, 0);
        sb.LineTo(15, 5);
        sb.LineTo(25, 10);
        sb.LineTo(20, 0);

        var pipe = Pipe.Create(body);
        Assert.That(pipe, Is.Not.Null);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "PolyPathG0")), Is.True);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void VaryBendRadius()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.StartPath(0, 0);
        sb.LineTo(10, 0);
        sb.LineTo(15, 5);
        sb.LineTo(25, 10);
        sb.LineTo(20, 0);

        var pipe = Pipe.Create(body);

        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "VaryBendRadius01")), Is.True);

        pipe.Flags = pipe.Flags.Removed(Pipe.PipeFlags.AutoBendRadius);
        pipe.BendRadius = 0.5;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "VaryBendRadius02")), Is.True);

        pipe.SizeX = 1.5;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "VaryBendRadius03")), Is.True);

        pipe.Flags = pipe.Flags.Added(Pipe.PipeFlags.AutoBendRadius);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "VaryBendRadius04")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ProfileCircle()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.StartPath(0, 0);
        sb.LineTo(10, 0);
        sb.LineTo(15, 5);
        sb.LineTo(25, 10);
        sb.LineTo(20, 0);

        var pipe = Pipe.Create(body);

        pipe.SizeX = 1.0;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileCircle01")), Is.True);

        pipe.SizeX = 2.0;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileCircle02")), Is.True);

        pipe.Flags = pipe.Flags.Removed(Pipe.PipeFlags.SymmetricProfile);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileCircle03")), Is.True);

        pipe.SizeX = 1.0;
        pipe.SizeY = 2.0;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileCircle04")), Is.True);

        pipe.Flags = pipe.Flags.Added(Pipe.PipeFlags.SymmetricProfile);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileCircle05")), Is.True);

        pipe.Flags = pipe.Flags.Removed(Pipe.PipeFlags.SymmetricProfile);
        pipe.Rotation = 20;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileCircle06")), Is.True);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ProfileHollowCircle()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.StartPath(0, 0);
        sb.LineTo(10, 0);
        sb.LineTo(15, 5);
        sb.LineTo(25, 10);
        sb.LineTo(20, 0);

        var pipe = Pipe.Create(body);
        pipe.Profile = Pipe.ProfileType.HollowCircle;

        pipe.SizeX = 0.5;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileHollowCircle01")), Is.True);

        pipe.Flags = pipe.Flags.Removed(Pipe.PipeFlags.SymmetricProfile);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileHollowCircle02")), Is.True);

        pipe.SizeX = 1.5;
        pipe.Thickness = 0.2;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileHollowCircle03")), Is.True);

        // Too thick
        pipe.SizeX = 1.5;
        pipe.Thickness = 1.0;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileHollowCircle04")), Is.True);
    }
                
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ProfileRectangle()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.StartPath(0, 0);
        sb.LineTo(10, 0);
        sb.LineTo(15, 5);
        sb.LineTo(25, 10);
        sb.LineTo(20, 0);

        var pipe = Pipe.Create(body);
        pipe.Profile = Pipe.ProfileType.Rectangle;

        pipe.SizeX = 0.5;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileRectangle01")), Is.True);

        pipe.Flags = pipe.Flags.Removed(Pipe.PipeFlags.SymmetricProfile);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileRectangle02")), Is.True);

        pipe.SizeX = 1.5;
        pipe.Flags = pipe.Flags.Added(Pipe.PipeFlags.SymmetricProfile);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileRectangle03")), Is.True);

        pipe.Flags = pipe.Flags.Removed(Pipe.PipeFlags.SymmetricProfile);
        pipe.Rotation = 20;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileRectangle04")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ProfileHollowRectangle()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.StartPath(0, 0);
        sb.LineTo(10, 0);
        sb.LineTo(15, 5);
        sb.LineTo(25, 10);
        sb.LineTo(20, 0);

        var pipe = Pipe.Create(body);
        pipe.Profile = Pipe.ProfileType.HollowRectangle;

        pipe.SizeX = 0.5;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileHollowRectangle01")), Is.True);

        pipe.Flags = pipe.Flags.Removed(Pipe.PipeFlags.SymmetricProfile);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileHollowRectangle02")), Is.True);

        pipe.SizeX = 1.5;
        pipe.Thickness = 0.2;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileHollowRectangle03")), Is.True);

        // Too thick
        pipe.SizeX = 1.5;
        pipe.Thickness = 1.0;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileHollowRectangle04")), Is.True);
    }
                
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ProfileCustom()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.StartPath(0, 0);
        sb.LineTo(10, 0);
        sb.LineTo(15, 5);
        sb.LineTo(25, 10);
        sb.LineTo(20, 0);

        var profile = Macad.Core.Shapes.Sketch.Create();
        sb = new SketchBuilder(profile);
        sb.StartPath(-0.5, -0.5);
        sb.LineTo(0, 0.5);
        sb.LineTo(0.5, -0.5);
        sb.LineTo(-0.5, -0.5);
        sb.ClosePath();

        var pipe = Pipe.Create(body, profile);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "ProfileCustom01")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    // The profile is the sketch of another body, which is placed away from the path. The profile's sketch origin
    // is placed at the path start, the placement of the profile body must neither be applied on top of that
    // nor be changed by making the pipe.
    [Test]
    public void ProfileCustomFromPlacedSketchBody()
    {
        var path = Macad.Core.Shapes.Sketch.Create();
        var body = Body.Create(path);
        new SketchBuilder(path).Line(0, 0, 50, 0);

        var profile = Macad.Core.Shapes.Sketch.Create();
        var center = profile.AddPoint(new Pnt2d(0, 0));
        var rim = profile.AddPoint(new Pnt2d(0, 2));
        profile.AddSegment(new SketchSegmentCircle(center, rim));
        var profileBody = Body.Create(profile);
        profileBody.Position = new Pnt(100, 30, 7);
        profileBody.Rotation = new Quaternion(0.3, 0.2, 0.1);
        var profileBoundsBefore = profile.GetTransformedBRep().BoundingBox();

        var pipe = Pipe.Create(body, new BodyShapeOperand(profileBody));
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);

        var pipeBRep = pipe.GetTransformedBRep();
        Assert.That(pipeBRep.Volume(), Is.EqualTo(System.Math.PI * 2 * 2 * 50).Within(1e-2));
        var bounds = pipeBRep.BoundingBox().MinMax();
        Assert.That(bounds.minX, Is.EqualTo(0).Within(1e-3), pipeBRep.BoundingBox().ToRoundedString());
        Assert.That(bounds.maxX, Is.EqualTo(50).Within(1e-3), pipeBRep.BoundingBox().ToRoundedString());
        Assert.That(System.Math.Abs(bounds.minY) + System.Math.Abs(bounds.maxY), Is.EqualTo(4).Within(1e-2), pipeBRep.BoundingBox().ToRoundedString());
        Assert.That(System.Math.Abs(bounds.minZ) + System.Math.Abs(bounds.maxZ), Is.EqualTo(4).Within(1e-2), pipeBRep.BoundingBox().ToRoundedString());

        Assert.That(profile.BoundToPlane, Is.Null, "The sketch of another body must not be bound to the path plane.");
        var profileBoundsAfter = profile.GetTransformedBRep().BoundingBox();
        Assert.That(profileBoundsAfter.IsSameBounds(profileBoundsBefore, 1e-6), Is.True,
                      $"Profile body moved from {profileBoundsBefore.ToRoundedString()} to {profileBoundsAfter.ToRoundedString()}");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeTooShortToBend()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.StartPath(0, 0);
        sb.LineTo(10, 0);
        sb.LineTo(15, 5);
        sb.LineTo(16, 5);
        sb.LineTo(10, -1);

        var pipe = Pipe.Create(body);
        pipe.Flags = pipe.Flags.Removed(Pipe.PipeFlags.AutoBendRadius);
        pipe.BendRadius = 1.0;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "EdgeTooShortToBend01")), Is.True);

        pipe.BendRadius = 3.0;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "EdgeTooShortToBend02")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UnsortedSpineSegments()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.Line(15, 5, 25, 10); // 3 - 0-1
        sb.Line(10, 0, 15, 5);  // 2 - 2-3
        sb.Line(25, 10, 20, 0); // 4 - 4-5
        sb.Line(0, 0, 10, 0);   // 1 - 6-7
        sketch.MergePoints(2,7);
        sketch.MergePoints(0,3);
        sketch.MergePoints(4,1);

        var pipe = Pipe.Create(body);
        Assert.That(pipe, Is.Not.Null);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "UnsortedSpineSegments01")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void NonLinePathG0()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.StartPath(0, 0);
        sb.ArcTo(10, 0, 5, 2);
        sb.BezierTo(20, 0, 15, -10);
        sb.LineTo(30, 0);
        sb.LineTo(35, 5);

        var pipe = Pipe.Create(body);
        Assert.That(pipe, Is.Not.Null);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "NonLinePathG0")), Is.True);
    }
        
    //--------------------------------------------------------------------------------------------------
                        
    [Test]
    public void SpineStartOffset()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.StartPath(40, -165);
        sb.LineTo(   48, -110);
        sb.LineTo(  105, -116);
        sb.LineTo(  160,  -80);
        sb.LineTo(  112,  -30);
        sb.LineTo(   73,  -25);

        var pipe = Pipe.Create(body);
        pipe.Profile = Pipe.ProfileType.Rectangle;
        pipe.SizeX = 3.0;

/*            pipe.Profile = Pipe.ProfileType.Circle;
            Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
            Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "SpineStartOffset01")), Is.True);*/

        pipe.Profile = Pipe.ProfileType.Rectangle;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "SpineStartOffset02")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void InitCustomProfile()
    {
        var pipe = TestGeomGenerator.CreatePipe();
        pipe.InitCustomProfile();
        pipe.Profile = Pipe.ProfileType.Custom;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(pipe.Operands.Count, Is.EqualTo(2));
        AssertHelper.IsSameModel2D(pipe.Operands[1].GetBRep(Ax3.XOY), Path.Combine(_BasePath, "InitCustomProfile01"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AutoBendRadiusWithSymmetric()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        SketchBuilder sb = new(sketch);
        sb.StartPath(-2.00, -0.54);
        sb.LineTo(-3.00, -0.50);
        sb.LineTo(-3.17, -0.06);
        sb.LineTo(-3.18, 0.06);
        sb.LineTo(-3.00, 0.52);
        sb.LineTo(-2.00, 0.55);
        var body = Body.Create(sketch);
        var pipe = Pipe.Create(body);
        pipe.SizeX = 0.05;
        pipe.Flags = Pipe.PipeFlags.SymmetricProfile | Pipe.PipeFlags.AutoBendRadius;
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(pipe, Path.Combine(_BasePath, "AutoBendRadiusWithSymmetric01")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_FromSketch()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        sketch.Guid = TestData.CreateGuid(1);
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.StartPath(0, 0);
        sb.LineTo(10, 0);
        sb.LineTo(15, 5);
        sb.LineTo(25, 10);
        
        var profile = Macad.Core.Shapes.Sketch.Create();
        profile.Guid = TestData.CreateGuid(2);
        sb = new SketchBuilder(profile);
        sb.StartPath(-0.5, -0.5);
        sb.LineTo(0, 0.5);
        sb.LineTo(0.5, -0.5);
        sb.LineTo(-0.5, -0.5);
        sb.ClosePath();

        var pipe = Pipe.Create(body, profile);
        pipe.Guid = TestData.CreateGuid(10);
        Assert.That(pipe, Is.Not.Null);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(pipe, allowedIndexBased: 0);
            AssertHelper.IsSameSubshapeReferences(pipe, Path.Combine(_BasePath, "SubshapeReferences_FromSketch"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_FromProfile()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        sketch.Guid = TestData.CreateGuid(1);
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.StartPath(0, 0);
        sb.LineTo(10, 0);
        sb.LineTo(15, 5);
        sb.LineTo(25, 10);

        var pipe = Pipe.Create(body);
        pipe.Guid = TestData.CreateGuid(10);
        pipe.Profile = Pipe.ProfileType.HollowRectangle;
        Assert.That(pipe, Is.Not.Null);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(pipe, allowedIndexBased: 0);
            AssertHelper.IsSameSubshapeReferences(pipe, Path.Combine(_BasePath, "SubshapeReferences_FromProfile"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_MultipleSegments()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        sketch.Guid = TestData.CreateGuid(1);
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.Line(0, 0, 0, 10);
        sb.Arc(10, 0, 8, 10, 5, 3);
        sb.Circle(20, 0, 5);
        sb.EllipticalArc(30, 0, 25, 10, 30, 4);
        sb.Ellipse(45, 0, 48, 8, 42, 0);
        sb.Bezier(55, 0, 55, 10, 58, 6);

        var pipe = Pipe.Create(body);
        pipe.Guid = TestData.CreateGuid(10);
        Assert.That(pipe, Is.Not.Null);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(pipe, allowedIndexBased: 0);
            AssertHelper.IsSameSubshapeReferences(pipe, Path.Combine(_BasePath, "SubshapeReferences_MultipleSegments"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("The names must not pile up when the shape is made again, and all of them must lead to the current shape")]
    public void SubshapeReferences_SurviveRemake()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.Circle(0, 0, 5);
        var pipe = Pipe.Create(body);
        Assert.That(pipe.Make(Shape.MakeFlags.None));
        var references = pipe.GetBRep().Faces().Cast<TopoDS_Shape>().Concat(pipe.GetBRep().Edges())
                             .Select(shape => pipe.GetSubshapeReference(pipe.GetBRep(), shape)).ToList();
        var firstFaceRef = new SubshapeReference(SubshapeType.Face, pipe.Guid, "First", 0);

        for (int i = 0; i < 3; i++)
        {
            pipe.SizeX *= 1.1;
            Assert.That(pipe.Make(Shape.MakeFlags.None));

            var subshapes = pipe.GetBRep().Faces().Cast<TopoDS_Shape>().Concat(pipe.GetBRep().Edges()).ToList();
            foreach (var reference in references)
            {
                var found = pipe.FindSubshape(reference, null);
                Assert.That(found, Has.Count.EqualTo(1), reference.ToString());
                Assert.That(subshapes.Any(found[0].IsSame), reference.ToString());
            }

            // A closed pipe has no face at start
            Assert.That(pipe.FindSubshape(firstFaceRef, null), Is.Null.Or.Empty);
        }
    }

    //--------------------------------------------------------------------------------------------------

}