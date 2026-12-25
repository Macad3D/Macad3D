using System.Collections.Generic;
using System.Linq;
using Macad.Core;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Wrapper;

[TestFixture]
public class OcctEqualityComparers
{
    [Test]
    public void TopoDSShape_Equals_Null()
    {
        var comparer = new TopoDSShapeEqualComparer();

        Assert.That(comparer.Equals(null, null), Is.True);
        Assert.That(comparer.Equals(new BRepPrimAPI_MakeBox(10.0, 20.0, 30.0).Solid(), null), Is.False);
        Assert.That(comparer.Equals(null, new BRepPrimAPI_MakeBox(10.0, 20.0, 30.0).Solid()), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TopoDSShape_Equals_Orientation()
    {
        var maker = new BRepPrimAPI_MakeBox(10.0, 20.0, 30.0);
        var original1 = maker.Solid();
        var original2 = original1.ToSolid(); // New instance!
        var reversed = original1.Reversed();
        var comparer = new TopoDSShapeEqualComparer();

        Assert.That(original1.IsEqual(original1), Is.True);
        Assert.That(original1.IsEqual(original2), Is.True);
        Assert.That(original1.IsEqual(reversed), Is.False);

        Assert.That(comparer.GetHashCode(original1), Is.EqualTo(comparer.GetHashCode(original2)));
        Assert.That(comparer.GetHashCode(original1), Is.Not.EqualTo(comparer.GetHashCode(reversed)));

        Assert.That(comparer.Equals(original1, original1), Is.True);
        Assert.That(comparer.Equals(original1, original2), Is.True);
        Assert.That(comparer.Equals(original1, reversed), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TopoDSShape_Same()
    {
        var original = new BRepPrimAPI_MakeBox(10.0, 20.0, 30.0).Solid();
        var reversed = original.Reversed();
        var moved = original.Located(new(new Trsf(new Pnt(0, 0, 0), new Pnt(10.0, 0.0, 0.0))));
        var comparer = new TopoDSShapeSameComparer();

        Assert.That(original.IsEqual(reversed), Is.False);
        Assert.That(original.IsSame(reversed), Is.True);

        Assert.That(comparer.Equals(original, reversed), Is.True);
        Assert.That(comparer.GetHashCode(original), Is.EqualTo(comparer.GetHashCode(reversed)));

        Assert.That(comparer.Equals(original, moved), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TopoDSShape_Partner()
    {
        var original = new BRepPrimAPI_MakeBox(10.0, 20.0, 30.0).Solid();
        var reversed = original.Reversed();
        var moved = original.Located(new(new Trsf(new Pnt(0, 0, 0), new Pnt(10.0, 0.0, 0.0))));
        var other = new BRepPrimAPI_MakeBox(10.0, 20.0, 30.0).Solid();
        var comparer = new TopoDSShapePartnerComparer();

        Assert.That(original.IsEqual(moved), Is.False);
        Assert.That(original.IsSame(moved), Is.False);
        Assert.That(original.IsPartner(moved), Is.True);

        Assert.That(comparer.Equals(original, reversed), Is.True);
        Assert.That(comparer.Equals(original, moved), Is.True);
        Assert.That(comparer.GetHashCode(original), Is.EqualTo(comparer.GetHashCode(moved)));

        Assert.That(comparer.Equals(original, other), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TopoDSShape_CollectionUsage()
    {
        var original = new BRepPrimAPI_MakeBox(10.0, 20.0, 30.0).Solid();
        var reversed = original.Reversed();
        var moved = original.Located(new(new Trsf(new Pnt(0, 0, 0), new Pnt(10.0, 0.0, 0.0))));
        var other = new BRepPrimAPI_MakeBox(10.0, 20.0, 30.0).Solid();
        var shapes = new[] { original, reversed, moved, other };

        var equalDistinct = shapes.Distinct(new TopoDSShapeEqualComparer()).Count();
        var sameDistinct = shapes.Distinct(new TopoDSShapeSameComparer()).Count();
        var partnerDistinct = shapes.Distinct(new TopoDSShapePartnerComparer()).Count();

        Assert.That(equalDistinct, Is.EqualTo(4));
        Assert.That(sameDistinct, Is.EqualTo(3));
        Assert.That(partnerDistinct, Is.EqualTo(2));

        var dict = new Dictionary<TopoDS_Shape, string>(new TopoDSShapePartnerComparer())
        {
            [original] = "A",
            [moved] = "B"
        };

        Assert.That(dict.Count, Is.EqualTo(1));
        Assert.That(dict[original], Is.EqualTo("B"));
    }

    //--------------------------------------------------------------------------------------------------
}