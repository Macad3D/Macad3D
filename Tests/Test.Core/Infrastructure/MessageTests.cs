using Macad.Test.Utils;
using Macad.Core;
using NUnit.Framework;

namespace Macad.Test.Core.Infrastructure;

[TestFixture]
public class MessageTests
{
    [SetUp]
    public void SetUp()
    {
        Context.InitWithDefault();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EntityMessages()
    {
        var box = TestGeomGenerator.CreateBox();
        Messages.Error("Hello World", null, box);

        Assert.That(Context.Current.MessageHandler.GetEntityMessages(box).Count, Is.EqualTo(1));
        Assert.That(Context.Current.MessageHandler.MessageItems.Count, Is.EqualTo(1));

        Context.Current.MessageHandler.ClearEntityMessages(box);
        Assert.That(Context.Current.MessageHandler.GetEntityMessages(box), Is.Null);
        Assert.That(Context.Current.MessageHandler.MessageItems.Count, Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EntityRemoved()
    {
        var box = TestGeomGenerator.CreateBox();
        Messages.Error("Hello World", null, box);
        Assert.That(Context.Current.MessageHandler.GetEntityMessages(box).Count == 1);
        Assert.That(Context.Current.MessageHandler.MessageItems.Count == 1);

        box.Remove();
        Assert.That(Context.Current.MessageHandler.GetEntityMessages(box), Is.Null);
        Assert.That(Context.Current.MessageHandler.MessageItems.Count, Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ProcessingScopeUsing()
    {
        var box = TestGeomGenerator.CreateBox();
        using(new ProcessingScope(box, "Pro"))
        {
            Messages.Error("Hello World");
        }

        Assert.That(Context.Current.MessageHandler.GetEntityMessages(box).Count, Is.EqualTo(1));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CascadedProcessingScope()
    {
        var box1 = TestGeomGenerator.CreateBox();
        var box2 = TestGeomGenerator.CreateBox();
        using(new ProcessingScope(box1, "Pro1"))
        {
            Messages.Error("Hello World");
            using(new ProcessingScope(box2, "Pro2"))
            {
                Messages.Error("Hello World");
            }
        }

        Assert.That(Context.Current.MessageHandler.GetEntityMessages(box1).Count, Is.EqualTo(1));
        Assert.That(Context.Current.MessageHandler.GetEntityMessages(box2).Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ProcessingScopeExecute()
    {
        var box = TestGeomGenerator.CreateBox();
        Assert.That(ProcessingScope.ExecuteWithGuards(box, "Pro", () =>
        {
            Messages.Error("Hello World");
            return true;
        }), Is.True);

        Assert.That(Context.Current.MessageHandler.GetEntityMessages(box).Count, Is.EqualTo(1));
    }
        
    //--------------------------------------------------------------------------------------------------

}