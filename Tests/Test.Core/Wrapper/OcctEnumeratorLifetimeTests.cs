using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Macad.Core;
using Macad.Occt;
using Macad.Occt.Helper;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Wrapper;

/// <summary>
/// Enumerators work directly on the native memory of the collection, so they must keep it alive,
/// even if the collection itself is not referenced anymore.
/// </summary>
[TestFixture]
public class OcctEnumeratorLifetimeTests
{
    const int _Count = 100;

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ListOfShape()
    {
        var shape = TestGeomGenerator.CreateBox().GetBRep();
        var result = _CollectAndRead(() =>
        {
            var list = new TopTools_ListOfShape();
            for (int i = 0; i < _Count; i++)
                list.Append(shape);
            return ((IEnumerable<TopoDS_Shape>)list).GetEnumerator();
        });

        Assert.That(result, Has.Count.EqualTo(_Count));
        Assert.That(result.All(s => !s.IsNull() && s.IsSame(shape)), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ListOfShapeFromMap()
    {
        var shape = TestGeomGenerator.CreateBox().GetBRep();
        var vertex = shape.Vertices()[0];
        var result = _CollectAndRead(() =>
        {
            var map = new TopTools_IndexedDataMapOfShapeListOfShape(4);
            TopExp.MapShapesAndAncestors(shape, TopAbs_ShapeEnum.VERTEX, TopAbs_ShapeEnum.EDGE, map);
            return map.FindFromKey(vertex).GetEnumerator();
        });

        Assert.That(result, Is.Not.Empty);
        Assert.That(result.All(s => s.ToEdge() != null), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MapOfInteger()
    {
        var result = _CollectAndRead(() =>
        {
            var map = new TColStd_MapOfInteger();
            for (int i = 0; i < _Count; i++)
                map.Add(i);
            return map.GetEnumerator();
        });

        Assert.That(result, Is.EquivalentTo(Enumerable.Range(0, _Count)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShapeExplorer()
    {
        var shape = TestGeomGenerator.CreateBox().GetBRep();
        var result = _CollectAndRead(() =>
        {
            IEnumerable<TopoDS_Shape> explorer = new TopoDS_Explorer(shape.Reversed(), TopAbs_ShapeEnum.SHELL, TopAbs_ShapeEnum.SHAPE, true, true);
            return explorer.GetEnumerator();
        });

        Assert.That(result, Has.Count.EqualTo(1));
        Assert.That(result[0].ShapeType(), Is.EqualTo(TopAbs_ShapeEnum.SHELL));
    }

    //--------------------------------------------------------------------------------------------------

    static List<T> _CollectAndRead<T>(Func<IEnumerator<T>> createEnumerator)
    {
        using var enumerator = _Create(createEnumerator);

        // Finalizes the collection, if the enumerator does not keep it alive
        GC.Collect();
        GC.WaitForPendingFinalizers();

        List<T> result = new();
        while (result.Count <= _Count && enumerator.MoveNext())
        {
            result.Add(enumerator.Current);
        }
        return result;
    }

    //--------------------------------------------------------------------------------------------------

    // Not inlined, so that no reference to the collection remains on the stack of the caller
    [MethodImpl(MethodImplOptions.NoInlining)]
    static IEnumerator<T> _Create<T>(Func<IEnumerator<T>> createEnumerator)
    {
        return createEnumerator();
    }
}
