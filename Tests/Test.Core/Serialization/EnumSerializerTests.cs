using Macad.Common.Serialization;
using NUnit.Framework;

namespace Macad.Test.Core.Serialization;

[TestFixture]
public class ClassEnumTests
{
    [OneTimeSetUp]
    public void SetUp()
    {
        Serializer.RegisterNamespaceAlias("Test", "Macad.Test.Unit.Serialization");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Simple()
    {
        var w = new Writer();
        var cs = new EnumSerializer(typeof(SimpleEnum));
        w.BeginList();
        w.BeginListValue();
        Assert.That(cs.Write(w, SimpleEnum.Third, null), Is.True);
        w.BeginListValue();
        Assert.That(cs.Write(w, SimpleEnum.Fifth, null), Is.True);
        w.EndList();
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[Third,Fifth]"));

        var r = new Reader(w.ToString());
        r.BeginList();
        r.BeginListValue();
        Assert.That((SimpleEnum)cs.Read(r, null, null), Is.EqualTo(SimpleEnum.Third));
        r.BeginListValue();
        Assert.That((SimpleEnum)cs.Read(r, null, null), Is.EqualTo(SimpleEnum.Fifth));
        r.EndList();
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Flags()
    {
        var w = new Writer();
        var cs = new EnumSerializer(typeof(FlagsEnum));
        w.BeginList();
        w.BeginListValue();
        Assert.That(cs.Write(w, FlagsEnum.One | FlagsEnum.Seven, null), Is.True);
        w.BeginListValue();
        Assert.That(cs.Write(w, FlagsEnum.Four, null), Is.True);
        w.BeginListValue();
        Assert.That(cs.Write(w, (FlagsEnum)0, null), Is.True);
        w.EndList();
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[One|Seven,Four,0]"));

        var r = new Reader(w.ToString());
        r.BeginList();
        r.BeginListValue();
        Assert.That((FlagsEnum)cs.Read(r, null, null), Is.EqualTo(FlagsEnum.One | FlagsEnum.Seven));
        r.BeginListValue();
        Assert.That((FlagsEnum)cs.Read(r, null, null), Is.EqualTo(FlagsEnum.Four));
        r.BeginListValue();
        Assert.That((FlagsEnum)cs.Read(r, null, null), Is.EqualTo((FlagsEnum)0));
        r.EndList();
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
    }

}