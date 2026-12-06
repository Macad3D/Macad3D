using System;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Wrapper.ValueTypes3D;

[TestFixture]
public class DirTests
{
    [Test]
    public void Origins()
    {
        Assert.That(Dir.DX, Is.EqualTo(new Dir(1, 0, 0)));
        Assert.That(Dir.DY, Is.EqualTo(new Dir(0, 1, 0)));
        Assert.That(Dir.DZ, Is.EqualTo(new Dir(0, 0, 1)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IsEqual()
    {
        var p1 = new Dir(1, 0, 0);
        var p2 = new Dir(0, 1, 0);
        Assert.That(p1.IsEqual(p2, 0.1), Is.False);
        Assert.That(p1.IsEqual(p2, Math.PI / 2), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IsNormal()
    {
        var p1 = new Dir(1, 0, 0);
        var p2 = new Dir(0, 1, 0);
        Assert.That(p1.IsNormal(p2, 0.1), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IsOpposite()
    {
        var p1 = new Dir(1, 0, 0);
        var p2 = new Dir(0, 1, 0);
        Assert.That(p1.IsOpposite(p2, 0.1), Is.False);
        Assert.That(p1.IsOpposite(p2, Math.PI / 2), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IsParallel()
    {
        var p1 = new Dir(1, 0, 0);
        var p2 = new Dir(0, 1, 0);
        Assert.That(p1.IsParallel(p2, 0.1), Is.False);
        Assert.That(p1.IsParallel(p2, Math.PI / 2), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Angle()
    {
        var p1 = new Dir(1, 0, 0);
        var p2 = new Dir(0, 1, 0);
        Assert.That(p1.Angle(p2), Is.EqualTo(Math.PI / 2));
        Assert.That(p1.AngleWithRef(p2, new Dir(0, 0, 1)), Is.EqualTo(Math.PI / 2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Cross()
    {
        var p1 = new Dir(1, 0, 0);
        Assert.That(p1.Crossed(new Dir(0, 1, 0)), Is.EqualTo(new Dir(0, 0, 1)));
        p1.Cross(new Dir(0, 1, 0));
        Assert.That(p1, Is.EqualTo(new Dir(0, 0, 1)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CrossCross()
    {
        var p1 = new Dir(1, 0, 0);
        Assert.That(p1.CrossCrossed(new Dir(0, 1, 0), new Dir(1, 0, 1)), Is.EqualTo(new Dir(0, 1, 0)));
        p1.CrossCross(new Dir(0, 1, 0), new Dir(1, 0, 1));
        Assert.That(p1, Is.EqualTo(new Dir(0, 1, 0)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Dot()
    {
        var p1 = new Dir(1, 0, 0);
        Assert.That(p1.Dot(new Dir(1, 1, 0)), Is.EqualTo(Math.Sqrt(2) / 2).Within(0.0000001));
        Assert.That(p1.DotCross(new Dir(0, 1, 0), new Dir(1, 0, 1)), Is.EqualTo(Math.Sqrt(2) / 2).Within(0.0000001));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Reverse()
    {
        var p1 = new Dir(1, 0, 0);
        Assert.That(p1.Reversed(), Is.EqualTo(new Dir(-1, 0, 0)));
        p1.Reverse();
        Assert.That(p1, Is.EqualTo(new Dir(-1, 0, 0)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MirrorDir()
    {
        var p1 = new Dir(1, 0, 0);
        Assert.That(p1.Mirrored(new Dir(0, 1, 0)), Is.EqualTo(new Dir(-1, 0, 0)));
        p1.Mirror(new Dir(0, 1, 0));
        Assert.That(p1, Is.EqualTo(new Dir(-1, 0, 0)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MirrorAx1()
    {
        var m2 = new Ax1(new Pnt(-1, 2, -3), new Dir(-1, 0, 0));
        var p1 = new Dir(1, 0, 0);
        Assert.That(p1.Mirrored(m2), Is.EqualTo(new Dir(1, 0, 0)));
        p1.Mirror(m2);
        Assert.That(p1, Is.EqualTo(new Dir(1, 0, 0)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MirrorAx2()
    {
        var a2 = new Ax2(new Pnt(-1, 2, -3), new Dir(-1, 0, 0));
        var p1 = new Dir(1, 0, 0);
        Assert.That(p1.Mirrored(a2), Is.EqualTo(new Dir(-1, 0, 0)));
        p1.Mirror(a2);
        Assert.That(p1, Is.EqualTo(new Dir(-1, 0, 0)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Rotate()
    {
        var p1 = new Dir(1, 0, 0);
        var m2 = new Ax1(new Pnt(-1, 2, -3), new Dir(-1, 0, 0));
        Assert.That(p1.Rotated(m2, Math.PI / 2), Is.EqualTo(new Dir(1, 0, 0)));
        p1.Rotate(m2, Math.PI / 2);
        Assert.That(p1, Is.EqualTo(new Dir(1, 0, 0)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Transform()
    {
        Trsf t1 = new Trsf();
        t1.SetRotation(Ax1.OZ, Math.PI / 2);
        var p2 = new Dir(0, 1, 0);
        Assert.That(new Dir(-1, 0, 0).IsEqual(p2.Transformed(t1), 0.0001));
        p2.Transform(t1);
        Assert.That(new Dir(-1, 0, 0).IsEqual(p2, 0.0001));
    }
}