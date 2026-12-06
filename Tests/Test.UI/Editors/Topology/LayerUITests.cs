using System.Linq;
using FlaUI.Core.WindowsAPI;
using Macad.Test.UI.Framework;
using Macad.Common;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Topology;

[TestFixture]
public class LayerUITests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SelectColorFromRibbon()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        MainWindow.Ribbon.ClickButton("ActiveLayerVisual");
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "LayerVisualPanel"), Is.True);
        var visualPanel = new ContextMenuAdaptor(MainWindow, "LayerVisualPanel");
        visualPanel.ExpandComboBox("ColorPicker");
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ColorPickerPopup"), Is.True);
        var colorPicker = new ContextMenuAdaptor(MainWindow, "ColorPickerPopup");
        var colors = colorPicker.GetListBoxItems("ColorList").ToList();
        Assert.That(colors.Count(), Is.GreaterThan(10));
        colorPicker.SelectListBoxItem("ColorList", 10);
        var color = new Color( colors[10].Split(',')[2] );
        var layerValue = Pipe.GetValue("$Context.Layers.ActiveLayer.Color");
        Assert.That(layerValue, Is.EqualTo(color.ToString()));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OpenVisualSettings()
    {
        var layerPanel = MainWindow.Layers;

        layerPanel.AddLayer();

        // From layer
        var layerItem = layerPanel.GetLayerItem(1);
        layerItem.Click("OpenLayerVisualPanel");
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "LayerVisualPanel"), Is.True);
        layerPanel.SelectItem(0);
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "LayerVisualPanel"), Is.False);

        // From toolbar
        layerPanel.SelectItem(1);
        layerPanel.Click("OpenLayerVisualPanel");
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "LayerVisualPanel"), Is.True);
        layerPanel.SelectItem(0);
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "LayerVisualPanel"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MoveLayer()
    {
        var layerPanel = MainWindow.Layers;

        // Add two layer
        layerPanel.AddLayer();
        var layer1 = Pipe.GetValue("$Context.Layers.[1]");
        layerPanel.AddLayer();
        var layer2 = Pipe.GetValue("$Context.Layers.[2]");

        // Move layer to swap positions
        layerPanel.GetLayerItem(2).Drag(-30);

        // Positions should be swapped
        Assert.That(Pipe.GetValue("$Context.Layers.[2]"), Is.EqualTo(layer1));
        Assert.That(Pipe.GetValue("$Context.Layers.[1]"), Is.EqualTo(layer2));

        // Layer should still be active
        Assert.That(Pipe.GetValue("$Context.Layers.ActiveLayer"), Is.EqualTo(layer2));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CannotMoveAfrontDefaultLayer()
    {
        var layerPanel = MainWindow.Layers;

        // Add two layer
        layerPanel.AddLayer();
        var layer1 = Pipe.GetValue("$Context.Layers.[1]");
        layerPanel.AddLayer();
        var layer2 = Pipe.GetValue("$Context.Layers.[2]");

        // Move layer to swap positions
        layerPanel.GetLayerItem(2).Drag(-52);

        // Positions should be kept
        Assert.That(Pipe.GetValue("$Context.Layers.[1]"), Is.EqualTo(layer1));
        Assert.That(Pipe.GetValue("$Context.Layers.[2]"), Is.EqualTo(layer2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DefaultLayerCannotMove()
    {
        var layerPanel = MainWindow.Layers;

        // Add two layer
        layerPanel.AddLayer();
        var layer1 = Pipe.GetValue("$Context.Layers.[1]");
        layerPanel.AddLayer();
        var layer2 = Pipe.GetValue("$Context.Layers.[2]");

        // Move layer to swap positions
        layerPanel.GetLayerItem(0).Drag(34);

        // Positions should be swapped
        Assert.That(Pipe.GetValue("$Context.Layers.[1]"), Is.EqualTo(layer1));
        Assert.That(Pipe.GetValue("$Context.Layers.[2]"), Is.EqualTo(layer2));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RenameLayer()
    {
        var layerPanel = MainWindow.Layers;

        layerPanel.AddLayer();
        var layerItem = layerPanel.GetLayerItem(1);
        Assert.That(layerItem.Text == "Unnamed");

        // Start editing
        layerPanel.SelectItem(1);
        layerPanel.Click("RenameLayer");
        layerItem.SetValue("LayerRenameBox", "MyLayer");
        Pipe.PressKey(VirtualKeyShort.ENTER);
        Assert.That(layerPanel.GetLayerItem(1).Text, Is.EqualTo("MyLayer"));
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SelectableAfterRenameLayer()
    {
        var layerPanel = MainWindow.Layers;

        layerPanel.AddLayer();
        layerPanel.AddLayer();
        layerPanel.AddLayer();
        var layerItem = layerPanel.GetLayerItem(1);
        Assert.That(layerItem.Text == "Unnamed");

        // Start editing
        layerPanel.SelectItem(1);
        layerPanel.Click("RenameLayer");
        layerItem.SetValue("LayerRenameBox", "ExtraLongLayerName");

        // Stop editing
        layerPanel.SelectItem(2);
        Assert.That(layerPanel.GetLayerItem(1).IsSelected, Is.False);

        // Can reselect item?
        layerPanel.SelectItem(1);
        Assert.That(layerPanel.GetLayerItem(1).IsSelected, Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Create()
    {
        var layerPanel = MainWindow.Layers;

        layerPanel.Click("CreateLayer");
        var layerItem = layerPanel.GetLayerItem(1);
        Assert.That(layerItem.Text == "Unnamed");

        // Autostart name editing
        layerItem.SetValue("LayerRenameBox", "MyLayer");
        Pipe.PressKey(VirtualKeyShort.ENTER);
        Assert.That(layerPanel.GetLayerItem(1).Text, Is.EqualTo("MyLayer"));

        // Auto-Activated
        var layerGuid = Pipe.GetValue("$Context.Layers.[1].Guid");
        Assert.That(Pipe.GetValue("$Context.Layers.ActiveLayer.Guid"), Is.EqualTo(layerGuid));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ActivateOnDoubleClick()
    {
        var layerPanel = MainWindow.Layers;

        layerPanel.AddLayer();
        layerPanel.AddLayer();
        var layerItem = layerPanel.GetLayerItem(1);
        layerItem.Click(doubleClick: true);
        var layerGuid = Pipe.GetValue("$Context.Layers.[1].Guid");
        Assert.That(Pipe.GetValue("$Context.Layers.ActiveLayer.Guid"), Is.EqualTo(layerGuid));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DontActivateOnButtonDoubleClick()
    {
        var layerPanel = MainWindow.Layers;

        layerPanel.AddLayer();
        layerPanel.AddLayer();
        var layerItem = layerPanel.GetLayerItem(1);
        layerItem.Click();
        layerItem.Click("ToggleIsVisible", doubleClick: true);
        var layerGuid = Pipe.GetValue("$Context.Layers.[1].Guid");
        Assert.That(Pipe.GetValue("$Context.Layers.ActiveLayer.Guid"), Is.Not.EqualTo(layerGuid));
    }
}