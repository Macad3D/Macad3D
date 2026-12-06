using Macad.Common.Serialization;
using NUnit.Framework;

namespace Macad.Test.Core.Serialization;

[TestFixture]
public class InterfaceSerializerTests
{
    [OneTimeSetUp]
    public void SetUp()
    {
        Serializer.RegisterNamespaceAlias("Test", "Macad.Test.Core.Serialization");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TwoDerivedClasses()
    {
        var value = new InterfaceClass3(10.0);
        var w = new Writer();
        var cs = new ClassSerializer(typeof(InterfaceClass3));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.InterfaceClass3{C1:!Test.InterfaceClass1{Value1:10},C2:!Test.InterfaceClass2{Value2:20}}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as InterfaceClass3;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(result.C1, Is.Not.Null);
        Assert.That(result.C1, Is.InstanceOf<InterfaceClass1>());
        Assert.That(result.C2, Is.Not.Null);
        Assert.That(result.C2, Is.InstanceOf<InterfaceClass2>());
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TwoDerivedStructs()
    {
        var value = new InterfaceStruct3(10.0);
        var w = new Writer();
        var cs = new ClassSerializer(typeof(InterfaceStruct3));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.InterfaceStruct3{C1:!Test.InterfaceStruct1{Value1:10},C2:!Test.InterfaceStruct2{Value2:20}}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as InterfaceStruct3?;
        Assert.That(result.HasValue, Is.True);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(result.Value.C1, Is.Not.Null);
        Assert.That(result.Value.C1, Is.InstanceOf<InterfaceStruct1>());
        Assert.That(result.Value.C2, Is.Not.Null);
        Assert.That(result.Value.C2, Is.InstanceOf<InterfaceStruct2>());
        Assert.That(value.IsSame(result.Value), Is.True, "Read back value is not the same.");
    }

}