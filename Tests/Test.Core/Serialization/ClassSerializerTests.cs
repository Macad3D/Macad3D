using System;
using System.Collections.Generic;
using Macad.Common;
using Macad.Common.Serialization;
using NUnit.Framework;

namespace Macad.Test.Core.Serialization;

[TestFixture]
public class ClassSerializerTests 
{
    [OneTimeSetUp]
    public void SetUp()
    {
        Serializer.RegisterNamespaceAlias("Test", "Macad.Test.Core.Serialization");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EmptyClass()
    {
        var value = new EmptyClass();
        var w = new Writer();
        var cs = new ClassSerializer(typeof(EmptyClass));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.EmptyClass{}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as EmptyClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Property()
    {
        var value = new PropertyClass
        {
            MyStringProperty = "Hello World!"
        };
        var w = new Writer();
        var cs = new ClassSerializer(typeof(PropertyClass));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.PropertyClass{MyStringProperty:\"Hello World!\"}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as PropertyClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CascadedClass()
    {
        var value = new CascadedClass
        {
            MyPropertyClass = {MyStringProperty = "Hello World!"}
        };
        var w = new Writer();
        var cs = new ClassSerializer(typeof(CascadedClass));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.CascadedClass{MyEmptyClass:!Test.EmptyClass{},MyPropertyClass:!Test.PropertyClass{MyStringProperty:\"Hello World!\"}}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as CascadedClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReferencedClass()
    {
        var value = new ReferencedClass
        {
            MyPropertyClass =
            {
                MyStringProperty = "Hello World!", 
                MyGuid = new Guid("{fb82b37c-cc56-415e-baea-773f4bbe7203}")
            },
        };
        var w = new Writer();
        var cs = new ClassSerializer(typeof(ReferencedClass));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.ReferencedClass{MyPropertyClass:!Test.PropertyClassGuid{MyGuid:fb82b37ccc56415ebaea773f4bbe7203,MyStringProperty:\"Hello World!\",ExGuid:?null},MyCascadedClass:!Test.CascadedClass{MyEmptyClass:!Test.EmptyClass{},MyPropertyClass:?fb82b37ccc56415ebaea773f4bbe7203}}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as ReferencedClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NullReferencedClass()
    {
        var value = new CascadedClass(null);
        var w = new Writer();
        var cs = new ClassSerializer(typeof(CascadedClass));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.CascadedClass{MyEmptyClass:!Test.EmptyClass{},MyPropertyClass:?null}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as CascadedClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializableCallback()
    {
        var value = new CallbackClass();
        var w = new Writer();
        var cs = new ClassSerializer(typeof(CallbackClass));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.CallbackClass{}"));
        Assert.That(value.AllSerializeCallbacksTriggered(), Is.True);

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as CallbackClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(result.AllDeserializeCallbacksTriggered(), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DerivedClass()
    {
        var value = new DerivedClass(true);
        var w = new Writer();
        var cs = new ClassSerializer(typeof(DerivedClass));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.DerivedClass{MyEmptyClass:!Test.DerivedClass{MyEmptyClass:?null}}"));

        var r = new Reader(w.ToString());
        var result = cs.Read(r, null, null) as DerivedClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(value.IsSame(result), Is.True, "Read back value is not the same.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SortedProperties()
    {
        var value = new SortedPropertyClass();
        var w = new Writer();
        var cs = new ClassSerializer(typeof(DerivedClass));
        Assert.That(cs.Write(w, value, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.SortedPropertyClass{MyString1Property:?null,MyString2Property:?null,MyString3Property:?null}"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SerializeColorStruct()
    {
        var value = new Color(1, 2, 3);
        var w = new Writer();
        Assert.That(w.WriteType(value, null), Is.True);
        Assert.That(w.IsValid(), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("[1,2,3]"));

        var r = new Reader(w.ToString());
        var value2 = r.ReadType<Color>(null, null);
        Assert.That(value.Equals(value2), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MissingProperty()
    {
        var cs = new ClassSerializer(typeof(EmptyClass));
        var r = new Reader("!Test.EmptyClass{MissingProp:1}");
        var result = cs.Read(r, null, null) as EmptyClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MissingClass()
    {
        var r = new Reader("!Test.CascadedClass{MyEmptyClass:!Test.UnknownClass{},MyPropertyClass:!Test.PropertyClass{MyStringProperty:\"Hello World!\"}}");
        var cs = new ClassSerializer(typeof(CascadedClass));
        var context = new SerializationContext();
        var result = cs.Read(r, null, context) as CascadedClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(context.HasErrors, Is.True);
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
        Assert.That(result.MyEmptyClass, Is.Null);
        Assert.That(result.MyPropertyClass, Is.InstanceOf(typeof(PropertyClass)));
        Assert.That(result.MyPropertyClass.MyStringProperty, Is.EqualTo("Hello World!"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CloneClass()
    {
        var value = new ReferencedClass
        {
            MyPropertyClass =
            {
                MyStringProperty = "Hello World!", 
                MyGuid = new Guid("{fb82b37c-cc56-415e-baea-773f4bbe7203}"),
                ExGuid = new Guid("{fb82b37c-cc56-415e-baea-773f4bbe7203}")
            },
        };
        var w = new Writer();
        Assert.That(Serializer.Serialize(w, value), Is.True);

        var r = new Reader(w.ToString(), ReadOptions.RecreateGuids);
        var result = Serializer.Deserialize<ReferencedClass>(r);

        Assert.That(result, Is.Not.Null);
        Assert.That(result.MyPropertyClass.MyGuid, Is.Not.EqualTo(value.MyPropertyClass.MyGuid));
        Assert.That(result.MyPropertyClass.MyGuid, Is.EqualTo(result.MyPropertyClass.ExGuid));
        Assert.That((result.MyCascadedClass.MyPropertyClass as PropertyClassGuid)?.MyGuid, Is.Not.EqualTo((value.MyCascadedClass.MyPropertyClass as PropertyClassGuid)?.MyGuid));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CustomPropertyWriter()
    {
        var cs = new ClassSerializer(typeof(CustomPropertySerializerClass));
        var obj = new CustomPropertySerializerClass();
        var w = new Writer();
        Assert.That(cs.Write(w, obj, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.CustomPropertySerializerClass{UseReader:False,TestString:\"Test\"}"));

        obj = new CustomPropertySerializerClass {UseWriter = true};
        w = new Writer();
        Assert.That(cs.Write(w, obj, null), Is.True);
        Assert.That(w.ToString(), Is.EqualTo("!Test.CustomPropertySerializerClass{UseReader:False,TestString:\"TEST\"}"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CustomPropertyReader()
    {
        var cs = new ClassSerializer(typeof(CustomPropertySerializerClass));
        var r = new Reader("!Test.CustomPropertySerializerClass{UseReader:False,TestString:\"Test\"}");
        var result = cs.Read(r, null, null) as CustomPropertySerializerClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(result.TestString, Is.EqualTo("Test"));

        r = new Reader("!Test.CustomPropertySerializerClass{UseReader:True,TestString:\"Test\"}");
        result = cs.Read(r, null, null) as CustomPropertySerializerClass;
        Assert.That(result, Is.Not.Null);
        Assert.That(result.TestString, Is.EqualTo("TEST"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AnticipateTypeDefinition()
    {
        var ctx = new SerializationContext();
        var r = new Reader("!Test.PropertyClassGuid{MyGuid:fb82b37ccc56415ebaea773f4bbe7203}");

        var anticipated = ClassSerializer.AnticipateType(r, ctx);
        Assert.That(anticipated.Guid, Is.EqualTo(new Guid("fb82b37ccc56415ebaea773f4bbe7203")));
        Assert.That(anticipated.Type, Is.EqualTo(typeof(PropertyClassGuid)));
        Assert.That(anticipated.Instance, Is.Null);

        Assert.That(r.ReadType<PropertyClassGuid>(null, null), Is.Not.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void InstanceInsideOfUnknownType()
    {
        const string guid = "fb82b37ccc56415ebaea773f4bbe7203";
        var r = new Reader("[!Test.UnknownClass{Inner:!Test.PropertyClassGuid{MyGuid:" + guid + ",MyStringProperty:\"Hello\"},Text:\"}\"},"
                           + "?" + guid + ",?" + guid + ",?null,?00000000000000000000000000000001]");
        var context = new SerializationContext();
        var result = Serializer.Deserialize<List<PropertyClass>>(r, context);

        Assert.That(context.HasErrors, Is.True, "The unknown type is reported");
        Assert.That(result.Count, Is.EqualTo(5));
        Assert.That(result[0], Is.Null, "The unknown type");
        Assert.That(result[1], Is.InstanceOf<PropertyClassGuid>());
        Assert.That(result[1].MyStringProperty, Is.EqualTo("Hello"));
        Assert.That(result[2], Is.SameAs(result[1]));
        Assert.That(result[3], Is.Null);
        Assert.That(result[4], Is.Null, "Not in the file");
        Assert.That(r.AnyLeft, Is.False, "Any characters left.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AnticipateTypeReference()
    {
        var ctx = new SerializationContext();
        var r = new Reader("!Test.PropertyClassGuid{MyGuid:fb82b37ccc56415ebaea773f4bbe7203}?fb82b37ccc56415ebaea773f4bbe7203");
        var obj = r.ReadType<PropertyClassGuid>(null, null);
        Assert.That(obj, Is.Not.Null);

        var anticipated = ClassSerializer.AnticipateType(r, ctx);
        Assert.That(anticipated.Guid, Is.EqualTo(new Guid("fb82b37ccc56415ebaea773f4bbe7203")));
        Assert.That(anticipated.Type, Is.EqualTo(typeof(PropertyClassGuid)));
        Assert.That(anticipated.Instance, Is.SameAs(obj));

        Assert.That(r.ReadType<PropertyClassGuid>(null, null), Is.SameAs(obj));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AnticipateSkippedTypeReference()
    {
        var ctx = new SerializationContext();
        var r = new Reader("[!Test.PropertyClassGuid{MyGuid:fb82b37ccc56415ebaea773f4bbe7203},?fb82b37ccc56415ebaea773f4bbe7203]");
        Assert.That(r.BeginList());
        Assert.That(r.BeginListValue());
        var anticipated = ClassSerializer.AnticipateType(r, ctx);
        Assert.That(anticipated.Guid, Is.EqualTo(new Guid("fb82b37ccc56415ebaea773f4bbe7203")));
        Assert.That(anticipated.Type, Is.EqualTo(typeof(PropertyClassGuid)));
        r.SkipListOrMapValue();

        Assert.That(r.BeginListValue());
        anticipated = ClassSerializer.AnticipateType(r, ctx);
        Assert.That(anticipated.Guid, Is.EqualTo(new Guid("fb82b37ccc56415ebaea773f4bbe7203")));
        Assert.That(anticipated.Type, Is.EqualTo(typeof(PropertyClassGuid)));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void AnticipateTypeNoContext()
    {
        var r = new Reader("!Test.PropertyClassGuid{MyGuid:fb82b37ccc56415ebaea773f4bbe7203}");

        var anticipated = ClassSerializer.AnticipateType(r, null);
        Assert.That(anticipated.Guid, Is.EqualTo(new Guid("fb82b37ccc56415ebaea773f4bbe7203")));
        Assert.That(anticipated.Type, Is.EqualTo(typeof(PropertyClassGuid)));
        Assert.That(anticipated.Instance, Is.Null);

        Assert.That(r.ReadType<PropertyClassGuid>(null, null), Is.Not.Null);
    }
}