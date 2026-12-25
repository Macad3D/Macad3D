using Macad.Core;
using Macad.Core.Geom;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;
using System.Linq;

namespace Macad.Test.Core.Modeling.Geom;

[TestFixture]
public class TopoUtilsTests
{
    [Test]
    public void CreateFacesFromWires_KeepOrderOfEdges()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        sketch.Points.Add(0, new(0, 0));
        sketch.Points.Add(1, new(0.6, 0.18622695860977245));
        sketch.Points.Add(2, new(0, 2.6));
        sketch.Points.Add(3, new(1.0, 2.6));
        sketch.Points.Add(4, new(0.8, 1.6));
        sketch.Points.Add(5, new(0.4, 0.6));
        sketch.Points.Add(7, new(0.6, 0));
        sketch.Points.Add(6, new(0.4, 0.6));
        sketch.Segments.Add(0, new SketchSegmentLine(0, 7));
        sketch.Segments.Add(1, new SketchSegmentLine(0, 2));
        sketch.Segments.Add(2, new SketchSegmentLine(2, 3));
        sketch.Segments.Add(3, new SketchSegmentLine(3, 4));
        sketch.Segments.Add(4, new SketchSegmentLine(4, 5));
        sketch.Segments.Add(6, new SketchSegmentBezier(5, 6, 1));
        sketch.Segments.Add(5, new SketchSegmentLine(1, 7));

        var body = Body.Create(sketch);
        body.Position = new(-6.25, 36.269, 36.2);
        body.Rotation = new(0.5, 0.5, 0.5, 0.5);

        var first = TopoUtils.CreateFacesFromWires(sketch.GetBRep(), sketch.Plane, out var history1).Edges().Select(e => e.BoundingBox()).ToArray();
        var second = TopoUtils.CreateFacesFromWires(sketch.GetBRep(), sketch.Plane, out var history2).Edges().Select(e => e.BoundingBox()).ToArray();

        sketch.Invalidate();
        var remade = TopoUtils.CreateFacesFromWires(sketch.GetBRep(), sketch.Plane, out var history3).Edges().Select(e => e.BoundingBox()).ToArray();

        Assert.That(first.Length, Is.EqualTo(second.Length), "First and second arrays have different lengths.");
        Assert.That(first.Length, Is.EqualTo(remade.Length), "First and remade arrays have different lengths.");
        Assert.Multiple(() =>
        {
            for (int i = 0; i < first.Length; i++)
            {
                Assert.That(first[i].IsSameBounds(second[i]), $"Bounds of first and second are not the same at index {i}");
                Assert.That(first[i].IsSameBounds(remade[i]), $"Bounds of first and remade are not the same at index {i}");
            }
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateFacesFromWires_SingleClosedWire()
    {
        var wire = TestBRepGenerator.MakeClosedRectWire(0, 0, 5, 5);
        var shape = TestBRepGenerator.ShapeFromWires(wire);
        var result = TopoUtils.CreateFacesFromWires(shape, Pln.XOY, out var history);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Faces().Count(), Is.GreaterThan(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateFacesFromWires_OnlyOpenWires()
    {
        var wire = TestBRepGenerator.MakeOpenWire();
        var shape = TestBRepGenerator.ShapeFromWires(wire);
        var result = TopoUtils.CreateFacesFromWires(shape, Pln.XOY, out var history);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.IsNull() || result.Faces().Count == 0, Is.True, "Expected an empty face when all wires are open.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateFacesFromWires_NoWires()
    {
        var builder = new BRep_Builder();
        var compound = new TopoDS_Compound();
        builder.MakeCompound(compound);
        var result = TopoUtils.CreateFacesFromWires(compound, Pln.XOY, out var history);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Faces().Count(), Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateFacesFromWires_OpenAndClosedWires()
    {
        var closedWire = TestBRepGenerator.MakeClosedRectWire(0, 0, 5, 5);
        var openWire = TestBRepGenerator.MakeOpenWire();
        var shape = TestBRepGenerator.ShapeFromWires(closedWire, openWire);
        var result = TopoUtils.CreateFacesFromWires(shape, Pln.XOY, out var history);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Faces().Count(), Is.GreaterThan(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateFacesFromWires_FaceWithHoles()
    {
        // Outer rect and a smaller inner rect (hole)
        var outerWire = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var innerWire = TestBRepGenerator.MakeClosedRectWire(2, 2, 5, 5);
        var shape = TestBRepGenerator.ShapeFromWires(outerWire, innerWire);
        var result = TopoUtils.CreateFacesFromWires(shape, Pln.XOY, out var history);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Wires().Count(), Is.EqualTo(2),
            "Expected face to contain both the outer wire and the inner hole wire.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateFacesFromWires_MultipleFaces()
    {
        // Outer rect and a smaller inner rect (hole)
        var wire1 = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var wire2 = TestBRepGenerator.MakeClosedRectWire(20, 0, 30, 10);
        var shape = TestBRepGenerator.ShapeFromWires(wire1, wire2);
        var result = TopoUtils.CreateFacesFromWires(shape, Pln.XOY, out var history);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Faces().Count, Is.EqualTo(2));
        // Two rects (8), copied (16) and faced (24)
        Assert.That(history.GetOriginals(result.Faces()[0]).Count(), Is.EqualTo(4));
        Assert.That(history.GetOriginals(result.Faces()[1]).Count(), Is.EqualTo(4));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateFacesFromWires_ResultFaceHasCorrectEdgeCount()
    {
        var wire = TestBRepGenerator.MakeClosedRectWire(0, 0, 4, 3);
        var shape = TestBRepGenerator.ShapeFromWires(wire);
        var result = TopoUtils.CreateFacesFromWires(shape, Pln.XOY, out var history);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.Edges().Count(), Is.EqualTo(4),
            "A rectangular closed wire should produce a face with exactly 4 edges.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CopyWithPCurves_PlanarFace_PCurvesExistOnAllEdges()
    {
        // A box face has PCurves on every boundary edge (parametric curves on the plane surface).
        var origFace = new BRepPrimAPI_MakeBox(5, 5, 5).BottomFace();

        var copy = TopoUtils.CopyWithPCurves(origFace, out _);

        var copyFace = copy.Faces().First().ToFace();
        Assert.Multiple(() =>
        {
            foreach (var edge in copyFace.Edges().Select(e => e.ToEdge()))
            {
                double first = 0, last = 0;
                var pcurve = BRep_Tool.CurveOnSurface(edge, copyFace, ref first, ref last);
                Assert.That(pcurve, Is.Not.Null,
                    "Every edge of a copied planar face must have a PCurve on the face surface.");
            }
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CopyWithPCurves_PlanarFace_PCurveRangesMatchOriginal()
    {
        var origFace = new BRepPrimAPI_MakeBox(5, 5, 5).BottomFace();

        // Collect (first, last) range for every edge PCurve on the original face.
        static (double First, double Last) GetRange(TopoDS_Edge edge, TopoDS_Face face)
        {
            double f = 0, l = 0;
            BRep_Tool.CurveOnSurface(edge, face, ref f, ref l);
            return (f, l);
        }

        var origEdges  = origFace.Edges().Select(e => e.ToEdge()).ToArray();
        var origRanges = origEdges.Select(e => GetRange(e, origFace)).ToArray();

        var copy     = TopoUtils.CopyWithPCurves(origFace, out _);
        var copyFace = copy.Faces().First().ToFace();
        var copyEdges  = copyFace.Edges().Select(e => e.ToEdge()).ToArray();
        var copyRanges = copyEdges.Select(e => GetRange(e, copyFace)).ToArray();

        Assert.That(copyRanges.Length, Is.EqualTo(origRanges.Length));
        Assert.Multiple(() =>
        {
            for (int i = 0; i < origRanges.Length; i++)
            {
                Assert.That(copyRanges[i].First, Is.EqualTo(origRanges[i].First).Within(Precision.Confusion()),
                    $"PCurve start parameter mismatch at edge index {i}.");
                Assert.That(copyRanges[i].Last,  Is.EqualTo(origRanges[i].Last).Within(Precision.Confusion()),
                    $"PCurve end parameter mismatch at edge index {i}.");
            }
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CopyWithPCurves_PlanarFace_PCurveGeometryIsDistinctFromOriginal()
    {
        BRep_CurveOnSurface __FirstCos(TopoDS_Edge edge)
        {
            return (edge.TShape() as BRep_TEdge)!.CurvesList().OfType<BRep_CurveOnSurface>().First();
        }

        //--------------------------------------------------------------------------------------------------

        // copyGeom=true in BRepBuilderAPI_Copy creates new geometry objects;
        // verify the copied PCurve instances are not shared with the original.
        var origFace = new BRepPrimAPI_MakeBox(5, 5, 5).BottomFace();

        var copy     = TopoUtils.CopyWithPCurves(origFace, out _);
        var copyFace = copy.Faces().First().ToFace();

        var origEdge = origFace.Edges().First().ToEdge();
        var copyEdge = copyFace.Edges().First().ToEdge();

        var origCos = __FirstCos(origEdge);
        var copyCos = __FirstCos(copyEdge);

        Assert.That(origCos, Is.Not.Null, "Original edge must have a CurveOnSurface.");
        Assert.That(copyCos, Is.Not.Null, "Copied edge must have a CurveOnSurface.");
        // Native pointers differ — the geometry was deep-copied, not shared.
        Assert.That(copyCos!.PCurve().GetHashCode(), Is.Not.EqualTo(origCos!.PCurve().GetHashCode()),
            "Copied PCurve must be a distinct geometry object, not a shared reference.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CopyWithPCurves_Cylinder_AllFaceEdgesHavePCurves()
    {
        // A complete cylinder has planar top/bottom faces and a curved lateral face with a seam.
        var cylinder = new BRepPrimAPI_MakeCylinder(5, 10).Shape();

        var copy = TopoUtils.CopyWithPCurves(cylinder, out _);

        Assert.Multiple(() =>
        {
            foreach (var face in copy.Faces().Select(f => f.ToFace()))
            {
                foreach (var edge in face.Edges().Select(e => e.ToEdge()))
                {
                    double first = 0, last = 0;
                    var pcurve = BRep_Tool.CurveOnSurface(edge, face, ref first, ref last);
                    Assert.That(pcurve, Is.Not.Null,
                        "Every edge of every face in the copied cylinder must have a PCurve.");
                }
            }
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CopyWithPCurves_Cylinder_SeamEdgeHasBothPCurves()
    {
        // The lateral face of a full cylinder has a seam edge represented by
        // BRep_CurveOnClosedSurface, which stores two PCurves (u=0 and u=2π).
        var cylinder = new BRepPrimAPI_MakeCylinder(5, 10).Shape();

        var copy = TopoUtils.CopyWithPCurves(cylinder, out _);

        var seamEdges = copy.Edges()
            .Select(e => e.ToEdge())
            .Where(e => (e.TShape() as BRep_TEdge)?
                            .CurvesList()
                            .Any(r => r is BRep_CurveOnClosedSurface) == true)
            .ToArray();

        Assert.That(seamEdges, Is.Not.Empty,
            "The copied cylinder must contain at least one seam edge (BRep_CurveOnClosedSurface).");

        Assert.Multiple(() =>
        {
            foreach (var seamEdge in seamEdges)
            {
                var closedCos = (seamEdge.TShape() as BRep_TEdge)!
                    .CurvesList()
                    .OfType<BRep_CurveOnClosedSurface>()
                    .First();

                Assert.That(closedCos.PCurve(),  Is.Not.Null,
                    "First PCurve of the seam edge must not be null after copying.");
                Assert.That(closedCos.PCurve2(), Is.Not.Null,
                    "Second PCurve of the seam edge must not be null after copying.");
            }
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CopyWithPCurves_History_MapsAllOriginalEdgesToCopiedEdges()
    {
        var origFace = new BRepPrimAPI_MakeBox(5, 5, 5).BottomFace();
        var origEdges = origFace.Edges().Select(e => e.ToEdge()).ToArray();

        TopoUtils.CopyWithPCurves(origFace, out var history);

        Assert.Multiple(() =>
        {
            foreach (var origEdge in origEdges)
            {
                var modified = history.GetModifiedOfSameType(origEdge);
                Assert.That(modified.Count, Is.EqualTo(1),
                    "Each original edge must map to exactly one copied edge in the history.");

                // The mapped edge must be a different topological object.
                var copyEdge = modified.ToList().First().ToEdge();
                Assert.That(copyEdge.TShape().GetHashCode(), Is.Not.EqualTo(origEdge.TShape().GetHashCode()),
                    "The history-mapped edge must be a distinct TShape from the original.");
            }
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SortByBoundingBox_Faces_SortsByCenterThenVolume()
    {
        // Create three boxes at different positions with different sizes
        // Box 1: at origin (0,0,0) to (1,1,1) - volume 1, center (0.5, 0.5, 0.5)
        var box1 = new BRepPrimAPI_MakeBox(1, 1, 1).Shape();

        // Box 2: at (5,0,0) to (7,1,1) - volume 2, center (6, 0.5, 0.5)
        var box2 = new BRepPrimAPI_MakeBox(new Ax2(new Pnt(5, 0, 0), Dir.DZ), 2, 1, 1).Shape();

        // Box 3: at (0,5,0) to (1,7,1) - volume 2, center (0.5, 6, 0.5)
        var box3 = new BRepPrimAPI_MakeBox(new Ax2(new Pnt(0, 5, 0), Dir.DZ), 1, 2, 1).Shape();

        var faces1 = box1.Faces();
        var faces2 = box2.Faces();
        var faces3 = box3.Faces();

        // Combine in reverse order to test sorting
        var unsorted = faces3.Concat(faces2).Concat(faces1).ToList();
        var sorted = TopoUtils.SortByBoundingBox(unsorted).ToList();

        Assert.That(sorted.Count, Is.EqualTo(unsorted.Count), "Sorted list should have same count as unsorted.");

        // Verify sorting by checking bounding box centers are in lexicographic order
        for (int i = 0; i < sorted.Count - 1; i++)
        {
            var center1 = sorted[i].BoundingBox().Center();
            var center2 = sorted[i + 1].BoundingBox().Center();

            // Primary sort: lexicographic by center (X, Y, Z)
            double cmpX = center1.X.CompareTo(center2.X);
            if (cmpX != 0)
            {
                Assert.That(center1.X, Is.LessThanOrEqualTo(center2.X),
                    $"At index {i}, center X should be <= next center X");
            }
            else
            {
                double cmpY = center1.Y.CompareTo(center2.Y);
                if (cmpY != 0)
                {
                    Assert.That(center1.Y, Is.LessThanOrEqualTo(center2.Y),
                        $"At index {i}, center Y should be <= next center Y when X is equal");
                }
                else
                {
                    double cmpZ = center1.Z.CompareTo(center2.Z);
                    if (cmpZ != 0)
                    {
                        Assert.That(center1.Z, Is.LessThanOrEqualTo(center2.Z),
                            $"At index {i}, center Z should be <= next center Z when X and Y are equal");
                    }
                    else
                    {
                        // Secondary sort: by volume
                        var (xMin1, yMin1, zMin1, xMax1, yMax1, zMax1) = sorted[i].BoundingBox().MinMax();
                        var (xMin2, yMin2, zMin2, xMax2, yMax2, zMax2) = sorted[i + 1].BoundingBox().MinMax();
                        double volume1 = (xMax1 - xMin1) * (yMax1 - yMin1) * (zMax1 - zMin1);
                        double volume2 = (xMax2 - xMin2) * (yMax2 - yMin2) * (zMax2 - zMin2);
                        Assert.That(volume1, Is.LessThanOrEqualTo(volume2),
                            $"At index {i}, volume should be <= next volume when centers are equal");
                    }
                }
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SortByBoundingBox_Edges_SortsByCenterThenVolume()
    {
        // Create three boxes at different positions with different sizes
        var box1 = new BRepPrimAPI_MakeBox(1, 1, 1).Shape();
        var box2 = new BRepPrimAPI_MakeBox(new Ax2(new Pnt(5, 0, 0), Dir.DZ), 2, 1, 1).Shape();
        var box3 = new BRepPrimAPI_MakeBox(new Ax2(new Pnt(0, 5, 0), Dir.DZ), 1, 2, 1).Shape();

        var edges1 = box1.Edges();
        var edges2 = box2.Edges();
        var edges3 = box3.Edges();

        // Combine in reverse order to test sorting
        var unsorted = edges3.Concat(edges2).Concat(edges1).ToList();
        var sorted = TopoUtils.SortByBoundingBox(unsorted).ToList();

        Assert.That(sorted.Count, Is.EqualTo(unsorted.Count), "Sorted list should have same count as unsorted.");

        // Verify sorting by checking bounding box centers are in lexicographic order
        for (int i = 0; i < sorted.Count - 1; i++)
        {
            var center1 = sorted[i].BoundingBox().Center();
            var center2 = sorted[i + 1].BoundingBox().Center();

            // Primary sort: lexicographic by center (X, Y, Z)
            double cmpX = center1.X.CompareTo(center2.X);
            if (cmpX != 0)
            {
                Assert.That(center1.X, Is.LessThanOrEqualTo(center2.X),
                    $"At index {i}, center X should be <= next center X");
            }
            else
            {
                double cmpY = center1.Y.CompareTo(center2.Y);
                if (cmpY != 0)
                {
                    Assert.That(center1.Y, Is.LessThanOrEqualTo(center2.Y),
                        $"At index {i}, center Y should be <= next center Y when X is equal");
                }
                else
                {
                    double cmpZ = center1.Z.CompareTo(center2.Z);
                    if (cmpZ != 0)
                    {
                        Assert.That(center1.Z, Is.LessThanOrEqualTo(center2.Z),
                            $"At index {i}, center Z should be <= next center Z when X and Y are equal");
                    }
                    else
                    {
                        // Secondary sort: by volume
                        var (xMin1, yMin1, zMin1, xMax1, yMax1, zMax1) = sorted[i].BoundingBox().MinMax();
                        var (xMin2, yMin2, zMin2, xMax2, yMax2, zMax2) = sorted[i + 1].BoundingBox().MinMax();
                        double volume1 = (xMax1 - xMin1) * (yMax1 - yMin1) * (zMax1 - zMin1);
                        double volume2 = (xMax2 - xMin2) * (yMax2 - yMin2) * (zMax2 - zMin2);
                        Assert.That(volume1, Is.LessThanOrEqualTo(volume2),
                            $"At index {i}, volume should be <= next volume when centers are equal");
                    }
                }
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SortByBoundingBox_Faces_EmptyCollection_ReturnsEmpty()
    {
        var emptyFaces = Enumerable.Empty<TopoDS_Face>();
        var sorted = TopoUtils.SortByBoundingBox(emptyFaces).ToList();

        Assert.That(sorted.Count, Is.EqualTo(0), "Empty input should return empty output.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SortByBoundingBox_Edges_EmptyCollection_ReturnsEmpty()
    {
        var emptyEdges = Enumerable.Empty<TopoDS_Edge>();
        var sorted = TopoUtils.SortByBoundingBox(emptyEdges).ToList();

        Assert.That(sorted.Count, Is.EqualTo(0), "Empty input should return empty output.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SortByBoundingBox_Faces_SingleItem_ReturnsSameItem()
    {
        var box = new BRepPrimAPI_MakeBox(1, 1, 1).Shape();
        var faces = box.Faces();
        var singleFace = faces.Take(1).ToList();

        var sorted = TopoUtils.SortByBoundingBox(singleFace).ToList();

        Assert.That(sorted.Count, Is.EqualTo(1), "Single item should be preserved.");
        Assert.That(sorted[0].IsSame(singleFace[0]), Is.True, "Item should be the same.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SortByBoundingBox_Edges_SingleItem_ReturnsSameItem()
    {
        var box = new BRepPrimAPI_MakeBox(1, 1, 1).Shape();
        var edges = box.Edges();
        var singleEdge = edges.Take(1).ToList();

        var sorted = TopoUtils.SortByBoundingBox(singleEdge).ToList();

        Assert.That(sorted.Count, Is.EqualTo(1), "Single item should be preserved.");
        Assert.That(sorted[0].IsSame(singleEdge[0]), Is.True, "Item should be the same.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MatchByBoundingBox_AllFound()
    {
        var sketch1 = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.MultiCircle);
        var edges1 = sketch1.GetTransformedBRep().Edges();
        var sketch2 = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.MultiCircle);
        var edges2 = sketch2.GetTransformedBRep().Edges();

        var pairs = TopoUtils.MatchByBoundingBox(edges1, edges2);
        Assert.That(pairs.Count(), Is.EqualTo(3));
        for (int i = 0; i < edges1.Count; i++)
        {
            var pairedEdge = pairs.FirstOrDefault(pair => ReferenceEquals(pair.Left, edges1[i]) );
            Assert.That(pairedEdge.Right, Is.Not.Null);
            Assert.That(pairedEdge.Right.IsEqual(edges2[i]), Is.True);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MatchByBoundingBox_NoneFound()
    {
        BRepHistory history = new();
        var sketch1 = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.MultiCircle, true);
        var edges1 = sketch1.GetTransformedBRep().Edges();
        var sketch2 = TestSketchGenerator.CreateSketch(TestSketchGenerator.SketchType.MultiCircle, true);
        sketch2.Body.Position = new(10, 0, 0);
        var edges2 = sketch2.GetTransformedBRep().Edges();

        var pairs = TopoUtils.MatchByBoundingBox(edges1, edges2);
        Assert.That(pairs.Count(), Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("An arc and its chord have the same bounding box")]
    public void MatchByBoundingBox_SameBounds()
    {
        var arc = new BRepBuilderAPI_MakeEdge(new Geom_Circle(new Ax2(new Pnt(10, 0, 0), Dir.DZ, Dir.DX), 10), System.Math.PI * 0.5, System.Math.PI).Edge();
        var chord = new BRepBuilderAPI_MakeEdge(new Pnt(0, 0, 0), new Pnt(10, 10, 0)).Edge();
        var arcCopy = new BRepBuilderAPI_Copy(arc).Shape().ToEdge();
        var chordCopy = new BRepBuilderAPI_Copy(chord).Shape().ToEdge();

        foreach (TopoDS_Edge[] right in new[] { [arcCopy, chordCopy], [chordCopy, arcCopy], new[] { arc, chord } })
        {
            var pairs = TopoUtils.MatchByBoundingBox([chord, arc], right).ToList();
            Assert.That(pairs, Has.Count.EqualTo(2));
            foreach (var pair in pairs)
            {
                bool isArc = pair.Right.IsSame(arcCopy) || pair.Right.IsSame(arc);
                Assert.That(pair.Left.IsSame(isArc ? arc : chord));
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

}