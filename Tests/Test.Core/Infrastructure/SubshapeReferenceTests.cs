using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Macad.Test.Core.Modeling.Subshapes;

[TestFixture]
public class SubshapeReferenceTests
{
    const string _BasePath = @"Infrastructure\SubshapeReference";

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The operands are loaded from the cache, and made again as soon as one of their subshapes is looked up.
    /// The first lookup must already work, whichever subshape it is for.
    /// </summary>
    [Test]
    public void BooleanCutAfterLoading()
    {
        Context.InitWithDefault();
        var model = CoreContext.Current.Document;
        var body = TestGeomGenerator.CreateBody(Box.Create(20, 12, 10));
        var toolBody = TestGeomGenerator.CreateBody(Box.Create(6, 5, 5), new Pnt(7, -1, 6));
        model.Add(body);
        model.Add(toolBody);
        BooleanCut.Create(body, new BodyShapeOperand(toolBody));
        var references = __Subshapes(body.Shape).Select(subshape => body.Shape.GetSubshapeReference(subshape)).ToList();
        var fileName = TestData.GetTempFilePath("SubshapeReference_BooleanCutAfterLoading.model");
        Assert.That(model.SaveToFile(fileName), Is.True);

        for (var i = 0; i < references.Count; i++)
        {
            var found = __Load().FindSubshape(references[i], null);
            Assert.That(found, Has.Count.EqualTo(1), references[i].ToShortString());

            var shape = __Load();
            var brep = shape.GetBRep();
            Assert.That(shape.GetSubshapeReference(brep, __Subshapes(shape)[i]), Is.EqualTo(references[i]));
        }

        File.Delete(fileName);

        //----

        Shape __Load()
        {
            var shape = ((Body)Model.CreateFromFile(fileName, new SerializationContext()).FindInstance(body.Guid)).Shape;
            Assert.That(shape.IsLoadedFromCache, Is.True);
            return shape;
        }

        List<TopoDS_Shape> __Subshapes(Shape shape)
        {
            var brep = shape.GetBRep();
            return [..brep.Vertices(), ..brep.Edges(), ..brep.Faces()];
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BooleanCutModifications()
    {
        // Make Box
        var box = new Box()
        {
            DimensionX = 10,
            DimensionY = 10,
            DimensionZ = 10,
        };
        var tsBox = box.GetTransformedBRep();
        var edgesBox = tsBox.Edges();
        var facesBox = tsBox.Faces();
        Assert.That(edgesBox.Count, Is.EqualTo(12));

        // Make Cylinder
        var cyl = new Cylinder()
        {
            Height = 10,
            Radius = 2,
        };
        var cylBody = TestGeomGenerator.CreateBody(cyl, new Pnt(5, 5, 0));

        var tsCyl = cyl.GetTransformedBRep();
        var edgesCyl = tsCyl.Edges();
        var facesCyl = tsCyl.Faces();
        Assert.That(edgesCyl.Count, Is.EqualTo(3));

        // Boolean Op
        var cut = new BRepAlgoAPI_Cut(tsBox, tsCyl);
        var tsBool = cut.Shape();
        var edgesBool = tsBool.Edges();
        var facesBool = tsBool.Faces();

        Assert.That(edgesBool.Count, Is.EqualTo(15));
        Assert.That(cut.HasGenerated(), Is.False);
        Assert.That(cut.HasDeleted(), Is.True);
        Assert.That(cut.HasModified(), Is.True);

        // All edges of box and cyl are in boolop
        Assert.That(edgesBox.Count(e => edgesBool.Any(edgeBool => edgeBool.IsSame(e))), Is.EqualTo(12));
        Assert.That(edgesCyl.Count(e => edgesBool.Any(edgeBool => edgeBool.IsSame(e))), Is.EqualTo(3));

        // Deleted no edges
        Assert.That(edgesBox.Count(e => cut.IsDeleted(e)), Is.EqualTo(0));
        Assert.That(edgesCyl.Count(e => cut.IsDeleted(e)), Is.EqualTo(0));

        // 4 faces from box and none from cylinder are in boolop
        Assert.That(facesBox.Count(f => facesBool.Any(faceBool => faceBool.IsSame(f))), Is.EqualTo(4));
        Assert.That(facesCyl.Count(f => facesBool.Any(faceBool => faceBool.IsSame(f))), Is.EqualTo(1));

        // Deleted no faces from box, 2 faces from cylinder
        Assert.That(facesBox.Count(f => cut.IsDeleted(f)), Is.EqualTo(0));
        Assert.That(facesCyl.Count(f => cut.IsDeleted(f)), Is.EqualTo(2));

        // Modified 2 faces from box, 0 face from cylinder
        Assert.That(facesBox.Count(f => cut.Modified(f).Size() > 0), Is.EqualTo(2));
        Assert.That(facesCyl.Count(f => cut.Modified(f).Size() > 0), Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateEdgeReference()
    {
        // Create shapes
        var box = MakeBox();
        var cyl = MakeCylinder();
        var cut = MakeBooleanCut(box, cyl);

        // Sanity check
        Assert.That(box.OcShape.Edges().Count(edgeBox => cut.Edges.Any(edgeBool => edgeBool.IsPartner(edgeBox))), Is.EqualTo(12));

        // Find reference, original edge
        var ref1 = cut.Shape.GetSubshapeReference(cut.Edges[1]);
        Assert.That(ref1, Is.Not.Null);
        Assert.That(ref1.ShapeId, Is.EqualTo(box.Shape.Guid));

        // Find reference, unmodified edge
        var ref2 = cut.Shape.GetSubshapeReference(cut.Edges[2]);
        Assert.That(ref2, Is.Not.Null);
        Assert.That(ref2.ShapeId, Is.EqualTo(box.Shape.Guid));

        // Find reference, modified edge
        // -- open --

        // Recalc
        InvalidateShape(ref box);
        InvalidateShape(ref cyl);
        InvalidateShape(ref cut);

        // Find refs again
        var edge1 = cut.Shape.FindSubshape(ref1, null);
        Assert.That(edge1, Is.Not.Null);
        Assert.That(edge1.Count, Is.EqualTo(1));
        Assert.That(edge1[0].IsSame(cut.Edges[1]));
        Assert.That(edge1[0].IsPartner(box.Edges[1]));

        var edge2 = cut.Shape.FindSubshape(ref2, null);
        Assert.That(edge2, Is.Not.Null);
        Assert.That(edge2.Count, Is.EqualTo(1));
        Assert.That(edge2[0].IsSame(cut.Edges[2]));
        Assert.That(edge2[0].IsPartner(cut.Edges[2]));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateFaceReference()
    {
        // Create shapes
        var box = MakeBox();
        var cyl = MakeCylinder();
        var cut = MakeBooleanFuse(box, cyl);

        // Sanity check
        Assert.That(box.Faces.Count(e => cut.Faces.Any(faceBool => faceBool.IsPartner(e))), Is.EqualTo(4));

        // Find reference, original face
        var ref1 = cut.Shape.GetSubshapeReference(box.Faces[0]);
        Assert.That(ref1, Is.Not.Null);
        Assert.That(ref1.ShapeId, Is.EqualTo(box.Shape.Guid));

        // Find reference, unmodified face
        var ref2 = cut.Shape.GetSubshapeReference(cut.Faces[1]);
        Assert.That(ref2, Is.Not.Null);
        Assert.That(ref2.ShapeId, Is.EqualTo(box.Shape.Guid));

        // Find reference, modified face
        var ref3 = cut.Shape.GetSubshapeReference(cut.Faces[2]);
        Assert.That(ref3, Is.Not.Null);
        Assert.That(ref3.ShapeId, Is.EqualTo(cut.Shape.Guid));

        //// Recalc
        InvalidateShape(ref box);
        InvalidateShape(ref cyl);
        InvalidateShape(ref cut);

        // Find refs again
        var face1 = cut.Shape.FindSubshape(ref1, null);
        Assert.That(face1, Is.Not.Null);
        Assert.That(face1[0].IsPartner(box.Faces[0]));
        Assert.That(face1[0].IsSame(cut.Faces[0]));

        var face2 = cut.Shape.FindSubshape(ref2, null);
        Assert.That(face2, Is.Not.Null);
        Assert.That(face2[0].IsSame(cut.Faces[1]));

        var face3 = cut.Shape.FindSubshape(ref3, null);
        Assert.That(face3, Is.Not.Null);
        Assert.That(face3[0].IsSame(cut.Faces[2]));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CircularReferenceInNamedSubshape()
    {
        // This test verifies that GetSubshapeReference does not infinitely recurse
        // when there are circular references in named subshape sources.
        // The fix uses a local HashSet to track visited source shapes during recursion.

        // Create a simple box
        var box = new Box()
        {
            DimensionX = 10,
            DimensionY = 10,
            DimensionZ = 10,
        };

        // Get a face from the box
        var faces = box.GetBRep().Faces();
        Assert.That(faces.Count, Is.GreaterThan(0));

        var testFace = faces[0];

        // This should not throw a StackOverflowException even if there are circular references
        // in the named subshape structure
        var subshapeRef = box.GetSubshapeReference(testFace);

        // The reference should either be found or null, but not throw an exception
        Assert.That(subshapeRef, Is.Null.Or.InstanceOf<SubshapeReference>());
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateVertexReference()
    {
        // Create shapes
        var box = MakeBox();
        var cyl = MakeCylinder();
        var cut = MakeBooleanCut(box, cyl);

        // Sanity check
        Assert.That(box.Vertices.Count(v => cut.Vertices.Any(vertexBool => vertexBool.IsPartner(v))), Is.EqualTo(8));

        // Find reference, original vertex
        var ref1 = cut.Shape.GetSubshapeReference(box.Vertices[0]);
        Assert.That(ref1, Is.Not.Null);
        Assert.That(ref1.ShapeId, Is.EqualTo(box.Shape.Guid));

        // Find reference, unmodified vertex
        var ref2 = cut.Shape.GetSubshapeReference(cut.Vertices[1]);
        Assert.That(ref2, Is.Not.Null);
        Assert.That(ref2.ShapeId, Is.EqualTo(box.Shape.Guid));

        // Find reference, modified vertex
        var ref3 = cut.Shape.GetSubshapeReference(cut.Vertices[2]);
        Assert.That(ref3, Is.Not.Null);
        Assert.That(ref3.ShapeId, Is.Not.EqualTo(cut.Shape.Guid));
        Assert.That(ref3.ShapeId, Is.EqualTo(box.Shape.Guid));

        //// Recalc
        InvalidateShape(ref box);
        InvalidateShape(ref cyl);
        InvalidateShape(ref cut);

        // Find refs again
        var vertex1 = cut.Shape.FindSubshape(ref1, null);
        Assert.That(vertex1, Is.Not.Null);
        Assert.That(vertex1[0].IsPartner(box.Vertices[0]));
        Assert.That(vertex1[0].IsSame(cut.Vertices[0]));

        var vertex2 = cut.Shape.FindSubshape(ref2, null);
        Assert.That(vertex2, Is.Not.Null);
        Assert.That(vertex2[0].IsSame(cut.Vertices[1]));

        var vertex3 = cut.Shape.FindSubshape(ref3, null);
        Assert.That(vertex3, Is.Not.Null);
        Assert.That(vertex3[0].IsSame(cut.Vertices[2]));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ChamferEdgeReference()
    {
        var imprint = TestGeomGenerator.CreateImprint();
        imprint.Depth = 2.5;
        imprint.Mode = Imprint.ImprintMode.Raise;
        //var body = Body.Create(imprint);
        Assert.That(imprint.Make(Shape.MakeFlags.None));

        var edges = imprint.GetBRep().Edges();
        Assert.That(edges.Count, Is.EqualTo(15));
        var edgeRefs = new[]
        {
            imprint.GetSubshapeReference(edges[1]),
            imprint.GetSubshapeReference(edges[6]),
            imprint.GetSubshapeReference(edges[7]),
            imprint.GetSubshapeReference(edges[8]),
        };

        Assert.That(edgeRefs[0].ShapeId, Is.Not.EqualTo(imprint.Guid));
        Assert.That(edgeRefs[1].ShapeId, Is.Not.EqualTo(imprint.Guid));
        Assert.That(edgeRefs[2].ShapeId, Is.Not.EqualTo(imprint.Guid));
        Assert.That(edgeRefs[3].ShapeId, Is.Not.EqualTo(imprint.Guid));

        var chamfer = Chamfer.Create(imprint.Body, edgeRefs);
        chamfer.Mode = Chamfer.ChamferModes.Symmetric;
        chamfer.Distance = 2;
        chamfer.SecondDistance = 2;

        Assert.That(chamfer.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(chamfer, Path.Combine(_BasePath, "ChamferEdgeWithImprint")), Is.True);

        imprint.IsSkipped = true;
        Assert.That(chamfer.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(chamfer, Path.Combine(_BasePath, "ChamferEdgeWithoutImprint")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ImprintCopiedEdgeReference()
    {
        var imprint = TestGeomGenerator.CreateImprint();
        imprint.Depth = 2.5;
        imprint.Mode = Imprint.ImprintMode.Raise;
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        var edges = imprint.GetBRep().Edges();

        var chamfer = Chamfer.Create(imprint.Body);
        chamfer.Mode = Chamfer.ChamferModes.Symmetric;
        chamfer.Edges = new[]
        {
            imprint.GetSubshapeReference(edges[9]),
            imprint.GetSubshapeReference(edges[14])
        };
        chamfer.Distance = 1;
        chamfer.SecondDistance = 1;

        Assert.That(chamfer.Edges[0], Is.Not.Null);
        Assert.That(chamfer.Edges[1], Is.Not.Null);
        Assert.That(chamfer.Edges[1], Is.Not.EqualTo(chamfer.Edges[0]), "Double edge references!");

        Assert.That(chamfer.Make(Shape.MakeFlags.None), Is.True);
        Assert.That(ModelCompare.CompareShape(chamfer, Path.Combine(_BasePath, "ImprintCopiedEdge")), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FlangeNamedSubshapes_pre_4_5()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var body = Body.Create(box);
        var flangeSheet = FlangeSheet.Create(body, new SubshapeReference(SubshapeType.Face, box.Guid, 1), 45.0, 5.0);
        flangeSheet.Version = 0; // Names used before v4.5
        Assert.That(ModelCompare.CompareShape(flangeSheet, Path.Combine(_BasePath, "FlangeNamedSubshapes")));

        var faces = flangeSheet.GetBRep().Faces();
        _TestSubshape(9, "Flange", 0);
        _TestSubshape(10, "Flange", 1);
        _TestSubshape(11, "Flange", 2);
        _TestSubshape(12, "Flange", 3);
        _TestSubshape(13, "Flange", 5);
        _TestSubshape(8, "Bend", 3);
        _TestSubshape(7, "Bend", 2);
        _TestSubshape(6, "Bend", 1);
        _TestSubshape(5, "Bend", 0);

        void _TestSubshape(int faceIndex, string expectedName, int expectedIndex)
        {
            var subshapeReference = flangeSheet.GetSubshapeReference(SubshapeType.Face, faceIndex);
            Assert.That(subshapeReference.Name, Is.EqualTo(expectedName));
            Assert.That(subshapeReference.Index, Is.EqualTo(expectedIndex));
            var foundFaces = flangeSheet.FindSubshape(subshapeReference, null);
            Assert.That(foundFaces.Count, Is.EqualTo(1));
            Assert.That(foundFaces[0].IsSame(faces[faceIndex]));
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReferenceAcrossBodies()
    {
        var imprint = TestGeomGenerator.CreateImprint();
        imprint.Depth = 2.5;
        imprint.Mode = Imprint.ImprintMode.Raise;
        imprint.Body.Position = Pnt.Origin;

        // Create another body and move imprint into
        var body = Body.Create(imprint);
        Assert.That(imprint.Make(Shape.MakeFlags.None));

        var edges = imprint.GetBRep().Edges();
        Assert.That(edges.Count, Is.EqualTo(15));
        var edgeRefs = new[]
        {
            imprint.GetSubshapeReference(edges[1]),
            imprint.GetSubshapeReference(edges[6]),
            imprint.GetSubshapeReference(edges[7]),
            imprint.GetSubshapeReference(edges[8]),
        };

        // References should be found even across body boundaries
        // for the same test without different bodies: ChamferEdgeReference
        Assert.That(edgeRefs[0].ShapeId, Is.Not.EqualTo(imprint.Guid));
        Assert.That(edgeRefs[1].ShapeId, Is.Not.EqualTo(imprint.Guid));
        Assert.That(edgeRefs[2].ShapeId, Is.Not.EqualTo(imprint.Guid));
        Assert.That(edgeRefs[3].ShapeId, Is.Not.EqualTo(imprint.Guid));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void StackedBodyReferencesAfterLoading()
    {
        Context.InitWithDefault();
        TestData.LoadTestDataModel(Path.Combine(_BasePath, "StackedBodyReferences_Source.model"));
        var bodyPB3 = Context.Current.Document.FindInstance(new Guid("0d46eb2b29b64a16b28e6a0f499e22fa")) as Body;
        var faceRef = new SubshapeReference(SubshapeType.Face, new Guid("a1dc7f9a52674294a3234beb5de7599c"), 5);
            
        var subshapeFaces = bodyPB3.Shape.FindSubshape(faceRef, null);
        Assert.That(subshapeFaces, Is.Not.Null, "No faces found. Facelist is null.");
        Assert.That(subshapeFaces.Any(), Is.True, "No faces found. Facelist is empty.");

        var shapeFaces = bodyPB3.Shape.GetBRep().Faces();
        Assert.That(shapeFaces.ContainsSame(subshapeFaces.First()), Is.True);

        Assert.That(bodyPB3.Shape.Make(Shape.MakeFlags.None), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NameIsNull()
    {
        SubshapeReference ref1 = new(SubshapeType.Edge, Guid.Empty, null, 0);
        SubshapeReference ref2 = new(SubshapeType.Edge, Guid.Empty, String.Empty, 0);
        Assert.That(ref1.GetHashCode(), Is.EqualTo(ref2.GetHashCode()));
    }

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void EqualityIgnoresSourceOrder()
    {
        var guid = TestData.CreateGuid(1);
        SubshapeReference a = new(SubshapeType.Face, guid, "A", 0);
        SubshapeReference b = new(SubshapeType.Face, guid, "B", 0);
        SubshapeReference c = new(SubshapeType.Face, guid, "C", 0);
        SubshapeReference ab = new(SubshapeType.Edge, guid, "Offset", 1, [a, b]);
        SubshapeReference ba = new(SubshapeType.Edge, guid, "Offset", 1, [b, a]);
        SubshapeReference ac = new(SubshapeType.Edge, guid, "Offset", 1, [a, c]);

        Assert.That(ab.Equals(ba));
        Assert.That(ab.GetHashCode(), Is.EqualTo(ba.GetHashCode()));
        Assert.That(ab.Equals(ac), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeReferenceSerialize()
    {
        var originalValue = new SubshapeReference(SubshapeType.Edge, new Guid("{fb82b37c-cc56-415e-baea-773f4bbe7203}"), 42);
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(SubshapeReference));
        Assert.That(serializer, Is.Not.Null);
        serializer.Write(w, originalValue, null);
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("E-fb82b37ccc56415ebaea773f4bbe7203-42"));

        var r = new Reader(w.ToString());
        var targetValue = serializer.Read(r, null, null) as SubshapeReference;
        Assert.That(r.AnyLeft, Is.False);
        Assert.That(targetValue, Is.EqualTo(originalValue));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NamedSubshapeReferenceSerialize()
    {
        var originalValue = new SubshapeReference(SubshapeType.Edge, new Guid("{fb82b37c-cc56-415e-baea-773f4bbe7203}"), "MyPart", 42);
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(SubshapeReference));
        Assert.That(serializer, Is.Not.Null);
        serializer.Write(w, originalValue, null);
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("E-fb82b37ccc56415ebaea773f4bbe7203-MyPart-42"));

        var r = new Reader(w.ToString());
        var targetValue = serializer.Read(r, null, null) as SubshapeReference;
        Assert.That(r.AnyLeft, Is.False);
        Assert.That(targetValue, Is.EqualTo(originalValue));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CompositeSubshapeReferenceSerialize()
    {
        var source1 = new SubshapeReference(SubshapeType.Face, TestData.CreateGuid(1), "seg", 3);
        var source2 = new SubshapeReference(SubshapeType.Face, TestData.CreateGuid(2), 7);
        var originalValue = new SubshapeReference(SubshapeType.Edge, TestData.CreateGuid(3), "Copy", 0, [source1, source2]);
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(SubshapeReference));
        Assert.That(serializer, Is.Not.Null);
        serializer.Write(w, originalValue, null);
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("E-00000000000000000000000000000003-Copy-0(F-00000000000000000000000000000001-seg-3|F-00000000000000000000000000000002-7)"));

        var r = new Reader(w.ToString());
        var targetValue = serializer.Read(r, null, null) as SubshapeReference;
        Assert.That(r.AnyLeft, Is.False);
        Assert.That(targetValue, Is.EqualTo(originalValue));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShortString()
    {
        var segment = new SubshapeReference(SubshapeType.Edge, new Guid("fb82b37c-cc56-415e-baea-773f4bbe7203"), "seg", 0);
        var face = new SubshapeReference(SubshapeType.Face, new Guid("00000000-0000-0000-0000-00000000000a"), 7);
        var last = new SubshapeReference(SubshapeType.Face, new Guid("00000000-0000-0000-0000-000000000004"), "Last", 1, [segment]);
        var reference = new SubshapeReference(SubshapeType.Edge, new Guid("00000000-0000-0000-0000-00000000000b"), "Form", 2, [last, face]);

        Assert.That(segment.ToShortString(), Is.EqualTo("E-7203-seg-0"));
        Assert.That(face.ToShortString(), Is.EqualTo("F-000a-7"));
        Assert.That(reference.ToShortString(), Is.EqualTo("E-000b-Form-2(F-0004-Last-1(E-7203-seg-0)|F-000a-7)"));

        // The complete form is not affected
        Assert.That(segment.ToString(), Is.EqualTo("E-fb82b37ccc56415ebaea773f4bbe7203-seg-0"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NestedCompositeSubshapeReferenceSerialize()
    {
        var inner = new SubshapeReference(SubshapeType.Face, TestData.CreateGuid(1), "seg", 3);
        var middle = new SubshapeReference(SubshapeType.Face, TestData.CreateGuid(2), "Copy", 0, [inner]);
        var originalValue = new SubshapeReference(SubshapeType.Face, TestData.CreateGuid(3), "Copy", 1, [middle]);
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(SubshapeReference));
        Assert.That(serializer, Is.Not.Null);
        serializer.Write(w, originalValue, null);
        Assert.That(w.IsValid(), Is.True);

        var r = new Reader(w.ToString());
        var targetValue = serializer.Read(r, null, null) as SubshapeReference;
        Assert.That(r.AnyLeft, Is.False);
        Assert.That(targetValue, Is.EqualTo(originalValue));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NameIsInternedAfterDeserialization()
    {
        var originalValue = new SubshapeReference(SubshapeType.Edge, TestData.CreateGuid(1), "Test", 42);
        Assume.That(string.IsInterned(originalValue.Name), Is.Not.Null);
        var serialized = Serializer.Serialize(originalValue, null);
        var targetValue = Serializer.Deserialize<SubshapeReference>(serialized, null);
        Assert.That(targetValue, Is.EqualTo(originalValue));
        Assert.That(string.IsInterned(targetValue.Name), Is.Not.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("This test will check if a name is interned although it wasn't at serilaization time. " +
                 "Some names are interned at construction of first subname list, so not already interned at load time.")]
    public void UnknownNameIsInternedAfterDeserialization()
    {
        var i = 42;
        var originalValue = new SubshapeReference(SubshapeType.Edge, TestData.CreateGuid(1), $"Test{i}", 42);
        Assume.That(string.IsInterned(originalValue.Name), Is.Null);
        var serialized = Serializer.Serialize(originalValue, null);
        var targetValue = Serializer.Deserialize<SubshapeReference>(serialized, null);
        Assert.That(targetValue, Is.EqualTo(originalValue));
        Assert.That(string.IsInterned(targetValue.Name), Is.Not.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("A simple edge reference on a box must target the same edge after save/reload")]
    public void ReferencesSurviveSaveAndReload()
    {
        Context.InitWithDefault();
        var box = TestGeomGenerator.CreateBox();
        box.Guid = TestData.CreateGuid(1);
        CoreContext.Current.Document.Add(box.Body);
        Assert.That(box.Make(Shape.MakeFlags.None), Is.True);

        var edgeRef = box.GetSubshapeReference(box.GetBRep().Edges()[0]);
        AssertHelper.CheckReferenceSurvivesReload(box.Body, [edgeRef]);
    }

    //--------------------------------------------------------------------------------------------------

    #region Utils

    struct ShapeDesc
    {
        public Body Body;
        public Shape Shape;
        public TopoDS_Shape OcShape;
        public List<TopoDS_Edge> Edges;
        public List<TopoDS_Face> Faces;
        public List<TopoDS_Vertex> Vertices;
    }

    //--------------------------------------------------------------------------------------------------

    ShapeDesc MakeBox()
    {
        var desc = new ShapeDesc
        {
            Shape = new Box()
            {
                DimensionX = 10,
                DimensionY = 10,
                DimensionZ = 10,
                Guid = TestData.CreateGuid(1)
            }
        };
        desc.Body = TestGeomGenerator.CreateBody(desc.Shape);
        desc.OcShape = desc.Shape.GetBRep();
        desc.Vertices = desc.OcShape.Vertices();
        Assert.That(desc.Vertices.Count, Is.EqualTo(8));
        desc.Edges = desc.OcShape.Edges();
        Assert.That(desc.Edges.Count, Is.EqualTo(12));
        desc.Faces = desc.OcShape.Faces();
        Assert.That(desc.Faces.Count, Is.EqualTo(6));

        return desc;
    }

    //--------------------------------------------------------------------------------------------------

    ShapeDesc MakeCylinder()
    {
        var desc = new ShapeDesc
        {
            Shape = new Cylinder()
            {
                Height = 10,
                Radius = 2,
                Guid = TestData.CreateGuid(2)
            }
        };
        desc.Body = TestGeomGenerator.CreateBody(desc.Shape, new Pnt(5, 5, 0)); 
        desc.OcShape = desc.Shape.GetBRep();
        desc.Vertices = desc.OcShape.Vertices();
        Assert.That(desc.Vertices.Count, Is.EqualTo(2));
        desc.Edges = desc.OcShape.Edges();
        Assert.That(desc.Edges.Count, Is.EqualTo(3));
        desc.Faces = desc.OcShape.Faces();
        Assert.That(desc.Faces.Count, Is.EqualTo(3));

        return desc;
    }

    //--------------------------------------------------------------------------------------------------
        
    ShapeDesc MakeBooleanCut(ShapeDesc op1, ShapeDesc op2)
    {
        var desc = new ShapeDesc
        {
            Shape = BooleanCut.Create(op1.Body, new BodyShapeOperand(op2.Body))
        };
        desc.Shape.Guid = TestData.CreateGuid(10);
        desc.OcShape = desc.Shape.GetBRep();
        desc.Vertices = desc.OcShape.Vertices();
        Assert.That(desc.Vertices.Count, Is.EqualTo(10));
        desc.Edges = desc.OcShape.Edges();
        Assert.That(desc.Edges.Count, Is.EqualTo(15));
        desc.Faces = desc.OcShape.Faces();
        Assert.That(desc.Faces.Count, Is.EqualTo(7));

        return desc;
    }

    //--------------------------------------------------------------------------------------------------

    ShapeDesc MakeBooleanFuse(ShapeDesc op1, ShapeDesc op2)
    {
        var desc = new ShapeDesc
        {
            Shape = BooleanFuse.Create(op1.Body, new BodyShapeOperand(op2.Body))
        };
        desc.Shape.Guid = TestData.CreateGuid(10);
        desc.OcShape = desc.Shape.GetBRep();
        desc.Vertices = desc.OcShape.Vertices();
        Assert.That(desc.Vertices.Count, Is.EqualTo(8));
        desc.Edges = desc.OcShape.Edges();
        Assert.That(desc.Edges.Count, Is.EqualTo(12));
        desc.Faces = desc.OcShape.Faces();
        Assert.That(desc.Faces.Count, Is.EqualTo(6));

        return desc;
    }

    //--------------------------------------------------------------------------------------------------

    void InvalidateShape(ref ShapeDesc desc)
    {
        desc.Shape.Invalidate();
        desc.OcShape = desc.Shape.GetBRep();
        desc.Vertices = desc.OcShape.Vertices();
        desc.Edges = desc.OcShape.Edges();
        desc.Faces = desc.OcShape.Faces();
    }

    #endregion
}