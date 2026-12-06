using System;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Wrapper.ValueTypes3D;

[TestFixture]
public class Ax1Tests
{
    [Test]
    public void Origins()
    {
        Assert.That(Ax1.OX, Is.EqualTo(new Ax1(Pnt.Origin, Dir.DX)));
        Assert.That(Ax1.OY, Is.EqualTo(new Ax1(Pnt.Origin, Dir.DY)));
        Assert.That(Ax1.OZ, Is.EqualTo(new Ax1(Pnt.Origin, Dir.DZ)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IsCoaxial()
    {
        var p1 = new Ax1(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        var p2 = new Ax1(new Pnt(2, 3, 4), new Dir(0, 1, 0));
        Assert.That(p1.IsCoaxial(p2, 0.1, 0.1), Is.False);
        Assert.That(p1.IsCoaxial(p2, Math.PI / 2, 0.1), Is.False);
        Assert.That(p1.IsCoaxial(p2, Math.PI / 2, 2.0), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IsNormal()
    {
        var p1 = new Ax1(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        var p2 = new Ax1(new Pnt(2, 3, 4), new Dir(0, 1, 0));
        Assert.That(p1.IsNormal(p2, 0.1), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IsOpposite()
    {
        var p1 = new Ax1(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        var p2 = new Ax1(new Pnt(2, 3, 4), new Dir(0, 1, 0));
        Assert.That(p1.IsOpposite(p2, 0.1), Is.False);
        Assert.That(p1.IsOpposite(p2, Math.PI / 2), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IsParallel()
    {
        var p1 = new Ax1(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        var p2 = new Ax1(new Pnt(2, 3, 4), new Dir(0, 1, 0));
        Assert.That(p1.IsParallel(p2, 0.1), Is.False);
        Assert.That(p1.IsParallel(p2, Math.PI / 2), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Angle()
    {
        var p1 = new Ax1(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        var p2 = new Ax1(new Pnt(2, 3, 4), new Dir(0, 1, 0));
        Assert.That(p1.Angle(p2), Is.EqualTo(Math.PI / 2)); 
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Reverse()
    {
        var m1 = new Ax1(new Pnt(1, 2, 3), new Dir(-1, 0, 0));
        var p1 = new Ax1(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        Assert.That(p1.Reversed(), Is.EqualTo(m1));
        p1.Reverse();
        Assert.That(p1, Is.EqualTo(m1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MirrorPnt()
    {
        var m1 = new Ax1(new Pnt(-1, 0, -3), new Dir(-1, 0, 0));
        var p1 = new Ax1(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        Assert.That(p1.Mirrored(new Pnt(0, 1, 0)), Is.EqualTo(m1));
        p1.Mirror(new Pnt(0, 1, 0));
        Assert.That(p1, Is.EqualTo(m1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MirrorAx1()
    {
        var m1 = new Ax1(new Pnt(-1, 2, -3), new Dir(-1, 0, 0));
        var m2 = new Ax1(new Pnt(0, 1, 0), new Dir(0, 1, 0));
        var p1 = new Ax1(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        Assert.That(p1.Mirrored(m2), Is.EqualTo(m1));
        Assert.That(p1.Mirrored(m2), Is.EqualTo(m1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MirrorAx2()
    {
        var a2 = new Ax2(new Pnt(-1, 2, -3), new Dir(-1, 0, 0));
        var p2 = new Ax1(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        Assert.That(new Pnt(-3, 2, 3).IsEqual(p2.Mirrored(a2).Location, 0.0000001));
        Assert.That(new Dir(-1, 0, 0).IsEqual(p2.Mirrored(a2).Direction, 0.0000001));
        p2.Mirror(a2);
        Assert.That(new Pnt(-3, 2, 3).IsEqual(p2.Location, 0.0000001));
        Assert.That(new Dir(-1, 0, 0).IsEqual(p2.Direction, 0.0000001));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Rotate()
    {
        var m1 = new Ax1(new Pnt(3, 2, -1), new Dir(0, 0, -1));
        var m2 = new Ax1(new Pnt(0, 1, 0), new Dir(0, 1, 0));
        var p1 = new Ax1(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        Assert.That(m1.IsCoaxial(p1.Rotated(m2, Math.PI / 2), 0.0001, 0.001), Is.True);
        p1.Rotate(m2, Math.PI / 2);
        Assert.That(m1.IsCoaxial(p1, 0.0001, 0.001), Is.True);

    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void Scale()
    {
        var m1 = new Ax1(new Pnt(-1, 0, 5), new Dir(1, 0, 0));
        var p1 = new Ax1(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        Assert.That(p1.Scaled(new Pnt(2, 3, 2), 3), Is.EqualTo(m1));
        p1.Scale(new Pnt(2, 3, 2), 3);
        Assert.That(p1, Is.EqualTo(m1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TranslatePntPnt()
    {
        var m1 = new Ax1(new Pnt(-1, -1, 2), new Dir(1, 0, 0));
        var p1 = new Ax1(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        Assert.That(p1.Translated(new Pnt(3, 5, 4), new Pnt(1, 2, 3)), Is.EqualTo(m1));
        p1.Translate(new Pnt(3, 5, 4), new Pnt(1, 2, 3));
        Assert.That(p1, Is.EqualTo(m1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TranslateVec()
    {
        var m1 = new Ax1(new Pnt(3, 5, 4), new Dir(1, 0, 0));
        var p1 = new Ax1(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        Assert.That(p1.Translated(new Vec(2, 3, 1)), Is.EqualTo(m1));
        p1.Translate(new Vec(2, 3, 1));
        Assert.That(p1, Is.EqualTo(m1));

    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Transform()
    {
        Trsf t1 = new Trsf();
        t1.SetRotation(Ax1.OZ, Math.PI / 2);
        var p1 = new Ax1(new Pnt(1, 2, 3), new Dir(1, 0, 0));
        Assert.That(new Pnt(-2, 1, 3).IsEqual(p1.Transformed(t1).Location, 0.0000001));
        Assert.That(new Dir(0, 1, 0).IsEqual(p1.Transformed(t1).Direction, 0.0000001));
        p1.Transform(t1);
        Assert.That(new Pnt(-2, 1, 3).IsEqual(p1.Location, 0.0000001));
        Assert.That(new Dir(0, 1, 0).IsEqual(p1.Direction, 0.0000001));

    }
}