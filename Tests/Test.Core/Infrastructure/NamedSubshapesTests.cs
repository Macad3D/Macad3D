using System;
using System.Collections.Generic;
using System.Linq;
using Macad.Core;
using Macad.Core.Shapes;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Infrastructure;

[TestFixture]
public class NamedSubshapesTests
{
    [Test]
    public void Add_WithValidSubshape()
    {
        // Arrange
        var manager = new NamedSubshapes();
        var wire = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var edges = wire.Edges();
        var edge = edges[0];

        // Act
        manager.Add("TestEdge", edge, 0);

        // Assert
        Assert.That(manager.Count, Is.EqualTo(1));
        var subshape = manager.GetAll()[0];
        Assert.That(subshape.Name, Is.EqualTo("TestEdge"));
        Assert.That(subshape.Shape.IsSame(edge), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Add_WithNullShape()
    {
        // Arrange
        var manager = new NamedSubshapes();

        // Act & Assert - Add with null returns early and doesn't throw
        manager.Add("Test", null, 0);
        Assert.That(manager.Count, Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Add_WithDuplicateName()
    {
        // Arrange
        var manager = new NamedSubshapes();
        var wire1 = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var wire2 = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30);
        var edges1 = wire1.Edges();
        var edges2 = wire2.Edges();
        var edge1 = edges1[0];
        var edge2 = edges2[0];

        // Act
        manager.Add("TestEdge", edge1, 0);
        manager.Add("TestEdge", edge2, 0);

        // Assert
        Assert.That(manager.Count, Is.EqualTo(1));
        var subshape = manager.GetAll()[0];
        Assert.That(subshape.Shape.IsSame(edge2), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Add_WithMultipleShapes()
    {
        // Arrange
        var manager = new NamedSubshapes();
        var wire = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var edges = wire.Edges();

        // Act
        for (int i = 0; i < edges.Count; i++)
        {
            manager.Add($"Edge{i}", edges[i], i);
        }

        // Assert
        Assert.That(manager.Count, Is.EqualTo(edges.Count));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AddFromShape()
    {
        // Arrange
        var manager = new NamedSubshapes();
        var wire = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var edges = wire.Edges();

        // Act
        manager.AddFromShape("Edge", wire);

        // Assert
        // AddFromShape adds faces, edges, and vertices; wire has edges but no faces in this case
        Assert.That(manager.Count, Is.GreaterThan(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AddAll_WithMultipleShapes()
    {
        // Arrange
        var manager = new NamedSubshapes();
        var wire1 = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var wire2 = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30);
        var shapes = new List<TopoDS_Shape> { wire1, wire2 };

        // Act
        manager.AddAll("Wire", shapes);

        // Assert
        // AddAll calls AddFromShape for each shape, which adds all faces/edges/vertices
        // So the count should be the total of all subshapes from both wires
        Assert.That(manager.Count, Is.GreaterThan(0));
        var all = manager.GetAll();
        // The first wire's subshapes should have names starting with "Wire0."
        var wire0Items = all.Where(item => item.Name.StartsWith("Wire0.")).ToList();
        Assert.That(wire0Items.Count, Is.GreaterThan(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FindByShape_WithExistingShape()
    {
        // Arrange
        var manager = new NamedSubshapes();
        var wire = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var edges = wire.Edges();
        var edge = edges[0];
        manager.Add("TestEdge", edge, 0);

        // Act
        var result = manager.FindByShape(edge);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Name, Is.EqualTo("TestEdge"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FindByShape_WithNonExistentShape()
    {
        // Arrange
        var manager = new NamedSubshapes();
        var wire1 = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var wire2 = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30);
        var edges1 = wire1.Edges();
        var edges2 = wire2.Edges();
        var edge1 = edges1[0];
        var edge2 = edges2[0];
        manager.Add("TestEdge", edge1, 0);

        // Act
        var result = manager.FindByShape(edge2);

        // Assert
        Assert.That(result, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FindByName_WithExistingName()
    {
        // Arrange
        var manager = new NamedSubshapes();
        var wire = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var edges = wire.Edges();
        var edge = edges[0];
        manager.Add("TestEdge", edge, 0);

        // Act
        var result = manager.FindByName(SubshapeType.Edge, "TestEdge", 0);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Name, Is.EqualTo("TestEdge"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FindByName_WithNonExistentName()
    {
        // Arrange
        var manager = new NamedSubshapes();
        var wire = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var edges = wire.Edges();
        var edge = edges[0];
        manager.Add("TestEdge", edge, 0);

        // Act
        var result = manager.FindByName(SubshapeType.Edge, "NonExistent", 0);

        // Assert
        Assert.That(result, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Clear()
    {
        // Arrange
        var manager = new NamedSubshapes();
        var wire = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var edges = wire.Edges();
        manager.Add("Edge", edges[0], 0);
        Assert.That(manager.Count, Is.EqualTo(1));

        // Act
        manager.Clear();

        // Assert
        Assert.That(manager.Count, Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetAll()
    {
        // Arrange
        var manager = new NamedSubshapes();
        var wire = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var edges = wire.Edges();
        manager.Add("Edge", edges[0], 0);

        // Act
        var all = manager.GetAll();

        // Assert
        Assert.That(all, Is.Not.Null);
        Assert.That(all.Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Indexer_WithValidIndex()
    {
        // Arrange
        var manager = new NamedSubshapes();
        var wire = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var edges = wire.Edges();
        var edge = edges[0];
        manager.Add("TestEdge", edge, 0);

        // Act
        var result = manager[0];

        // Assert
        Assert.That(result.Name, Is.EqualTo("TestEdge"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Indexer_WithInvalidIndex()
    {
        // Arrange
        var manager = new NamedSubshapes();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => _ = manager[0]);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Count_WithEmptyCollection()
    {
        // Arrange
        var manager = new NamedSubshapes();

        // Act
        var count = manager.Count;

        // Assert
        Assert.That(count, Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Count_WithItems()
    {
        // Arrange
        var manager = new NamedSubshapes();
        var wire = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var edges = wire.Edges();

        // Act
        for (int i = 0; i < edges.Count; i++)
        {
            manager.Add($"Edge{i}", edges[i], i);
        }

        // Assert
        Assert.That(manager.Count, Is.EqualTo(edges.Count));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetEnumerator_AllowsIteratingOverItems()
    {
        // Arrange
        var manager = new NamedSubshapes();
        var wire = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var edges = wire.Edges();
        for (int i = 0; i < edges.Count; i++)
        {
            manager.Add($"Edge{i}", edges[i], i);
        }

        // Act
        var enumeratedCount = manager.Count(item => item.Name.StartsWith("Edge"));

        // Assert
        Assert.That(enumeratedCount, Is.EqualTo(edges.Count));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IndexOf_WithMatchingPredicate()
    {
        // Arrange
        var manager = new NamedSubshapes();
        var wire = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var edges = wire.Edges();
        for (int i = 0; i < edges.Count; i++)
        {
            manager.Add($"Edge{i}", edges[i], i);
        }

        // Act
        var index = manager.IndexOf(item => item.Name == "Edge1");

        // Assert
        Assert.That(index, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IndexOf_WithNoMatch()
    {
        // Arrange
        var manager = new NamedSubshapes();
        var wire = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var edges = wire.Edges();
        manager.Add("Edge", edges[0], 0);

        // Act
        var index = manager.IndexOf(item => item.Name == "NonExistent");

        // Assert
        Assert.That(index, Is.EqualTo(-1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FindByName_WithMatch()
    {
        var manager = new NamedSubshapes();
        var edges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        manager.Add("First", edges[0], 1, [edges[1], edges[2]]);

        var found = manager.FindByName(SubshapeType.Edge, "First", 1, [edges[2], edges[1]]);

        Assert.That(found, Is.Not.Null);
        Assert.That(found.Shape.IsSame(edges[0]), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FindByName_WithDifferentSources()
    {
        var manager = new NamedSubshapes();
        var edges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        manager.Add("First", edges[0], 1, [edges[1], edges[2]]);

        Assert.That(manager.FindByName(SubshapeType.Edge, "First", 1, [edges[1]]), Is.Null);
        Assert.That(manager.FindByName(SubshapeType.Edge, "First", 1, [edges[1], edges[3]]), Is.Null);
        Assert.That(manager.FindByName(SubshapeType.Edge, "First", 1, [edges[1], edges[2], edges[3]]), Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FindByName_WithDifferentTypeNameOrIndex()
    {
        var manager = new NamedSubshapes();
        var edges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        manager.Add("First", edges[0], 1, [edges[1]]);

        Assert.That(manager.FindByName(SubshapeType.Face, "First", 1, [edges[1]]), Is.Null);
        Assert.That(manager.FindByName(SubshapeType.Edge, "Last", 1, [edges[1]]), Is.Null);
        Assert.That(manager.FindByName(SubshapeType.Edge, "First", 2, [edges[1]]), Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FindByName_IgnoresEntriesWithoutSources()
    {
        var manager = new NamedSubshapes();
        var edges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        manager.Add("First", edges[0], 1);

        Assert.That(manager.FindByName(SubshapeType.Edge, "First", 1, []), Is.Null);
    }

    //--------------------------------------------------------------------------------------------------
}
