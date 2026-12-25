using System;
using System.IO;
using Macad.Test.Utils;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using NUnit.Framework;
using Macad.Interaction;
using System.Linq;

namespace Macad.Test.Core.Modeling.Assemble;

[TestFixture]
public class BoxJointTests
{
    const string _BasePath = @"Modeling\Assemble\BoxJoint";

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithDefault();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SimpleEdge()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(-5, -5, -5));

        var (first, second) = BoxJoint.Create(body1, body2);
        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(first, Path.Combine(_BasePath, "SimpleEdge1"));

        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(second, Path.Combine(_BasePath, "SimpleEdge2"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SimpleMiddle()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(0, -5, -5));

        var (first, second) = BoxJoint.Create(body1, body2);

        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(first, Path.Combine(_BasePath, "SimpleMiddle1"));

        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(second, Path.Combine(_BasePath, "SimpleMiddle2"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void HalfIntrusion()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(0, -4, -5));

        var (first, second) = BoxJoint.Create(body1, body2);

        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(first, Path.Combine(_BasePath, "HalfIntrusion1"));

        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(second, Path.Combine(_BasePath, "HalfIntrusion2"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DifferentHeights()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(-5, -5, 0));

        var (first, second) = BoxJoint.Create(body1, body2);
        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(first, Path.Combine(_BasePath, "DifferentHeights1"));

        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(second, Path.Combine(_BasePath, "DifferentHeights2"));
    }

    //--------------------------------------------------------------------------------------------------
                 
    [Test]
    public void MultipleSolids()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(0, -5, -5));
        var carveBody = TestGeomGenerator.CreateBody(Box.Create(2, 5, 4), new Pnt(0, -5, -2));
        BooleanCut.Create(body2, new BodyShapeOperand(carveBody));

        var (first, second) = BoxJoint.Create(body1, body2);

        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(first, Path.Combine(_BasePath, "MultipleSolids1"));

        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(second, Path.Combine(_BasePath, "MultipleSolids2"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void RemoveExcess()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(0, -6, -5));

        var (first, second) = BoxJoint.Create(body1, body2);
        second.RemoveExcess = true;

        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(first, Path.Combine(_BasePath, "RemoveExcess1"));

        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(second, Path.Combine(_BasePath, "RemoveExcess2"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemoveMultipleExcess()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(0, -6, -5));
        var carveBody = TestGeomGenerator.CreateBody(Box.Create(2, 5, 4), new Pnt(0, -6, -2));
        BooleanCut.Create(body2, new BodyShapeOperand(carveBody));

        var (first, second) = BoxJoint.Create(body1, body2);
        second.RemoveExcess = true;

        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(first, Path.Combine(_BasePath, "RemoveMultipleExcess1"));

        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(second, Path.Combine(_BasePath, "RemoveMultipleExcess2"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Cascaded()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(-5, -5, -5));
        var body3 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(0, -5, -5));

        var (_, second) = BoxJoint.Create(body1, body2);
        var (first, third) = BoxJoint.Create(body1, body3);

        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(first, Path.Combine(_BasePath, "Cascaded1"));

        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(second, Path.Combine(_BasePath, "Cascaded2"));

        Assert.That(third.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(third, Path.Combine(_BasePath, "Cascaded3"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void VaryBoxCount()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(-5, -5, -5));

        var (first, second) = BoxJoint.Create(body1, body2);
        first.BoxCount = 4;

        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(first, Path.Combine(_BasePath, "VaryBoxCount1"));

        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(second, Path.Combine(_BasePath, "VaryBoxCount2"));

        second.BoxCount = 5;

        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(first, Path.Combine(_BasePath, "VaryBoxCount3"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void VaryOrder()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(-5, -5, -5));

        var (first, second) = BoxJoint.Create(body1, body2);
        first.ReverseOrder = true;

        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(first, Path.Combine(_BasePath, "VaryOrder1"));

        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(second, Path.Combine(_BasePath, "VaryOrder2"));

        second.ReverseOrder = false;

        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(first, Path.Combine(_BasePath, "VaryOrder3"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void DeleteBoth()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(-5, -5, -5));

        var (first, second) = BoxJoint.Create(body1, body2);

        body1.RemoveShape(first);

        Assert.That(body1.Shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(body1.Shape.GetBRep().Faces().Count, Is.EqualTo(6));

        Assert.That(body2.Shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(second.Body, Is.Null, "The associated shape is still connected to it's body.");
        Assert.That(body2.Shape.GetBRep().Faces().Count, Is.EqualTo(6), "The associated shape was not deleted.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DeleteOneBody()
    {
        var model = CoreContext.Current.Document;
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        model.Add(body1);
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(-5, -5, -5));
        model.Add(body2);

        var (first, second) = BoxJoint.Create(body1, body2);
        model.UndoHandler.Commit();

        model.SafeDelete(new[] {body1});
        model.UndoHandler.Commit();

        Assert.That(body1.Shape, Is.Null);

        Assert.That(body2.Shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(second.Body, Is.Null, "The associated shape is still connected to it's body.");
        Assert.That(body2.Shape.GetBRep().Faces().Count, Is.EqualTo(6), "The associated shape was not deleted.");

        Assert.That(first.Body, Is.Null, "The reference to the first shape still exists.");

        // Check undo
        Assert.That(model.UndoHandler.CanUndo, Is.True);
        model.UndoHandler.DoUndo(1);

        Assert.That(body2.Shape, Is.InstanceOf<BoxJoint>());
        Assert.That(body2.Shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(body2.Shape.GetBRep().Faces().Count, Is.GreaterThan(6));

        body1 = model.FindInstance(body1.Guid) as Body;
        Assert.That(body1, Is.Not.Null);
        Assert.That(body1.Shape, Is.InstanceOf<BoxJoint>());
        Assert.That(body1.Shape.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(body1.Shape.GetBRep().Faces().Count, Is.GreaterThan(6));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SameBeginning()
    {
        var body1 = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "Source1.brep"));
        var body2 = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "Source2.brep"));

        var (first, second) = BoxJoint.Create(body1, body2);
        first.ReverseOrder = false;
        first.BoxCount = 4; // Only visible if boxcount is even
        first.RemoveExcess = true;
        second.RemoveExcess = true;
        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);

        var compound = new TopoDS_Compound();
        var builder = new BRep_Builder();
        builder.MakeCompound(compound);
        builder.Add(compound, body1.GetTransformedBRep());
        builder.Add(compound, body2.GetTransformedBRep());
        AssertHelper.IsSameModel(compound, Path.Combine(_BasePath, "SameBeginning"));

        first.ReverseOrder = true;
        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);

        compound = new TopoDS_Compound();
        builder.MakeCompound(compound);
        builder.Add(compound, body1.GetTransformedBRep());
        builder.Add(compound, body2.GetTransformedBRep());
        AssertHelper.IsSameModel(compound, Path.Combine(_BasePath, "SameBeginning2"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void Ratio()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(-5, -5, -5));

        var (first, second) = BoxJoint.Create(body1, body2);
        first.Ratio = 0.25;

        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(first, Path.Combine(_BasePath, "Ratio01"));
        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(second, Path.Combine(_BasePath, "Ratio02"));

        second.ReverseOrder = true;
        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(first, Path.Combine(_BasePath, "Ratio11"));
        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(second, Path.Combine(_BasePath, "Ratio12"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CustomBoxRatios()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(-5, -5, -5));

        var (first, second) = BoxJoint.Create(body1, body2);

        first.BoxCount = 5;
        first.CustomBoxRatios = new[] {0.1, 0.2, 0.3, 0.4, 0.5};

        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(first, Path.Combine(_BasePath, "CustomBoxRatios01a"));
        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(second, Path.Combine(_BasePath, "CustomBoxRatios01b"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CustomBoxRatiosOrder()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(-5, -5, -5));

        var (first, second) = BoxJoint.Create(body1, body2);

        first.BoxCount = 5;
        first.CustomBoxRatios = new[] {0.1, 0.2, 0.3, 0.4, 0.5};
        first.ReverseOrder = true;

        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(first, Path.Combine(_BasePath, "CustomBoxRatiosOrder01a"));
        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(second, Path.Combine(_BasePath, "CustomBoxRatiosOrder01b"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CustomBoxRatiosAreSynced()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(-5, -5, -5));

        var (first, second) = BoxJoint.Create(body1, body2);
        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(second.Make(Shape.MakeFlags.None), Is.True);

        first.CustomBoxRatios = new[] {0.1, 0.2, 0.3, 0.2, 0.2};
        Assert.That(first.CustomBoxRatios, Is.EqualTo(new[] {0.1, 0.2, 0.3, 0.2, 0.2}));
        Assert.That(second.CustomBoxRatios, Is.EqualTo(new[] {0.1, 0.2, 0.3, 0.2, 0.2}));
        Assert.That(second.CustomBoxRatios, Is.Not.SameAs(first.CustomBoxRatios));

        second.CustomBoxRatios = null;
        Assert.That(first.CustomBoxRatios, Is.Null);
        Assert.That(second.CustomBoxRatios, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SyncDoesNotReadBackFromPartiallySyncedPartner()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(-5, -5, -5));

        var (first, second) = BoxJoint.Create(body1, body2);

        // Bring the partner out of sync, so that syncing changes a property before CustomBoxRatios
        typeof(BoxJoint).GetField("_BoxCount", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                        .SetValue(second, 4);

        first.CustomBoxRatios = new[] {0.1, 0.2, 0.3, 0.2, 0.2};
        Assert.That(first.CustomBoxRatios, Is.EqualTo(new[] {0.1, 0.2, 0.3, 0.2, 0.2}));
        Assert.That(first.BoxCount, Is.EqualTo(5));
        Assert.That(second.CustomBoxRatios, Is.EqualTo(new[] {0.1, 0.2, 0.3, 0.2, 0.2}));
        Assert.That(second.BoxCount, Is.EqualTo(5));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CustomBoxRatiosAreSyncedAfterReload([Values(false, true)] bool changeSecond)
    {
        var model = CoreContext.Current.Document;
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        model.Add(body1);
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(-5, -5, -5));
        model.Add(body2);
        BoxJoint.Create(body1, body2);

        // Reload without making the shapes, like when the BReps are loaded from the cache
        var serialized = Serializer.Serialize(model, new SerializationContext());
        model = Serializer.Deserialize<Model>(serialized, new SerializationContext());
        CoreContext.Current.Document = model;
        var first = (model.FindInstance(body1.Guid) as Body)?.Shape as BoxJoint;
        var second = (model.FindInstance(body2.Guid) as Body)?.Shape as BoxJoint;
        Assert.That(first, Is.Not.Null);
        Assert.That(second, Is.Not.Null);

        var changed = changeSecond ? second : first;
        changed.CustomBoxRatios = new[] {0.1, 0.2, 0.3, 0.2, 0.2};
        Assert.That(first.CustomBoxRatios, Is.EqualTo(new[] {0.1, 0.2, 0.3, 0.2, 0.2}));
        Assert.That(second.CustomBoxRatios, Is.EqualTo(new[] {0.1, 0.2, 0.3, 0.2, 0.2}));

        changed.CustomBoxRatios = null;
        Assert.That(first.CustomBoxRatios, Is.Null);
        Assert.That(second.CustomBoxRatios, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CustomBoxRatiosLessEntries()
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(-5, -5, -5));

        var (first, second) = BoxJoint.Create(body1, body2);

        first.BoxCount = 5;
        first.CustomBoxRatios = new[] {0.1, 0.2, 0.3, 0.4};

        Assert.That(first.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(first, Path.Combine(_BasePath, "CustomBoxRatiosLessEntries01"));
    }

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void Clone()
    {
        var model = CoreContext.Current.Document;
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        model.Add(body1);
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(-5, -5, -5));
        model.Add(body2);
        BoxJoint.Create(body1, body2);
        var clones = InteractiveContext.Current.DocumentController.Duplicate([body2], new CloneOptions(cloneReferencedBodies: false)).ToList();

        var third = (clones[0] as Body)?.Shape as BoxJoint;
        Assert.That(third != null);
        third.Body.Position = new Pnt(0, -5, -5);

        Assert.That((third.Operands[1] as BodyShapeOperand)?.Body, Is.EqualTo(body1));
        Assert.That(((body1.Shape as ModifierBase)?.Operands[1] as BodyShapeOperand)?.Body, Is.EqualTo(third.Body));

        Assert.That(body1.Shape.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(body1.Shape, Path.Combine(_BasePath, "Clone1"));

        Assert.That(third.Make(Shape.MakeFlags.None), Is.True);
        AssertHelper.IsSameModel(third, Path.Combine(_BasePath, "Clone3"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void CloneBothBodies()
    {        
        var model = CoreContext.Current.Document;
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        model.Add(body1);
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), new Pnt(-5, -5, -5));
        model.Add(body2);
        BoxJoint.Create(body1, body2);
        var clones = InteractiveContext.Current.DocumentController.Duplicate([body1, body2]).ToList();

        Assert.That(clones.Count, Is.EqualTo(2));
        Assert.That(clones, Is.All.Not.Null);
        var clone1 = clones[0] as Body;
        var clone2 = clones[1] as Body;
        Assert.That((clone1.RootShape as BoxJoint).AssociatedShape.Body, Is.EqualTo(clone2));
        Assert.That((clone2.RootShape as BoxJoint).AssociatedShape.Body, Is.EqualTo(clone1));
        Assert.That((clone1.RootShape as BoxJoint).Operands[0], Is.Not.TypeOf<BoxJoint>());
        Assert.That((clone2.RootShape as BoxJoint).Operands[0], Is.Not.TypeOf<BoxJoint>());
        Assert.That(body1.Shape.Make(Shape.MakeFlags.None));
    }
        
    //--------------------------------------------------------------------------------------------------
    

    //--------------------------------------------------------------------------------------------------

    static BoxJoint _CreateForSubshapeReferences(string source, bool isFirst)
    {
        var body1 = TestGeomGenerator.CreateBody(Box.Create(10, 2, 10), new Pnt(-5, -5, -5));
        var body2 = TestGeomGenerator.CreateBody(Box.Create(2, 10, 10), source switch
        {
            "Edge" or "ManyBoxes" => new Pnt(-5, -5, -5),
            "Middle" or "MultipleSolids" => new Pnt(0, -5, -5),
            "Excess" => new Pnt(0, -6, -5),
            _ => throw new ArgumentException(source)
        });
        body1.Shape.Guid = TestData.CreateGuid(1);
        body2.Shape.Guid = TestData.CreateGuid(2);

        if (source == "MultipleSolids")
        {
            var carveBody = TestGeomGenerator.CreateBody(Box.Create(2, 5, 4), new Pnt(0, -5, -2));
            carveBody.Shape.Guid = TestData.CreateGuid(3);
            BooleanCut.Create(body2, new BodyShapeOperand(carveBody)).Guid = TestData.CreateGuid(4);
        }

        var (first, second) = BoxJoint.Create(body1, body2);
        first.Guid = TestData.CreateGuid(10);
        second.Guid = TestData.CreateGuid(11);
        first.BoxCount = source == "ManyBoxes" ? 5 : 3;
        first.RemoveExcess = second.RemoveExcess = source == "Excess";

        var joint = isFirst ? first : second;
        Assert.That(joint.Make(Shape.MakeFlags.None));
        return joint;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences([Values("Edge", "ManyBoxes", "Middle", "MultipleSolids", "Excess")] string source, [Values] bool isFirst)
    {
        var joint = _CreateForSubshapeReferences(source, isFirst);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(joint, allowedIndexBased: 0);
            AssertHelper.IsSameSubshapeReferences(joint, Path.Combine(_BasePath, $"SubshapeReferences_{source}{(isFirst ? 1 : 2)}"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_SurviveChange([Values("Edge", "ManyBoxes", "Middle", "MultipleSolids", "Excess")] string source, [Values] bool isFirst)
    {
        var joint = _CreateForSubshapeReferences(source, isFirst);

        AssertHelper.AreSubshapeReferencesStableAfterChange(joint, () => joint.Ratio *= 1.05);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_SurviveReload([Values] bool isFirst)
    {
        var joint = _CreateForSubshapeReferences("Edge", isFirst);
        var brep = joint.GetBRep();
        var references = brep.Faces().Cast<TopoDS_Shape>()
                             .Concat(brep.Edges())
                             .Select(shape => joint.GetSubshapeReference(brep, shape));

        // Named references without sources must be found again, too
        foreach (var reference in references)
        {
            var text = Serializer.Serialize(reference, new SerializationContext());
            var restored = Serializer.Deserialize<SubshapeReference>(text, new SerializationContext());
            Assert.That(restored, Is.EqualTo(reference));
            Assert.That(joint.FindSubshape(restored, null), Has.Count.EqualTo(1), reference.ToString());
        }
    }

    //--------------------------------------------------------------------------------------------------

}