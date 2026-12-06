using System;
using Macad.Common;
using NUnit.Framework;

namespace Macad.Test.Core.Common;

[TestFixture]
public class WeakTableTests
{
    [Test]
    public void WeakTableStorage()
    {
        var table = new WeakTable<BaseObject, string>();
        var obj1 = new BaseObject();

        table.SetValue(obj1, "obj1");
        Assert.That(table.HasValue(obj1), Is.True);
        Assert.That(table.GetValue(obj1), Is.EqualTo("obj1"));

        string s;
        Assert.That(table.TryGetValue(obj1, out s), Is.True);
        Assert.That(s, Is.EqualTo("obj1"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WeakTableIndexer()
    {
        var table = new WeakTable<BaseObject, string>();
        var obj1 = new BaseObject();

        table[obj1] = "obj1";
        Assert.That(table.HasValue(obj1), Is.True);
        Assert.That(table[obj1], Is.EqualTo("obj1"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WeakTableNoValue()
    {
        var table = new WeakTable<BaseObject, string>();
        var obj1 = new BaseObject();

        Assert.That(table.HasValue(obj1), Is.False);
        Assert.That(table.GetValue(obj1), Is.Null);
        Assert.That(table.TryGetValue(obj1, out _), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WeakTableKeyIsNull()
    {
        var table = new WeakTable<BaseObject, string>();

        Assert.That(table.HasValue(null), Is.False);
        Assert.That(table.GetValue(null), Is.Null);
        Assert.That(table.TryGetValue(null, out _), Is.False);

        table.SetValue(null, "obj0");
        string s;
        Assert.That(table.TryGetValue(null, out s), Is.True);
        Assert.That(s, Is.EqualTo("obj0"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WeakTableForget()
    {
        var table = new WeakTable<BaseObject, string>();
        WeakReference weakref;

        void _WorkWithObj1()
        {
            var obj1 = new BaseObject();

            table[obj1] = "obj1";
            Assert.That(table.HasValue(obj1), Is.True);
            Assert.That(table[obj1], Is.EqualTo("obj1"));

            weakref = new WeakReference(obj1);
            obj1 = null;
        }

        _WorkWithObj1();

        GC.Collect();
        Assert.That(table.HasValue(weakref.Target as BaseObject), Is.False);
        Assert.That(table.GetValue(weakref.Target as BaseObject), Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

}