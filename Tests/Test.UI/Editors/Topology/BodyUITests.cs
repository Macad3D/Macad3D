using System;
using System.Linq;
using FlaUI.Core.WindowsAPI;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Topology;

[TestFixture]
public class BodyUITests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void VisibilityTriggersUndo()
    {
        var _Viewport = MainWindow.Viewport;
        TestDataGenerator.GenerateBox(MainWindow);
        var bodyPanel = MainWindow.PropertyView.FindPanelByClass("BodyPropertyPanel");
        Assert.That(bodyPanel, Is.Not.Null);
        var bodyGuid = Pipe.GetValue<Guid>("$Selected.Guid");

        // Hide
        bodyPanel.Click("VisibilityToggle");
        Assert.That(Pipe.GetValue<bool>($"!{bodyGuid}.IsVisible"), Is.False);

        // If hidden, then also not selectable
        _Viewport.ClickRelative(0.5, 0.5);
        bodyPanel = MainWindow.PropertyView.FindPanelByClass("BodyPropertyPanel");
        Assert.That(bodyPanel, Is.Null);

        // Undo
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        MainWindow.Ribbon.ClickButton("Undo");

        // Then box is selectable again
        _Viewport.ClickRelative(0.5, 0.5);
        bodyPanel = MainWindow.PropertyView.FindPanelByClass("BodyPropertyPanel");
        Assert.That(bodyPanel, Is.Not.Null);
        Assert.That(Pipe.GetValue<bool>($"!{bodyGuid}.IsVisible"), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShapeStackDelKey()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateOffset");
        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Offset"));

        var shapePanel = MainWindow.PropertyView.FindPanelByClass("BodyShapePropertyPanel");
        Assert.That(shapePanel, Is.Not.Null);

        shapePanel.SelectTreeItem("ShapeTree", "Offset");
        Pipe.TypeKey(VirtualKeyShort.DELETE);
        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Box"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void ShapeStackDelKey_BlockedByTool()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateLinearArray");
        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Linear Array"));
        Assert.That(Pipe.GetValue<string>("$Context.WorkspaceController.CurrentTool.Id"), Is.EqualTo("CreateLinearArrayTool"));

        var shapePanel = MainWindow.PropertyView.FindPanelByClass("BodyShapePropertyPanel");
        Assert.That(shapePanel, Is.Not.Null);

        shapePanel.SelectTreeItem("ShapeTree", "Linear Array");
        Pipe.TypeKey(VirtualKeyShort.DELETE);
        shapePanel.SelectTreeItem("ShapeTree", "Linear Array");

        Pipe.TypeKey(VirtualKeyShort.ESCAPE);
        Assert.That(Pipe.GetValue("$Context.WorkspaceController.CurrentTool"), Is.EqualTo("?null"));
        Pipe.TypeKey(VirtualKeyShort.DELETE);
        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Box"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ChangeLayer()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        var bodyPanel = MainWindow.PropertyView.FindPanelByClass("BodyPropertyPanel");
        Assert.That(bodyPanel, Is.Not.Null);

        var layer = MainWindow.Layers.AddLayer();
        layer.Click("ToggleIsLocked");

        Assert.That(Pipe.GetValue<string>("$Selected.Layer.Name"), Is.EqualTo("0 (Default)"));
        bodyPanel.SelectComboBoxItem("LayerBox", "Unnamed");
        Assert.That(Pipe.GetValue<string>("$Selected.Layer.Name"), Is.EqualTo("Unnamed"));

        // Deselect
        MainWindow.Viewport.ClickRelative(0.1, 0.9);
        Assert.That(MainWindow.Document.GetSelectedItems().Count(), Is.EqualTo(0));

        // Try to reselect, since layer is locked, it should not work
        MainWindow.Viewport.ClickRelative(0.5, 0.5);
        Assert.That(MainWindow.Document.GetSelectedItems().Count(), Is.EqualTo(0));
    }
}