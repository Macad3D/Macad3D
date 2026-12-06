using Macad.Common.Serialization;
using Macad.Core;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Serialization;

[TestFixture]
public class OcctSerializerTests
{
    [OneTimeSetUp]
    public void SetUp()
    {
        Serializer.RegisterNamespaceAlias("Test", "Macad.Test.Core.Serialization");
        OcctSerializers.Init();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Serialize_Pnt()
    {
        var originalValue = new Pnt(1.5, 42.3, 11);
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(Pnt));
        Assert.That(serializer, Is.Not.Null);
        serializer.Write(w, originalValue, null);
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[1.5,42.3,11]"));

        var r = new Reader(w.ToString());
        var targetValue = serializer.Read(r, null, null) as Pnt?;
        Assert.That(r.AnyLeft, Is.False);
        Assert.That(targetValue.HasValue, Is.True);
        Assert.That(targetValue.Value, Is.EqualTo(originalValue));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Serialize_Pnt2d()
    {
        var originalValue = new Pnt2d(1.5, 42.3);
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(Pnt2d));
        Assert.That(serializer, Is.Not.Null);
        serializer.Write(w, originalValue, null);
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[1.5,42.3]"));

        var r = new Reader(w.ToString());
        var targetValue = serializer.Read(r, null, null) as Pnt2d?;
        Assert.That(r.AnyLeft, Is.False);
        Assert.That(targetValue.HasValue, Is.True);
        Assert.That(targetValue.Value, Is.EqualTo(originalValue));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Serialize_Vec()
    {
        var originalValue = new Vec(1.5, 42.3, 11);
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(Vec));
        Assert.That(serializer, Is.Not.Null);
        serializer.Write(w, originalValue, null);
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[1.5,42.3,11]"));

        var r = new Reader(w.ToString());
        var targetValue = serializer.Read(r, null, null) as Vec?;
        Assert.That(r.AnyLeft, Is.False);
        Assert.That(targetValue.HasValue, Is.True);
        Assert.That(targetValue.Value, Is.EqualTo(originalValue));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Serialize_Dir()
    {
        var originalValue = new Dir(1, 0, 0);
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(Dir));
        Assert.That(serializer, Is.Not.Null);
        serializer.Write(w, originalValue, null);
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[1,0,0]"));

        var r = new Reader(w.ToString());
        var targetValue = serializer.Read(r, null, null) as Dir?;
        Assert.That(r.AnyLeft, Is.False);
        Assert.That(targetValue.HasValue, Is.True);
        Assert.That(targetValue.Value, Is.EqualTo(originalValue));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Serialize_Quaternion()
    {
        var originalValue = new Quaternion(1.5, 42.3, 11, 1);
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(Quaternion));
        Assert.That(serializer, Is.Not.Null);
        serializer.Write(w, originalValue, null);
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[1.5,42.3,11,1]"));

        var r = new Reader(w.ToString());
        var targetValue = serializer.Read(r, null, null) as Quaternion?;
        Assert.That(r.AnyLeft, Is.False);
        Assert.That(targetValue.HasValue, Is.True);
        Assert.That(targetValue.Value, Is.EqualTo(originalValue));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Serialize_Ax1()
    {
        var originalValue = new Ax1(new Pnt(1.5, 42.3, 11), new Dir(0.911322376865767, 0.39056673294247157, 0.13018891098082386));
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(Ax1));
        Assert.That(serializer, Is.Not.Null);
        serializer.Write(w, originalValue, null);
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[1.5,42.3,11,0.9113223768657671,0.39056673294247163,0.13018891098082389]"));

        var r = new Reader(w.ToString());
        var targetValue = serializer.Read(r, null, null) as Ax1?;
        Assert.That(r.AnyLeft, Is.False);
        Assert.That(targetValue.HasValue, Is.True);
        Assert.That(targetValue.Value, Is.EqualTo(originalValue));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Serialize_Pln()
    {
        var originalValue = new Pln(new Pnt(1.5, 42.3, 11), new Dir(1, 0, -1));
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(Pln));
        Assert.That(serializer, Is.Not.Null);
        serializer.Write(w, originalValue, null);
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[1.5,42.3,11,0,0.9238795325112867,0,0.3826834323650898]"));

        var r = new Reader(w.ToString());
        var targetValue = serializer.Read(r, null, null) as Pln?;
        Assert.That(r.AnyLeft, Is.False);
        Assert.That(targetValue.HasValue, Is.True);
        Assert.That(originalValue.Distance(targetValue.Value), Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Serialize_BndBox()
    {
        var originalValue = new Bnd_Box(new(1.5, 42.3, 11), new(2.5, 43.3, 12));
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(Bnd_Box));
        Assert.That(serializer, Is.Not.Null);
        serializer.Write(w, originalValue, null);
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[1.5,42.3,11,2.5,43.3,12]"));

        var r = new Reader(w.ToString());
        var targetValue = serializer.Read(r, null, null) as Bnd_Box;
        Assert.That(r.AnyLeft, Is.False);
        Assert.That(originalValue.Distance(targetValue), Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------

}