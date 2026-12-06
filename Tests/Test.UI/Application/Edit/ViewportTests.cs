using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using Macad.Test.UI.Framework;
using NUnit.Framework;
using System.Text.RegularExpressions;
using System.Threading;

namespace Macad.Test.UI.Application.Edit;

[TestFixture]
public class ViewportTests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoMoveAfterContextMenuClosed()
    {
        var lastX = Pipe.GetValue<double>("$Context.ViewportController.Viewport.EyePoint.X");
        var lastY = Pipe.GetValue<double>("$Context.ViewportController.Viewport.EyePoint.Y");
        var lastZ = Pipe.GetValue<double>("$Context.ViewportController.Viewport.EyePoint.Z");

        MainWindow.Viewport.ClickRelative(0.4, 0.4, MouseButton.Right);
        MainWindow.Viewport.ClickRelative(0.6, 0.6, MouseButton.Right, false);

        Assert.That(Pipe.GetValue<double>("$Context.ViewportController.Viewport.EyePoint.X"), Is.EqualTo(lastX));
        Assert.That(Pipe.GetValue<double>("$Context.ViewportController.Viewport.EyePoint.Y"), Is.EqualTo(lastY));
        Assert.That(Pipe.GetValue<double>("$Context.ViewportController.Viewport.EyePoint.Z"), Is.EqualTo(lastZ));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EscapeClosesContextMenu()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSphere");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateSphere"));
        MainWindow.Viewport.ClickRelative(0.5, 0.5);

        MainWindow.Viewport.ClickRelative(0.4, 0.4, MouseButton.Right);
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportContextMenu"), Is.True);

        Pipe.TypeKey(VirtualKeyShort.ESCAPE);
        Thread.Sleep(500); // Allow fadeout
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportContextMenu"), Is.False);

        Assert.That(() => ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportContextMenu"), Is.False.After(1000, 100));
        Assert.That(MainWindow.Ribbon.IsChecked("CreateSphere"));

        // Select button prior to ESC
        MainWindow.Viewport.ClickRelative(0.4, 0.4, MouseButton.Right);
        var menu = new ContextMenuAdaptor(MainWindow, "ViewportContextMenu");
        menu.Click("SnappingEnabled");
        Pipe.TypeKey(VirtualKeyShort.ESCAPE);
        Thread.Sleep(500); // Allow fadeout
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportContextMenu"), Is.False);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateSphere"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LeftClickClosesContextMenu()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSphere");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateSphere"));
        MainWindow.Viewport.ClickRelative(0.5, 0.5);

        MainWindow.Viewport.ClickRelative(0.4, 0.4, MouseButton.Right);
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportContextMenu"), Is.True);
        MainWindow.Viewport.ClickRelative(0.4, 0.4, MouseButton.Left);
        Assert.That(() => ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportContextMenu"), Is.False.After(1000, 100));
        Assert.That(MainWindow.Ribbon.IsChecked("CreateSphere"));

        // Select button prior to LMB
        MainWindow.Viewport.ClickRelative(0.4, 0.4, MouseButton.Right);
        var menu = new ContextMenuAdaptor(MainWindow, "ViewportContextMenu");
        menu.Click("SnappingEnabled");
        MainWindow.Viewport.ClickRelative(0.4, 0.4, MouseButton.Left);
        Assert.That(() => ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportContextMenu"), Is.False.After(1000, 100));
        Assert.That(MainWindow.Ribbon.IsChecked("CreateSphere"), Is.True);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MoveAwayClosesContextMenu()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSphere");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateSphere"));
        MainWindow.Viewport.ClickRelative(0.5, 0.5);

        MainWindow.Viewport.ClickRelative(0.4, 0.4, MouseButton.Right);
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportContextMenu"), Is.True);
        MainWindow.Viewport.MoveRelative(0.3, 0.3);
        Assert.That(() => ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportContextMenu"), Is.False.After(1000, 100));
        Assert.That(MainWindow.Ribbon.IsChecked("CreateSphere"), Is.True);
        MainWindow.Viewport.ClickRelative(0.3, 0.3, MouseButton.Left);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateSphere"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MoveAwayClosesContextMenuBigMenus()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSphere");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateSphere"));
        MainWindow.Viewport.ClickRelative(0.5, 0.5);

        MainWindow.Viewport.ClickRelative(0.4, 0.4, MouseButton.Right);
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportContextMenu"), Is.True);
        var contextMenu = new ContextMenuAdaptor(MainWindow, "ViewportContextMenu");
        contextMenu.ClickMenuItem("Stepping");
        MainWindow.Viewport.MoveRelative(0.6, 0.55);
        Assert.That(() => ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportContextMenu"), Is.True.After(1000, 100));
        MainWindow.Viewport.MoveRelative(0.7, 0.55);
        Assert.That(() => ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportContextMenu"), Is.False.After(1000, 100));
        Assert.That(MainWindow.Ribbon.IsChecked("CreateSphere"), Is.True);
        MainWindow.Viewport.ClickRelative(0.3, 0.3, MouseButton.Left);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateSphere"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DynamicContextMenuItems()
    {
        TestDataGenerator.GenerateBox(MainWindow);

        MainWindow.Viewport.ClickRelative(0.4, 0.4, MouseButton.Right);
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportContextMenu"), Is.True);
        var menu = new ContextMenuAdaptor(MainWindow, "ViewportContextMenu");
        menu.ClickMenuItem("Transform Entity");

        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        Assert.That(MainWindow.Ribbon.IsChecked("Transform"), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MouseClickBlockedByViewCube()
    {
        // Start tool
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateBox");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBox"), Is.True);

        // Three point creation
        var viewport = MainWindow.Viewport;
        viewport.ClickRelative(0.3, 0.3);
        viewport.ClickRelative(0.6, 0.6);

        // Click to ViewCube
        viewport.ClickRelative(0.9, 0.1);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBox"), Is.True);

        // Final click
        viewport.ClickRelative(0.6, 0.3);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBox"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DoubleClickStartsEditing()
    {
        TestDataGenerator.GenerateSketch(MainWindow);
        Assert.That(Pipe.GetValue<string>("$Context.EditorState.ActiveTool"), Is.EqualTo("SketchEditorTool"));
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("CloseSketchEditor");
        Assert.That(Pipe.GetValue<string>("$Context.EditorState.ActiveTool"), Is.Not.EqualTo("SketchEditorTool"));

        MainWindow.Viewport.ClickRelative(0.4, 0.46, doubleClick: true);
        Assert.That(Pipe.GetValue<string>("$Context.EditorState.ActiveTool"), Is.EqualTo("SketchEditorTool"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase("SolidShaded")]
    [TestCase("HLR")]
    [TestCase("Raytraced")]
    public void RenderModes(string mode)
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.View);
        MainWindow.Ribbon.ClickButton("ViewRenderMode");
        var menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem($"ViewRenderMode{mode}");
        Assert.That(Pipe.GetValue("$Context.ViewportController.Viewport.RenderMode"), Is.EqualTo(mode));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ViewportLayouts()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.View);
        MainWindow.Ribbon.ClickButton("ViewportLayout");
        
        var menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("ViewportLayoutDualHorizontal");
        Assert.That(Regex.Matches(Pipe.GetValue("$Context.WorkspaceController.Workspace.ViewportLayout"), "ViewportContentFrame").Count, Is.EqualTo(2));
        MainWindow.Ribbon.ClickButton("ViewportLayout");
        
        menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("ViewportLayoutTripleRight");
        Assert.That(Regex.Matches(Pipe.GetValue("$Context.WorkspaceController.Workspace.ViewportLayout"), "ViewportContentFrame").Count, Is.EqualTo(3));
        MainWindow.Ribbon.ClickButton("ViewportLayout");
        
        menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("ViewportLayoutQuad");
        Assert.That(Regex.Matches(Pipe.GetValue("$Context.WorkspaceController.Workspace.ViewportLayout"), "ViewportContentFrame").Count, Is.EqualTo(4));

        MainWindow.Ribbon.ClickButton("ViewportLayout");
        menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("ViewportLayoutSingle");
        Assert.That(Regex.Matches(Pipe.GetValue("$Context.WorkspaceController.Workspace.ViewportLayout"), "ViewportContentFrame").Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ViewportMaximize()
    {
        Assert.That(Pipe.GetValue<bool>("$Context.WorkspaceController.ViewportLayoutManager.HasMaximizedViewport"), Is.False);
        MainWindow.Ribbon.SelectTab(RibbonTabs.View);

        // Disable for single viewport
        Assert.That(MainWindow.Ribbon.IsEnabled("ToggleMaximizeViewport"), Is.False);

        // Enable multi viewport
        MainWindow.Ribbon.ClickButton("ViewportLayout");
        var menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("ViewportLayoutDualHorizontal");
        Assert.That(MainWindow.Ribbon.IsEnabled("ToggleMaximizeViewport"), Is.True);

        // Toggle
        MainWindow.Ribbon.ClickButton("ToggleMaximizeViewport");
        Assert.That(Pipe.GetValue<bool>("$Context.WorkspaceController.ViewportLayoutManager.HasMaximizedViewport"), Is.True);
        MainWindow.Ribbon.ClickButton("ToggleMaximizeViewport");
        Assert.That(Pipe.GetValue<bool>("$Context.WorkspaceController.ViewportLayoutManager.HasMaximizedViewport"), Is.False);
    }
}