using Macad.Core;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Test.Utils;
using NUnit.Framework;
using System.IO;
using System.Linq;
using static Macad.Core.Shapes.Loft;

namespace Macad.Test.Core.Modeling.Modify;

[TestFixture]
public class OffsetTests
{
    const string _BasePath = @"Modeling\Modify\Offset";

    //--------------------------------------------------------------------------------------------------

    #region Sketch

    [Test]
    [TestCase(TestSketchGenerator.SketchType.Circle)]
    [TestCase(TestSketchGenerator.SketchType.Rectangle)]
    [TestCase(TestSketchGenerator.SketchType.MultiCircle)]
    [TestCase(TestSketchGenerator.SketchType.SimpleAsymmetric)]
    public void SketchInflate(TestSketchGenerator.SketchType sketchType)
    {
        var sketch = TestSketchGenerator.CreateSketch(sketchType, true);
        var offset = Offset.Create(sketch.Body, 1.0);
        offset.KeepOriginal = true;

        Assert.That(offset.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(offset, Path.Combine(_BasePath, $"SketchInflate_{sketchType}"));
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(TestSketchGenerator.SketchType.Circle)]
    [TestCase(TestSketchGenerator.SketchType.Rectangle)]
    [TestCase(TestSketchGenerator.SketchType.MultiCircle)]
    [TestCase(TestSketchGenerator.SketchType.SimpleAsymmetric)]
    public void SketchDeflate(TestSketchGenerator.SketchType sketchType)
    {
        var sketch = TestSketchGenerator.CreateSketch(sketchType, true);
        var offset = Offset.Create(sketch.Body, -1.0);
        offset.KeepOriginal = true;

        Assert.That(offset.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(offset, Path.Combine(_BasePath, $"SketchDeflate_{sketchType}"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(Offset.CornerType.Round)]
    [TestCase(Offset.CornerType.Angular)]
    public void SketchCorner(Offset.CornerType corner)
    {
        var sketch = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.SimpleAsymmetric, true);
        var offset = Offset.Create(sketch.Body, 2.0);
        offset.KeepOriginal = true;
        offset.Corner = corner;

        Assert.That(offset.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(offset, Path.Combine(_BasePath, $"SketchCorner_{corner}"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SketchDiscardOriginal()
    {
        var sketch = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.Circle, true);
        var offset = Offset.Create(sketch.Body, -4.0);
        offset.KeepOriginal = false;

        Assert.That(offset.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(offset, Path.Combine(_BasePath, $"SketchDiscardOriginal"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SketchOpenWire()
    {
        Macad.Core.Shapes.Sketch sketch = Macad.Core.Shapes.Sketch.Create();
        SketchBuilder sb = new(sketch);
        sb.StartPath(-5, -5);
        sb.LineTo(-2, 0);
        sb.ArcTo(2, 0, 0, 2);
        sb.LineTo(5, -5);
        Body body = Body.Create(sketch);
        var offset = Offset.Create(sketch.Body, 0.5);

        Assert.That(offset.Make(Shape.MakeFlags.None), Is.False);
        Assert.That(Context.Current.MessageHandler.GetEntityMessages(offset).Any(msg => msg.Text.Contains("closed wires")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SketchTransformedPlane()
    {
        var section = TestGeomGenerator.CreateCrossSection();
        var offset = Offset.Create(section.Body, 1.0);
        Assert.That(offset.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(offset, Path.Combine(_BasePath, "SketchTransformedPlane"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(Offset.CornerType.Round)]
    [TestCase(Offset.CornerType.Angular)]
    public void Sketch_SubshapeReferences_Inflate(Offset.CornerType corner)
    {
        var sketch = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.RectAndCircle, true);
        sketch.Guid = TestData.CreateGuid(1);
        var offset = Offset.Create(sketch.Body, 1.0);
        offset.KeepOriginal = true;
        offset.Guid = TestData.CreateGuid(10);
        offset.Corner = corner;
        Assert.That(offset.Make(Shape.MakeFlags.None), Is.True);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(offset);
            AssertHelper.IsSameSubshapeReferences(offset, Path.Combine(_BasePath, $"Sketch_SubshapeReferences_Inflate_{corner}"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Sketch_SubshapeReferences_Deflate()
    {
        var sketch = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.RectAndCircle, true);
        sketch.Guid = TestData.CreateGuid(1);
        var offset = Offset.Create(sketch.Body, -1.0);
        offset.KeepOriginal = true;
        offset.Guid = TestData.CreateGuid(10);
        Assert.That(offset.Make(Shape.MakeFlags.None), Is.True);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(offset);
            AssertHelper.IsSameSubshapeReferences(offset, Path.Combine(_BasePath, "Sketch_SubshapeReferences_Deflate"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Solid

    [Test]
    public void SolidInflate()
    {
        var body = TestGeomGenerator.CreateImprint().Body;
        var offset = Offset.Create(body, 0.5);

        Assert.That(offset.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(body.Shape, Path.Combine(_BasePath, "SolidInflate"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SolidDeflate()
    {
        var body = TestGeomGenerator.CreateImprint().Body;
        var offset = Offset.Create(body, -0.5);

        Assert.That(offset.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(offset, Path.Combine(_BasePath, "SolidDeflate"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(Offset.CornerType.Round)]
    [TestCase(Offset.CornerType.Angular)]
    public void SolidCorner(Offset.CornerType corner)
    {
        var body = TestGeomGenerator.CreateBox().Body;
        var offset = Offset.Create(body, 1.0);
        offset.Corner = corner;

        Assert.That(offset.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(offset, Path.Combine(_BasePath, $"SolidCorner_{corner}"));

    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SolidCompound()
    {
        var body = TestGeomGenerator.CreateBox().Body;
        var linearArray = LinearArray.Create(body);
        linearArray.Quantity1 = 2;
        linearArray.Quantity2 = 2;
        linearArray.Distance1 = 2;
        linearArray.Distance2 = 2;
        linearArray.DistanceMode1 = LinearArray.DistanceMode.Spacing;
        linearArray.DistanceMode2 = LinearArray.DistanceMode.Spacing;

        var offset = Offset.Create(body, 0.5);
        Assert.That(offset.Make(Shape.MakeFlags.None), Is.True);

        AssertHelper.IsSameModel(offset, Path.Combine(_BasePath, "SolidCompound"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Solid_SubshapeReferences_Deflate()
    {
        var body = TestGeomGenerator.CreateImprint(startGuid: 1).Body;
        var offset = Offset.Create(body, -0.5);
        offset.Guid = TestData.CreateGuid(10);
        Assert.That(offset.Make(Shape.MakeFlags.None), Is.True);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(offset);
            AssertHelper.IsSameSubshapeReferences(offset, Path.Combine(_BasePath, "Solid_SubshapeReferences_Deflate"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(Offset.CornerType.Round)]
    [TestCase(Offset.CornerType.Angular)]
    public void Solid_SubshapeReferences_Inflate(Offset.CornerType corner)
    {
        var box = TestGeomGenerator.CreateBox();
        box.Guid = TestData.CreateGuid(1);
        var offset = Offset.Create(box.Body, 1.0);
        offset.Guid = TestData.CreateGuid(10);
        offset.Corner = corner;
        Assert.That(offset.Make(Shape.MakeFlags.None), Is.True);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(offset);
            AssertHelper.IsSameSubshapeReferences(offset, Path.Combine(_BasePath, $"Solid_SubshapeReferences_Inflate_{corner}"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Solid_SubshapeReferences_Compound()
    {
        var box = TestGeomGenerator.CreateBox();
        box.Guid = TestData.CreateGuid(1);
        var linearArray = LinearArray.Create(box.Body);
        linearArray.Guid = TestData.CreateGuid(2);
        linearArray.Quantity1 = 2;
        linearArray.Quantity2 = 2;
        linearArray.Distance1 = 2;
        linearArray.Distance2 = 2;
        linearArray.DistanceMode1 = LinearArray.DistanceMode.Spacing;
        linearArray.DistanceMode2 = LinearArray.DistanceMode.Spacing;
        var offset = Offset.Create(box.Body, 0.5);
        offset.Guid = TestData.CreateGuid(10);
        Assert.That(offset.Make(Shape.MakeFlags.None), Is.True);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(offset);
            AssertHelper.IsSameSubshapeReferences(offset, Path.Combine(_BasePath, "Solid_SubshapeReferences_Compound"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Solid_SubshapeReferences_SurvivesDistanceChange([Values] bool useImprint, [Values(-0.5, 0.5)] double distance, [Values] Offset.CornerType corner)
    {
        var body = useImprint ? TestGeomGenerator.CreateImprint().Body : TestGeomGenerator.CreateBox().Body;
        var offset = Offset.Create(body, distance);
        offset.Corner = corner;
        Assert.That(offset.Make(Shape.MakeFlags.None), Is.True);

        AssertHelper.AreSubshapeReferencesStableAfterChange(offset, () => offset.Distance = distance * 1.05);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(-0.5, Offset.CornerType.Round)]
    [TestCase(-0.5, Offset.CornerType.Angular)]
    [TestCase(0.5, Offset.CornerType.Angular)]
    public void Solid_SourceEdgeReferencesSurviveOffset(double distance, Offset.CornerType corner)
    {
        var box = TestGeomGenerator.CreateBox();
        var references = box.GetBRep().Edges().Select(edge => box.GetSubshapeReference(edge)).ToList();
        var offset = Offset.Create(box.Body, distance);
        offset.Corner = corner;
        Assert.That(offset.Make(Shape.MakeFlags.None), Is.True);

        Assert.That(references, Has.Count.EqualTo(12));
        Assert.That(references.All(reference => offset.FindSubshape(reference, null)?.Count == 1));
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

}