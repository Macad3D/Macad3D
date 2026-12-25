using System.IO;
using System.Linq;
using Macad.Common.Serialization;
using Macad.Test.Utils;
using Macad.Core;
using Macad.Core.Geom;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Modeling.Sheet;

[TestFixture]
public class FlangeSheetTests
{
    const string _BasePath = @"Modeling\Sheet\FlangeSheet";

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Simple()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 45.0, 5.0);

        Assert.That(ModelCompare.CompareShape(flangeSheet, Path.Combine(_BasePath, "Simple")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Continuity()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 45.0, 5.0);

        var brep = flangeSheet.GetBRep();
        Assert.That(brep, Is.Not.Null);

        int countG1 = 0;
        foreach (var face in brep.Faces().Skip(5).Take(4))
        {
            foreach (var sharedEdge in face.Edges())
            {
                var otherFace = FaceAlgo.FindConnectedFace(brep, face, sharedEdge);
                if (BRep_Tool.Continuity(sharedEdge, face, otherFace) >= GeomAbs_Shape.G1)
                {
                    countG1++;
                }
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Reverse()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 45.0, 5.0);
        flangeSheet.Reverse = true;

        Assert.That(ModelCompare.CompareShape(flangeSheet, Path.Combine(_BasePath, "Reverse")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoRadius()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 45.0, 5.0, 0.0);

        Assert.That(ModelCompare.CompareShape(flangeSheet, Path.Combine(_BasePath, "NoRadius")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void Multiple()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet1 = FlangeSheet.Create(body, box.GetSubshapeReference(SubshapeType.Face, 1), 20.0, 5.0);
        var flangeSheet2 = FlangeSheet.Create(body, box.GetSubshapeReference(SubshapeType.Face, 3), 40.0, 5.0);
        var flangeSheet3 = FlangeSheet.Create(body, box.GetSubshapeReference(SubshapeType.Face, 0), 60.0, 5.0);
        var flangeSheet4 = FlangeSheet.Create(body, box.GetSubshapeReference(SubshapeType.Face, 2), 80.0, 5.0);
        var flangeSheet5 = FlangeSheet.Create(body, flangeSheet4.GetSubshapeReference(SubshapeType.Face, 7), 30.0, 5.0);

        Assert.That(ModelCompare.CompareShape(flangeSheet5, Path.Combine(_BasePath, "Multiple")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoLength()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 45.0, 0);

        Assert.That(ModelCompare.CompareShape(flangeSheet, Path.Combine(_BasePath, "NoLength")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoBend()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 0.0, 5);

        Assert.That(ModelCompare.CompareShape(flangeSheet, Path.Combine(_BasePath, "NoBend")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReliefRectangular()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 45.0, 5.0, 1.0);
        flangeSheet.Relief = FlangeSheet.ReliefFlags.Rectangular;

        Assert.That(ModelCompare.CompareShape(flangeSheet, Path.Combine(_BasePath, "ReliefRectangular")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReliefRectangularReversed()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 45.0, 5.0, 1.0);
        flangeSheet.Reverse = true;
        flangeSheet.Relief = FlangeSheet.ReliefFlags.Rectangular;

        Assert.That(ModelCompare.CompareShape(flangeSheet, Path.Combine(_BasePath, "ReliefRectangularReversed")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReliefRectangularOutside()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 45.0, 5.0, 1.0);
        flangeSheet.Relief = FlangeSheet.ReliefFlags.Rectangular | FlangeSheet.ReliefFlags.OppositeSide;

        Assert.That(ModelCompare.CompareShape(flangeSheet, Path.Combine(_BasePath, "ReliefRectangularOutside")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GapStart()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 45.0, 5.0);
        flangeSheet.StartGap = 2.5;

        Assert.That(ModelCompare.CompareShape(flangeSheet, Path.Combine(_BasePath, "GapStart")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GapEnd()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 45.0, 5.0);
        flangeSheet.EndGap = 2.5;

        Assert.That(ModelCompare.CompareShape(flangeSheet, Path.Combine(_BasePath, "GapEnd")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GapStartEnd()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 45.0, 5.0);
        flangeSheet.StartGap = 2.0;
        flangeSheet.EndGap = 5.0;

        Assert.That(ModelCompare.CompareShape(flangeSheet, Path.Combine(_BasePath, "GapStartEnd")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GapToBig()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 45.0, 5.0);
        flangeSheet.StartGap = 5.0;
        flangeSheet.EndGap = 5.0;

        Assert.That(flangeSheet.Make(Shape.MakeFlags.None), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GapAndRelief()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 45.0, 5.0);
        flangeSheet.StartGap = 2.0;
        flangeSheet.EndGap = 5.0;
        flangeSheet.Relief = FlangeSheet.ReliefFlags.Rectangular;

        Assert.That(ModelCompare.CompareShape(flangeSheet, Path.Combine(_BasePath, "GapAndRelief")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SwappedEdgeDirection()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 2), 45.0, 5.0);
        flangeSheet.StartGap = 2.0;
        flangeSheet.EndGap = 5.0;
        flangeSheet.Relief = FlangeSheet.ReliefFlags.Rectangular;

        Assert.That(ModelCompare.CompareShape(flangeSheet, Path.Combine(_BasePath, "SwappedEdgeDirection")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TwoFlangesOnSameFace()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet1 = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 45.0, 5.0);
        flangeSheet1.StartGap = 7.5;
        flangeSheet1.EndGap = 0.5;
        flangeSheet1.Relief = FlangeSheet.ReliefFlags.Rectangular;
        var flangeSheet2= FlangeSheet.Create(body, flangeSheet1.GetSubshapeReference(SubshapeType.Face, 7), 45.0, 5.0);
        flangeSheet2.StartGap = 5.0;
        flangeSheet2.EndGap = 0.5;
        flangeSheet2.Relief = FlangeSheet.ReliefFlags.Rectangular | FlangeSheet.ReliefFlags.OppositeSide;
        var flangeSheet3 = FlangeSheet.Create(body, flangeSheet2.GetSubshapeReference(SubshapeType.Face, 6), 45.0, 5.0);
        flangeSheet3.StartGap = 1.0;
        flangeSheet3.EndGap = 1.0;

        Assert.That(ModelCompare.CompareShape(flangeSheet3, Path.Combine(_BasePath, "TwoFlangesOnSameFace")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SecondFlangeOnFlangeSide()
    {
        var source = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "SecondFlangeOnFlangeSide_Source.brep"));
        Assert.That(source, Is.Not.Null);

        var flangeSheet = FlangeSheet.Create(source, new SubshapeReference(SubshapeType.Face, source.Shape.Guid, 2), 45.0, 5.0);

        Assert.That(ModelCompare.CompareShape(flangeSheet, Path.Combine(_BasePath, "SecondFlangeOnFlangeSide")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Compatibility_pre_4_5_GapFaceNames()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 45.0, 5.0);
        flangeSheet.Version = 0; // Names used before v4.5
        flangeSheet.StartGap = 2.0;
        flangeSheet.EndGap = 5.0;
        Assert.That(flangeSheet.Make(Shape.MakeFlags.None));

        Assert.Multiple(() =>
        {
            var faceRef = flangeSheet.GetSubshapeReference(SubshapeType.Face, 7);
            Assert.That(faceRef, Is.EqualTo(new SubshapeReference(SubshapeType.Face, flangeSheet.Guid, "StartGap", 0)), "Test 1");
            faceRef = flangeSheet.GetSubshapeReference(SubshapeType.Face, 5);
            Assert.That(faceRef, Is.EqualTo(new SubshapeReference(SubshapeType.Face, flangeSheet.Guid, "EndGap", 0)), "Test 2");

            // Reversed
            flangeSheet.Reverse = true;
            Assert.That(flangeSheet.Make(Shape.MakeFlags.None));
            faceRef = flangeSheet.GetSubshapeReference(SubshapeType.Face, 5);
            Assert.That(faceRef, Is.EqualTo(new SubshapeReference(SubshapeType.Face, flangeSheet.Guid, "StartGap", 0)), "Test 3");
            faceRef = flangeSheet.GetSubshapeReference(SubshapeType.Face, 7);
            Assert.That(faceRef, Is.EqualTo(new SubshapeReference(SubshapeType.Face, flangeSheet.Guid, "EndGap", 0)), "Test 4");

            // With relief
            flangeSheet.Relief = FlangeSheet.ReliefFlags.Rectangular;
            Assert.That(flangeSheet.Make(Shape.MakeFlags.None));
            faceRef = flangeSheet.GetSubshapeReference(SubshapeType.Face, 5);
            Assert.That(faceRef, Is.EqualTo(new SubshapeReference(SubshapeType.Face, flangeSheet.Guid, "StartGap", 0)), "Test 5");
            faceRef = flangeSheet.GetSubshapeReference(SubshapeType.Face, 7);
            Assert.That(faceRef, Is.EqualTo(new SubshapeReference(SubshapeType.Face, flangeSheet.Guid, "EndGap", 0)), "Test 6");

            // Start only
            flangeSheet.EndGap = 0;
            Assert.That(flangeSheet.Make(Shape.MakeFlags.None));
            faceRef = flangeSheet.GetSubshapeReference(SubshapeType.Face, 5);
            Assert.That(faceRef, Is.EqualTo(new SubshapeReference(SubshapeType.Face, flangeSheet.Guid, "StartGap", 0)), "Test 7");
            Assert.That(flangeSheet.FindSubshape(faceRef, null), Is.EqualTo(flangeSheet.FindSubshape(new SubshapeReference(SubshapeType.Face, flangeSheet.Guid, "EndGap", 0), null)), "Test 8");

            // No gap
            flangeSheet.StartGap = 0;
            Assert.That(flangeSheet.Make(Shape.MakeFlags.None));
            Assert.That(flangeSheet.FindSubshape(new SubshapeReference(SubshapeType.Face, flangeSheet.Guid, "StartGap", 0), null), Is.Null, "Test 9");
            Assert.That(flangeSheet.FindSubshape(new SubshapeReference(SubshapeType.Face, flangeSheet.Guid, "EndGap", 0), null), Is.Null, "Test 10");

            // End only
            flangeSheet.EndGap = 5.0;
            Assert.That(flangeSheet.Make(Shape.MakeFlags.None));
            faceRef = flangeSheet.GetSubshapeReference(SubshapeType.Face, 8);
            Assert.That(faceRef, Is.EqualTo(new SubshapeReference(SubshapeType.Face, flangeSheet.Guid, "EndGap", 0)), "Test 11");
            Assert.That(flangeSheet.FindSubshape(faceRef, null), Is.EqualTo(flangeSheet.FindSubshape(new SubshapeReference(SubshapeType.Face, flangeSheet.Guid, "StartGap", 0), null)), "Test 12");

            // Skipped
            flangeSheet.IsSkipped = true;
            Assert.That(flangeSheet.FindSubshape(new SubshapeReference(SubshapeType.Face, flangeSheet.Guid, "StartGap", 0), null), Is.Not.Null, "Test 13");
            Assert.That(flangeSheet.FindSubshape(new SubshapeReference(SubshapeType.Face, flangeSheet.Guid, "EndGap", 0), null), Is.Not.Null, "Test 14");
        });
    }


    //--------------------------------------------------------------------------------------------------

    [Test]
    [Explicit("ToDo")]
    public void FlangesOnSameFaceWithNoGaps()
    {
        /* The Flange modifier shouldn't allow this:
         * 1. The Unfold modifier will probably have problems finding bend section, since faces are shared between bend sections.
         * 2. It cannot be produced. To have separate flanges there must be a minimum gap between them (by cutting, edging, etc)
         */
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet1 = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 45.0, 5.0);
        flangeSheet1.StartGap = 7.5;
        flangeSheet1.EndGap = 0.0;
        flangeSheet1.Relief = FlangeSheet.ReliefFlags.Rectangular;
        var flangeSheet2 = FlangeSheet.Create(body, flangeSheet1.GetSubshapeReference(SubshapeType.Face, 7), 45.0, 5.0);
        flangeSheet2.StartGap = 5.0;
        flangeSheet2.EndGap = 0.0;
        flangeSheet2.Relief = FlangeSheet.ReliefFlags.Rectangular | FlangeSheet.ReliefFlags.OppositeSide;
        var flangeSheet3 = FlangeSheet.Create(body, flangeSheet2.GetSubshapeReference(SubshapeType.Face, 12), 45.0, 5.0);
        flangeSheet3.StartGap = 0.0;
        flangeSheet3.EndGap = 0.0;
        Assert.That(flangeSheet3.Make(Shape.MakeFlags.None));

        Assert.That(flangeSheet3.Make(Shape.MakeFlags.DebugOutput));
        Assert.That(ModelCompare.CompareShape(flangeSheet3, Path.Combine(_BasePath, "FlangesOnSameFaceWithNoGaps")));
    }

    //--------------------------------------------------------------------------------------------------

    static FlangeSheet _CreateForSubshapeReferences(string source)
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        box.Guid = TestData.CreateGuid(1);
        var body = Body.Create(box);
        var flange = FlangeSheet.Create(body, box.GetSubshapeReference(SubshapeType.Face, 1), 45.0, 5.0);
        flange.Guid = TestData.CreateGuid(10);

        switch (source)
        {
            case "Simple":
                break;
            case "Reverse":
                flange.Reverse = true;
                break;
            case "StartGap":
                flange.StartGap = 2.0;
                break;
            case "EndGap":
                flange.EndGap = 3.0;
                break;
            case "Gaps":
                (flange.StartGap, flange.EndGap) = (2.0, 3.0);
                break;
            case "Relief":
                flange.Relief = FlangeSheet.ReliefFlags.Rectangular;
                break;
            case "GapsRelief":
                (flange.StartGap, flange.EndGap) = (2.0, 3.0);
                flange.Relief = FlangeSheet.ReliefFlags.Rectangular;
                break;
            case "GapsReliefOpposite":
                (flange.StartGap, flange.EndGap) = (2.0, 3.0);
                flange.Relief = FlangeSheet.ReliefFlags.Rectangular | FlangeSheet.ReliefFlags.OppositeSide;
                break;
            case "NoBend":
                flange.Angle = 0.0;
                break;
            case "NoLength":
                flange.Length = 0.0;
                break;
            case "Stacked":
                Assert.That(flange.Make(Shape.MakeFlags.None));
                var tipFace = flange.FindSubshape(new SubshapeReference(SubshapeType.Face, flange.Guid, "FlangeTip", 0), null).Single();
                flange = FlangeSheet.Create(body, flange.GetSubshapeReference(flange.GetBRep(), tipFace), 30.0, 4.0);
                flange.Guid = TestData.CreateGuid(11);
                break;
            default:
                Assert.Fail(source);
                break;
        }

        Assert.That(flange.Make(Shape.MakeFlags.None));
        return flange;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences([Values("Simple", "Reverse", "StartGap", "EndGap", "Gaps", "Relief", "GapsRelief", "GapsReliefOpposite", "NoBend", "NoLength", "Stacked")] string source)
    {
        var flange = _CreateForSubshapeReferences(source);

        Assert.Multiple(() =>
        {
            AssertHelper.HasValidSubshapeReferences(flange, allowedIndexBased: 0);
            AssertHelper.IsSameSubshapeReferences(flange, Path.Combine(_BasePath, $"SubshapeReferences_{source}"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferences_SurviveChange([Values("Simple", "Reverse", "StartGap", "EndGap", "Gaps", "Relief", "GapsRelief", "GapsReliefOpposite", "NoBend", "NoLength", "Stacked")] string source)
    {
        var flange = _CreateForSubshapeReferences(source);

        // The angle is not changed, so that the faces keep their direction
        AssertHelper.AreSubshapeReferencesStableAfterChange(flange, () =>
        {
            flange.Length *= 1.05;
            flange.Radius *= 1.05;
            flange.StartGap *= 1.05;
            flange.EndGap *= 1.05;
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("The faces of the flange must be found again if gaps and relief are added")]
    public void SubshapeReferences_SurviveAddingGapsAndRelief()
    {
        var flange = _CreateForSubshapeReferences("Simple");
        string[] names = ["BendInner", "BendOuter", "BendStart", "BendEnd", "FlangeInner", "FlangeOuter", "FlangeStart", "FlangeEnd", "FlangeTip"];
        var references = names.Select(name => new SubshapeReference(SubshapeType.Face, flange.Guid, name, 0)).ToList();
        var directions = references.Select(__GetDirection).ToList();

        (flange.StartGap, flange.EndGap) = (2.0, 3.0);
        flange.Relief = FlangeSheet.ReliefFlags.Rectangular;
        Assert.That(flange.Make(Shape.MakeFlags.None));

        for (int i = 0; i < names.Length; i++)
        {
            Assert.That(__GetDirection(references[i]).IsEqual(directions[i], 0.0001), names[i]);
        }

        Dir __GetDirection(SubshapeReference reference)
        {
            var found = flange.FindSubshape(reference, null);
            Assert.That(found, Is.Not.Null, reference.ToString());
            Assert.That(found, Has.Count.EqualTo(1), reference.ToString());
            return FaceAlgo.GetFaceCenterNormal(found[0].ToFace()).Direction;
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("If only one gap remains, its face must be found by the names of both gaps")]
    public void SubshapeReferences_GapFaces()
    {
        var flange = _CreateForSubshapeReferences("Gaps");
        SubshapeReference[] sources = [((Box)flange.Predecessor).GetSubshapeReference(SubshapeType.Face, 1)];
        var startRef = new SubshapeReference(SubshapeType.Face, flange.Guid, "StartGap", 1, sources);
        var endRef = new SubshapeReference(SubshapeType.Face, flange.Guid, "EndGap", 1, sources);

        var startFace = flange.FindSubshape(startRef, null).Single();
        var endFace = flange.FindSubshape(endRef, null).Single();
        Assert.That(startFace.IsSame(endFace), Is.False);
        Assert.That(flange.GetSubshapeReference(startFace), Is.EqualTo(startRef));
        Assert.That(flange.GetSubshapeReference(endFace), Is.EqualTo(endRef));

        // Start only
        flange.EndGap = 0;
        Assert.That(flange.Make(Shape.MakeFlags.None));
        startFace = flange.FindSubshape(startRef, null).Single();
        Assert.That(flange.FindSubshape(endRef, null).Single().IsSame(startFace));
        Assert.That(flange.GetSubshapeReference(startFace), Is.EqualTo(startRef));

        // End only
        (flange.StartGap, flange.EndGap) = (0.0, 3.0);
        Assert.That(flange.Make(Shape.MakeFlags.None));
        endFace = flange.FindSubshape(endRef, null).Single();
        Assert.That(flange.FindSubshape(startRef, null).Single().IsSame(endFace));
        Assert.That(flange.GetSubshapeReference(endFace), Is.EqualTo(endRef));

        // No gap
        flange.EndGap = 0;
        Assert.That(flange.Make(Shape.MakeFlags.None));
        Assert.That(flange.FindSubshape(startRef, null), Is.Null);
        Assert.That(flange.FindSubshape(endRef, null), Is.Null);

        // Skipped, both names lead to the face of the source
        flange.IsSkipped = true;
        startFace = flange.FindSubshape(startRef, null).Single();
        Assert.That(flange.FindSubshape(endRef, null).Single().IsSame(startFace));
        Assert.That(flange.GetSubshapeReference(startFace), Is.EqualTo(sources[0]));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("Files of older versions contain references with the old names, which must still be found")]
    public void Compatibility_pre_4_5()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var first = FlangeSheet.Create(body, box.GetSubshapeReference(SubshapeType.Face, 1), 45.0, 5.0);
        Assert.That(first.Version, Is.EqualTo(1));

        Assert.That(first.Make(Shape.MakeFlags.None));
        var tipCenter = first.FindSubshape(new SubshapeReference(SubshapeType.Face, first.Guid, "FlangeTip", 0), null).Single().CenterOfMass();

        // Reference the tip of the flange by its old name
        first.Version = 0;
        Assert.That(first.Make(Shape.MakeFlags.None));
        var tipFace = first.GetBRep().Faces().Single(face => face.CenterOfMass().Distance(tipCenter) < 0.0001);
        var reference = first.GetSubshapeReference(first.GetBRep(), tipFace);
        Assert.That(reference.Name, Is.EqualTo("Flange"));
        Assert.That(reference.Sources, Is.Null);
        var second = FlangeSheet.Create(body, reference, 30.0, 4.0);
        second.Version = 0;
        Assert.That(second.Make(Shape.MakeFlags.None));
        var volume = second.GetBRep().Volume();
        first.Version = 1;
        second.Version = 1;

        // Load as file of an old version
        var serialized = Serializer.Serialize(body);
        body = Serializer.Deserialize<Body>(serialized, new SerializationContext { Version = new(4, 4) });
        second = body?.Shape as FlangeSheet;
        Assert.That(second, Is.Not.Null);
        first = second.Predecessor as FlangeSheet;
        Assert.That(first, Is.Not.Null);
        Assert.That(first.Version, Is.EqualTo(0));
        Assert.That(second.Version, Is.EqualTo(0));
        Assert.That(second.Make(Shape.MakeFlags.None));
        Assert.That(second.GetBRep().Volume(), Is.EqualTo(volume).Within(0.0001));

        // The old version must be kept when saved with the current version
        serialized = Serializer.Serialize(body);
        body = Serializer.Deserialize<Body>(serialized, new SerializationContext());
        second = body?.Shape as FlangeSheet;
        Assert.That(second, Is.Not.Null);
        Assert.That(second.Version, Is.EqualTo(0));
        Assert.That(second.Make(Shape.MakeFlags.None));
        Assert.That(second.GetBRep().Volume(), Is.EqualTo(volume).Within(0.0001));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("Undo, duplicate and copy/paste have no file version, the names must not change")]
    public void Compatibility_NoFileVersion([Values(0, 1)] int version)
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flange = FlangeSheet.Create(body, box.GetSubshapeReference(SubshapeType.Face, 1), 45.0, 5.0);
        flange.Version = version;

        var serialized = Serializer.Serialize(body);
        body = Serializer.Deserialize<Body>(serialized, new SerializationContext());
        Assert.That(((FlangeSheet)body.Shape).Version, Is.EqualTo(version));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("Files saved by development versions already have the new file version, but do not contain the version of the flange")]
    public void Compatibility_MissingVersion()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        FlangeSheet.Create(body, box.GetSubshapeReference(SubshapeType.Face, 1), 45.0, 5.0);

        var serialized = Serializer.Serialize(body);
        var withoutVersion = System.Text.RegularExpressions.Regex.Replace(serialized, @"Version:\s*1\s*,?", "");
        Assert.That(withoutVersion, Is.Not.EqualTo(serialized));
        body = Serializer.Deserialize<Body>(withoutVersion, new SerializationContext { Version = new(5, 0) });
        Assert.That(((FlangeSheet)body.Shape).Version, Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------

}
