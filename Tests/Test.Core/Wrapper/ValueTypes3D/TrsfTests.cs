using System;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Wrapper.ValueTypes3D;

[TestFixture]
public class TrsfTests
{
    [Test]
    public void FromTrsf2d()
    {
        Trsf2d m2d = new Trsf2d();
        m2d.SetRotation(Pnt2d.Origin, Math.PI / 2);
        var m1 = new Trsf(m2d);
        Assert.That(m1.Form, Is.EqualTo(TrsfForm.Rotation));
        Assert.That(m1.GetRotation().GetRotationAngle(), Is.EqualTo(Math.PI/2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Transform()
    {
        Trsf m1 = new Trsf();
        m1.SetRotation(Ax1.OZ, Math.PI/2);
        var c1 = new XYZ(10, 5, 2);
        m1.Transforms(ref c1);
        Assert.That(c1.X, Is.EqualTo(-5).Within(0.000001));
        Assert.That(c1.Y, Is.EqualTo(10).Within(0.000001));
        Assert.That(c1.Z, Is.EqualTo(2).Within(0.000001));
    }
}