using System;
using System.IO;
using Macad.Common;
using Macad.Core;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Modeling.Modifier2D;

[TestFixture]
public class CrossSectionTests
{
    const string _BasePath = @"Modeling\Modifier2D\CrossSection";

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(CrossSection.WireFilter.All)]
    [TestCase(CrossSection.WireFilter.Inner)]
    [TestCase(CrossSection.WireFilter.Outer)]
    public void Filter(CrossSection.WireFilter filter)
    {
        var body = TestGeomGenerator.CreateHollowCylinder()?.Body;
        Assert.That(body, Is.Not.Null);

        var section = CrossSection.Create(body, Pln.XOY.Translated(new Vec(0, 0, 5)));
        section.Filter = filter;
        Assert.That(section, Is.Not.Null);

        AssertHelper.IsMade(section);
        AssertHelper.IsSameModel(section, Path.Combine(_BasePath, $"Filter{filter}"));
    }
    
    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void FilterInnerInexistent()
    {
        var body = TestGeomGenerator.CreateCylinder()?.Body;
        Assert.That(body, Is.Not.Null);

        var section = CrossSection.Create(body, Pln.XOY.Translated(new Vec(0, 0, 5)));
        section.Filter = CrossSection.WireFilter.Inner;
        Assert.That(section, Is.Not.Null);

        Assert.That(section.Make(Shape.MakeFlags.None), Is.False);
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(CrossSection.WireFilter.All)]
    [TestCase(CrossSection.WireFilter.Inner)]
    [TestCase(CrossSection.WireFilter.Outer)]
    public void MultipleSections(CrossSection.WireFilter filter)
    {
        var body = TestGeomGenerator.CreateHollowCylinder()?.Body;
        var body2 = TestGeomGenerator.CreateHollowCylinder()?.Body;
        body2.Position = new Pnt(25, 0, 0);
        BooleanFuse.Create(body, new BodyShapeOperand(body2));

        var section = CrossSection.Create(body, Pln.XOY.Translated(new Vec(0, 0, 5)));
        section.Filter = filter;
        Assert.That(section, Is.Not.Null);

        AssertHelper.IsMade(section);
        AssertHelper.IsSameModel(section, Path.Combine(_BasePath, $"MultipleSections{filter}"));

    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(0.0, 0.0)]
    [TestCase(0.0, 10.0)]
    [TestCase(0.0, 11.0)]
    [TestCase(45.0, 0.0)]
    [TestCase(45.0, 4.0)]
    public void PlaneProposal(double rotation, double planeZ)
    {
        var cylinder = TestGeomGenerator.CreateCylinder();
        Taper.Create(cylinder.Body, cylinder.GetSubshapeReference(SubshapeType.Face, 0), cylinder.GetSubshapeReference(SubshapeType.Edge, 2), 40.0);
        var body = cylinder.Body;
        body.Position = new Pnt(0, 0, 10);
        body.Rotation = new Quaternion(Dir.DY.ToVec(), rotation.ToRad());

        var proposedPlane = CrossSection.ProposePlane(body, Pln.XOY.Translated(new Vec(0, 0, planeZ)));
        var section = CrossSection.Create(body, proposedPlane);
        Assert.That(section, Is.Not.Null);

        AssertHelper.IsMade(section);
        AssertHelper.IsSameModel(section, Path.Combine(_BasePath, $"PlaneProposal_{rotation}_{planeZ}"));
    }

    //--------------------------------------------------------------------------------------------------

    static CrossSection _CreateForSubshapeReferences(string source)
    {
        Body body;
        var plane = Pln.XOY.Translated(new Vec(0, 0, 5));

        switch (source)
        {
            case "Box":
            case "Coplanar":
            case "ThroughEdges":
            case "DoubleCutFaces":
                var box = TestGeomGenerator.CreateBox();
                box.Guid = TestData.CreateGuid(1);
                body = box.Body;
                if (source == "Coplanar")
                {
                    plane = Pln.XOY.Translated(new Vec(0, 0, 10));
                }
                else if (source == "ThroughEdges")
                {
                    plane = new Pln(new Pnt(5, 5, 5), new Dir(1, -1, 0));
                }
                else if (source == "DoubleCutFaces")
                {
                    // The notch leaves two U-shaped faces, each of them generates two edges
                    var notch = TestGeomGenerator.CreateBody(Box.Create(2, 20, 20), new Pnt(3, -5, 3));
                    notch.Shape.Guid = TestData.CreateGuid(2);
                    BooleanCut.Create(body, new BodyShapeOperand(notch)).Guid = TestData.CreateGuid(3);
                }
                break;

            case "HollowCylinder":
                var cut = TestGeomGenerator.CreateHollowCylinder();
                cut.Guid = TestData.CreateGuid(3);
                ((Shape)cut.Operands[0]).Guid = TestData.CreateGuid(1);
                ((Shape)cut.Operands[1]).Guid = TestData.CreateGuid(2);
                body = cut.Body;
                break;

            case "Imprint":
                body = TestGeomGenerator.CreateImprint(startGuid: 1).Body;
                plane = Pln.XOY.Translated(new Vec(0, 0, 5.5));
                break;

            default:
                throw new ArgumentException(source);
        }

        var section = CrossSection.Create(body, plane);
        section.Guid = TestData.CreateGuid(10);
        Assert.That(section.Make(Shape.MakeFlags.None));
        return section;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences([Values("Box", "Coplanar", "ThroughEdges", "HollowCylinder", "DoubleCutFaces", "Imprint")] string source)
    {
        var section = _CreateForSubshapeReferences(source);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(section, allowedIndexBased: 0);
            AssertHelper.IsSameSubshapeReferences(section, Path.Combine(_BasePath, $"SubshapeReferences_{source}"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_SurvivePlaneChange([Values("Box", "DoubleCutFaces", "Imprint")] string source)
    {
        var section = _CreateForSubshapeReferences(source);

        AssertHelper.AreSubshapeReferencesStableAfterChange(section, () => section.Plane = section.Plane.Translated(new Vec(0, 0, 0.2)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("The names of the section edges must be usable by the following modifiers")]
    public void SubshapeReferences_Extruded()
    {
        var section = _CreateForSubshapeReferences("Box");
        var extrude = Extrude.Create(section.Body);
        extrude.Guid = TestData.CreateGuid(11);
        Assert.That(extrude.Make(Shape.MakeFlags.None));

        AssertHelper.HasValidSubshapeReferences(extrude, allowedIndexBased: 0);
        AssertHelper.AreSubshapeReferencesStableAfterChange(extrude, () => section.Plane = section.Plane.Translated(new Vec(0, 0, 0.2)));
    }

    //--------------------------------------------------------------------------------------------------

}