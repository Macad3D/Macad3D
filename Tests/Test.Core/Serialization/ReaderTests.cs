using Macad.Common.Serialization;
using NUnit.Framework;

namespace Macad.Test.Core.Serialization;

[TestFixture]
public class ReaderTests
{
    [Test]
    public void PeekAndReadChar()
    {
        var r = new Reader("abcd");

        Assert.That(r.PeekChar(), Is.EqualTo('a'));
        Assert.That(r.ReadChar(), Is.EqualTo('a'));
        Assert.That(r.ReadChar(), Is.EqualTo('b'));
        Assert.That(r.ReadChar(), Is.EqualTo('c'));
        Assert.That(r.PeekChar(), Is.EqualTo('d'));
        Assert.That(r.AnyLeft, Is.True);
        Assert.That(r.ReadChar(), Is.EqualTo('d'));
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(@"MyString", ExpectedResult = @"MyString")]
    [TestCase(@"My\\String", ExpectedResult = @"My\String")]
    [TestCase(@"My\""String", ExpectedResult = @"My""String")]
    [TestCase(@"My\'String", ExpectedResult = @"My'String")]
    [TestCase(@"My\{String", ExpectedResult = @"My{String")]
    [TestCase(@"My\}String", ExpectedResult = @"My}String")]
    [TestCase(@"My\:String", ExpectedResult = @"My:String")]
    [TestCase(@"My\,String", ExpectedResult = @"My,String")]
    public string ReadString(string input)
    {
        var r = new Reader(input);
        var s = r.ReadValueString();
        if(s != null)
            Assert.That(r.AnyLeft, Is.False);
        return s;
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(@"MyString", ExpectedResult = null)]
    [TestCase(@"""MyString""", ExpectedResult = @"MyString")]
    [TestCase(@"""My\\String""", ExpectedResult = @"My\String")]
    [TestCase(@"""My\""String""", ExpectedResult = @"My""String")]
    public string ReadQuotedString(string input)
    {
        var r = new Reader(input);
        var s = r.ReadQuotedString();
        if(s != null)
            Assert.That(r.AnyLeft, Is.False);
        return s;
    }

    //--------------------------------------------------------------------------------------------------

    #region Map

    [Test]
    public void ReadEmptyMap()
    {
        var r = new Reader("{}");
        Assert.That(r.BeginMap(), Is.True);
        Assert.That(r.BeginMapKey(), Is.False);
        Assert.That(r.EndMap(), Is.True);
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReadMapOneItem()
    {
        var r = new Reader("{Key1:Value1}");
        Assert.That(r.BeginMap(), Is.True);
        Assert.That(r.BeginMapKey(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Key1"));
        Assert.That(r.BeginMapValue(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Value1"));
        Assert.That(r.BeginMapKey(), Is.False);
        Assert.That(r.EndMap(), Is.True);
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReadMapTwoItems()
    {
        var r = new Reader("{Key1:Value1,Key2:Value2}");
        Assert.That(r.BeginMap(), Is.True);
        Assert.That(r.BeginMapKey(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Key1"));
        Assert.That(r.BeginMapValue(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Value1"));
        Assert.That(r.BeginMapKey(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Key2"));
        Assert.That(r.BeginMapValue(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Value2"));
        Assert.That(r.BeginMapKey(), Is.False);
        Assert.That(r.EndMap(), Is.True);
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReadMapCascaded()
    {
        var r = new Reader("{Key1:Value1,Key2:{Key3:Value3}}");
        Assert.That(r.BeginMap(), Is.True);
        Assert.That(r.BeginMapKey(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Key1"));
        Assert.That(r.BeginMapValue(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Value1"));
        Assert.That(r.BeginMapKey(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Key2"));
        Assert.That(r.BeginMapValue(), Is.True);

        Assert.That(r.BeginMap(), Is.True);
        Assert.That(r.BeginMapKey(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Key3"));
        Assert.That(r.BeginMapValue(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Value3"));
        Assert.That(r.BeginMapKey(), Is.False);
        Assert.That(r.EndMap(), Is.True);
        Assert.That(r.AnyLeft, Is.True);

        Assert.That(r.BeginMapKey(), Is.False);
        Assert.That(r.EndMap(), Is.True);
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SkipMapValues()
    {
        var r = new Reader("{Key1:Key2{Key3:Value3,Key4{Key5:Value5}},Key6:Value6}");
        Assert.That(r.BeginMap(), Is.True);
        Assert.That(r.BeginMapKey(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Key1"));

        r.BeginMapValue();
        r.SkipListOrMapValue();

        Assert.That(r.BeginMapKey(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Key6"));
        Assert.That(r.BeginMapValue(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Value6"));
        Assert.That(r.BeginMapKey(), Is.False);
        Assert.That(r.EndMap(), Is.True);
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SkipMapValueString()
    {
        var r = new Reader("{Key1:\"SkipThis[{}}]\",Key6:Value6}");
        Assert.That(r.BeginMap(), Is.True);
        Assert.That(r.BeginMapKey(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Key1"));

        r.BeginMapValue();
        r.SkipListOrMapValue();

        Assert.That(r.BeginMapKey(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Key6"));
        Assert.That(r.BeginMapValue(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Value6"));
        Assert.That(r.BeginMapKey(), Is.False);
        Assert.That(r.EndMap(), Is.True);
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SkipMapValueList()
    {
        var r = new Reader("{Key1:[Key2:Value2,Key3:Value3,Key4{Key5:Value5,Key6:\"Value6\"}],Key7:Value7}");
        Assert.That(r.BeginMap(), Is.True);
        Assert.That(r.BeginMapKey(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Key1"));

        r.BeginMapValue();
        r.SkipListOrMapValue();

        Assert.That(r.BeginMapKey(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Key7"));
        Assert.That(r.BeginMapValue(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Value7"));
        Assert.That(r.BeginMapKey(), Is.False);
        Assert.That(r.EndMap(), Is.True);
        Assert.That(r.AnyLeft, Is.False);
    }
    //--------------------------------------------------------------------------------------------------

    #endregion

    #region List

    [Test]
    public void ReadEmptyList()
    {
        var r = new Reader("[]");
        Assert.That(r.BeginList(), Is.True);
        Assert.That(r.BeginListValue(), Is.False);
        Assert.That(r.EndList(), Is.True);
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReadListOneItem()
    {
        var r = new Reader("[Value1]");
        Assert.That(r.BeginList(), Is.True);
        Assert.That(r.BeginListValue(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Value1"));
        Assert.That(r.BeginListValue(), Is.False);
        Assert.That(r.EndList(), Is.True);
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReadListTwoItems()
    {
        var r = new Reader("[Value1,Value2]");
        Assert.That(r.BeginList(), Is.True);
        Assert.That(r.BeginListValue(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Value1"));
        Assert.That(r.BeginListValue(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Value2"));
        Assert.That(r.BeginListValue(), Is.False);
        Assert.That(r.EndList(), Is.True);
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReadListCascaded()
    {
        var r = new Reader("[Value1,[Value2,Value3]]");
        Assert.That(r.BeginList(), Is.True);
        Assert.That(r.BeginListValue(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Value1"));
        Assert.That(r.BeginListValue(), Is.True);

        Assert.That(r.BeginList(), Is.True);
        Assert.That(r.BeginListValue(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Value2"));
        Assert.That(r.BeginListValue(), Is.True);
        Assert.That(r.ReadValueString(), Is.EqualTo("Value3"));
        Assert.That(r.BeginListValue(), Is.False);
        Assert.That(r.EndList(), Is.True);
        Assert.That(r.AnyLeft, Is.True);

        Assert.That(r.BeginListValue(), Is.False);
        Assert.That(r.EndList(), Is.True);
        Assert.That(r.AnyLeft, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

}