using System.IO;
using Macad.Core.Shapes;
using Macad.Core.Toolkits;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Modeling.Toolkits;

[TestFixture]
public class ConvertToSolidTests
{
    const string _BasePath = @"Modeling\Toolkits\ConvertToSolid";

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void CollapseBody()
    {
        var body = TestGeomGenerator.CreateImprint()?.Body;
        Assert.That(ConvertToSolid.CollapseShapeStack(new []{body}), Is.True);
        Assert.That(body.RootShape, Is.InstanceOf<Solid>());
        AssertHelper.IsSameModel(body.RootShape, Path.Combine(_BasePath, "CollapseBody"));
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CollapseMultipleBodies()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(-5, -5, -5));

        var (first, second) = BoxJoint.Create(body1, body2);
        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);

        Assert.That(ConvertToSolid.CollapseShapeStack(new []{body1, body2}), Is.True);
        Assert.That(body1.RootShape, Is.InstanceOf<Solid>());
        Assert.That(body2.RootShape, Is.InstanceOf<Solid>());

        Assert.That(body1.Shape.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(body1.Shape, Path.Combine(_BasePath, "CollapseMultipleBodies1"));
        Assert.That(body2.Shape.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(body2.Shape, Path.Combine(_BasePath, "CollapseMultipleBodies2"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CollapseWithAssociated()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10,  2, 2), new Pnt(-5, -1, 0));
        var body2 = TestGeomGenerator.CreateBody(Box.Create( 2, 10, 2), new Pnt(-1, -5, 0));

        var (first, second) = HalvedJoint.Create(body1, body2);
        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);

        Assert.That(ConvertToSolid.CollapseShapeStack(new []{body1}), Is.True);
        Assert.That(body1.RootShape, Is.InstanceOf<Solid>());
        Assert.That(body2.RootShape, Is.InstanceOf<Box>());
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ConvertMesh()
    {
        var body = TestData.GetBodyFromBRep("SourceData\\Mesh\\CompoundMesh.brep", ShapeType.Mesh);

        Assert.That(ConvertToSolid.CollapseShapeStack(new []{body}), Is.True);
        Assert.That(body.RootShape, Is.InstanceOf<Solid>());
        AssertHelper.IsSameModel(body.RootShape, Path.Combine(_BasePath, "ConvertMesh"));
    }
    
    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void ConvertMeshWithModifier()
    {
        var body = TestData.GetBodyFromBRep("SourceData\\Mesh\\CompoundMesh.brep", ShapeType.Mesh);
        Scale.Create(body, 1.5);

        Assert.That(ConvertToSolid.CollapseShapeStack(new []{body}), Is.True);
        Assert.That(body.RootShape, Is.InstanceOf<Solid>());
        AssertHelper.IsSameModel(body.RootShape, Path.Combine(_BasePath, "ConvertMeshWithModifier"));
    }
    
    //--------------------------------------------------------------------------------------------------

}
