using System.Collections.Generic;
using System.Linq;
using Macad.Core;
using Macad.Core.Geom;
using Macad.Core.Shapes;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Infrastructure;

[TestFixture]
public class NamedSubshapeUtilsTests
{
    #region Remove bijective

    [Test]
    public void RemoveBijective_RemovesUniqueOneToOneMappedShape()
    {
        // A modified shape which has exactly one source, and that source is used
        // exactly once across all modifications, is considered bijective and gets removed,
        // since the source's name can be reused directly.
        var sourceEdges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var modEdges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [modEdges[0]] = new NamedSubshapeUtils.ShapeName("Test", 1, [sourceEdges[0]])
        };

        var stage = new SubshapeNamingStage("Test", 1, new BRepHistory(), null, shapeDict);
        stage.RemoveBijective();

        Assert.That(shapeDict.ContainsKey(modEdges[0]), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemoveBijective_KeepsShapeWithNonUniqueSource()
    {
        // Two different modified shapes referencing the same source shape are ambiguous,
        // so neither can be safely reduced to the source's name.
        var sourceEdges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var modEdges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [modEdges[0]] = new NamedSubshapeUtils.ShapeName("Test", 1, [sourceEdges[0]]),
            [modEdges[1]] = new NamedSubshapeUtils.ShapeName("Test", 1, [sourceEdges[0]])
        };

        var stage = new SubshapeNamingStage("Test", 1, new BRepHistory(), null, shapeDict);
        stage.RemoveBijective();

        Assert.That(shapeDict.ContainsKey(modEdges[0]), Is.True);
        Assert.That(shapeDict.ContainsKey(modEdges[1]), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemoveBijective_KeepsShapeWithMultipleSources()
    {
        // A modified shape with more than one source is not bijective and must be kept.
        var sourceEdges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var modEdges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [modEdges[0]] = new NamedSubshapeUtils.ShapeName("Test", 1, [sourceEdges[0], sourceEdges[1]])
        };

        var stage = new SubshapeNamingStage("Test", 1, new BRepHistory(), null, shapeDict);
        stage.RemoveBijective();

        Assert.That(shapeDict.ContainsKey(modEdges[0]), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemoveBijective_IgnoresEntriesOfOtherModificationIndex()
    {
        // Entries belonging to a different modification index must not be touched.
        var sourceEdges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var modEdges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [modEdges[0]] = new NamedSubshapeUtils.ShapeName("Test", 2, [sourceEdges[0]])
        };

        var stage = new SubshapeNamingStage("Test", 1, new BRepHistory(), null, shapeDict);
        stage.RemoveBijective();

        Assert.That(shapeDict.ContainsKey(modEdges[0]), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemoveBijective_SubstitutesReferencesToRemovedShape()
    {
        // When a bijective shape is removed, any other entry referencing it as a source
        // must be updated to reference the original source shape instead. This substitution
        // can even cascade: if the updated entry itself becomes bijective, it gets removed too,
        // and its own references get substituted with the original source.
        var sourceEdges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var modEdges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [modEdges[0]] = new NamedSubshapeUtils.ShapeName("Test", 1, [sourceEdges[0]]),                              // bijective -> removed
            [modEdges[1]] = new NamedSubshapeUtils.ShapeName("Test", 1, [sourceEdges[1]]),                              // non-unique source below -> kept
            [modEdges[2]] = new NamedSubshapeUtils.ShapeName("Test", 1, [sourceEdges[1], sourceEdges[2]]),              // multiple sources -> kept
            [modEdges[3]] = new NamedSubshapeUtils.ShapeName("Test", 1, [modEdges[0]])                                  // references modEdges[0]
        };

        var stage = new SubshapeNamingStage("Test", 1, new BRepHistory(), null, shapeDict);
        stage.RemoveBijective();

        // Both modEdges[0] and the cascading modEdges[3] should be gone,
        // since modEdges[3]'s reference gets substituted with sourceEdges[0], which is itself bijective.
        Assert.That(shapeDict.ContainsKey(modEdges[0]), Is.False);
        Assert.That(shapeDict.ContainsKey(modEdges[3]), Is.False);

        // Entries with ambiguous / multiple sources must survive untouched.
        Assert.That(shapeDict.ContainsKey(modEdges[1]), Is.True);
        Assert.That(shapeDict[modEdges[1]].Sources, Is.EquivalentTo(new[] {sourceEdges[1]}));

        Assert.That(shapeDict.ContainsKey(modEdges[2]), Is.True);
        Assert.That(shapeDict[modEdges[2]].Sources, Is.EquivalentTo(new[] {sourceEdges[1], sourceEdges[2]}));
    }

    //--------------------------------------------------------------------------------------------------
    
    #endregion

    #region FindNonDistinctEntries

    [Test]
    public void FindNonDistinctEntries_FindsEntriesWithEqualIndexAndSources()
    {
        var edges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var sourceEdge = edges[0];
        var duplicateA = edges[1];
        var duplicateB = edges[2];
        var unique = edges[3];

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [duplicateA] = new NamedSubshapeUtils.ShapeName("Test", 1, [sourceEdge]),
            [duplicateB] = new NamedSubshapeUtils.ShapeName("Test", 1, [sourceEdge]), // Same index and sources as duplicateA -> non-distinct
            [unique] = new NamedSubshapeUtils.ShapeName("Test", 2, [sourceEdge])       // Different index -> distinct
        };

        var result = NamedSubshapeUtils.FindNonDistinctEntries(shapeDict);

        Assert.That(result, Does.Contain(duplicateA));
        Assert.That(result, Does.Contain(duplicateB));
        Assert.That(result, Does.Not.Contain(unique));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FindNonDistinctEntries_ReturnsEmptyForAllDistinctEntries()
    {
        var edges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [edges[0]] = new NamedSubshapeUtils.ShapeName("Test", 1, [edges[2]]),
            [edges[1]] = new NamedSubshapeUtils.ShapeName("Test", 1, [edges[3]]) // Different sources -> distinct
        };

        var result = NamedSubshapeUtils.FindNonDistinctEntries(shapeDict);

        Assert.That(result, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region UniquifyByIndex

    [Test]
    public void UniquifyByIndex_NoChanges_WhenAllEntriesDistinct()
    {
        var edges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [edges[0]] = new NamedSubshapeUtils.ShapeName("Test", 1, [edges[2]]),
            [edges[1]] = new NamedSubshapeUtils.ShapeName("Test", 1, [edges[3]]) // Different sources -> distinct
        };

        NamedSubshapeUtils.UniquifyByIndex(shapeDict);

        Assert.That(shapeDict.Count, Is.EqualTo(2));
        Assert.That(shapeDict[edges[0]].Index, Is.EqualTo(1));
        Assert.That(shapeDict[edges[1]].Index, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UniquifyByIndex_NumbersDuplicatesInGeometricOrder()
    {
        var source = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges()[0];
        // Edge centers: [0] (25,20), [1] (30,25), [2] (25,30), [3] (20,25)
        var edges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        // Insert in an order different from the geometric order
        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [edges[1]] = new NamedSubshapeUtils.ShapeName("Test", 1, [source]),
            [edges[2]] = new NamedSubshapeUtils.ShapeName("Test", 1, [source]),
            [edges[0]] = new NamedSubshapeUtils.ShapeName("Test", 1, [source]),
            [edges[3]] = new NamedSubshapeUtils.ShapeName("Test", 2, [source]) // Different index -> distinct
        };

        NamedSubshapeUtils.UniquifyByIndex(shapeDict);

        // Sorted by X, then Y: [0] (25,20), [2] (25,30), [1] (30,25)
        Assert.That(shapeDict.Count, Is.EqualTo(4));
        Assert.That(shapeDict[edges[0]].Index, Is.EqualTo(1));
        Assert.That(shapeDict[edges[2]].Index, Is.EqualTo(1 | 1 << 16));
        Assert.That(shapeDict[edges[1]].Index, Is.EqualTo(1 | 2 << 16));
        Assert.That(shapeDict[edges[3]].Index, Is.EqualTo(2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UniquifyByIndex_CountsGroupsIndependently()
    {
        var sources = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var edges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        // Edge centers: [0] (25,20), [1] (30,25), [2] (25,30), [3] (20,25)
        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [edges[0]] = new NamedSubshapeUtils.ShapeName("Test", 1, [sources[0]]), // Group A
            [edges[1]] = new NamedSubshapeUtils.ShapeName("Test", 1, [sources[1]]), // Group B
            [edges[2]] = new NamedSubshapeUtils.ShapeName("Test", 1, [sources[0]]), // Group A
            [edges[3]] = new NamedSubshapeUtils.ShapeName("Test", 1, [sources[1]])  // Group B
        };

        NamedSubshapeUtils.UniquifyByIndex(shapeDict);

        // Group A: [0] before [2] (same X, lower Y); Group B: [3] before [1] (lower X)
        Assert.That(shapeDict[edges[0]].Index, Is.EqualTo(1));
        Assert.That(shapeDict[edges[2]].Index, Is.EqualTo(1 | 1 << 16));
        Assert.That(shapeDict[edges[3]].Index, Is.EqualTo(1));
        Assert.That(shapeDict[edges[1]].Index, Is.EqualTo(1 | 1 << 16));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UniquifyByIndex_PreservesModificationBits()
    {
        var source = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges()[0];
        var edges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [edges[0]] = new NamedSubshapeUtils.ShapeName("Test", 1 | 4, [source]),
            [edges[1]] = new NamedSubshapeUtils.ShapeName("Test", 1 | 4, [source])
        };

        NamedSubshapeUtils.UniquifyByIndex(shapeDict);

        Assert.That(shapeDict[edges[0]].Index, Is.EqualTo(5));
        Assert.That(shapeDict[edges[1]].Index, Is.EqualTo(5 | 1 << 16));
        Assert.That(shapeDict[edges[0]].Index & 0xFFFF, Is.EqualTo(5));
        Assert.That(shapeDict[edges[1]].Index & 0xFFFF, Is.EqualTo(5));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UniquifyByIndex_TreatsSourcesOrderInsensitive()
    {
        var sources = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var edges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [edges[0]] = new NamedSubshapeUtils.ShapeName("Test", 1, [sources[0], sources[1]]),
            [edges[1]] = new NamedSubshapeUtils.ShapeName("Test", 1, [sources[1], sources[0]])
        };

        NamedSubshapeUtils.UniquifyByIndex(shapeDict);

        Assert.That(shapeDict[edges[0]].Index, Is.EqualTo(1));
        Assert.That(shapeDict[edges[1]].Index, Is.EqualTo(1 | 1 << 16));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UniquifyByIndex_DoesNotGroupDifferentNames()
    {
        var source = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges()[0];
        var edges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [edges[0]] = new NamedSubshapeUtils.ShapeName("A", 1, [source]),
            [edges[1]] = new NamedSubshapeUtils.ShapeName("B", 1, [source])
        };

        NamedSubshapeUtils.UniquifyByIndex(shapeDict);

        Assert.That(shapeDict[edges[0]].Index, Is.EqualTo(1));
        Assert.That(shapeDict[edges[1]].Index, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UniquifyByIndex_DoesNotGroupDifferentShapeTypes()
    {
        var box = Box.Create(10.0, 10.0, 1.0).GetBRep();
        var face = box.Faces()[0];
        var edge = box.Edges()[0];
        var source = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges()[0];

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [face] = new NamedSubshapeUtils.ShapeName("Test", 1, [source]),
            [edge] = new NamedSubshapeUtils.ShapeName("Test", 1, [source]) // Same name, but EDGE instead of FACE
        };

        NamedSubshapeUtils.UniquifyByIndex(shapeDict);

        Assert.That(shapeDict[face].Index, Is.EqualTo(1));
        Assert.That(shapeDict[edge].Index, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UniquifyByIndex_RemovesEntriesBeyondCounterRange()
    {
        var source = TestBRepGenerator.MakeClosedRectWire(-10, -10, -5, -5).Edges()[0];

        // Edges with ascending X, so geometric order equals list order
        List<TopoDS_Edge> keys = new();
        for (var i = 0; i < 258; i++)
        {
            keys.Add(new BRepBuilderAPI_MakeEdge(new Pnt(i, 0, 0), new Pnt(i, 1, 0)).Edge());
        }

        // Insert in reverse order
        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary();
        foreach (var key in Enumerable.Reverse(keys))
        {
            shapeDict[key] = new NamedSubshapeUtils.ShapeName("Test", 1, [source]);
        }

        NamedSubshapeUtils.UniquifyByIndex(shapeDict);

        Assert.That(shapeDict.Count, Is.EqualTo(256));
        for (var i = 0; i < 256; i++)
        {
            Assert.That(shapeDict[keys[i]].Index, Is.EqualTo(1 | i << 16), $"Entry {i}");
        }
        Assert.That(shapeDict.ContainsKey(keys[256]), Is.False);
        Assert.That(shapeDict.ContainsKey(keys[257]), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Naming_KeepsDuplicatesWithDistinctIndex()
    {
        // Two modified shapes from the same original get identical names. Instead of being
        // dropped, the second one must get a duplicate counter in its index.
        var source = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges()[0];
        var modEdges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        var history = new BRepHistory();
        history.AddOrUpdate(source, new TopoDS_Shape[] {modEdges[0], modEdges[1]});

        var namedSubshapes = new NamedSubshapes();
        var naming = new SubshapeNaming(namedSubshapes);
        naming.Add("Test", 1, history);
        naming.Apply();

        var all = namedSubshapes.GetAll();
        Assert.That(all.Count, Is.EqualTo(2));
        Assert.That(all.Single(ns => ns.Shape.IsSame(modEdges[0])).Index, Is.EqualTo(1));
        Assert.That(all.Single(ns => ns.Shape.IsSame(modEdges[1])).Index, Is.EqualTo(1 | 1 << 16));
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Identify by adjacent faces

    [Test]
    public void IdentifyByAdjacentFaces_SkipsShapesAlreadyInDictionary()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var faces = box.GetBRep().Faces();
        var sentinel = TestBRepGenerator.MakeClosedRectWire(0, 0, 1, 1).Edges()[0];
        var otherSentinel = TestBRepGenerator.MakeClosedRectWire(5, 5, 6, 6).Edges()[0];

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [faces[0]] = new NamedSubshapeUtils.ShapeName("Test", 1, [sentinel])
        };

        var stage = new SubshapeNamingStage("Test", 2, new BRepHistory(), box.GetBRep(), shapeDict);
        stage.IdentifyByAdjacentFaces([otherSentinel]);

        // Entry was already present, must be untouched (index and sources unchanged).
        Assert.That(shapeDict[faces[0]].Index, Is.EqualTo(1));
        Assert.That(shapeDict[faces[0]].Sources, Is.EquivalentTo(new[] {sentinel}));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IdentifyByAdjacentFaces_SkipsShapesThatAreSourceSubShapes()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var resultShape = box.GetBRep();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary();
        var stage = new SubshapeNamingStage("Test", 1, new BRepHistory(), resultShape, shapeDict);
        stage.IdentifyByAdjacentFaces([resultShape]);

        // Every result subshape is also a source subshape, so nothing should be identified.
        Assert.That(shapeDict, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IdentifyByAdjacentFaces_SkipsShapesWithHistoryOriginals()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var faces = box.GetBRep().Faces();
        var sentinel = TestBRepGenerator.MakeClosedRectWire(0, 0, 1, 1).Edges()[0];

        var history = new BRepHistory();
        history.AddOrUpdate(sentinel, faces[0]); // Gives faces[0] a (fake) original, so it must be skipped.

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary();
        var stage = new SubshapeNamingStage("Test", 1, history, box.GetBRep(), shapeDict);
        stage.IdentifyByAdjacentFaces([sentinel]);

        Assert.That(shapeDict.ContainsKey(faces[0]), Is.False);

        // Other, unrelated faces without a history entry should still be processed.
        Assert.That(shapeDict.ContainsKey(faces[1]), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IdentifyByAdjacentFaces_PropagatesSourcesFromKnownAdjacentFaces()
    {
        // Pre-seed all faces except faces[0], each with its own distinct sentinel source.
        // This way, when faces[0] gets processed, all its potential neighbors are already
        // resolved, and cascading propagation (a neighbor inheriting from another neighbor
        // processed earlier in the same call) cannot influence the result.
        var box = Box.Create(10.0, 10.0, 1.0);
        var resultShape = box.GetBRep();
        var faces = resultShape.Faces();
        var unrelatedSourceShape = TestBRepGenerator.MakeClosedRectWire(5, 5, 6, 6).Edges()[0];

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary();
        var sentinelsByFace = new Dictionary<TopoDS_Face, TopoDS_Shape>();
        for (var i = 1; i < faces.Count; i++)
        {
            var sentinel = TestBRepGenerator.MakeClosedRectWire(i, i, i + 1, i + 1).Edges()[0];
            sentinelsByFace[faces[i]] = sentinel;
            shapeDict[faces[i]] = new NamedSubshapeUtils.ShapeName("Test", 7, [sentinel]);
        }

        var stage = new SubshapeNamingStage("Test", 7, new BRepHistory(), resultShape, shapeDict);
        stage.IdentifyByAdjacentFaces([unrelatedSourceShape]);

        var expectedSources = faces.Skip(1).Where(f => _SharesEdge(faces[0], f)).ToList();

        Assert.That(shapeDict.ContainsKey(faces[0]), Is.True);
        Assert.That(shapeDict[faces[0]].Index, Is.EqualTo(7));
        Assert.That(shapeDict[faces[0]].Sources, Is.EquivalentTo(expectedSources));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IdentifyByAdjacentFaces_AddsBothAdjacentFacesAsSourcesForUnknownEdge()
    {
        var box = Box.Create(10.0, 10.0, 1.0);
        var resultShape = box.GetBRep();
        var faces = resultShape.Faces();
        var edge = resultShape.Edges()[0];
        var unrelatedSourceShape = TestBRepGenerator.MakeClosedRectWire(5, 5, 6, 6).Edges()[0];

        var expectedAdjacentFaces = faces.Where(f => f.Edges().Any(edge.IsSame)).ToList();
        Assert.That(expectedAdjacentFaces.Count, Is.EqualTo(2));

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary();
        var stage = new SubshapeNamingStage("Test", 3, new BRepHistory(), resultShape, shapeDict);
        stage.IdentifyByAdjacentFaces([unrelatedSourceShape]);

        Assert.That(shapeDict.ContainsKey(edge), Is.True);
        Assert.That(shapeDict[edge].Index, Is.EqualTo(3));
        Assert.That(shapeDict[edge].Sources, Is.EquivalentTo(expectedAdjacentFaces));
    }
    
    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Map intersection edges

    [Test]
    public void MapIntersectionEdges_MapsEdgeBetweenModifiedFaces()
    {
        var source = Box.Create(10.0, 10.0, 1.0).GetBRep();
        var result = Box.Create(12.0, 12.0, 3.0).GetBRep();

        // Only two adjacent faces are known, so only the edge between them can be identified.
        var (face1, face2, edges) = EdgeAlgo.GetEdgesByFacePair(source)[0];
        var resultFace1 = result.Faces()[source.Faces().IndexOf(face1)];
        var resultFace2 = result.Faces()[source.Faces().IndexOf(face2)];
        var expectedEdge = resultFace1.Edges().Single(edge => resultFace2.Edges().Any(edge.IsSame));

        var history = new BRepHistory();
        history.AddOrUpdate(face1, resultFace1);
        history.AddOrUpdate(face2, resultFace2);

        var naming = new SubshapeNaming(new NamedSubshapes());
        naming.Add("Test", 1, history, result)
              .MapIntersectionEdges(source);

        Assert.That(naming.Names, Has.Count.EqualTo(3));
        Assert.That(naming.Names[expectedEdge].Sources, Is.EquivalentTo(new[] {edges[0]}));
        Assert.That(history.GetModified(edges[0]).Single().IsSame(expectedEdge));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetEdgesByFacePair_SkipsSeamEdges()
    {
        Assert.That(EdgeAlgo.GetEdgesByFacePair(Box.Create(10.0, 10.0, 1.0).GetBRep()), Has.Count.EqualTo(12));
        Assert.That(EdgeAlgo.GetEdgesByFacePair(TestGeomGenerator.CreateCylinder().GetBRep()), Has.Count.EqualTo(2));
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Create subshape names for modifications

    [Test]
    public void Naming_MapsModifiedShapeToOriginalSource()
    {
        var sourceEdges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var modEdges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        var history = new BRepHistory();
        history.AddOrUpdate(sourceEdges[0], modEdges[0]);

        var naming = new SubshapeNaming(new NamedSubshapes());
        naming.Add("Test", 1, history);
        var result = naming.Names;

        Assert.That(result.ContainsKey(modEdges[0]), Is.True);
        Assert.That(result[modEdges[0]].Index, Is.EqualTo(1));
        Assert.That(result[modEdges[0]].Sources, Is.EquivalentTo(new[] {sourceEdges[0]}));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Naming_SkipsModifiedShapesNotInResult()
    {
        // When a ResultShape (and thus ResultSubShapes) is set, modified shapes not contained
        // in it must be ignored, even if the history reports them as modified.
        var sourceEdges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var modEdges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();
        var resultWire = TestBRepGenerator.MakeClosedRectWire(40, 40, 50, 50);
        var resultEdges = resultWire.Edges();

        var history = new BRepHistory();
        history.AddOrUpdate(sourceEdges[0], modEdges[0]); // modEdges[0] is not part of resultWire.
        history.AddOrUpdate(sourceEdges[1], resultEdges[0]);

        var naming = new SubshapeNaming(new NamedSubshapes());
        naming.Add("Test", 1, history, resultWire);
        var result = naming.Names;

        Assert.That(result.ContainsKey(modEdges[0]), Is.False);
        Assert.That(result.ContainsKey(resultEdges[0]), Is.True);
        Assert.That(result[resultEdges[0]].Sources, Is.EquivalentTo(new[] {sourceEdges[1]}));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Naming_ChainsThroughMultipleModifications()
    {
        // A shape modified by a first modification, then further modified by a second one,
        // ends up referencing the intermediate shape as its source (the intermediate entry
        // itself is left in place, since it belongs to a different modification index).
        var sourceEdges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var intermediateEdges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();
        var finalEdges = TestBRepGenerator.MakeClosedRectWire(40, 40, 50, 50).Edges();

        var history1 = new BRepHistory();
        history1.AddOrUpdate(sourceEdges[0], intermediateEdges[0]);

        var history2 = new BRepHistory();
        history2.AddOrUpdate(intermediateEdges[0], finalEdges[0]);

        var naming = new SubshapeNaming(new NamedSubshapes());
        naming.Add("Modification1", 1, history1);
        naming.Add("Modification2", 2, history2);
        var result = naming.Names;

        Assert.That(result.ContainsKey(intermediateEdges[0]), Is.True);
        Assert.That(result[intermediateEdges[0]].Index, Is.EqualTo(1));

        Assert.That(result.ContainsKey(finalEdges[0]), Is.True);
        Assert.That(result[finalEdges[0]].Index, Is.EqualTo(1 | 2));
        Assert.That(result[finalEdges[0]].Sources, Is.EquivalentTo(new[] {intermediateEdges[0]}));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Naming_MergesSourcesWhenMultipleOriginalsMapToSameModified()
    {
        // Two different original shapes that are both mapped to the same modified shape
        // (e.g. by a boolean/merge operation) must both end up as sources for it.
        var sourceEdges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var modEdges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        var history = new BRepHistory();
        history.AddOrUpdate(sourceEdges[0], modEdges[0]);
        history.AddOrUpdate(sourceEdges[1], modEdges[0]);

        var naming = new SubshapeNaming(new NamedSubshapes());
        naming.Add("Test", 1, history);
        var result = naming.Names;

        Assert.That(result.ContainsKey(modEdges[0]), Is.True);
        Assert.That(result[modEdges[0]].Sources, Is.EquivalentTo(new[] {sourceEdges[0], sourceEdges[1]}));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Naming_MergedIndexDoesNotDependOnSourceOrder([Values] bool reverse)
    {
        // Two shapes named by different modifications and an unnamed one are merged into a single shape.
        // The index must include all of the prior modifications, regardless of the order of the originals.
        var sourceEdges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var namedEdges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();
        var mergedEdge = TestBRepGenerator.MakeClosedRectWire(40, 40, 50, 50).Edges()[0];

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [namedEdges[0]] = new NamedSubshapeUtils.ShapeName("First", 1, [sourceEdges[0]]),
            [namedEdges[1]] = new NamedSubshapeUtils.ShapeName("Second", 2, [sourceEdges[1]])
        };

        List<TopoDS_Shape> originals = [namedEdges[0], sourceEdges[2], namedEdges[1]];
        if (reverse)
        {
            originals.Reverse();
        }

        var history = new BRepHistory();
        foreach (var original in originals)
        {
            history.AddOrUpdate(original, mergedEdge);
        }

        var stage = new SubshapeNamingStage("Merge", 4, history, null, shapeDict);
        stage.NameModifiedShapes();

        Assert.That(shapeDict[mergedEdge].Name, Is.EqualTo("Merge"));
        Assert.That(shapeDict[mergedEdge].Index, Is.EqualTo(1 | 2 | 4));
        Assert.That(shapeDict[mergedEdge].Sources, Is.EquivalentTo(originals));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Custom_IsInvokedWithStage()
    {
        var sourceEdges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var modEdges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        var history = new BRepHistory();
        history.AddOrUpdate(sourceEdges[0], modEdges[0]);

        SubshapeNamingStage capturedStage = null;
        var naming = new SubshapeNaming(new NamedSubshapes());
        var stage = naming.Add("Test", 1, history)
                          .Custom(s =>
                          {
                              capturedStage = s;
                              s.SetName(modEdges[1], "Special", [sourceEdges[1]]);
                          });

        Assert.That(capturedStage, Is.SameAs(stage));
        Assert.That(stage.Names, Is.SameAs(naming.Names));
        Assert.That(naming.Names[modEdges[0]].Name, Is.EqualTo("Test"));
        Assert.That(naming.Names[modEdges[1]].Name, Is.EqualTo("Special"));
        Assert.That(naming.Names[modEdges[1]].Index, Is.EqualTo(1));
    }

    #endregion

    #region Remove circular references

    [Test]
    public void RemoveCircularReferences_RemovesTwoShapeDirectCycle()
    {
        // Two shapes that directly reference each other should have those references removed
        var edges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [edges[0]] = new NamedSubshapeUtils.ShapeName("EdgeA", 1, [edges[1]]),
            [edges[1]] = new NamedSubshapeUtils.ShapeName("EdgeB", 1, [edges[0]])
        };

        NamedSubshapeUtils.RemoveCircularReferences(shapeDict);

        Assert.That(shapeDict[edges[0]].Sources, Is.Empty);
        Assert.That(shapeDict[edges[1]].Sources, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemoveCircularReferences_RemovesThreeShapeCycle()
    {
        // Three shapes forming a cycle: A → B → C → A should have all cross-references removed
        var edges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [edges[0]] = new NamedSubshapeUtils.ShapeName("EdgeA", 1, [edges[1]]),
            [edges[1]] = new NamedSubshapeUtils.ShapeName("EdgeB", 1, [edges[2]]),
            [edges[2]] = new NamedSubshapeUtils.ShapeName("EdgeC", 1, [edges[0]])
        };

        NamedSubshapeUtils.RemoveCircularReferences(shapeDict);

        Assert.That(shapeDict[edges[0]].Sources, Is.Empty);
        Assert.That(shapeDict[edges[1]].Sources, Is.Empty);
        Assert.That(shapeDict[edges[2]].Sources, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemoveCircularReferences_PreservesNonCircularReferences()
    {
        // References to shapes outside the circular group should be preserved
        var edges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var otherEdges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [edges[0]] = new NamedSubshapeUtils.ShapeName("EdgeA", 1, [edges[1], otherEdges[0]]),
            [edges[1]] = new NamedSubshapeUtils.ShapeName("EdgeB", 1, [edges[0], otherEdges[1]])
        };

        NamedSubshapeUtils.RemoveCircularReferences(shapeDict);

        // Circular references removed
        Assert.That(shapeDict[edges[0]].Sources.Contains(edges[1]), Is.False);
        Assert.That(shapeDict[edges[1]].Sources.Contains(edges[0]), Is.False);

        // Non-circular references preserved
        Assert.That(shapeDict[edges[0]].Sources.Contains(otherEdges[0]), Is.True);
        Assert.That(shapeDict[edges[1]].Sources.Contains(otherEdges[1]), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemoveCircularReferences_HandlesMultipleIndependentCycles()
    {
        // Two independent 2-cycles should both be cleaned up
        var edges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var otherEdges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            // First cycle: edges[0] ↔ edges[1]
            [edges[0]] = new NamedSubshapeUtils.ShapeName("EdgeA", 1, [edges[1]]),
            [edges[1]] = new NamedSubshapeUtils.ShapeName("EdgeB", 1, [edges[0]]),

            // Second cycle: otherEdges[0] ↔ otherEdges[1]
            [otherEdges[0]] = new NamedSubshapeUtils.ShapeName("EdgeC", 1, [otherEdges[1]]),
            [otherEdges[1]] = new NamedSubshapeUtils.ShapeName("EdgeD", 1, [otherEdges[0]])
        };

        NamedSubshapeUtils.RemoveCircularReferences(shapeDict);

        // First cycle cleaned
        Assert.That(shapeDict[edges[0]].Sources, Is.Empty);
        Assert.That(shapeDict[edges[1]].Sources, Is.Empty);

        // Second cycle cleaned
        Assert.That(shapeDict[otherEdges[0]].Sources, Is.Empty);
        Assert.That(shapeDict[otherEdges[1]].Sources, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemoveCircularReferences_HandlesSelfReferences()
    {
        // A shape referencing itself should have that reference removed
        var edges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [edges[0]] = new NamedSubshapeUtils.ShapeName("EdgeA", 1, [edges[0], edges[1]])
        };

        NamedSubshapeUtils.RemoveCircularReferences(shapeDict);

        // Self-reference removed, but external reference preserved
        Assert.That(shapeDict[edges[0]].Sources.Contains(edges[0]), Is.False);
        Assert.That(shapeDict[edges[0]].Sources.Contains(edges[1]), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemoveCircularReferences_HandlesComplexCycleWithMixedReferences()
    {
        // Complex scenario: A → {B, D}, B → {C}, C → {A}, D → {E}
        // Cycle: A → B → C → A should be broken
        // Reference A → D and D → E should be preserved
        var edges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var otherEdges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [edges[0]] = new NamedSubshapeUtils.ShapeName("EdgeA", 1, [edges[1], otherEdges[0]]), // A → {B, D}
            [edges[1]] = new NamedSubshapeUtils.ShapeName("EdgeB", 1, [edges[2]]),                  // B → {C}
            [edges[2]] = new NamedSubshapeUtils.ShapeName("EdgeC", 1, [edges[0]]),                  // C → {A}
            [otherEdges[0]] = new NamedSubshapeUtils.ShapeName("EdgeD", 1, [otherEdges[1]])        // D → {E}
        };

        NamedSubshapeUtils.RemoveCircularReferences(shapeDict);

        // Cycle A-B-C broken: remove B and C references
        Assert.That(shapeDict[edges[0]].Sources.Contains(edges[1]), Is.False);
        Assert.That(shapeDict[edges[1]].Sources.Contains(edges[2]), Is.False);
        Assert.That(shapeDict[edges[2]].Sources.Contains(edges[0]), Is.False);

        // External references preserved
        Assert.That(shapeDict[edges[0]].Sources.Contains(otherEdges[0]), Is.True);
        Assert.That(shapeDict[otherEdges[0]].Sources.Contains(otherEdges[1]), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemoveCircularReferences_HandlesEmptyDict()
    {
        // Empty dictionary should not cause issues
        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary();

        // Should not throw
        Assert.DoesNotThrow(() => NamedSubshapeUtils.RemoveCircularReferences(shapeDict));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemoveCircularReferences_HandlesNoCycles()
    {
        // Dictionary with no cycles should remain unchanged
        var edges = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10).Edges();
        var otherEdges = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();

        var shapeDict = new NamedSubshapeUtils.ShapeNameDictionary
        {
            [edges[0]] = new NamedSubshapeUtils.ShapeName("EdgeA", 1, [otherEdges[0]]),
            [edges[1]] = new NamedSubshapeUtils.ShapeName("EdgeB", 1, [otherEdges[1]]),
            [otherEdges[0]] = new NamedSubshapeUtils.ShapeName("EdgeC", 1, []),
            [otherEdges[1]] = new NamedSubshapeUtils.ShapeName("EdgeD", 1, [])
        };

        NamedSubshapeUtils.RemoveCircularReferences(shapeDict);

        // All references should be preserved
        Assert.That(shapeDict[edges[0]].Sources.Contains(otherEdges[0]), Is.True);
        Assert.That(shapeDict[edges[1]].Sources.Contains(otherEdges[1]), Is.True);
        Assert.That(shapeDict[otherEdges[0]].Sources, Is.Empty);
        Assert.That(shapeDict[otherEdges[1]].Sources, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Helper

    static bool _SharesEdge(TopoDS_Face faceA, TopoDS_Face faceB)
    {
        var edgesA = faceA.Edges();
        var edgesB = faceB.Edges();
        return edgesA.Any(edgeA => edgesB.Any(edgeA.IsSame));
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

}