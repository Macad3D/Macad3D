using System.IO;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Auxiliary;

[TestFixture]
public class DatumPlaneUITests : UITestBase
{
    [Test]
    public void CreateDatumPlane()
    {
        // Start tool
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateDatumPlane");

        // Check for instance
        Assert.That(Pipe.GetValue<int>("$Context.Document.EntityCount"), Is.EqualTo(1));
            
        // Check property panel for correct creation
        var panel = MainWindow.PropertyView.FindPanelByClass("DatumPlanePropertyPanel");
        Assert.That(panel, Is.Not.Null);
        Assert.That(panel.GetValue<string>("EntityName"), Is.EqualTo("DatumPlane_1"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PropertyPanelDimension()
    {
        // Start tool
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateDatumPlane");
        var panel = MainWindow.PropertyView.FindPanelByClass("DatumPlanePropertyPanel");
        Assert.That(panel, Is.Not.Null);

        // Edit size, keep aspect
        Assert.That(panel.IsChecked("KeepAspectRatio"), Is.True);
        panel.EnterValue("DimensionX", 50.0);
        Assert.That(panel.GetValue<double>("DimensionY"), Is.EqualTo(50.0));
        panel.EnterValue("DimensionY", 25.0);
        Assert.That(panel.GetValue<double>("DimensionX"), Is.EqualTo(25.0));

        // Edit size, no aspect
        panel.Click("KeepAspectRatio");
        Assert.That(panel.IsChecked("KeepAspectRatio"), Is.False);
        panel.EnterValue("DimensionX", 10.0);
        Assert.That(panel.GetValue<double>("DimensionY"), Is.EqualTo(25.0));
        panel.EnterValue("DimensionY", 15.0);
        Assert.That(panel.GetValue<double>("DimensionX"), Is.EqualTo(10.0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LoadImage()
    {
        string path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UITests\SourceData\Image_300x150.png"));

        // Start tool
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateDatumPlane");
        var panel = MainWindow.PropertyView.FindPanelByClass("DatumPlanePropertyPanel");
        Assert.That(panel, Is.Not.Null);

        // Load without aspect correction
        Assert.That(panel.IsChecked("KeepAspectRatio"), Is.True);
        panel.Click("LoadImageFile");

        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.True);
        var fileDialog = new FileDialogAdaptor(MainWindow);
        fileDialog.Load(path);

        Assert.That(TaskDialogAdaptor.IsTaskDialogOpen(MainWindow), Is.True);
        var taskDialog = new TaskDialogAdaptor(MainWindow);
        taskDialog.ClickButton(TaskDialogAdaptor.Button.No);

        Assert.That(Pipe.GetValue<string>("$Selected.ImageFilePath"), Is.Not.Empty);
        Assert.That(panel.GetValue<double>("DimensionX"), Is.EqualTo(100.0));
        Assert.That(panel.GetValue<double>("DimensionY"), Is.EqualTo(100.0));

        // Load with aspect correction
        Assert.That(panel.IsChecked("KeepAspectRatio"), Is.True);
        panel.Click("LoadImageFile");

        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.True);
        fileDialog = new FileDialogAdaptor(MainWindow);
        fileDialog.Load(path);

        Assert.That(TaskDialogAdaptor.IsTaskDialogOpen(MainWindow), Is.True);
        taskDialog = new TaskDialogAdaptor(MainWindow);
        taskDialog.ClickButton(TaskDialogAdaptor.Button.Yes);

        Assert.That(Pipe.GetValue<string>("$Selected.ImageFilePath"), Is.Not.Empty);
        Assert.That(panel.GetValue<double>("DimensionX"), Is.EqualTo(79.4).Within(0.1));
        Assert.That(panel.GetValue<double>("DimensionY"), Is.EqualTo(39.7).Within(0.1));

        // Check undo
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        MainWindow.Ribbon.ClickButton("Undo");
        Assert.That(Pipe.GetValue<string>("$Selected.ImageFilePath"), Is.Not.Empty);
        Assert.That(panel.GetValue<double>("DimensionX"), Is.EqualTo(100.0));
        Assert.That(panel.GetValue<double>("DimensionY"), Is.EqualTo(100.0));
        MainWindow.Ribbon.ClickButton("Undo");
        Assert.That(Pipe.GetValue<string>("$Selected.ImageFilePath"), Is.Null.Or.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateSketchOnPlane()
    {
        // Start tool
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateDatumPlane");

        // Select as WorkingPlane
        MainWindow.Viewport.ClickRelative(0.5, 0.5, MouseButton.Right, false);
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportContextMenu"));
        var contextMenu = new ContextMenuAdaptor(MainWindow, "ViewportContextMenu");
        contextMenu.ClickMenuItem("Set as Working Plane");

        // Create sketch on new plane
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        Assert.That(Pipe.GetValue<string>("$Context.EditorState.ActiveTool"), Is.EqualTo("SketchEditorTool"));

        // Exit sketch editor
        Pipe.TypeKey(VirtualKeyShort.ESCAPE);
        Assert.That(Pipe.GetValue<string>("$Context.EditorState.ActiveTool"), Is.EqualTo(""));

        // Let it crash
        MainWindow.Viewport.ClickRelative(0.5, 0.5, MouseButton.Right, false);
    }
}