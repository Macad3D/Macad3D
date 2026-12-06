using Macad.Common.Serialization;
using NUnit.Framework;

namespace Macad.Test.Core.Serialization;

[TestFixture]
public class DictionarySerializerTests
{
    [OneTimeSetUp]
    public void SetUp()
    {
        Serializer.RegisterNamespaceAlias("Test", "Macad.Test.Core.Serialization");
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DictIsNull()
    {
        var value = new DictionaryClass();
        var w = new Writer();
        var cs = new ClassSerializer(typeof(DictionaryClass));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.DictionaryClass{Dict1:?null}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as DictionaryClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EmptyDict()
    {
        var value = new DictionaryClass(false);
        var w = new Writer();
        var cs = new ClassSerializer(typeof(DictionaryClass));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.DictionaryClass{Dict1:{}}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as DictionaryClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FilledDict()
    {
        var value = new DictionaryClass(true);
        var w = new Writer();
        var cs = new ClassSerializer(typeof(DictionaryClass));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.DictionaryClass{Dict1:{\"11\":11,\"42\":42,\"65\":65}}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as DictionaryClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DictAlreadyInstantiated()
    {
        var value = new DictionaryClassInitialized(true);
        var w = new Writer();
        var cs = new ClassSerializer(typeof(DictionaryClassInitialized));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.DictionaryClassInitialized{Dict1:{\"11\":11,\"42\":42,\"65\":65}}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as DictionaryClassInitialized;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DictReferenced()
    {
        var value = new DictionaryClassReferenced(true);
        var w = new Writer();
        var cs = new ClassSerializer(typeof(DictionaryClassReferenced));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.DictionaryClassReferenced{Dict1:{\"11\":11,\"42\":42,\"65\":65},Dict2:{\"11\":11,\"42\":42,\"65\":65}}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as DictionaryClassReferenced;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.False, "Read back value is not the same.");
    }
    
    //--------------------------------------------------------------------------------------------------

}