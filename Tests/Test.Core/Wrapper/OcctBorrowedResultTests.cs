using System;
using System.Runtime.CompilerServices;
using Macad.Core;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Wrapper;

/// <summary>
/// Some native methods return a pointer to a part of another object. The wrapper object returned for it
/// must not delete that part.
/// </summary>
/// <remarks>
/// If this fails, the heap is corrupted, so most likely the whole test process crashes.
/// </remarks>
[TestFixture]
public class OcctBorrowedResultTests
{
    [Test]
    public void CurveWeights()
    {
        _Repeat(() =>
        {
            var curve = GeomConvert.CurveToBSplineCurve(new Geom_Circle(new Ax2(Pnt.Origin, Dir.DZ), 5));
            var expected = curve.Weight(2);

            _CallAndCollect(() => Assert.That(curve.Weights().Value(2), Is.EqualTo(expected)));

            Assert.That(curve.Weight(2), Is.EqualTo(expected));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SurfaceWeights()
    {
        _Repeat(() =>
        {
            var surface = GeomConvert.SurfaceToBSplineSurface(new Geom_SphericalSurface(new Ax3(Pnt.Origin, Dir.DZ), 5));
            var expected = surface.Weight(2, 2);

            _CallAndCollect(() => Assert.That(surface.Weights().Value(2, 2), Is.EqualTo(expected)));

            Assert.That(surface.Weight(2, 2), Is.EqualTo(expected));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CurveWithoutWeights()
    {
        var curve = GeomConvert.CurveToBSplineCurve(new Geom_TrimmedCurve(new Geom_Line(Pnt.Origin, Dir.DX), 0, 1));
        Assert.That(curve.Weights(), Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MapSeek()
    {
        var shape = TestGeomGenerator.CreateBox().GetBRep();
        _Repeat(() =>
        {
            var map = new TopTools_DataMapOfShapeShape();
            map.Bind(shape, shape);

            _CallAndCollect(() => Assert.That(map.Seek(shape).IsSame(shape), Is.True));
            _CallAndCollect(() => Assert.That(map.ChangeSeek(shape).IsSame(shape), Is.True));

            Assert.That(map.Find(shape).IsSame(shape), Is.True);
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MapSeekUnknownKey()
    {
        var shape = TestGeomGenerator.CreateBox().GetBRep();
        var map = new TopTools_DataMapOfShapeShape();
        Assert.That(map.Seek(shape), Is.Null);
        Assert.That(map.ChangeSeek(shape), Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MapBound()
    {
        var shape = TestGeomGenerator.CreateBox().GetBRep();
        _Repeat(() =>
        {
            var map = new TopTools_DataMapOfShapeShape();

            _CallAndCollect(() => Assert.That(map.Bound(shape, shape).IsSame(shape), Is.True));

            Assert.That(map.Find(shape).IsSame(shape), Is.True);
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MapSeekList()
    {
        var shape = TestGeomGenerator.CreateBox().GetBRep();
        _Repeat(() =>
        {
            var map = new TopTools_IndexedDataMapOfShapeListOfShape(4);
            TopExp.MapShapesAndAncestors(shape, TopAbs_ShapeEnum.VERTEX, TopAbs_ShapeEnum.EDGE, map);
            var vertex = map.FindKey(1);
            var expected = map.FindFromKey(vertex).Size();

            _CallAndCollect(() => Assert.That(map.Seek(vertex).Size(), Is.EqualTo(expected)));

            Assert.That(map.FindFromKey(vertex).Size(), Is.EqualTo(expected));
        });
    }

    //--------------------------------------------------------------------------------------------------

    // The result must also stay valid if its former owner does not exist anymore
    [Test]
    public void ResultSurvivesOwner()
    {
        var shape = TestGeomGenerator.CreateBox().GetBRep();
        _Repeat(() =>
        {
            var result = _SeekInTemporaryMap(shape);
            _Collect();
            Assert.That(result.IsSame(shape), Is.True);
        });
    }

    //--------------------------------------------------------------------------------------------------

    [MethodImpl(MethodImplOptions.NoInlining)]
    static TopoDS_Shape _SeekInTemporaryMap(TopoDS_Shape shape)
    {
        var map = new TopTools_DataMapOfShapeShape();
        map.Bind(shape, shape);
        return map.Seek(shape);
    }

    //--------------------------------------------------------------------------------------------------

    static void _Repeat(Action action)
    {
        for (var i = 0; i < 20; i++)
        {
            action();
        }
    }

    //--------------------------------------------------------------------------------------------------

    // Not inlined, so that the results of the call are not referenced anymore when collecting
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void _Call(Action action)
    {
        action();
    }

    //--------------------------------------------------------------------------------------------------

    static void _CallAndCollect(Action action)
    {
        _Call(action);
        _Collect();
    }

    //--------------------------------------------------------------------------------------------------

    static void _Collect()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
    }
}
