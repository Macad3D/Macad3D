using System.IO;
using System.Linq;
using Macad.Common;
using Macad.Test.Utils;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Occt.Helper;
using NUnit.Framework;

namespace Macad.Test.Core.Drawings;

[TestFixture]
public class HlrDrawingTests
{
    const string _BasePath = @"Drawing\Hlr";

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        Context.Current.Deinit();
    }

    //--------------------------------------------------------------------------------------------------

    readonly Ax3 _Projection = new Ax3(Pnt.Origin, new Vec(1, 1, 1).ToDir(), new Vec(-2, 0, -1).ToDir());

    [Test]
    public void HlrGeneration()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);
        var ocShape = imprint.GetTransformedBRep();

        // Create HLR Algo
        var hlrAlgo = new HlrBRepAlgo(new[] {ocShape});
        hlrAlgo.SetProjection(_Projection);
        hlrAlgo.Update();

        // Get Hlr Shape
        var visibleSharp = hlrAlgo.GetResult(HlrEdgeTypes.VisibleSharp);
        Assert.That(visibleSharp, Is.Not.Null);
        Assert.That(ModelCompare.CompareShape(visibleSharp, Path.Combine(_BasePath, "VisSharp")), Is.True);

        var hiddenSharp = hlrAlgo.GetResult(HlrEdgeTypes.HiddenSharp);
        Assert.That(hiddenSharp, Is.Not.Null);
        Assert.That(ModelCompare.CompareShape(hiddenSharp, Path.Combine(_BasePath, "HidSharp")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("OCCT 28242")]
    public void HlrPolyGeneration()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);
        var ocShape = imprint.GetTransformedBRep();

        // Create HLR Algo
        var hlrAlgo = new HlrBRepAlgoPoly(new[] { ocShape });
        hlrAlgo.SetProjection(_Projection);
        hlrAlgo.Update();

        // Get Hlr Shape
        var visibleSharp = hlrAlgo.GetResult(HlrEdgeTypes.VisibleSharp);
        Assert.That(visibleSharp, Is.Not.Null);
        Assert.That(ModelCompare.CompareShape(visibleSharp, Path.Combine(_BasePath, "Poly_VisSharp")), Is.True);

        var hiddenSharp = hlrAlgo.GetResult(HlrEdgeTypes.HiddenSharp);
        Assert.That(hiddenSharp, Is.Not.Null);
        Assert.That(ModelCompare.CompareShape(hiddenSharp, Path.Combine(_BasePath, "Poly_HidSharp")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GenerateHlrMultiShape()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);
        var ocShape = imprint.GetTransformedBRep();

        var box = new Box() { DimensionX = 10, DimensionY = 10, DimensionZ = 10 };
        Assert.That(box.Make(Shape.MakeFlags.None), Is.True);
        var ocBoxShape = box.GetBRep();

        // Create HLR Algo
        var hlrAlgo = new HlrBRepAlgo(new[] { ocShape, ocBoxShape });
        hlrAlgo.SetProjection(_Projection);
        hlrAlgo.Update();

        // Get Hlr Shape
        var visibleSharp = hlrAlgo.GetResult(HlrEdgeTypes.VisibleSharp);
        Assert.That(visibleSharp, Is.Not.Null);
        Assert.That(ModelCompare.CompareShape(visibleSharp, Path.Combine(_BasePath, "MultiShape_VisSharp")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("OCCT 28242")]
    public void GenerateHlrPolyMultiShape()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);
        var ocShape = imprint.GetTransformedBRep();

        var box = new Box() { DimensionX = 10, DimensionY = 10, DimensionZ = 10 };
        Assert.That(box.Make(Shape.MakeFlags.None), Is.True);
        var ocBoxShape = box.GetBRep();

        // Create HLR Algo
        var hlrAlgo = new HlrBRepAlgoPoly(new[] { ocShape, ocBoxShape });
        hlrAlgo.SetProjection(_Projection);
        hlrAlgo.Update();

        // Get Hlr Shape
        var visibleSharp = hlrAlgo.GetResult(HlrEdgeTypes.VisibleSharp);
        Assert.That(visibleSharp, Is.Not.Null);
        Assert.That(ModelCompare.CompareShape(visibleSharp, Path.Combine(_BasePath, "PolyMultiShape_VisSharp")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    [TestCase(false, true, TestName = "EntityHidden")]
    [TestCase(true, false, TestName = "LayerHidden")]
    public void IgnoreInvisibleShapes(bool entityIsVisible, bool layerIsVisible)
    {
        var ctx = Context.InitWithView(500);

        // Create simple geometry
        var layer = new Layer
        {
            IsVisible = layerIsVisible,
        };
        ctx.Document.Layers.Add(layer);
        var imprint = TestGeomGenerator.CreateImprint();
        var box = TestGeomGenerator.CreateBox();
        box.Body.IsVisible = entityIsVisible;
        box.Body.Layer = layer;

        ctx.WorkspaceController.Invalidate(forceRedraw: true);

        var breps = ctx.WorkspaceController.VisualObjects.GetVisibleEntities()
                       .OfType<Body>()
                       .Select(body => body.GetTransformedBRep());

        // Create HLR Algo
        var hlrAlgo = new HlrBRepAlgo(breps);
        hlrAlgo.SetProjection(_Projection);
        hlrAlgo.Update();

        // Get Hlr Shape
        var visibleSharp = hlrAlgo.GetResult(HlrEdgeTypes.VisibleSharp);
        Assert.That(visibleSharp, Is.Not.Null);
        Assert.That(ModelCompare.CompareShape(visibleSharp, Path.Combine(_BasePath, "IgnoreInvisible")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RolledView()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);
        var ocShape = imprint.GetTransformedBRep();

        // Rotate the shape around the same axis as the projection, but in the opposite direction
        // The result must be cumulative, not complementary.
        Trsf transform = new();
        transform.SetRotation(new Ax1(Pnt.Origin, new Dir(0, 1, 0)), -Maths.PI / 8);
        var hlrAlgo = new HlrBRepAlgo([ocShape.Located(new TopLoc_Location(transform))]);
        Ax3 projection = new(Pnt.Origin, new Dir(0, 1, 0), new Dir(1, 0, 0).Rotated(new Ax1(Pnt.Origin, new Dir(0, 1, 0)), Maths.PI / 8));
        hlrAlgo.SetProjection(projection);
        hlrAlgo.Update();

        // Get Hlr Shape
        var visibleSharp = hlrAlgo.GetResult(HlrEdgeTypes.VisibleSharp);
        Assert.That(visibleSharp, Is.Not.Null);
        Assert.That(ModelCompare.CompareShape2D(visibleSharp, Path.Combine(_BasePath, "RolledView01")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

}