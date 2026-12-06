using System;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Serialization;

[TestFixture]
public class StandardSerializerTests
{
    [OneTimeSetUp]
    public void SetUp()
    {
        Serializer.RegisterNamespaceAlias("Test", "Macad.Test.Core.Serialization");
        OcctSerializers.Init();
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase("MyString", ExpectedResult = "\"MyString\"")]
    [TestCase("", ExpectedResult = "\"\"")]
    [TestCase(null, ExpectedResult = "?null")]
    public string SerializeString(string value)
    {
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(string));
        Assert.That(serializer, Is.Not.Null);
        Assert.That(serializer.Write(w, value, null), Is.True);
        Assert.That(w.IsValid(), Is.True);
        return w.ToString();
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase("\"MyString\"", ExpectedResult = "MyString")]
    [TestCase("\"\"", ExpectedResult = "")]
    public string DeserializeString(string input)
    {
        var r = new Reader(input);
        var serializer = Serializer.GetSerializer(typeof(string));
        Assert.That(serializer, Is.Not.Null);
        var result = serializer.Read(r, null, null) as string;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False);
        return result;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DeserializeNullString()
    {
        var r = new Reader("?null");
        var serializer = Serializer.GetSerializer(typeof(string));
        Assert.That(serializer, Is.Not.Null);
        var result = serializer.Read(r, null, null) as string;
        Assert.That(r.AnyLeft, Is.False);
        Assert.That(result, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeBool()
    {
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(bool));
        Assert.That(serializer, Is.Not.Null);
        w.BeginList();
        w.BeginListValue();
        Assert.That(serializer.Write(w, true, null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, false, null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, true, null), Is.True);
        w.EndList();
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[True,False,True]"));

        var r = new Reader(w.ToString());
        r.BeginList();
        r.BeginListValue();
        Assert.That((bool)serializer.Read(r, null, null), Is.True);
        r.BeginListValue();
        Assert.That((bool)serializer.Read(r, null, null), Is.False);
        r.BeginListValue();
        Assert.That((bool)serializer.Read(r, null, null), Is.True);
        r.EndList();
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeChar()
    {
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(char));
        Assert.That(serializer, Is.Not.Null);
        w.BeginList();
        w.BeginListValue();
        Assert.That(serializer.Write(w, 'c', null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, '"', null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, '\\', null), Is.True);
        w.EndList();
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[\"c\",\"\\\"\",\"\\\\\"]"));

        var r = new Reader(w.ToString());
        r.BeginList();
        r.BeginListValue();
        Assert.That((char)serializer.Read(r, null, null), Is.EqualTo('c'));
        r.BeginListValue();
        Assert.That((char)serializer.Read(r, null, null), Is.EqualTo('"'));
        r.BeginListValue();
        Assert.That((char)serializer.Read(r, null, null), Is.EqualTo('\\'));
        r.EndList();
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeByte()
    {
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(byte));
        Assert.That(serializer, Is.Not.Null);
        w.BeginList();
        w.BeginListValue();
        Assert.That(serializer.Write(w, byte.MinValue, null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, byte.MaxValue, null), Is.True);
        w.EndList();
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[0,255]"));

        var r = new Reader(w.ToString());
        r.BeginList();
        r.BeginListValue();
        Assert.That((byte)serializer.Read(r, null, null), Is.EqualTo(byte.MinValue));
        r.BeginListValue();
        Assert.That((byte)serializer.Read(r, null, null), Is.EqualTo(byte.MaxValue));
        r.EndList();
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeInt16()
    {
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(Int16));
        Assert.That(serializer, Is.Not.Null);
        w.BeginList();
        w.BeginListValue();
        Assert.That(serializer.Write(w, 100, null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, -100, null), Is.True);
        w.EndList();
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[100,-100]"));

        var r = new Reader(w.ToString());
        r.BeginList();
        r.BeginListValue();
        Assert.That((Int16)serializer.Read(r, null, null), Is.EqualTo(100));
        r.BeginListValue();
        Assert.That((Int16)serializer.Read(r, null, null), Is.EqualTo(-100));
        r.EndList();
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeUInt16()
    {
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(UInt16));
        Assert.That(serializer, Is.Not.Null);
        w.BeginList();
        w.BeginListValue();
        Assert.That(serializer.Write(w, 100, null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, 255, null), Is.True);
        w.EndList();
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[100,255]"));

        var r = new Reader(w.ToString());
        r.BeginList();
        r.BeginListValue();
        Assert.That((UInt16)serializer.Read(r, null, null), Is.EqualTo(100));
        r.BeginListValue();
        Assert.That((UInt16)serializer.Read(r, null, null), Is.EqualTo(255));
        r.EndList();
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeInt32()
    {
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(Int32));
        Assert.That(serializer, Is.Not.Null);
        w.BeginList();
        w.BeginListValue();
        Assert.That(serializer.Write(w, Int32.MinValue, null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, Int32.MaxValue, null), Is.True);
        w.EndList();
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[-2147483648,2147483647]"));

        var r = new Reader(w.ToString());
        r.BeginList();
        r.BeginListValue();
        Assert.That((Int32)serializer.Read(r, null, null), Is.EqualTo(Int32.MinValue));
        r.BeginListValue();
        Assert.That((Int32)serializer.Read(r, null, null), Is.EqualTo(Int32.MaxValue));
        r.EndList();
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeUInt32()
    {
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(UInt32));
        Assert.That(serializer, Is.Not.Null);
        w.BeginList();
        w.BeginListValue();
        Assert.That(serializer.Write(w, UInt32.MinValue, null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, UInt32.MaxValue, null), Is.True);
        w.EndList();
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[0,4294967295]"));

        var r = new Reader(w.ToString());
        r.BeginList();
        r.BeginListValue();
        Assert.That((UInt32)serializer.Read(r, null, null), Is.EqualTo(UInt32.MinValue));
        r.BeginListValue();
        Assert.That((UInt32)serializer.Read(r, null, null), Is.EqualTo(UInt32.MaxValue));
        r.EndList();
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeInt64()
    {
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(Int64));
        Assert.That(serializer, Is.Not.Null);
        w.BeginList();
        w.BeginListValue();
        Assert.That(serializer.Write(w, Int64.MinValue, null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, Int64.MaxValue, null), Is.True);
        w.EndList();
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[-9223372036854775808,9223372036854775807]"));

        var r = new Reader(w.ToString());
        r.BeginList();
        r.BeginListValue();
        Assert.That((Int64)serializer.Read(r, null, null), Is.EqualTo(Int64.MinValue));
        r.BeginListValue();
        Assert.That((Int64)serializer.Read(r, null, null), Is.EqualTo(Int64.MaxValue));
        r.EndList();
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeUInt64()
    {
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(UInt64));
        Assert.That(serializer, Is.Not.Null);
        w.BeginList();
        w.BeginListValue();
        Assert.That(serializer.Write(w, UInt64.MinValue, null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, UInt64.MaxValue, null), Is.True);
        w.EndList();
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[0,18446744073709551615]"));

        var r = new Reader(w.ToString());
        r.BeginList();
        r.BeginListValue();
        Assert.That((UInt64)serializer.Read(r, null, null), Is.EqualTo(UInt64.MinValue));
        r.BeginListValue();
        Assert.That((UInt64)serializer.Read(r, null, null), Is.EqualTo(UInt64.MaxValue));
        r.EndList();
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeGuid()
    {
        var guid = new Guid("8ee3f021a8eb41bfb4874bce2570ff5e");
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(Guid));
        Assert.That(serializer, Is.Not.Null);
        Assert.That(serializer.Write(w, guid, null), Is.True);
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("8ee3f021a8eb41bfb4874bce2570ff5e"));

        var r = new Reader(w.ToString());
        Assert.That((Guid)serializer.Read(r, null, null), Is.EqualTo(guid));
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeGuidEmpty()
    {
        var guid = new Guid();
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(Guid));
        Assert.That(serializer, Is.Not.Null);
        Assert.That(serializer.Write(w, guid, null), Is.True);
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("?null"));

        var r = new Reader(w.ToString());
        Assert.That((Guid)serializer.Read(r, null, null), Is.EqualTo(guid));
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeFloat()
    {
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(float));
        Assert.That(serializer, Is.Not.Null);
        w.BeginList();
        w.BeginListValue();
        Assert.That(serializer.Write(w, 0.0f, null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, (float)Math.PI, null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, float.MinValue, null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, float.MaxValue, null), Is.True);
        w.EndList();
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[0,3.1415927,-3.4028235E+38,3.4028235E+38]"));

        var r = new Reader(w.ToString());
        r.BeginList();
        r.BeginListValue();
        Assert.That((float)serializer.Read(r, null, null), Is.EqualTo(0.0f));
        r.BeginListValue();
        Assert.That((float)serializer.Read(r, null, null), Is.EqualTo((float)Math.PI));
        r.BeginListValue();
        Assert.That((float)serializer.Read(r, null, null), Is.EqualTo(float.MinValue));
        r.BeginListValue();
        Assert.That((float)serializer.Read(r, null, null), Is.EqualTo(float.MaxValue));
        r.EndList();
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeDouble()
    {
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(double));
        Assert.That(serializer, Is.Not.Null);
        w.BeginList();
        w.BeginListValue();
        Assert.That(serializer.Write(w, 0.0, null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, Math.PI, null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, double.MinValue, null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, double.MaxValue, null), Is.True);
        w.EndList();
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[0,3.141592653589793,-1.7976931348623157E+308,1.7976931348623157E+308]"));

        var r = new Reader(w.ToString());
        r.BeginList();
        r.BeginListValue();
        Assert.That((double)serializer.Read(r, null, null), Is.EqualTo(0.0));
        r.BeginListValue();
        Assert.That((double)serializer.Read(r, null, null), Is.EqualTo(Math.PI));
        r.BeginListValue();
        Assert.That((double)serializer.Read(r, null, null), Is.EqualTo(double.MinValue));
        r.BeginListValue();
        Assert.That((double)serializer.Read(r, null, null), Is.EqualTo(double.MaxValue));
        r.EndList();
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeByteArray()
    {
        var b1 = new byte[] {0x01, 0x02, 0x03, 0xff, 0x13};
        var b2 = new byte[] { 0xf1, 0xf2, 0xf3, 0x13, 0x45, 0x24, 0xe1, 0xe2, 0x3, 0x13, 0x45, 0x24 };
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(byte[]));
        Assert.That(serializer, Is.Not.Null);
        w.BeginList();
        w.BeginListValue();
        Assert.That(serializer.Write(w, b1, null), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, b2, null), Is.True);
        w.EndList();
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[AQID/xM=,8fLzE0Uk4eIDE0Uk]"));

        var r = new Reader(w.ToString());
        r.BeginList();
        r.BeginListValue();
        Assert.That((byte[])serializer.Read(r, null, null), Is.EqualTo(b1));
        r.BeginListValue();
        Assert.That((byte[])serializer.Read(r, null, null), Is.EqualTo(b2));
        r.BeginListValue();
        r.EndList();
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeNullable()
    {
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(NullableClass));
        Assert.That(serializer, Is.Not.Null);
        serializer.Write(w, new NullableClass(true), null);
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.NullableClass{V1:?null,V2:1,V3:?null,V4:[1,2,3]}"));

        var r = new Reader(w.ToString());
        var res = serializer.Read(r, null, null) as NullableClass;
        Assert.That(res, Is.Not.Null);
        Assert.That(res.V1, Is.Null);
        Assert.That(res.V2, Is.EqualTo(1.0));
        Assert.That(res.V3, Is.Null);
        Assert.That(res.V4, Is.EqualTo(new Pnt(1,2,3)));
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeDateTime()
    {
        var dt = new DateTime(2020, 06, 07, 01, 37, 25, DateTimeKind.Utc);
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(DateTime));
        Assert.That(serializer, Is.Not.Null);
        Assert.That(serializer.Write(w, dt, null), Is.True);
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo(@"2020-06-07T01\:37\:25.0000000Z"));

        var r = new Reader(w.ToString());
        var readDt = serializer.Read(r, null, null);
        Assert.That(readDt, Is.Not.Null);
        Assert.That((DateTime)readDt, Is.EqualTo(dt));
        Assert.That(r.AnyLeft, Is.False);
    }
}