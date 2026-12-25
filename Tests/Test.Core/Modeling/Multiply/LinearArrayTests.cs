using Macad.Core;
using Macad.Core.Shapes;
using Macad.Test.Utils;
using NUnit.Framework;
using System.IO;
using System.Linq;

namespace Macad.Test.Core.Modeling.Multiply;

[TestFixture]
public class LinearArrayTests
{
    const string _BasePath = @"Modeling\Multiply\LinearArray";

    //--------------------------------------------------------------------------------------------------

    #region Sketch

    [Test]
    public void SketchDefault()
    {
        var sketch = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.SimpleAsymmetric, true);

        var array = LinearArray.Create(sketch.Body);
        array.Quantity1 = 4;
        array.Distance1 = 10;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Quantity2 = 3;
        array.Distance2 = 25;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Sketch));
        AssertHelper.IsSameModel2D(array, Path.Combine(_BasePath, "SketchDefault"));

        // Ensure that original shape is still unmodified
        AssertHelper.IsSameModel2D(sketch, Path.Combine(_BasePath, "SketchDefaultUnmodified"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SketchExtent()
    {
        var sketch = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.SimpleAsymmetric, true);

        var array = LinearArray.Create(sketch.Body);
        array.Quantity1 = 4;
        array.Distance1 = 30;
        array.DistanceMode1 = LinearArray.DistanceMode.Extent;
        array.Quantity2 = 3;
        array.Distance2 = 50;
        array.DistanceMode2 = LinearArray.DistanceMode.Extent;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Sketch));
        AssertHelper.IsSameModel2D(array, Path.Combine(_BasePath, "SketchExtent"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SketchSpacing()
    {
        var sketch = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.SimpleAsymmetric, true);

        var array = LinearArray.Create(sketch.Body);
        array.Quantity1 = 4;
        array.Distance1 = 5;
        array.DistanceMode1 = LinearArray.DistanceMode.Spacing;
        array.Quantity2 = 3;
        array.Distance2 = 5;
        array.DistanceMode2 = LinearArray.DistanceMode.Spacing;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Sketch));
        AssertHelper.IsSameModel2D(array, Path.Combine(_BasePath, "SketchSpacing"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SketchOverallExtent()
    {
        var sketch = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.SimpleAsymmetric, true);

        var array = LinearArray.Create(sketch.Body);
        array.Quantity1 = 4;
        array.Distance1 = 100;
        array.DistanceMode1 = LinearArray.DistanceMode.OverallExtent;
        array.Quantity2 = 3;
        array.Distance2 = 100;
        array.DistanceMode2 = LinearArray.DistanceMode.OverallExtent;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Sketch));
        AssertHelper.IsSameModel2D(array, Path.Combine(_BasePath, "SketchOverallExtent"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SketchBorder()
    {
        var sketch = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.SimpleAsymmetric, true);

        var array = LinearArray.Create(sketch.Body);
        array.Quantity1 = 4;
        array.Distance1 = 10;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Quantity2 = 3;
        array.Distance2 = 25;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        array.Border = true;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Sketch));
        AssertHelper.IsSameModel2D(array, Path.Combine(_BasePath, "SketchBorder"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SketchAlignCenter()
    {
        var sketch = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.SimpleAsymmetric, true);

        var array = LinearArray.Create(sketch.Body);
        array.Quantity1 = 4;
        array.Distance1 = 10;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Alignment1 = LinearArray.AlignmentMode.Center;
        array.Quantity2 = 3;
        array.Distance2 = 25;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        array.Alignment2 = LinearArray.AlignmentMode.Center;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Sketch));
        AssertHelper.IsSameModel2D(array, Path.Combine(_BasePath, "SketchAlignCenter"));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SketchAlignLast()
    {
        var sketch = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.SimpleAsymmetric, true);

        var array = LinearArray.Create(sketch.Body);
        array.Quantity1 = 4;
        array.Distance1 = 10;
        array.Alignment1 = LinearArray.AlignmentMode.Last;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Quantity2 = 3;
        array.Distance2 = 25;
        array.Alignment2 = LinearArray.AlignmentMode.Last;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Sketch));
        AssertHelper.IsSameModel2D(array, Path.Combine(_BasePath, "SketchAlignLast"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SketchRotation()
    {
        var sketch = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.SimpleAsymmetric, true);

        var array = LinearArray.Create(sketch.Body);
        array.Quantity1 = 4;
        array.Distance1 = 10;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Quantity2 = 3;
        array.Distance2 = 25;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        array.Rotation = 45;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Sketch));
        AssertHelper.IsSameModel2D(array, Path.Combine(_BasePath, "SketchRotation"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void SketchRotationAlignCenter()
    {
        var sketch = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.SimpleAsymmetric, true);

        var array = LinearArray.Create(sketch.Body);
        array.Quantity1 = 4;
        array.Distance1 = 10;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Alignment1 = LinearArray.AlignmentMode.Center;
        array.Quantity2 = 3;
        array.Distance2 = 25;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        array.Alignment2 = LinearArray.AlignmentMode.Center;
        array.Rotation = 45;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Sketch));
        AssertHelper.IsSameModel2D(array, Path.Combine(_BasePath, "SketchRotationAlignCenter"));
    }

    //--------------------------------------------------------------------------------------------------
            
    [Test]
    public void SketchTransformedPlane()
    {
        var section = TestGeomGenerator.CreateCrossSection();
        var array = LinearArray.Create(section.Body);
        array.Quantity1 = 4;
        array.Distance1 = 10;
        array.DistanceMode1 = LinearArray.DistanceMode.Spacing;
        array.Quantity2 = 3;
        array.Distance2 = 25;
        array.DistanceMode2 = LinearArray.DistanceMode.Spacing;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel2D(array, Path.Combine(_BasePath, "SketchTransformedPlane"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("Every subshape of every array copy must get an order-independent composite reference")]
    public void SketchSubshapeReferences()
    {
        var sketch = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.SimpleAsymmetric, true);
        sketch.Guid = TestData.CreateGuid(1);

        var array = LinearArray.Create(sketch.Body);
        array.Guid = TestData.CreateGuid(10);
        array.Quantity1 = 3;
        array.Distance1 = 25;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Quantity2 = 2;
        array.Distance2 = 30;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);

        AssertHelper.HasValidSubshapeReferences(array);
        AssertHelper.IsSameSubshapeReferences(array, Path.Combine(_BasePath, "SketchSubshapeReferences"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("Referencing a subshape of the original sketch must return the same subshape for all instances")]
    public void SketchAllInstancesInModifiedList()
    {
        var sketch = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.SimpleAsymmetric, true);
        sketch.Guid = TestData.CreateGuid(1);

        var array = LinearArray.Create(sketch.Body);
        array.Quantity1 = 3;
        array.Distance1 = 25;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Quantity2 = 2;
        array.Distance2 = 30;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        array.Guid = TestData.CreateGuid(2);
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);

        var subshapes = array.FindSubshape(new SubshapeReference(SubshapeType.Edge, sketch.Guid, "seg", 0), null);
        Assert.That(subshapes, Is.Not.Null);
        Assert.That(subshapes, Has.Count.EqualTo(6));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("An array's instance edges must not swap identity when the spacing changes")]
    public void SketchSubshapeReferencesSurvivesDistanceChange()
    {
        var sketch = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.SimpleAsymmetric, true);
        sketch.Guid = TestData.CreateGuid(1);

        var array = LinearArray.Create(sketch.Body);
        array.Quantity1 = 3;
        array.Distance1 = 25;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Guid = TestData.CreateGuid(2);
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);

        AssertHelper.AreSubshapeReferencesStableAfterChange(array, () => array.Distance1 = 26);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SketchVertexReferences([Values(TestSketchGenerator.SketchType.SimpleAsymmetric, TestSketchGenerator.SketchType.Rectangle, TestSketchGenerator.SketchType.Circle)] TestSketchGenerator.SketchType type)
    {
        var sketch = TestSketchGenerator.CreateSketch(type, true);
        var array = LinearArray.Create(sketch.Body);
        array.Quantity1 = 3;
        array.Distance1 = 125;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Quantity2 = 2;
        array.Distance2 = 130;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        Assert.That(array.Make(Shape.MakeFlags.None));

        var vertexCount = sketch.GetBRep().Vertices().Count;
        AssertHelper.AreSourceVerticesFoundInCopies(array, Enumerable.Repeat(6, vertexCount).ToArray());
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Solid

    [Test]
    public void SolidDefault()
    {
        var solid = TestGeomGenerator.CreateImprint();

        var array = LinearArray.Create(solid.Body);
        array.Quantity1 = 4;
        array.Distance1 = 25;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Quantity2 = 3;
        array.Distance2 = 30;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Solid));
        AssertHelper.IsSameModel(array, Path.Combine(_BasePath, "SolidDefault"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void SolidPlaneZX()
    {
        var solid = TestGeomGenerator.CreateImprint();

        var array = LinearArray.Create(solid.Body);
        array.Plane = LinearArray.PlaneType.ZX; 
        array.Quantity1 = 4;
        array.Distance1 = 25;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Quantity2 = 3;
        array.Distance2 = 30;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Solid));
        AssertHelper.IsSameModel(array, Path.Combine(_BasePath, "SolidPlaneZX"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SolidPlaneYZ()
    {
        var solid = TestGeomGenerator.CreateImprint();

        var array = LinearArray.Create(solid.Body);
        array.Plane = LinearArray.PlaneType.YZ;
        array.Quantity1 = 4;
        array.Distance1 = 25;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Quantity2 = 3;
        array.Distance2 = 30;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Solid));
        AssertHelper.IsSameModel(array, Path.Combine(_BasePath, "SolidPlaneYZ"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SolidExtent()
    {
        var solid = TestGeomGenerator.CreateImprint();

        var array = LinearArray.Create(solid.Body);
        array.Quantity1 = 4;
        array.Distance1 = 100;
        array.DistanceMode1 = LinearArray.DistanceMode.Extent;
        array.Quantity2 = 3;
        array.Distance2 = 100;
        array.DistanceMode2 = LinearArray.DistanceMode.Extent;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Solid));
        AssertHelper.IsSameModel(array, Path.Combine(_BasePath, "SolidExtent"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void SolidSpacing()
    {
        var solid = TestGeomGenerator.CreateImprint();

        var array = LinearArray.Create(solid.Body);
        array.Quantity1 = 4;
        array.Distance1 = 5;
        array.DistanceMode1 = LinearArray.DistanceMode.Spacing;
        array.Quantity2 = 3;
        array.Distance2 = 10;
        array.DistanceMode2 = LinearArray.DistanceMode.Spacing;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Solid));
        AssertHelper.IsSameModel(array, Path.Combine(_BasePath, "SolidSpacing"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SolidOverallExtent()
    {
        var solid = TestGeomGenerator.CreateImprint();

        var array = LinearArray.Create(solid.Body);
        array.Quantity1 = 4;
        array.Distance1 = 100;
        array.DistanceMode1 = LinearArray.DistanceMode.OverallExtent;
        array.Quantity2 = 3;
        array.Distance2 = 100;
        array.DistanceMode2 = LinearArray.DistanceMode.OverallExtent;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Solid));
        AssertHelper.IsSameModel(array, Path.Combine(_BasePath, "SolidOverallExtent"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void SolidSpacingYZandZX()
    {
        var solid = TestGeomGenerator.CreateImprint();

        var array = LinearArray.Create(solid.Body);
        array.Plane = LinearArray.PlaneType.YZ;
        array.Quantity1 = 4;
        array.Distance1 = 5;
        array.DistanceMode1 = LinearArray.DistanceMode.Spacing;
        array.Quantity2 = 3;
        array.Distance2 = 10;
        array.DistanceMode2 = LinearArray.DistanceMode.Spacing;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Solid));
        AssertHelper.IsSameModel(array, Path.Combine(_BasePath, "SolidSpacingYZ"));

        array.Plane = LinearArray.PlaneType.ZX;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Solid));
        AssertHelper.IsSameModel(array, Path.Combine(_BasePath, "SolidSpacingZX"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void SolidBorder()
    {
        var solid = TestGeomGenerator.CreateImprint();

        var array = LinearArray.Create(solid.Body);
        array.Quantity1 = 4;
        array.Distance1 = 25;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Quantity2 = 3;
        array.Distance2 = 30;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        array.Border = true;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Solid));
        AssertHelper.IsSameModel(array, Path.Combine(_BasePath, "SolidBorder"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SolidAlignCenter()
    {
        var solid = TestGeomGenerator.CreateImprint();

        var array = LinearArray.Create(solid.Body);
        array.Quantity1 = 4;
        array.Distance1 = 25;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Alignment1 = LinearArray.AlignmentMode.Center;
        array.Quantity2 = 3;
        array.Distance2 = 30;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        array.Alignment2 = LinearArray.AlignmentMode.Center;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Solid));
        AssertHelper.IsSameModel(array, Path.Combine(_BasePath, "SolidAlignCenter"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SolidAlignLast()
    {
        var solid = TestGeomGenerator.CreateImprint();

        var array = LinearArray.Create(solid.Body);
        array.Quantity1 = 4;
        array.Distance1 = 25;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Alignment1 = LinearArray.AlignmentMode.Last;
        array.Quantity2 = 3;
        array.Distance2 = 30;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        array.Alignment2 = LinearArray.AlignmentMode.Last;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Solid));
        AssertHelper.IsSameModel(array, Path.Combine(_BasePath, "SolidAlignLast"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SolidRotation()
    {
        var solid = TestGeomGenerator.CreateImprint();

        var array = LinearArray.Create(solid.Body);
        array.Quantity1 = 4;
        array.Distance1 = 25;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Quantity2 = 3;
        array.Distance2 = 30;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        array.Rotation = 45;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Solid));
        AssertHelper.IsSameModel(array, Path.Combine(_BasePath, "SolidRotation"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void SolidRotationAlignCenter()
    {
        var solid = TestGeomGenerator.CreateImprint();

        var array = LinearArray.Create(solid.Body);
        array.Quantity1 = 4;
        array.Distance1 = 25;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Alignment1 = LinearArray.AlignmentMode.Center;
        array.Quantity2 = 3;
        array.Distance2 = 30;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        array.Alignment2 = LinearArray.AlignmentMode.Center;
        array.Rotation = 45;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(array.ShapeType, Is.EqualTo(ShapeType.Solid));
        AssertHelper.IsSameModel(array, Path.Combine(_BasePath, "SolidRotationAlignCenter"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("Every subshape of every array copy must get an order-independent composite reference")]
    public void SolidSubshapeReferences()
    {
        var solid = TestGeomGenerator.CreateBox();
        solid.Guid = TestData.CreateGuid(1);

        var array = LinearArray.Create(solid.Body);
        array.Quantity1 = 3;
        array.Distance1 = 25;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Quantity2 = 2;
        array.Distance2 = 30;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        array.Guid = TestData.CreateGuid(2);
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);

        AssertHelper.HasValidSubshapeReferences(array);
        AssertHelper.IsSameSubshapeReferences(array, Path.Combine(_BasePath, "SolidSubshapeReferences"));
    }

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    [Description("Referencing a subshape of the original solid must return the same subshape for all instances")]
    public void SolidAllInstancesInModifiedList()
    {
        var solid = TestGeomGenerator.CreateBox();
        var array = LinearArray.Create(solid.Body);
        array.Quantity1 = 3;
        array.Distance1 = 25;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Quantity2 = 2;
        array.Distance2 = 30;
        array.DistanceMode2 = LinearArray.DistanceMode.Interval;
        array.Guid = TestData.CreateGuid(2);
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);

        var subshapes = array.FindSubshape(new SubshapeReference(SubshapeType.Face, solid.Guid, "ZMax", 0), null);
        Assert.That(subshapes, Is.Not.Null);
        Assert.That(subshapes, Has.Count.EqualTo(6));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("An array's instance faces must not swap identity when the spacing changes")]
    public void SolidSubshapeReferencesSurvivesDistanceChange()
    {
        var box = TestGeomGenerator.CreateBox();
        var array = LinearArray.Create(box.Body);
        array.Quantity1 = 3;
        array.Distance1 = 25;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        array.Guid = TestData.CreateGuid(2);
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);

        AssertHelper.AreSubshapeReferencesStableAfterChange(array, () => array.Distance1 = 26);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SolidSubshapeReferenceSurvivesSaveReload()
    {
        Context.InitWithDefault();
        var box = TestGeomGenerator.CreateBox();
        CoreContext.Current.Document.Add(box.Body);

        var array = LinearArray.Create(box.Body);
        array.Quantity1 = 3;
        array.Distance1 = 25;
        array.DistanceMode1 = LinearArray.DistanceMode.Interval;
        Assert.That(array.Make(Shape.MakeFlags.None), Is.True);

        AssertHelper.CheckReferenceSurvivesReload(array.Body, [new SubshapeReference(SubshapeType.Edge, box.Guid, "ZMaxXMin", 0)]);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

}