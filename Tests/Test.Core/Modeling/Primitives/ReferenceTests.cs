using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Macad.Test.Utils;
using Macad.Core;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Modeling.Primitives;

[TestFixture]
public class ReferenceTests
{
    const string _BasePath = @"Modeling\Primitives\Reference";

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BodyReferenceSimple()
    {
        var body1 = TestGeomGenerator.CreateBox().Body;
        var body2 = Reference.Create(body1);
        body2.Position = new Pnt(20, 0, 0);

        Assert.That(body2.Shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(body1.Shape.IsValid, Is.True);
        AssertHelper.IsSameModel(body2.Shape, Path.Combine(_BasePath, "BodyReferenceSimple01"));

        (body1.Shape as Box).DimensionX /= 2;
        AssertHelper.IsSameModel(body2.Shape, Path.Combine(_BasePath, "BodyReferenceSimple02"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BodyReferenceSubshapeForwarding()
    {
        var body1 = TestGeomGenerator.CreateBox().Body;
        body1.Position = new Pnt(10, 0, 0);
        var body2 = Reference.Create(body1);
        body2.Position = new Pnt(20, 0, 0);

        Assert.That(body2.Shape.Make(Shape.MakeFlags.None));

        var subshaperef = body2.Shape.GetSubshapeReference(SubshapeType.Edge, 1);
        Assert.That(subshaperef.ShapeId, Is.EqualTo(body1.Shape.Guid));

        var subshape = body2.Shape.FindSubshape(subshaperef, body2.GetCoordinateSystem());
        Assert.That(subshape.Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DeleteReferencedBody()
    {
        var model = new Model();
        var body1 = TestGeomGenerator.CreateBox().Body;
        model.Add(body1);
        var body2 = Reference.Create(body1);
        body2.Position = new Pnt(20, 0, 0);
        model.Add(body2);

        Assert.That(body2.Shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(body2.Shape, Is.InstanceOf<Reference>());

        model.SafeDelete(new[] {body1});
        Assert.That(body2.Shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(body2.Shape, Is.InstanceOf<Solid>());
        AssertHelper.IsSameModel(body2.Shape, Path.Combine(_BasePath, "DeleteReferencedBody01"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(true, TestName = "CloneReferencedBody")]
    [TestCase(false, TestName = "ReuseReferencedBody")]
    public void CloneMultipleReferences(bool cloneReferencedBody)
    {
        var ctx = Context.InitWithDefault();
        var body1 = TestGeomGenerator.CreateBox().Body;
        ctx.Document.Add(body1);
        var refs = new List<InteractiveEntity> { Reference.Create(body1), Reference.Create(body1) };
        refs.ForEach(r => ctx.Document.Add(r));
        Assert.That(ctx.DocumentController.CanDuplicate(refs));

        var clones = ctx.DocumentController.Duplicate(refs, new CloneOptions(cloneReferencedBody)).Cast<Body>().ToList();
        Assert.That(clones.Count(), Is.EqualTo(2));
        Assert.That(clones[0].Shape.IsValid, Is.True);
        Assert.That(clones[1].Shape.IsValid, Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BodyReferenceNonCurrent()
    {
        var ctx = Context.InitWithDefault();
        var body1 = TestGeomGenerator.CreateImprint().Body;
        ctx.Document.Add(body1);
        Box box = body1.RootShape.Predecessor as Box;
        var body2 = Reference.Create(body1, box);
        body2.Position = new Pnt(20, 0, 0);

        Assert.That(body2.Shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(box.IsValid, Is.True);
        AssertHelper.IsSameModel(body2.Shape, Path.Combine(_BasePath, "BodyReferenceNonCurrent01"));

        box.DimensionX /= 2;
        AssertHelper.IsSameModel(body2.Shape, Path.Combine(_BasePath, "BodyReferenceNonCurrent02"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateReferenceNonCurrent()
    {
        var ctx = Context.InitWithDefault();
        var body1 = TestGeomGenerator.CreateImprint().Body;
        ctx.Document.Add(body1);

        ctx.WorkspaceController.Selection.SelectEntity(body1);
        ModelCommands.CreateReference.Execute();
        var reference1 = (ctx.WorkspaceController.Selection.SelectedEntities.First() as Body)?.Shape as Reference;
        Assert.That(reference1, Is.Not.Null);
        var shapeid1 = (reference1.Operands[1] as BodyShapeOperand)?.ShapeId;
        Assert.That(shapeid1, Is.EqualTo(Guid.Empty));

        ctx.WorkspaceController.Selection.SelectEntity(body1);
        Box box = body1.RootShape.Predecessor as Box;
        body1.Shape = box;
        ModelCommands.CreateReference.Execute();
        var reference2 = (ctx.WorkspaceController.Selection.SelectedEntities.First() as Body)?.Shape as Reference;
        Assert.That(reference2, Is.Not.Null);
        var shapeid2 = (reference2.Operands[1] as BodyShapeOperand)?.ShapeId;
        Assert.That(shapeid2, Is.EqualTo(box.Guid));
    }

    //--------------------------------------------------------------------------------------------------

}