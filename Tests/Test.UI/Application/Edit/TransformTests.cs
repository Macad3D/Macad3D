using FlaUI.Core.Input;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Application.Edit;

[TestFixture]
public class TransformTests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CloseOnClick()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        Assert.That(MainWindow.Ribbon.IsEnabled("Transform"), Is.True);
        MainWindow.Ribbon.ClickButton("Transform");
        Assert.That(Pipe.GetValue<string>("$Context.EditorState.ActiveTool"), Is.EqualTo("TransformTool"));
        MainWindow.Viewport.ClickRelative(0.1, 0.1);
        Assert.That(Pipe.GetValue<string>("$Context.EditorState.ActiveTool"), Is.Not.EqualTo("TransformTool"));
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ContextMenu()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        Assert.That(MainWindow.Ribbon.IsEnabled("Transform"), Is.True);
        MainWindow.Ribbon.ClickButton("Transform");
        Assert.That(Pipe.GetValue<string>("$Context.EditorState.ActiveTool"), Is.EqualTo("TransformTool"));

        // Open context menu via RMB
        MainWindow.Viewport.ClickRelative(0.4, 0.4, MouseButton.Right);
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportContextMenu"), Is.True);

        // Close context menu via LMB, tool should keep active
        MainWindow.Viewport.ClickRelative(0.4, 0.4);
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportContextMenu"), Is.False);
        Assert.That(Pipe.GetValue<string>("$Context.EditorState.ActiveTool"), Is.EqualTo("TransformTool"));
    }
}