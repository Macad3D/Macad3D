using Macad.Common;
using NUnit.Framework;

namespace Macad.Test.Core.Common;

[TestFixture]
public class MathsTests
{
    [Test]
    public void NormalizeAngleDegrees()
    {
        Assert.That(Maths.NormalizeAngleDegree(0), Is.EqualTo(0));
        Assert.That(Maths.NormalizeAngleDegree(100), Is.EqualTo(100));
        Assert.That(Maths.NormalizeAngleDegree(270), Is.EqualTo(270));
        Assert.That(Maths.NormalizeAngleDegree(360), Is.EqualTo(0));
        Assert.That(Maths.NormalizeAngleDegree(361), Is.EqualTo(1));
        Assert.That(Maths.NormalizeAngleDegree(3601), Is.EqualTo(1));
        Assert.That(Maths.NormalizeAngleDegree(-180), Is.EqualTo(180));
        Assert.That(Maths.NormalizeAngleDegree(-360), Is.EqualTo(0));
        Assert.That(Maths.NormalizeAngleDegree(-3700), Is.EqualTo(260));
    }
}