using System;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Wrapper.ValueTypes2D;

[TestFixture]
public class Dir2dTests
{
    [Test]
    public void Origins()
    {
        Assert.That(Dir2d.DX, Is.EqualTo(new Dir2d(1, 0)));
        Assert.That(Dir2d.DY, Is.EqualTo(new Dir2d(0, 1)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IsEqual()
    {
        var p1 = new Dir2d(1, 0);
        var p2 = new Dir2d(0, 1);
        Assert.That(p1.IsEqual(p2, 0.1), Is.False);
        Assert.That(p1.IsEqual(p2, Math.PI / 2), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IsNormal()
    {
        var p1 = new Dir2d(1, 0);
        var p2 = new Dir2d(0, 1);
        Assert.That(p1.IsNormal(p2, 0.1), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IsOpposite()
    {
        var p1 = new Dir2d(1, 0);
        var p2 = new Dir2d(0, 1);
        Assert.That(p1.IsOpposite(p2, 0.1), Is.False);
        Assert.That(p1.IsOpposite(p2, Math.PI / 2), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IsParallel()
    {
        var p1 = new Dir2d(1, 0);
        var p2 = new Dir2d(0, 1);
        Assert.That(p1.IsParallel(p2, 0.1), Is.False);
        Assert.That(p1.IsParallel(p2, Math.PI / 2), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Angle()
    {
        var p1 = new Dir2d(1, 0);
        var p2 = new Dir2d(0, 1);
        Assert.That(p1.Angle(p2), Is.EqualTo(Math.PI / 2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Cross()
    {
        var p1 = new Dir2d(1, 0);
        Assert.That(p1.Crossed(new Dir2d(0, 1)), Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Dot()
    {
        var p1 = new Dir2d(1, 0);
        Assert.That(p1.Dot(new Dir2d(1, 1)), Is.EqualTo(Math.Sqrt(2) / 2).Within(0.0000001));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Reverse()
    {
        var p2 = new Dir2d(1, 0);
        Assert.That(p2.Reversed(), Is.EqualTo(new Dir2d(-1, 0)));
        p2.Reverse();
        Assert.That(p2, Is.EqualTo(new Dir2d(-1, 0)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MirrorDir2d()
    {
        var p2 = new Dir2d(1, 0);
        Assert.That(p2.Mirrored(new Dir2d(0, 1)), Is.EqualTo(new Dir2d(-1, 0)));
        p2.Mirror(new Dir2d(0, 1));
        Assert.That(p2, Is.EqualTo(new Dir2d(-1, 0)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MirrorAx2d()
    {
        var m2 = new Ax2d(new Pnt2d(-1, 2), new Dir2d(-1, 0));
        var p2 = new Dir2d(1, 0);
        Assert.That(p2.Mirrored(m2), Is.EqualTo(new Dir2d(1, 0)));
        p2.Mirror(m2);
        Assert.That(p2, Is.EqualTo(new Dir2d(1, 0)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Rotate()
    {
        var p2 = new Dir2d(1, 0);
        Assert.That(new Dir2d(0, 1).IsEqual(p2.Rotated(Math.PI / 2), 0.00001), Is.True);
        p2.Rotate(Math.PI / 2);
        Assert.That(new Dir2d(0, 1).IsEqual(p2, 0.0001), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Transform()
    {
        Trsf2d t1 = new Trsf2d();
        t1.SetRotation(new Pnt2d(1, 2), Math.PI / 2);
        var p2 = new Dir2d(0, 1);
        Assert.That(new Dir2d(-1, 0).IsEqual(p2.Transformed(t1), 0.0001), Is.True);
        p2.Transform(t1);
        Assert.That(new Dir2d(-1, 0).IsEqual(p2, 0.0001), Is.True);
    }
}