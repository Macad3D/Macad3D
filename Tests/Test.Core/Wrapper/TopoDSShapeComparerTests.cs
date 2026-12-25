using System.Collections.Generic;
using System.Linq;
using Macad.Core;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Wrapper;

[TestFixture]
public class TopoDSShapeComparerTests
{
    readonly TopoDSShapeSameComparer _SameComparer = new();

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SameMode_HashIsStable()
    {
        var edge = new BRepPrimAPI_MakeBox(10, 10, 10).Shape().Edges()[0];

#pragma warning disable NUnit2009 // The same value has been provided as both the actual and the expected argument
        Assert.That(_SameComparer.GetHashCode(edge), Is.EqualTo(_SameComparer.GetHashCode(edge)));
#pragma warning restore NUnit2009 // The same value has been provided as both the actual and the expected argument
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SameMode_ReversedShapeIsFound()
    {
        var edge = new BRepPrimAPI_MakeBox(10, 10, 10).Shape().Edges()[0];
        var reversed = edge.Reversed();

        Assert.That(_SameComparer.Equals(edge, reversed));
        Assert.That(_SameComparer.GetHashCode(reversed), Is.EqualTo(_SameComparer.GetHashCode(edge)));

        var set = new HashSet<TopoDS_Shape>(_SameComparer) { edge };
        Assert.That(set.Contains(reversed));

        var dictionary = new Dictionary<TopoDS_Shape, int>(_SameComparer) { [edge] = 1 };
        Assert.That(dictionary.ContainsKey(reversed));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SameMode_DistinctRemovesSharedEdges()
    {
        // Each edge of a box is shared by two faces, with different orientations
        var box = new BRepPrimAPI_MakeBox(10, 10, 10).Shape();
        var edgesOfFaces = box.Faces().SelectMany(face => face.Edges()).ToList();
        Assert.That(edgesOfFaces.Count, Is.EqualTo(24));

        Assert.That(edgesOfFaces.Distinct(_SameComparer).Count(), Is.EqualTo(12));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SameMode_DifferentLocationIsNotSame()
    {
        var edge = new BRepPrimAPI_MakeBox(10, 10, 10).Shape().Edges()[0];
        var moved = edge.Moved(new TopLoc_Location(new Trsf(new Vec(1, 0, 0))));

        Assert.That(_SameComparer.Equals(edge, moved), Is.False);

        var set = new HashSet<TopoDS_Shape>(_SameComparer) { edge };
        Assert.That(set.Contains(moved), Is.False);
    }
}
