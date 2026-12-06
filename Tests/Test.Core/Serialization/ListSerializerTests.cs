using System;
using Macad.Common.Serialization;
using NUnit.Framework;

namespace Macad.Test.Core.Serialization;

[TestFixture]
public class ListSerializerTests
{
    [OneTimeSetUp]
    public void SetUp()
    {
        Serializer.RegisterNamespaceAlias("Test", "Macad.Test.Core.Serialization");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NonGenericList()
    {
        var value = new ArrayListClass();
        var w = new Writer();
        Assert.Catch<Exception>(() => new ClassSerializer(typeof(ArrayListClass)));
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ListIsNull()
    {
        var value = new IntListClass();
        var w = new Writer();
        var cs = new ClassSerializer(typeof(IntListClass));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.IntListClass{List1:?null}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as IntListClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EmptyList()
    {
        var value = new IntListClass(false);
        var w = new Writer();
        var cs = new ClassSerializer(typeof(IntListClass));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.IntListClass{List1:[]}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as IntListClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FilledList()
    {
        var value = new IntListClass(true);
        var w = new Writer();
        var cs = new ClassSerializer(typeof(IntListClass));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.IntListClass{List1:[11,42,65]}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as IntListClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ListAlreadyInstantiated()
    {
        var value = new IntListClassInitialized(true);
        var w = new Writer();
        var cs = new ClassSerializer(typeof(IntListClassInitialized));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.IntListClassInitialized{List1:[11,42,65]}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as IntListClassInitialized;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ListReferenced()
    {
        var value = new IntListClassReferenced(true);
        var w = new Writer();
        var cs = new ClassSerializer(typeof(IntListClassReferenced));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.IntListClassReferenced{List1:[11,42,65],List2:[11,42,65]}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as IntListClassReferenced;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.False, "Read back value is not the same.");
    }
    
    //--------------------------------------------------------------------------------------------------

}