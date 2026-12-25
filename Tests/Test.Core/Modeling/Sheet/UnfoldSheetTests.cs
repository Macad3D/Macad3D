using Macad.Core;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;
using System.IO;
using System.Linq;

namespace Macad.Test.Core.Modeling.Sheet;

[TestFixture]
public class UnfoldSheetTests
{
    const string _BasePath = @"Modeling\Sheet\UnfoldSheet";

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Simple()
    {
        var source = TestData.GetBodyFromBRep(Path.Combine(_BasePath, @"..\FlangeSheet\Simple.brep"));
        Assert.That(source, Is.Not.Null);

        var unfold = UnfoldSheet.Create(source); // Root face assumed: 12
        Assert.That(unfold, Is.Not.Null);
            
        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "Simple")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GapAndRelief()
    {
        var source = TestData.GetBodyFromBRep(Path.Combine(_BasePath, @"..\FlangeSheet\GapAndRelief.brep"));
        Assert.That(source, Is.Not.Null);

        var unfold = UnfoldSheet.Create(source);
        Assert.That(unfold, Is.Not.Null);

        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "GapAndRelief")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SimpleMultiple()
    {
        var source = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "SimpleMultiple_Source.brep"));
        Assert.That(source, Is.Not.Null);

        var unfold = UnfoldSheet.Create(source);
        Assert.That(unfold, Is.Not.Null);

        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "SimpleMultiple")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Multiple()
    {
        var source = TestData.GetBodyFromBRep(Path.Combine(_BasePath, @"..\FlangeSheet\Multiple.brep"));
        Assert.That(source, Is.Not.Null);

        var unfold = UnfoldSheet.Create(source);
        Assert.That(unfold, Is.Not.Null);

        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        Assert.That(Context.Current.MessageHandler.GetEntityMessages(unfold).Where(msg => msg.Severity == MessageSeverity.Error).Count, Is.Zero, "Shape has error.");
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "Multiple")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoRadius()
    {
        var source = TestData.GetBodyFromBRep(Path.Combine(_BasePath, @"..\FlangeSheet\NoRadius.brep"));
        Assert.That(source, Is.Not.Null);

        var unfold = UnfoldSheet.Create(source);
        Assert.That(unfold, Is.Not.Null);

        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "NoRadius")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoLength()
    {
        var source = TestData.GetBodyFromBRep(Path.Combine(_BasePath, @"..\FlangeSheet\NoLength.brep"));
        Assert.That(source, Is.Not.Null);

        var unfold = UnfoldSheet.Create(source);
        Assert.That(unfold, Is.Not.Null);

        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "NoLength")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Complex()
    {
        var source = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "Complex_Source.brep"));
        Assert.That(source, Is.Not.Null);

        var unfold = UnfoldSheet.Create(source);
        Assert.That(unfold, Is.Not.Null);

        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "Complex")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoFlange()
    {
        var source = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "NoFlange_Source.brep"));
        Assert.That(source, Is.Not.Null);

        var unfold = UnfoldSheet.Create(source);
        Assert.That(unfold, Is.Not.Null);

        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "NoFlange")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AnotherStartFace()
    {
        var source = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "NoFlange_Source.brep"));
        Assert.That(source, Is.Not.Null);

        var unfold = UnfoldSheet.Create(source, source.Shape.GetSubshapeReference(SubshapeType.Face, 3)); // Also try with 2
        Assert.That(unfold, Is.Not.Null);

        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "AnotherStartFace")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AbandonedFaces()
    {
        var source = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "AbandonedFaces_Source.brep"));
        Assert.That(source, Is.Not.Null);

        var unfold = UnfoldSheet.Create(source);
        Assert.That(unfold, Is.Not.Null);

        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "AbandonedFaces")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CircEdgesOnFlatSection()
    {
        var body = TestData.GetBodyFromBRep(Path.Combine(_BasePath, @"CircEdgesOnFlatSection_Source.brep"));
        Assert.That(body, Is.Not.Null);

        var unfold = UnfoldSheet.Create(body);
        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "CircEdgesOnFlatSection")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CircCutoutOnFlatSection()
    {
        var body = TestData.GetBodyFromBRep(Path.Combine(_BasePath, @"CircCutoutOnFlatSection_Source.brep"));
        Assert.That(body, Is.Not.Null);

        var unfold = UnfoldSheet.Create(body);
        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "CircCutoutOnFlatSection")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ArcCutoutOnFlatSection()
    {
        var source = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "ArcCutoutOnFlatSection_Source.brep"));
        Assert.That(source, Is.Not.Null);
        var unfold = UnfoldSheet.Create(source);

        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, $"ArcCutoutOnFlatSection")));
        Assert.That(Context.Current.MessageHandler.GetEntityMessages(unfold).All(msg => msg.Severity == MessageSeverity.Trace));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SliceSideFaces()
    {
        var source = TestData.GetTestDataBRep(Path.Combine(_BasePath, @"..\FlangeSheet\Simple.brep"));
        Assert.That(source, Is.Not.Null);
        ShapeUpgrade_UnifySameDomain unify = new(source, true);
        unify.Build();
        var body = Body.Create(Solid.Create(unify.Shape()));

        var unfold = UnfoldSheet.Create(body);
        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "SliceSideFaces")));
    }

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void SliceSideFaces_Multiple()
    {
        var source = TestData.GetTestDataBRep(Path.Combine(_BasePath, "SimpleMultiple_Source.brep"));
        Assert.That(source, Is.Not.Null);
        ShapeUpgrade_UnifySameDomain unify = new(source, true);
        unify.Build();
        var body = Body.Create(Solid.Create(unify.Shape()));

        var unfold = UnfoldSheet.Create(body);
        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "SliceSideFaces_Multiple")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SliceSideFaces_NoFlange()
    {
        var source = TestData.GetTestDataBRep(Path.Combine(_BasePath, "NoFlange_Source.brep"));
        Assert.That(source, Is.Not.Null);
        ShapeUpgrade_UnifySameDomain unify = new(source, true);
        unify.Build();
        var body = Body.Create(Solid.Create(unify.Shape()));

        var unfold = UnfoldSheet.Create(body);
        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "SliceSideFaces_NoFlange")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SliceSideFaces_Relief()
    {
        var source = TestData.GetTestDataBRep(Path.Combine(_BasePath, @"..\FlangeSheet\ReliefRectangular.brep"));
        Assert.That(source, Is.Not.Null);
        ShapeUpgrade_UnifySameDomain unify = new(source, true);
        unify.Build();
        var body = Body.Create(Solid.Create(unify.Shape()));

        var unfold = UnfoldSheet.Create(body);
        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "SliceSideFaces_Relief")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase("Bracket")]
    [TestCase("Seam")]
    [TestCase("Breakthrough")]
    [TestCase("Crimp")]
    [TestCase("DoubleBendSection")]
    [TestCase("Slotted", Explicit = true)] // Not supported yet
    public void ImportedCases(string caseName)
    {
        var source = TestData.GetBodyFromBRep(Path.Combine(_BasePath, $"Imported{caseName}_Source.brep"));
        Assert.That(source, Is.Not.Null);

        var unfold = UnfoldSheet.Create(source);
        Assert.That(unfold, Is.Not.Null);

        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, $"Imported{caseName}")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EllipticalSideEdge()
    {
        var body = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "EllipticalSideEdge_Source.brep"));
        Assert.That(body, Is.Not.Null);

        var unfold = UnfoldSheet.Create(body);
        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "EllipticalSideEdge")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EllipticalNonplanarUnified()
    {
        var body = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "EllipticalNonplanarUnified_Source.brep"));
        Assert.That(body, Is.Not.Null);
        var solidShape = body.Shape;

        var unfold = UnfoldSheet.Create(body, solidShape.GetSubshapeReference(SubshapeType.Face, 21));
        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "EllipticalNonplanarUnified1")));

        unfold.StartFace = solidShape.GetSubshapeReference(SubshapeType.Face, 15);
        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "EllipticalNonplanarUnified2")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MultipleSolids()
    {
        var body1 = TestData.GetBodyFromBRep(Path.Combine(_BasePath, @"..\FlangeSheet\Simple.brep"));
        var body2 = TestData.GetBodyFromBRep(Path.Combine(_BasePath, @"..\FlangeSheet\Simple.brep"));
        body2.Position = new(0, 30, 0);
        BooleanFuse.Create(body1, new BodyShapeOperand(body2));
        Assert.That(body1.Shape.GetBRep().Solids().Count, Is.EqualTo(2));

        var unfold = UnfoldSheet.Create(body1);
        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "MultipleSolids1")));

        unfold.StartFace = (unfold.Predecessor as Shape).GetSubshapeReference(SubshapeType.Face, 14);
        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "MultipleSolids2")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BSplineSideEdge()
    {
        // Imported model, one side face of the bend is a freeform BSpline surface, its arcs
        // are non-planar BSpline curves split into two edges each.
        var body = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "BSplineSideEdge_Source.brep"));
        Assert.That(body, Is.Not.Null);

        var unfold = UnfoldSheet.Create(body);
        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "BSplineSideEdge")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FreeformSideSplitArc()
    {
        // Synthetic model: L-shaped sheet with a 90 deg bend (R1/R2). The near side face of the bend
        // is planar with circular arcs. The far side face of the bend is a BSpline surface bulging out
        // of the flange ends, the bend was built from two halves, so its BSpline arcs are split into
        // two edges each.
        var body = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "FreeformSideSplitArc_Source.brep"));
        Assert.That(body, Is.Not.Null);

        var unfold = UnfoldSheet.Create(body);
        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "FreeformSideSplitArc")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FreeformSideNotCoaxial()
    {
        // Synthetic model: like FreeformSideSplitArc, but the outer bend cylinder is not coaxial to
        // the inner one. This is no valid bend section and must not be unfolded.
        var body = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "FreeformSideNotCoaxial_Source.brep"));
        Assert.That(body, Is.Not.Null);

        var unfold = UnfoldSheet.Create(body);
        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        Assert.That(Context.Current.MessageHandler.GetEntityMessages(unfold)
                           .Any(msg => msg.Severity == MessageSeverity.Warning && msg.Text.Contains("No bend sections found")),
                    "Bend section was detected.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NurbsBendFace()
    {
        // Synthetic model: L-shaped sheet with a 90 deg bend (R1/R2), fused from flanges and bend
        // without unifying, then converted to NURBS. All faces are BSpline surfaces, the bend faces
        // are BSpline cylinders, all edges are BSpline curves. Face 12 is the bottom of the horizontal flange.
        var body = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "NurbsBendFace_Source.brep"));
        Assert.That(body, Is.Not.Null);

        var unfold = UnfoldSheet.Create(body, body.Shape.GetSubshapeReference(SubshapeType.Face, 12));
        Assert.That(unfold.Make(Shape.MakeFlags.DebugOutput));
        Assert.That(Context.Current.MessageHandler.GetEntityMessages(unfold).All(msg => msg.Severity == MessageSeverity.Trace));
        AssertHelper.IsWatertight(unfold);
        Assert.That(ModelCompare.CompareShape(unfold, Path.Combine(_BasePath, "NurbsBendFace")));
    }

    //--------------------------------------------------------------------------------------------------

    static (UnfoldSheet Unfold, FlangeSheet Flange) _CreateForSubshapeReferences(string source)
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        box.Guid = TestData.CreateGuid(1);
        var body = Body.Create(box);
        var flange = FlangeSheet.Create(body, box.GetSubshapeReference(SubshapeType.Face, 1), 45.0, 5.0);
        flange.Guid = TestData.CreateGuid(2);

        switch (source)
        {
            case "Simple":
                break;

            case "GapsRelief":
                (flange.StartGap, flange.EndGap) = (2.0, 3.0);
                flange.Relief = FlangeSheet.ReliefFlags.Rectangular;
                break;

            case "TwoSides":
                FlangeSheet.Create(body, box.GetSubshapeReference(SubshapeType.Face, 0), 60.0, 4.0).Guid = TestData.CreateGuid(3);
                break;

            case "Stacked":
                Assert.That(flange.Make(Shape.MakeFlags.None));
                var tipFace = flange.FindSubshape(new SubshapeReference(SubshapeType.Face, flange.Guid, "FlangeTip", 0), null).Single();
                FlangeSheet.Create(body, flange.GetSubshapeReference(flange.GetBRep(), tipFace), 30.0, 4.0).Guid = TestData.CreateGuid(3);
                break;

            case "MergedSideFaces":
                // The boolean operation merges the side faces of flat and bend sections. The second solid isn't unfold.
                var otherBody = TestGeomGenerator.CreateBody(Box.Create(5, 5, 1), new Pnt(-20, 0, 0));
                otherBody.Shape.Guid = TestData.CreateGuid(3);
                BooleanFuse.Create(body, new BodyShapeOperand(otherBody)).Guid = TestData.CreateGuid(4);
                break;

            default:
                Assert.Fail(source);
                break;
        }

        var unfold = UnfoldSheet.Create(body, box.GetSubshapeReference(SubshapeType.Face, 4));
        unfold.Guid = TestData.CreateGuid(10);
        Assert.That(unfold.Make(Shape.MakeFlags.None));
        return (unfold, flange);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences([Values("Simple", "GapsRelief", "TwoSides", "Stacked", "MergedSideFaces")] string source)
    {
        var (unfold, _) = _CreateForSubshapeReferences(source);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(unfold, allowedIndexBased: 0);
            AssertHelper.IsSameSubshapeReferences(unfold, Path.Combine(_BasePath, $"SubshapeReferences_{source}"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("If no side faces must be split, all references must be taken over from the source")]
    public void SubshapeReferences_SameAsSource([Values("Simple", "GapsRelief", "TwoSides", "Stacked")] string source)
    {
        var (unfold, _) = _CreateForSubshapeReferences(source);

        AssertHelper.HasSameSubshapeReferencesAsSource(unfold);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_SurviveChange([Values("Simple", "GapsRelief", "TwoSides", "Stacked", "MergedSideFaces")] string source)
    {
        var (unfold, flange) = _CreateForSubshapeReferences(source);

        AssertHelper.AreSubshapeReferencesStableAfterChange(unfold, () =>
        {
            // Keep the change smaller than the bend sections, since the expected subshapes are found by their position
            flange.Length *= 1.01;
            flange.Radius *= 1.01;
        });
    }

    //--------------------------------------------------------------------------------------------------

}
