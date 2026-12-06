using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Wrapper;

[TestFixture]
public class ValueTypeTests
{
    [Test]
    public void BaseFunctionality()
    {
        // Verify value type
        var p1 = new Pnt(1, 2, 3);
        var p2 = p1;
        p1.X = 4;
        Assert.That(p2, Is.Not.EqualTo(p1));

        // Test general function
        Assert.That(p1.Distance(p2), Is.EqualTo(3));

        // Test bridge to native
        Assert.That(p1.Mirrored(p2), Is.EqualTo(new Pnt(-2, 2, 3)));

        // Test bridge to native as reference

        // Test operator overloading
        Assert.That(p1 + p2, Is.EqualTo(p1.Translated(p2.ToVec())));
    }

    //--------------------------------------------------------------------------------------------------

}