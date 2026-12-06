using System;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Wrapper.ValueTypes3D;

[TestFixture]
public class QuaternionTests
{
    [Test]
    public void Components()
    {
        Quaternion q1 = new Quaternion(new Vec(1, 0, 0), Math.PI);
        Assert.That(q1.X, Is.EqualTo(1.0).Within(0.000001));
        Assert.That(q1.Y, Is.EqualTo(0.0).Within(0.000001));
        Assert.That(q1.Z, Is.EqualTo(0.0).Within(0.000001));
        Assert.That(q1.W, Is.EqualTo(0.0).Within(0.000001));

        q1 = new Quaternion(new Vec(1, 0, 0), new Vec(1, 2, 0));
        Assert.That(q1.X, Is.EqualTo(0.0).Within(0.000001));
        Assert.That(q1.Y, Is.EqualTo(0.0).Within(0.000001));
        Assert.That(q1.Z, Is.EqualTo(0.525731112).Within(0.000001));
        Assert.That(q1.W, Is.EqualTo(0.8506508083).Within(0.000001));

        q1.Set(1, 2, 3, 4);
        Assert.That(q1.X, Is.EqualTo(1.0).Within(0.000001));
        Assert.That(q1.Y, Is.EqualTo(2.0).Within(0.000001));
        Assert.That(q1.Z, Is.EqualTo(3.0).Within(0.000001));
        Assert.That(q1.W, Is.EqualTo(4.0).Within(0.000001));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Identity()
    {
        var q1 = new Quaternion();
        q1.SetIdent();
        Assert.That(q1.X, Is.EqualTo(0.0).Within(0.000001));
        Assert.That(q1.Y, Is.EqualTo(0.0).Within(0.000001));
        Assert.That(q1.Z, Is.EqualTo(0.0).Within(0.000001));
        Assert.That(q1.W, Is.EqualTo(1.0).Within(0.000001));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FromMat()
    {
        var mat = new Mat();
        mat.SetIdentity();
        var q1 = new Quaternion(mat);
        Assert.That(q1.X, Is.EqualTo(0.0).Within(0.000001));
        Assert.That(q1.Y, Is.EqualTo(0.0).Within(0.000001));
        Assert.That(q1.Z, Is.EqualTo(0.0).Within(0.000001));
        Assert.That(q1.W, Is.EqualTo(1.0).Within(0.000001));
        Assert.That(q1.IsEqual(new Quaternion(0, 0, 0, 1)), Is.True);
        Assert.That(q1.GetMatrix(), Is.EqualTo(mat));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FromVecAngle()
    {
        var q1 = new Quaternion(new Vec(1, 0, 0), Math.PI);
        Vec vec = new Vec();
        double angle = 0;
        q1.GetVectorAndAngle(ref vec, ref angle);
        Assert.That(angle, Is.EqualTo(Math.PI));
        Assert.That(vec, Is.EqualTo(new Vec(1, 0, 0)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EulerAngles()
    {
        var q1 = new Quaternion();
        q1.SetEulerAngles(EulerSequence.EulerAngles, 1.0, 2.0, 3.0);
        double a = 0;
        double b = 0;
        double c = 0;
        q1.GetEulerAngles(EulerSequence.EulerAngles, ref a, ref b, ref c);
        Assert.That(a, Is.EqualTo(1.0).Within(0.0000001));
        Assert.That(b, Is.EqualTo(2.0).Within(0.0000001));
        Assert.That(c, Is.EqualTo(3.0).Within(0.0000001));
    }


    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Reverse()
    {
        var q1 = new Quaternion();
        q1.Set(1, 2, 3, 4);
        var q2 = q1.Reversed();
        Assert.That(q2.X, Is.EqualTo(-1.0).Within(0.000001));
        Assert.That(q2.Y, Is.EqualTo(-2.0).Within(0.000001));
        Assert.That(q2.Z, Is.EqualTo(-3.0).Within(0.000001));
        Assert.That(q2.W, Is.EqualTo(4.0).Within(0.000001));
        q1.Reverse();
        Assert.That(q1.X, Is.EqualTo(-1.0).Within(0.000001));
        Assert.That(q1.Y, Is.EqualTo(-2.0).Within(0.000001));
        Assert.That(q1.Z, Is.EqualTo(-3.0).Within(0.000001));
        Assert.That(q1.W, Is.EqualTo(4.0).Within(0.000001));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Invert()
    {
        var q1 = new Quaternion();
        q1.Set(1, 2, 3, 4);
        var q2 = q1.Inverted();
        Assert.That(q2.X, Is.EqualTo(-0.03333333).Within(0.000001));
        Assert.That(q2.Y, Is.EqualTo(-0.06666666).Within(0.000001));
        Assert.That(q2.Z, Is.EqualTo(-0.1).Within(0.000001));
        Assert.That(q2.W, Is.EqualTo(0.13333333).Within(0.000001));
        q1.Invert();
        Assert.That(q1.X, Is.EqualTo(-0.03333333).Within(0.000001));
        Assert.That(q1.Y, Is.EqualTo(-0.06666666).Within(0.000001));
        Assert.That(q1.Z, Is.EqualTo(-0.1).Within(0.000001));
        Assert.That(q1.W, Is.EqualTo(0.13333333).Within(0.000001));
        Assert.That(q1.SquareNorm(), Is.EqualTo(0.0333333333333333).Within(0.000000000001));
        Assert.That(q1.Norm(), Is.EqualTo(0.182574185835055).Within(0.000000000001));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Scale()
    {
        var q1 = new Quaternion();
        q1.Set(1, 2, 3, 4);
        var q2 = q1.Scaled(2);
        Assert.That(q2.X, Is.EqualTo(2).Within(0.000001));
        Assert.That(q2.Y, Is.EqualTo(4).Within(0.000001));
        Assert.That(q2.Z, Is.EqualTo(6).Within(0.000001));
        Assert.That(q2.W, Is.EqualTo(8).Within(0.000001));
        q1.Scale(2);
        Assert.That(q1.X, Is.EqualTo(2).Within(0.000001));
        Assert.That(q1.Y, Is.EqualTo(4).Within(0.000001));
        Assert.That(q1.Z, Is.EqualTo(6).Within(0.000001));
        Assert.That(q1.W, Is.EqualTo(8).Within(0.000001));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void StabilizeLength()
    {
        var q1 = new Quaternion();
        q1.Set(2,2,0,1);
        q1.StabilizeLength();
        Assert.That(q1.X, Is.EqualTo(0.4).Within(0.000001));
        Assert.That(q1.Y, Is.EqualTo(0.4).Within(0.000001));
        Assert.That(q1.Z, Is.EqualTo(0).Within(0.000001));
        Assert.That(q1.W, Is.EqualTo(0.2).Within(0.000001));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Normalize()
    {
        var q1 = new Quaternion();
        q1.Set(2,2,0,1);
        var q2 = q1.Normalized();
        Assert.That(q2.X, Is.EqualTo(0.66666666).Within(0.000001));
        Assert.That(q2.Y, Is.EqualTo(0.66666666).Within(0.000001));
        Assert.That(q2.Z, Is.EqualTo(0).Within(0.000001));
        Assert.That(q2.W, Is.EqualTo(0.33333333).Within(0.000001));
        q1.Normalize();
        Assert.That(q1.X, Is.EqualTo(0.66666666).Within(0.000001));
        Assert.That(q1.Y, Is.EqualTo(0.66666666).Within(0.000001));
        Assert.That(q1.Z, Is.EqualTo(0).Within(0.000001));
        Assert.That(q1.W, Is.EqualTo(0.33333333).Within(0.000001));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Negate()
    {
        var q1 = new Quaternion();
        q1.Set(2, 2, 0, 1);
        var q2 = q1.Negated();
        Assert.That(q2.X, Is.EqualTo(-2).Within(0.000001));
        Assert.That(q2.Y, Is.EqualTo(-2).Within(0.000001));
        Assert.That(q2.Z, Is.EqualTo(0).Within(0.000001));
        Assert.That(q2.W, Is.EqualTo(-1).Within(0.000001));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Add()
    {
        var q1 = new Quaternion();
        q1.Set(1, 2, 3, 4);
        var q2 = q1.Added(new Quaternion(2,3,4,5));
        Assert.That(q2.X, Is.EqualTo(3).Within(0.000001));
        Assert.That(q2.Y, Is.EqualTo(5).Within(0.000001));
        Assert.That(q2.Z, Is.EqualTo(7).Within(0.000001));
        Assert.That(q2.W, Is.EqualTo(9).Within(0.000001));
        q1.Add(new Quaternion(2,3,4,5));
        Assert.That(q1.X, Is.EqualTo(3).Within(0.000001));
        Assert.That(q1.Y, Is.EqualTo(5).Within(0.000001));
        Assert.That(q1.Z, Is.EqualTo(7).Within(0.000001));
        Assert.That(q1.W, Is.EqualTo(9).Within(0.000001));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Subtract()
    {
        var q1 = new Quaternion();
        q1.Set(1, 2, 3, 4);
        var q2 = q1.Subtracted(new Quaternion(-2, -3, -4, -5));
        Assert.That(q2.X, Is.EqualTo(3).Within(0.000001));
        Assert.That(q2.Y, Is.EqualTo(5).Within(0.000001));
        Assert.That(q2.Z, Is.EqualTo(7).Within(0.000001));
        Assert.That(q2.W, Is.EqualTo(9).Within(0.000001));
        q1.Subtract(new Quaternion(-2, -3, -4, -5));
        Assert.That(q1.X, Is.EqualTo(3).Within(0.000001));
        Assert.That(q1.Y, Is.EqualTo(5).Within(0.000001));
        Assert.That(q1.Z, Is.EqualTo(7).Within(0.000001));
        Assert.That(q1.W, Is.EqualTo(9).Within(0.000001));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MultiplyQuaternion()
    {
        var q1 = new Quaternion();
        q1.Set(1, 2, 3, 4);
        var q2 = q1.Multiplied(new Quaternion(2, 3, 4, 5));
        Assert.That(q2.X, Is.EqualTo(12).Within(0.000001));
        Assert.That(q2.Y, Is.EqualTo(24).Within(0.000001));
        Assert.That(q2.Z, Is.EqualTo(30).Within(0.000001));
        Assert.That(q2.W, Is.EqualTo(0).Within(0.000001));
        q1.Multiply(new Quaternion(2, 3, 4, 5));
        Assert.That(q1.X, Is.EqualTo(12).Within(0.000001));
        Assert.That(q1.Y, Is.EqualTo(24).Within(0.000001));
        Assert.That(q1.Z, Is.EqualTo(30).Within(0.000001));
        Assert.That(q1.W, Is.EqualTo(0).Within(0.000001));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MultiplyVec()
    {
        var q1 = new Quaternion(new Vec(1, 0, 0), Math.PI);
        var v1 = q1.Multiply(new Vec(1, 2, 3));
        Assert.That(v1.X, Is.EqualTo(1).Within(0.000001));
        Assert.That(v1.Y, Is.EqualTo(-2).Within(0.000001));
        Assert.That(v1.Z, Is.EqualTo(-3).Within(0.000001));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Dot()
    {
        var q1 = new Quaternion();
        q1.Set(1, 2, 3, 1);
        Assert.That(q1.Dot(new Quaternion(2, 2, 1, 3)), Is.EqualTo(12));
        Assert.That(q1.GetRotationAngle(), Is.EqualTo(2.6192778317837444).Within(0.00000000000001));
    }

    //--------------------------------------------------------------------------------------------------

}