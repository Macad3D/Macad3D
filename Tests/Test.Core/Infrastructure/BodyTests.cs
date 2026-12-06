using System;
using System.IO;
using Macad.Test.Utils;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using NUnit.Framework;
using System.Linq;

namespace Macad.Test.Core.Infrastructure;

[TestFixture]
public class BodyTests
{
    const string _BasePath = @"Infrastructure\Body";

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithDefault();
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void InvalidationAcrossBodyOperand()
    {
        var box1 = TestGeomGenerator.CreateBox();
        var body1 = box1.Body;
        TransformUtils.Translate(body1, new Vec(-2.5, -2.5, 0));

        var box2 = TestGeomGenerator.CreateBox();
        var body2 = box2.Body;
        TransformUtils.Translate(body2, new Vec(2.5, 2.5, 0));
        BooleanFuse.Create(body2, new BodyShapeOperand(body1));

        AssertHelper.IsSameModel(body2.Shape, Path.Combine(_BasePath, "InvalidationAcrossBodyOperand1"));

        // Change the first, the second should get invalid, too
        box1.DimensionZ = 5;
        AssertHelper.IsSameModel(body2.Shape, Path.Combine(_BasePath, "InvalidationAcrossBodyOperand2"));

        // Move body
        body1.Position = body1.Position.Translated(new Vec(0, 0, 2.5));
        AssertHelper.IsSameModel(body2.Shape, Path.Combine(_BasePath, "InvalidationAcrossBodyOperand3"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AddShapeOnTop()
    {
        var imprint = TestGeomGenerator.CreateImprint();
        var body = imprint.Body;
        BooleanFuse.Create(body, Box.Create(1, 1, 10));

        // Current and root shape is boolean fuse
        Assert.That(body.Shape, Is.TypeOf<BooleanFuse>());
        Assert.That(body.RootShape, Is.TypeOf<BooleanFuse>());

        // Check result shape
        AssertHelper.IsSameModel(body.Shape, Path.Combine(_BasePath, "AddShapeOnTop"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SetCurrentShape()
    {
        var imprint = TestGeomGenerator.CreateImprint();
        var body = imprint.Body;
        BooleanFuse.Create(body, Box.Create(1, 1, 10));

        // Current and root shape is boolean fuse
        Assert.That(body.Shape, Is.TypeOf<BooleanFuse>());
        Assert.That(body.RootShape, Is.TypeOf<BooleanFuse>());

        // Switch current
        body.Shape = imprint;
        Assert.That(body.Shape, Is.TypeOf<Imprint>());
        Assert.That(body.RootShape, Is.TypeOf<BooleanFuse>());

        // Check result shape
        AssertHelper.IsSameModel(body.Shape, Path.Combine(_BasePath, "SetCurrentShape"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void InsertShapeInTheMiddle()
    {
        var imprint = TestGeomGenerator.CreateImprint();
        var body = imprint.Body;
        BooleanFuse.Create(body, Box.Create(1, 1, 10));

        // Current and root shape is boolean fuse
        Assert.That(body.Shape, Is.TypeOf<BooleanFuse>());
        Assert.That(body.RootShape, Is.TypeOf<BooleanFuse>());

        // Set current and add new shape
        body.Shape = imprint;
        Assert.That(body.Shape, Is.TypeOf<Imprint>());
        BooleanCut.Create(body, Box.Create(2, 2, 5));
        Assert.That(body.Shape, Is.TypeOf<BooleanCut>());

        // Check result shape
        AssertHelper.IsSameModel(body.Shape, Path.Combine(_BasePath, "InsertShapeInTheMiddle1"));
        AssertHelper.IsSameModel(body.RootShape, Path.Combine(_BasePath, "InsertShapeInTheMiddle2"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemoveShapeFromTop()
    {
        var imprint = TestGeomGenerator.CreateImprint();
        var body = imprint.Body;
        BooleanFuse.Create(body, Box.Create(1, 1, 10));

        // Current and root shape is boolean fuse
        Assert.That(body.Shape, Is.TypeOf<BooleanFuse>());
        Assert.That(body.RootShape, Is.TypeOf<BooleanFuse>());

        // Remove
        body.RemoveShape(body.Shape);
        Assert.That(body.Shape, Is.TypeOf<Imprint>());
        Assert.That(body.RootShape, Is.TypeOf<Imprint>());

        // Check result shape
        AssertHelper.IsSameModel(body.Shape, Path.Combine(_BasePath, "RemoveShapeFromTop"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemoveShapeFromTheMiddle()
    {
        var imprint = TestGeomGenerator.CreateImprint();
        var body = imprint.Body;
        BooleanFuse.Create(body, Box.Create(1, 1, 10));

        // Current and root shape is boolean fuse
        Assert.That(body.Shape, Is.TypeOf<BooleanFuse>());
        Assert.That(body.RootShape, Is.TypeOf<BooleanFuse>());

        // Remove
        body.RemoveShape(imprint);
        Assert.That(body.Shape, Is.TypeOf<BooleanFuse>());
        Assert.That(body.RootShape, Is.TypeOf<BooleanFuse>());

        // Check result shape
        AssertHelper.IsSameModel(body.Shape, Path.Combine(_BasePath, "RemoveShapeFromTheMiddle"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemoveSkippedShape()
    {
        var imprint = TestGeomGenerator.CreateImprint();
        var body = imprint.Body;
        var fuse = BooleanFuse.Create(body, Box.Create(1, 1, 10));

        // Current and root shape is boolean fuse
        Assert.That(body.RootShape, Is.EqualTo(fuse));
        Assert.That(body.Shape, Is.EqualTo(fuse));

        // Skip and remove top shape
        body.Shape = imprint;
        body.RemoveShape(fuse);
        Assert.That(body.RootShape, Is.EqualTo(imprint));
        Assert.That(body.Shape, Is.EqualTo(imprint));

        // Add new shape
        var cut = BooleanCut.Create(body, Box.Create(1, 1, 10));
        Assert.That(body.RootShape, Is.EqualTo(cut));
        Assert.That(body.Shape, Is.EqualTo(cut));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DeleteBody()
    {
        var model = CoreContext.Current.Document;
        var body = TestGeomGenerator.CreateImprint().Body;
        model.Add(body);
        Assert.That(CoreContext.Current.Document.EntityCount, Is.EqualTo(1));
        Assert.That(CoreContext.Current.Document.Instances.Count, Is.EqualTo(7));

        model.SafeDelete(new[] {body});
        Assert.That(CoreContext.Current.Document.EntityCount, Is.EqualTo(0));
        Assert.That(CoreContext.Current.Document.Instances.Count, Is.EqualTo(3));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DeleteBodyUndo()
    {
        var model = CoreContext.Current.Document;
        var body = TestGeomGenerator.CreateImprint().Body;
        model.Add(body);
        model.UndoHandler.Commit();
        Assert.That(CoreContext.Current.Document.EntityCount, Is.EqualTo(1));

        model.SafeDelete(new[] {body});
        model.UndoHandler.Commit();
        Assert.That(CoreContext.Current.Document.EntityCount, Is.EqualTo(0));

        Assert.That(CoreContext.Current.UndoHandler.UndoStack.Count, Is.EqualTo(2));
        CoreContext.Current.UndoHandler.DoUndo(1);
        Assert.That(CoreContext.Current.Document.EntityCount, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DeleteReferencedBody()
    {
        var model = CoreContext.Current.Document;
        var boxBody = Body.Create(new Box()
        {
            DimensionX = 20,
            DimensionY = 20,
            DimensionZ = 10,
        });
        boxBody.Position = new Pnt(-10, -10, 0);
        model.Add(boxBody);

        var cylBody = Body.Create(new Sphere()
        {
            Radius = 15
        });
        cylBody.Position = new Pnt(-10, -10, 0);
        model.Add(cylBody);

        Assert.That(CoreContext.Current.Document.EntityCount, Is.EqualTo(2));

        var boolOp = BooleanCut.Create(boxBody, new BodyShapeOperand(cylBody));
        model.UndoHandler.Commit();
        Assert.That(boolOp.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(boxBody.Shape, Path.Combine(_BasePath, "DeleteReferencedBody")), Is.True);

        model.SafeDelete(new[] {cylBody});
        model.UndoHandler.Commit();
        Assert.That(CoreContext.Current.Document.EntityCount, Is.EqualTo(1));
        Assert.That(boxBody.Shape.IsValid, Is.False);
        Assert.That((boxBody.Shape as ModifierBase)?.Operands[1] is Solid);
        Assert.That(boolOp.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(boxBody.Shape, Path.Combine(_BasePath, "DeleteReferencedBody")), Is.True);

        // Check Undo
        CoreContext.Current.UndoHandler.DoUndo(1);
        Assert.That(CoreContext.Current.Document.EntityCount, Is.EqualTo(2));
        Assert.That((boxBody.Shape as ModifierBase)?.Operands[1] is BodyShapeOperand);
        Assert.That(ModelCompare.CompareShape(boxBody.Shape, Path.Combine(_BasePath, "DeleteReferencedBody")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void UndoDeletionOfReferencingBody()
    {
        var model = CoreContext.Current.Document;
        var body1 = TestGeomGenerator.CreateBody(Box.Create(5, 5, 5), new Pnt());
        model.Add(body1);
        var body2 = TestGeomGenerator.CreateBody(Box.Create(5, 5, 5), new Pnt(2, 2, 0));
        model.Add(body2);
        BooleanFuse.Create(body2, new BodyShapeOperand(body1));
        model.UndoHandler.Commit();
        Assert.That(model.EntityCount, Is.EqualTo(2));

        model.SafeDelete(new []{body2});
        model.UndoHandler.Commit();
        Assert.That(model.EntityCount, Is.EqualTo(1));

        // Undo should link to the SAME body as before
        CoreContext.Current.UndoHandler.DoUndo(1);
        Assert.That(model.EntityCount, Is.EqualTo(2));
        var newBody2 = model.Get(1) as Body;
        Assert.That(((newBody2.RootShape as ModifierBase)?.Operands[1] as BodyShapeOperand)?.Body, Is.SameAs(body1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BodyNaming()
    {
        var body = Body.Create(new Box());
        Assert.That(body.Name, Is.EqualTo("Box_1"));
        body = Body.Create(new Box());
        Assert.That(body.Name, Is.EqualTo("Box_2"));
        body = Body.Create(new Cylinder());
        Assert.That(body.Name, Is.EqualTo("Cylinder_1"));

        // Serialization
        var serializedModel = Serializer.Serialize(Context.Current.Document, new SerializationContext());
        body = Body.Create(new Box());
        Assert.That(body.Name, Is.EqualTo("Box_3"));
        body = null;
        Context.Current.Document = Serializer.Deserialize<Model>(serializedModel, new SerializationContext());
        body = Body.Create(new Box());
        Assert.That(body.Name, Is.EqualTo("Box_3"));
    }
        
    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void WrapShapeOperandOnAdd()
    {
        var body1 = Body.Create(new Box());
        var body2 = Body.Create(new Box());
        var boolean = BooleanFuse.Create(body1, body2.Shape);
        Assert.That(boolean.Operands[1], Is.InstanceOf<BodyShapeOperand>());
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(false, TestName = "SecondBodyAlreadySerialized")]
    [TestCase(true, TestName = "SecondBodyInlineSerialized")]
    public void KeepBodyReferenceAcrossBodyOperand(bool order)
    {
        var model = CoreContext.Current.Document;
        var body1 = Body.Create(new Box());
        var body2 = Body.Create(new Box());
        var boolean = BooleanFuse.Create(body1, body2.Shape);
        var imprint = Imprint.Create(body1, body1.Shape.GetSubshapeReference(SubshapeType.Face, 1));
        if (order)
        {
            model.Add(body1);
            model.Add(body2);
        }
        else
        {
            model.Add(body2);
            model.Add(body1);
        }
        var serialized = Serializer.Serialize(model, new SerializationContext());
        Console.WriteLine(Serializer.Format(serialized));

        Context.InitWithDefault();
        model = Serializer.Deserialize<Model>(serialized, new SerializationContext());
        body1 = model.FindInstance(body1.Guid) as Body;
        Assert.That(body1, Is.Not.Null);
        body2 = model.FindInstance(body2.Guid) as Body;
        Assert.That(body2, Is.Not.Null);

        // The imprint shape and it's sketch must be part of body1, even if the context changed to body2
        // while deserializing the second boolean fuse operand.
        imprint = body1.Shape as Imprint;
        Assert.That(imprint.Body, Is.EqualTo(body1));
        Assert.That(imprint.Sketch.Body, Is.EqualTo(body1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DetectCircularReferenceOfShapes()
    {
        var body1 = TestGeomGenerator.CreateBox().Body;
        var body2 = Reference.Create(body1);
        body2.Position = new Pnt(20, 0, 0);

        BooleanFuse.Create(body1, new BodyShapeOperand(body2));
        Assert.That(body2.Shape.Make(Shape.MakeFlags.None), Is.False);
        Assert.That(Context.Current.MessageHandler.GetEntityMessages(body1.Shape).Any(msg => msg.Text.Contains("Circular dependency detected.")));
    }
}