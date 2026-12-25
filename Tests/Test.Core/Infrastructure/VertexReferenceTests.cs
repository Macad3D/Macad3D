using System.Collections.Generic;
using System.Linq;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Geom;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Infrastructure;

[TestFixture]
public class VertexReferenceTests
{
    [Test]
    public void ReferencesConnectedEdges()
    {
        var box = TestGeomGenerator.CreateBox();
        var brep = box.GetBRep();

        foreach (var vertex in brep.Vertices())
        {
            var reference = box.GetSubshapeReference(vertex);
            Assert.That(reference.Name, Is.EqualTo("Vertex"));
            Assert.That(reference.Index, Is.EqualTo(0));
            var expectedSources = brep.Edges().Where(edge => edge.Vertices().ContainsSame(vertex)).Select(edge => box.GetSubshapeReference(edge));
            Assert.That(reference.Sources, Is.EquivalentTo(expectedSources));
            Assert.That(reference.Sources, Has.Length.EqualTo(3));

            // Save and restore
            var text = Serializer.Serialize(reference, new SerializationContext());
            var restored = Serializer.Deserialize<SubshapeReference>(text, new SerializationContext());
            Assert.That(restored, Is.EqualTo(reference));

            var found = box.FindSubshape(restored, null);
            Assert.That(found, Has.Count.EqualTo(1));
            Assert.That(found[0].IsSame(vertex));
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("Older files contain references which consist of the index only")]
    public void FindsReferenceByIndex()
    {
        var box = TestGeomGenerator.CreateBox();
        var vertices = box.GetBRep().Vertices();
        for (int i = 0; i < vertices.Count; i++)
        {
            var found = box.FindSubshape(new SubshapeReference(SubshapeType.Vertex, box.Guid, i), null);
            Assert.That(found, Has.Count.EqualTo(1));
            Assert.That(found[0].IsSame(vertices[i]));
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("Vertices of the source keep their reference, except the ones at the removed edge")]
    public void Chamfer_ForwardsRemainingVertices()
    {
        var box = TestGeomGenerator.CreateBox();
        var edge = box.GetBRep().Edges()[0];
        var removed = edge.Vertices().Select(vertex => box.GetSubshapeReference(vertex)).ToList();
        var remaining = box.GetBRep().Vertices().Select(vertex => box.GetSubshapeReference(vertex)).Except(removed).ToList();
        Assert.That(removed, Has.Count.EqualTo(2));
        Assert.That(remaining, Has.Count.EqualTo(6));

        var chamfer = Chamfer.Create(box.Body, [box.GetSubshapeReference(edge)]);
        Assert.That(chamfer.Make(Shape.MakeFlags.None));

        foreach (var reference in remaining)
        {
            var found = chamfer.FindSubshape(reference, null);
            Assert.That(found, Has.Count.EqualTo(1), reference.ToString());
            Assert.That(chamfer.GetSubshapeReference(found[0]), Is.EqualTo(reference));
        }
        foreach (var reference in removed)
        {
            Assert.That(chamfer.FindSubshape(reference, null), Is.Null.Or.Empty, reference.ToString());
        }

        // The four new vertices are referenced by the edges of the chamfer
        var newReferences = chamfer.GetBRep().Vertices().Select(vertex => chamfer.GetSubshapeReference(vertex)).Except(remaining).ToList();
        Assert.That(newReferences, Has.Count.EqualTo(4));
        Assert.That(newReferences.All(reference => reference.ShapeId == chamfer.Guid && reference.Name == "Vertex"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("The vertex is still found if one of its edges is removed, as long as the others identify it")]
    public void RemovedEdge()
    {
        var sketch = Sketch.Create();
        Body.Create(sketch);
        sketch.Points.Add(0, new Pnt2d(0, 0));
        sketch.Points.Add(1, new Pnt2d(10, 0));
        sketch.Points.Add(2, new Pnt2d(0, 10));
        sketch.Points.Add(3, new Pnt2d(-10, -5));
        sketch.Segments.Add(0, new SketchSegmentLine(0, 1));
        sketch.Segments.Add(1, new SketchSegmentLine(0, 2));
        sketch.Segments.Add(2, new SketchSegmentLine(0, 3));
        Assert.That(sketch.Make(Shape.MakeFlags.None));

        // Wires are built separately if they branch, so the reference is composed here
        var sources = new[] {0, 1, 2}.Select(segment => new SubshapeReference(SubshapeType.Edge, sketch.Guid, "seg", segment)).ToArray();
        var reference = new SubshapeReference(SubshapeType.Vertex, sketch.Guid, "Vertex", 0, sources);

        sketch.DeleteSegment(sketch.Segments[2]);
        Assert.That(sketch.Make(Shape.MakeFlags.None));
        var found = sketch.FindSubshape(reference, null);
        Assert.That(found, Has.Count.EqualTo(1));
        Assert.That(found[0].ToVertex().Pnt().Distance(Pnt.Origin), Is.LessThan(0.0001));

        // One edge is not enough, it has two vertices
        sketch.DeleteSegment(sketch.Segments[1]);
        Assert.That(sketch.Make(Shape.MakeFlags.None));
        Assert.That(sketch.FindSubshape(reference, null), Is.Null.Or.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("Both vertices are connected to the same edges, they must be distinguished independent of their position")]
    public void SameEdges()
    {
        var sketch = Sketch.Create();
        Body.Create(sketch);
        sketch.Points.Add(0, new Pnt2d(-5, 0));
        sketch.Points.Add(1, new Pnt2d(5, 0));
        sketch.Points.Add(2, new Pnt2d(0, 5));
        sketch.Points.Add(3, new Pnt2d(0, -3));
        sketch.Segments.Add(0, new SketchSegmentArc(0, 1, 2));
        sketch.Segments.Add(1, new SketchSegmentArc(1, 0, 3));
        Assert.That(sketch.Make(Shape.MakeFlags.None));

        var references = new Dictionary<int, SubshapeReference>();
        foreach (var vertex in sketch.GetBRep().Vertices())
        {
            references.Add(vertex.Pnt().X < 0 ? 0 : 1, sketch.GetSubshapeReference(vertex));
        }
        Assert.That(references[0], Is.Not.EqualTo(references[1]));
        Assert.That(references[0].Sources, Is.EquivalentTo(references[1].Sources));

        // Rotate by 180 degree
        foreach (var index in sketch.Points.Keys.ToArray())
        {
            sketch.Points[index] = new Pnt2d(-sketch.Points[index].X, -sketch.Points[index].Y);
        }
        sketch.Invalidate();
        Assert.That(sketch.Make(Shape.MakeFlags.None));

        foreach (var (pointIndex, reference) in references)
        {
            var found = sketch.FindSubshape(reference, null);
            Assert.That(found, Has.Count.EqualTo(1));
            Assert.That(found[0].ToVertex().Pnt().X, Is.EqualTo(sketch.Points[pointIndex].X).Within(0.0001));
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("The offset algorithm does not report vertices, they are found by their edges")]
    public void Offset_FindsSourceVertices([Values(-1.0, 1.0)] double distance)
    {
        var box = TestGeomGenerator.CreateBox();
        var offset = Offset.Create(box.Body, distance);
        offset.Corner = Offset.CornerType.Angular;
        Assert.That(offset.Make(Shape.MakeFlags.None));

        var center = new Pnt(5, 5, 5);
        foreach (var vertex in box.GetBRep().Vertices())
        {
            var reference = box.GetSubshapeReference(vertex);
            var found = offset.FindSubshape(reference, null);
            Assert.That(found, Has.Count.EqualTo(1), reference.ToString());

            // Each corner is moved by the distance in all directions
            var direction = new Vec(center, vertex.Pnt());
            var expected = center.Translated(direction * ((5 + distance) / 5));
            Assert.That(found[0].ToVertex().Pnt().Distance(expected), Is.LessThan(0.0001), reference.ToString());
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("A taper must stay at its base vertex if the order of the vertices changes")]
    public void Taper_StaysAtBaseVertex()
    {
        var box = TestGeomGenerator.CreateBox();
        var chamfer = Chamfer.Create(box.Body, [new SubshapeReference(SubshapeType.Edge, box.Guid, "YMaxZMin", 0)]);
        chamfer.Distance = 2;
        Assert.That(chamfer.Make(Shape.MakeFlags.None));

        // Use a vertex created by the chamfer as base
        var position = new Pnt(10, 10, 2);
        var oldIndex = __FindVertexIndex();
        var vertexReference = chamfer.GetSubshapeReference(SubshapeType.Vertex, oldIndex);
        Assert.That(vertexReference.ShapeId, Is.EqualTo(chamfer.Guid));

        var taper = Taper.Create(box.Body, new SubshapeReference(SubshapeType.Face, box.Guid, "XMax", 0), vertexReference, 5.0);
        Assert.That(taper.Make(Shape.MakeFlags.None));
        Assert.That(taper.GetReferenceAxis(out var axis));
        Assert.That(axis.Location.Distance(position), Is.LessThan(0.0001));

        // Chamfer another edge which is not connected to the tapered face
        chamfer.AddEdge(new SubshapeReference(SubshapeType.Edge, box.Guid, "XMinYMin", 0));
        Assert.That(taper.Make(Shape.MakeFlags.None));
        Assert.That(__FindVertexIndex(), Is.Not.EqualTo(oldIndex), "The index must change, otherwise this test is useless.");
        Assert.That(taper.GetReferenceAxis(out axis));
        Assert.That(axis.Location.Distance(position), Is.LessThan(0.0001));

        int __FindVertexIndex()
        {
            return chamfer.GetBRep().Vertices().FindIndex(vertex => vertex.Pnt().Distance(position) < 0.0001);
        }
    }

    //--------------------------------------------------------------------------------------------------

}
