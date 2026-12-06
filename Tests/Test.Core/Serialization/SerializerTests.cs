using Macad.Common;
using Macad.Common.Serialization;
using NUnit.Framework;

namespace Macad.Test.Core.Serialization;

[TestFixture]
public class SerializerTests
{
    [OneTimeSetUp]
    public void SetUp()
    {
        Serializer.RegisterNamespaceAlias("Test", "Macad.Test.Core.Serialization");
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EmptyClassDocument()
    {
        var root = new EmptyClass();
        var doc = Serializer.Serialize(root, null);

        Assert.That(doc, Is.Not.Null);
        Assert.That(doc, Is.EqualTo("!Test.EmptyClass{}"));

        var readRoot = Serializer.Deserialize<EmptyClass>(doc, null);
        Assert.That(root.IsSame(readRoot), Is.True);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EmptyDocumentWithHeader()
    {
        var context = new SerializationContext();
        var root = new BaseObject();
        var document = new DocumentHeader()
        {
            ContentType = root.GetType().Name,
            MajorVersion = 1, 
            MinorVersion = 0
        };
        var writer = new Writer();
        Assert.That(Serializer.Serialize(writer, document, context), Is.True);
        Assert.That(Serializer.Serialize(writer, root, context), Is.True);

        var serialized = writer.ToString();
        Assert.That(serialized, Is.Not.Null);
        Assert.That(serialized, Is.EqualTo("!Common.DocumentHeader{ContentType:\"BaseObject\",MajorVersion:1,MinorVersion:0}!Common.BaseObject{}"));

        var reader = new Reader(serialized);
        var readDoc = Serializer.Deserialize<DocumentHeader>(reader, context);
        Assert.That(readDoc, Is.Not.Null);
        var readRoot = Serializer.Deserialize<BaseObject>(reader, context);
        Assert.That(readRoot, Is.Not.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NamespaceAlias()
    {
        var alias = Serializer.ApplyNamespaceAlias("Macad.Test.Core.Serialization.MyNamespace.MyClass");
        Assert.That(alias, Is.EqualTo("Test.MyNamespace.MyClass"));

        var full = Serializer.ResolveNamespaceAlias(alias);
        Assert.That(full, Is.EqualTo("Macad.Test.Core.Serialization.MyNamespace.MyClass"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FormatDocument()
    {
        var root = new CascadedClass
        {
            MyPropertyClass = { MyStringProperty = "Hello World!" }
        };
        var doc = Serializer.Format(Serializer.Serialize(root, null));

        Assert.That(doc, Is.Not.Null);
        Assert.That(doc, Is.EqualTo("!Test.CascadedClass\r\n{\r\n\tMyEmptyClass: !Test.EmptyClass\r\n\t{\r\n\t\t\r\n\t},\r\n\tMyPropertyClass: !Test.PropertyClass\r\n\t{\r\n\t\tMyStringProperty: \"Hello World!\"\r\n\t}\r\n}"));

        var readRoot = Serializer.Deserialize<CascadedClass>(doc, null);
        Assert.That(root.IsSame(readRoot), Is.True);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FormatRespectsQuotedStrings()
    {
        var root = new CascadedClass
        {
            MyPropertyClass = { MyStringProperty = "[a:Hello] {World}!" }
        };
        var doc = Serializer.Format(Serializer.Serialize(root, null));

        Assert.That(doc, Is.Not.Null);
        Assert.That(doc, Is.EqualTo("!Test.CascadedClass\r\n{\r\n\tMyEmptyClass: !Test.EmptyClass\r\n\t{\r\n\t\t\r\n\t},\r\n\tMyPropertyClass: !Test.PropertyClass\r\n\t{\r\n\t\tMyStringProperty: \"[a:Hello] {World}!\"\r\n\t}\r\n}"));

        var readRoot = Serializer.Deserialize<CascadedClass>(doc, null);
        Assert.That(root.IsSame(readRoot), Is.True);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RootIsNull()
    {
        var doc = Serializer.Serialize(null, null);

        Assert.That(doc, Is.Not.Null);
        Assert.That(doc, Is.EqualTo("?null"));

        var readRoot = Serializer.Deserialize<CascadedClass>(doc, null);
        Assert.That(readRoot, Is.Null);
    }
}