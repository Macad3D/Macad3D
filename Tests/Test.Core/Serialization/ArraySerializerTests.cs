using System;
using Macad.Common.Serialization;
using NUnit.Framework;

namespace Macad.Test.Core.Serialization;

[TestFixture]
public class ArraySerializerTests
{
    [OneTimeSetUp]
    public void SetUp()
    {
        Serializer.RegisterNamespaceAlias("Test", "Macad.Test.Core.Serialization");
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ArrayList()
    {
        var value = new ArrayListClass();
        var w = new Writer();
        Assert.Catch<Exception>(() => new ClassSerializer(typeof(ArrayListClass)));
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ArrayIsNull()
    {
        var value = new ArrayClass();
        var w = new Writer();
        var cs = new ClassSerializer(typeof(ArrayClass));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.ArrayClass{Array1:?null}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as ArrayClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EmptyArray()
    {
        var value = new ArrayClass(false);
        var w = new Writer();
        var cs = new ClassSerializer(typeof(ArrayClass));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.ArrayClass{Array1:[]}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as ArrayClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FilledArray()
    {
        var value = new ArrayClass(true);
        var w = new Writer();
        var cs = new ClassSerializer(typeof(ArrayClass));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.ArrayClass{Array1:[11,42,65]}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as ArrayClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ArrayAlreadyInstantiated()
    {
        var value = new ArrayClassInitialized(true);
        var w = new Writer();
        var cs = new ClassSerializer(typeof(ArrayClassInitialized));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.ArrayClassInitialized{Array1:[11,42,65]}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as ArrayClassInitialized;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ArrayReferenced()
    {
        var value = new ArrayClassReferenced(true);
        var w = new Writer();
        var cs = new ClassSerializer(typeof(ArrayClassReferenced));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.ArrayClassReferenced{Array1:[11,42,65],Array2:[11,42,65]}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as ArrayClassReferenced;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.False); // Reference has been lost
    }
    
    //--------------------------------------------------------------------------------------------------

}