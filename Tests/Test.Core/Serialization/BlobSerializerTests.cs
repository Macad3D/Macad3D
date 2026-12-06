using System.Collections.Generic;
using Macad.Common.Serialization;
using NUnit.Framework;

namespace Macad.Test.Core.Serialization;

[TestFixture]
public class BlobSerializerTests
{
    [OneTimeSetUp]
    public void SetUp()
    {
        Serializer.RegisterNamespaceAlias("Test", "Macad.Test.Unit.Serialization");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeByteArray()
    {
        var archive = new TestBlobArchive();
        var context = new SerializationContext()
        {
            BlobArchive = archive
        };

        var b1 = new byte[] {0x01, 0x02, 0x03, 0xff, 0x13};
        var b2 = new byte[] {0xf1, 0xf2, 0xf3, 0x13, 0x45, 0x24, 0xe1, 0xe2, 0x3, 0x13, 0x45, 0x24};
        var w = new Writer();
        var serializer = Serializer.GetSerializer(typeof(byte[]));
        Assert.That(serializer, Is.Not.Null);
        w.BeginList();
        w.BeginListValue();
        Assert.That(serializer.Write(w, b1, context), Is.True);
        w.BeginListValue();
        Assert.That(serializer.Write(w, b2, context), Is.True);
        w.EndList();
        Assert.That(w.IsValid(), Is.True);

        Assert.That(w.ToString(), Is.EqualTo("[blob_42,blob_43]"));
        Assert.That(archive.SavedBytes[0], Is.EqualTo(b1));
        Assert.That(archive.SavedBytes[1], Is.EqualTo(b2));

        var r = new Reader(w.ToString());
        r.BeginList();
        r.BeginListValue();
        Assert.That((byte[]) serializer.Read(r, null, context), Is.EqualTo(b1));
        r.BeginListValue();
        Assert.That((byte[]) serializer.Read(r, null, context), Is.EqualTo(b2));
        r.BeginListValue();
        r.EndList();
        Assert.That(r.AnyLeft, Is.False);
    }
}

//--------------------------------------------------------------------------------------------------

public class TestBlobArchive : IBlobArchive
{
    public List<byte[]> SavedBytes = new List<byte[]>();

    public int WriteBlob(byte[] data)
    {
        SavedBytes.Add(data);
        return 41 + SavedBytes.Count;
    }

    public byte[] ReadBlob(int reference)
    {
        return SavedBytes[reference - 42];
    }
}