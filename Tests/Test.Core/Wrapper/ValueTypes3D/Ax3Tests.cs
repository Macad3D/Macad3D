using System;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Wrapper.ValueTypes3D;

[TestFixture]
public class Ax3Tests
{
    [Test]
    public void Components()
    {
        var p1 = new Ax3(new Pnt(1, 2, 3), new Dir(1, 0, 0));

        Assert.That(p1.Location, Is.EqualTo(new Pnt(1, 2, 3)));
        Assert.That(p1.Direction, Is.EqualTo(new Dir(1, 0, 0)));
        Assert.That(p1.XDirection, Is.EqualTo(new Dir(0, 0, 1)));
        Assert.That(p1.YDirection, Is.EqualTo(new Dir(0, -1, 0)));
            
        p1.Location = new Pnt(3, 2, 1);
        Assert.That(p1.Location, Is.EqualTo(new Pnt(3, 2, 1)));
        p1.Direction = new Dir(0, 1, 0);
        Assert.That(p1.Direction, Is.EqualTo(new Dir(0, 1, 0)));
        p1.XDirection = new Dir(0, 0, -1);
        Assert.That(p1.XDirection, Is.EqualTo(new Dir(0, 0, -1)));
        p1.YDirection = new Dir(1, 0, 0);
        Assert.That(p1.YDirection, Is.EqualTo(new Dir(1, 0, 0)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IsCoplanar()
    {
        var p1 = new Ax3(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        var p2 = new Ax3(new Pnt(2, 3, 4), new Dir(0, 1, 0));
        Assert.That(p1.IsCoplanar(p2, 0.1, 0.1), Is.False);
        Assert.That(p1.IsCoplanar(p2, 0.1, 2.0), Is.False);
        Assert.That(p1.IsCoplanar(p2, 0.1, Math.PI / 2), Is.False);
        Assert.That(p1.IsCoplanar(p2, 1.0, Math.PI / 2), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Direct()
    {
        var p2 = new Ax3(new Pnt(2, 3, 4), new Dir(0, 1, 0));
        p2.XReverse();
        p2.YReverse();
        p2.ZReverse();
        Assert.That(p2.Direct(), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Angle()
    {
        var p1 = new Ax3(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        var p2 = new Ax3(new Pnt(2, 3, 4), new Dir(0, 1, 0));
        Assert.That(p1.Angle(p2), Is.EqualTo(Math.PI / 2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Reverse()
    {
        var p2 = new Ax3(new Pnt(2, 3, 4), new Dir(0, 1, 0));
        p2.XReverse();
        Assert.That(p2.XDirection, Is.EqualTo(new Dir(0, 0, -1)));
        p2.YReverse();
        Assert.That(p2.YDirection, Is.EqualTo(new Dir(-1, 0, 0)));
        p2.ZReverse();
        Assert.That(p2.Direction, Is.EqualTo(new Dir(0, -1, 0)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MirrorPnt()
    {
        var res = new Ax3(new Pnt(1, -2, -3), new Dir(-1, 0, 0), new Dir(0, 0, -1));
        res.YReverse();
        var p2 = new Ax3(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        Assert.That(p2.Mirrored(new Pnt(1, 0, 0)), Is.EqualTo(res));
        p2.Mirror(new Pnt(1, 0, 0));
        Assert.That(p2, Is.EqualTo(res));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MirrorAx1()
    {
        var res = new Ax3(new Pnt(1, -2, -3), new Dir(1, 0, 0), new Dir(0, 0, -10));
        var a1 = new Ax1(new Pnt(1, 0, 0), new Dir(1, 0, 0));
        var p2 = new Ax3(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        Assert.That(p2.Mirrored(a1), Is.EqualTo(res));
        p2.Mirror(a1);
        Assert.That(p2, Is.EqualTo(res));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MirrorAx2()
    {
        var res = new Ax3(new Pnt(1, -2, 3), new Dir(1, 0, 0), new Dir(0, 0, 1));
        res.YReverse();
        var a2 = new Ax2(new Pnt(1, 0, 0), new Dir(0, 1, 0));
        var p2 = new Ax3(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        Assert.That(p2.Mirrored(a2), Is.EqualTo(res));
        p2.Mirror(a2);
        Assert.That(p2, Is.EqualTo(res));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Rotate()
    {
        var res = new Ax3(new Pnt(1, 1, 2), new Dir(1, 0, 0), new Dir(0, -1, 0));
        var a1 = new Ax1(new Pnt(2, 2, 2), new Dir(1, 0, 0));
        var p2 = new Ax3(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        Assert.That(res.IsCoplanar(p2.Rotated(a1, Math.PI / 2), 0, 0), Is.True);
        p2.Rotate(a1, Math.PI / 2);
        Assert.That(res.IsCoplanar(p2, 0, 0), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Scale()
    {
        var res = new Ax3(new Pnt(-1, 0, 5), new Dir(1, 0, 0));
        var p2 = new Ax3(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        Assert.That(p2.Scaled(new Pnt(2, 3, 2), 3), Is.EqualTo(res));
        p2.Scale(new Pnt(2, 3, 2), 3);
        Assert.That(p2, Is.EqualTo(res));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TranslatePnt()
    {
        var res = new Ax3(new Pnt(-1, -1, 2), new Dir(1, 0, 0));
        var p2 = new Ax3(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        Assert.That(p2.Translated(new Pnt(3, 5, 4), new Pnt(1, 2, 3)), Is.EqualTo(res));
        p2.Translate(new Pnt(3, 5, 4), new Pnt(1, 2, 3));
        Assert.That(p2, Is.EqualTo(res));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TranslateVec()
    {
        var res = new Ax3(new Pnt(3, 5, 4), new Dir(1, 0, 0));
        var p2 = new Ax3(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        Assert.That(p2.Translated(new Vec(2, 3, 1)), Is.EqualTo(res));
        p2.Translate(new Vec(2, 3, 1));
        Assert.That(p2, Is.EqualTo(res));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Transform()
    {
        Trsf t1 = new Trsf();
        t1.SetRotation(Ax1.OZ, Math.PI / 2);
        var p2 = new Ax3(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        var p3 = p2.Transformed(t1);
        Assert.That(new Pnt(-2, 1, 3).IsEqual(p3.Location, 0.0000001));
        Assert.That(new Dir(0, 0, 1).IsEqual(p3.XDirection, 0.0000001));
        Assert.That(new Dir(1, 0, 0).IsEqual(p3.YDirection, 0.0000001));
        Assert.That(new Dir(0, 1, 0).IsEqual(p3.Direction, 0.0000001));
        p2.Transform(t1);
        Assert.That(new Pnt(-2, 1, 3).IsEqual(p2.Location, 0.0000001));
        Assert.That(new Dir(0, 0, 1).IsEqual(p2.XDirection, 0.0000001));
        Assert.That(new Dir(1, 0, 0).IsEqual(p2.YDirection, 0.0000001));
        Assert.That(new Dir(0, 1, 0).IsEqual(p2.Direction, 0.0000001));
    }
}