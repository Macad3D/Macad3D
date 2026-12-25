using System;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Wrapper.ValueTypes3D;

[TestFixture]
public class XYZTests
{
    [Test]
    public void IsEqual()
    {
        var p1 = new XYZ(1, 2, 3);
        var p2 = new XYZ(4, 5, 6);
        Assert.That(p1.IsEqual(p2, 3), Is.True);
        Assert.That(p1.IsEqual(p2, 2.99), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Modulus()
    {
        var p1 = new XYZ(1, 2, 3);
        Assert.That(p1.SquareModulus(), Is.EqualTo(14));
        Assert.That(p1.Modulus(), Is.EqualTo(Math.Sqrt(14)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Add()
    {
        var p1 = new XYZ(1, 2, 3);
        Assert.That(p1.Added(new XYZ(1, 2, 3)), Is.EqualTo(new XYZ(2, 4, 6)));
        Assert.That(p1 + new XYZ(1, 2, 3), Is.EqualTo(new XYZ(2, 4, 6)));
        p1.Add(new XYZ(1, 2, 3));
        Assert.That(p1, Is.EqualTo(new XYZ(2, 4, 6)));
        p1 += new XYZ(1, 2, 3);
        Assert.That(p1, Is.EqualTo(new XYZ(3, 6, 9)));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Cross()
    {
        var p1 = new XYZ(1, 2, 3);
        Assert.That(p1.Crossed(new XYZ(3, 2, 1)), Is.EqualTo(new XYZ(-4, 8, -4)));
        p1.Cross(new XYZ(3, 2, 1));
        Assert.That(p1, Is.EqualTo(new XYZ(-4, 8, -4)));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CrossMagnitude()
    {
        var p1 = new XYZ(1, 2, 3);
        Assert.That(p1.CrossMagnitude(new XYZ(3, 2, 1)), Is.EqualTo(Math.Sqrt(96)));
        Assert.That(p1.CrossSquareMagnitude(new XYZ(3, 2, 1)), Is.EqualTo(96));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CrossCross()
    {
        var p1 = new XYZ(1, 2, 3);
        Assert.That(p1.CrossCrossed(new XYZ(1, 2, 3), new XYZ(4, 5, 6)), Is.EqualTo(new XYZ(-24, -6, 12)));
        p1.CrossCross(new XYZ(1, 2, 3), new XYZ(4, 5, 6));
        Assert.That(p1, Is.EqualTo(new XYZ(-24, -6, 12)));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DivideScalar()
    {
        var p1 = new XYZ(1, 2, 3);
        Assert.That(p1.Divided(2), Is.EqualTo(new XYZ(0.5, 1, 1.5)));
        p1.Divide(2);
        Assert.That(p1, Is.EqualTo(new XYZ(0.5, 1, 1.5)));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Dot()
    {
        var p1 = new XYZ(1, 2, 3);
        Assert.That(p1.Dot(new XYZ(1, 2, 3)), Is.EqualTo(14));
        Assert.That(p1.DotCross(new XYZ(4, 5, 6), new XYZ(4, 5, 6)), Is.EqualTo(0));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MultiplyScalar()
    {
        var p1 = new XYZ(1, 2, 3);
        Assert.That(p1.Multiplied(2), Is.EqualTo(new XYZ(2, 4, 6)));
        Assert.That(p1 * 2, Is.EqualTo(new XYZ(2, 4, 6)));
        p1.Multiply(2);
        Assert.That(p1, Is.EqualTo(new XYZ(2, 4, 6)));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MultiplyXYZ()
    {
        var p1 = new XYZ(1, 2, 3);
        Assert.That(p1.Multiplied(new XYZ(1, 2, 3)), Is.EqualTo(new XYZ(1, 4, 9)));
        Assert.That(p1 * new XYZ(1, 2, 3), Is.EqualTo(new XYZ(1, 4, 9)));
        p1.Multiply(new XYZ(1, 2, 3));
        Assert.That(p1, Is.EqualTo(new XYZ(1, 4, 9)));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MultiplyMat()
    {
        var m1 = new Mat();
        m1.SetRotation(Dir.DZ.Coord, Math.PI / 2);
        var p1 = new XYZ(4, 5, 6);
        var p3 = p1.Multiplied(m1);
        Assert.That(p3.X, Is.EqualTo(-5.0).Within(0.0000001));
        Assert.That(p3.Y, Is.EqualTo(4.0).Within(0.0000001));
        Assert.That(p3.Z, Is.EqualTo(6.0).Within(0.0000001));
        p3 = p1 * m1;
        Assert.That(p3.X, Is.EqualTo(-5.0).Within(0.0000001));
        Assert.That(p3.Y, Is.EqualTo(4.0).Within(0.0000001));
        Assert.That(p3.Z, Is.EqualTo(6.0).Within(0.0000001));
        p1.Multiply(m1);
        Assert.That(p1.X, Is.EqualTo(-5.0).Within(0.0000001));
        Assert.That(p1.Y, Is.EqualTo(4.0).Within(0.0000001));
        Assert.That(p1.Z, Is.EqualTo(6.0).Within(0.0000001));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Normalize()
    {
        var p1 = new XYZ(1, 2, 3);
        Assert.That(p1.Normalized().IsEqual(new XYZ(0.26726, 0.53452, 0.80178), 0.00001), Is.True);
        p1.Normalize();
        Assert.That(p1.IsEqual(new XYZ(0.26726, 0.53452, 0.80178), 0.00001), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Reverse()
    {
        var p1 = new XYZ(1, 2, 3);
        Assert.That(p1.Reversed(), Is.EqualTo(new XYZ(-1, -2, -3)));
        p1.Reverse();
        Assert.That(p1, Is.EqualTo(new XYZ(-1, -2, -3)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Subtract()
    {
        var p1 = new XYZ(1, 2, 3);
        Assert.That(p1.Subtracted(new XYZ(3, 2, 1)), Is.EqualTo(new XYZ(-2, 0, 2)));
        Assert.That(p1 - new XYZ(3, 2, 1), Is.EqualTo(new XYZ(-2, 0, 2)));
        p1.Subtract(new XYZ(3, 2, 1));
        Assert.That(p1, Is.EqualTo(new XYZ(-2, 0, 2)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SetLinearForm()
    {
        XYZ p2 = new XYZ();
        p2.SetLinearForm(new XYZ(1, 2, 3), new XYZ(4, 5, 6));
        Assert.That(p2, Is.EqualTo(new XYZ(5, 7, 9)));
        p2.SetLinearForm(2, new XYZ(1, 2, 3), new XYZ(4, 5, 6));
        Assert.That(p2, Is.EqualTo(new XYZ(6, 9, 12)));
        p2.SetLinearForm(2, new XYZ(1, 2, 3), 3, new XYZ(4, 5, 6));
        Assert.That(p2, Is.EqualTo(new XYZ(14, 19, 24)));
        p2.SetLinearForm(2, new XYZ(1, 2, 3), 3, new XYZ(4, 5, 6), new XYZ(7, 8, 9));
        Assert.That(p2, Is.EqualTo(new XYZ(21, 27, 33)));
        p2.SetLinearForm(2, new XYZ(1, 2, 3), 3, new XYZ(4, 5, 6), 4, new XYZ(7, 8, 9));
        Assert.That(p2, Is.EqualTo(new XYZ(42, 51, 60)));
        p2.SetLinearForm(2, new XYZ(1, 2, 3), 3, new XYZ(4, 5, 6), 4, new XYZ(7, 8, 9), new XYZ(10, 11, 12));
        Assert.That(p2, Is.EqualTo(new XYZ(52, 62, 72)));
        //TestContext.Out.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0},{1},{2}", gp2.x, gp2.y, gp2.z));            
    }

    //--------------------------------------------------------------------------------------------------
}