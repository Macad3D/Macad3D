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

    [TearDown]
    public void TearDown()
    {
        // Close the color picker and the layer visual panel, if a test left them open
        for (int i = 0; i < 2 && ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "LayerVisualPanel"); i++)
        {
            Pipe.TypeKey(VirtualKeyShort.ESCAPE);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SelectColorFromRibbon()
    {
        var colorPicker = _OpenColorPicker();
        var colors = colorPicker.PaletteItems;
        Assert.That(colors.Count, Is.EqualTo(13 * 9));

        colorPicker.ClickPaletteItem(10);
        Assert.That(_GetLayerColor(), Is.EqualTo(new Color(ColorPickerAdaptor.HexOf(colors[10])).ToString()));

        // Picker stays open to try further colors
        Assert.That(colorPicker.IsOpen, Is.True);
        colorPicker.Close();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ColorPickerOpensOnPaletteForPaletteColor()
    {
        var colorPicker = _OpenColorPicker();
        colorPicker.ClickPaletteItem("Teal 400");
        colorPicker.Close();

        colorPicker.Open();
        Assert.That(colorPicker.IsTabSelected("PaletteTab"), Is.True);
        Assert.That(colorPicker.IsTabSelected("CustomTab"), Is.False);
        Assert.That(colorPicker.IsPaletteItemSelected("Teal 400"), Is.True);
        colorPicker.Close();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ColorPickerOpensOnCustomForNonPaletteColor()
    {
        var colorPicker = _OpenColorPicker();
        colorPicker.SelectTab("CustomTab");
        colorPicker.EnterValue("HexInput", "#123456");
        colorPicker.Close();

        colorPicker.Open();
        Assert.That(colorPicker.IsTabSelected("CustomTab"), Is.True);
        Assert.That(colorPicker.IsTabSelected("PaletteTab"), Is.False);
        colorPicker.Close();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ColorPickerCustomInputs()
    {
        var colorPicker = _OpenColorPicker();
        colorPicker.SelectTab("CustomTab");

        // Hex
        colorPicker.EnterValue("HexInput", "#123456");
        Assert.That(_GetLayerColor(), Is.EqualTo(new Color("#123456").ToString()));
        Assert.That(colorPicker.GetValue("RedInput"), Is.EqualTo("18"));

        // RGB
        colorPicker.EnterValue("RedInput", "255");
        colorPicker.EnterValue("GreenInput", "128");
        colorPicker.EnterValue("BlueInput", "0");
        Assert.That(_GetLayerColor(), Is.EqualTo(new Color("#FF8000").ToString()));
        Assert.That(colorPicker.GetValue("HexInput"), Is.EqualTo("#FF8000"));

        // HSV
        colorPicker.EnterValue("HueInput", "210");
        colorPicker.EnterValue("SaturationInput", "50");
        colorPicker.EnterValue("ValueInput", "80");
        Assert.That(_GetLayerColor(), Is.EqualTo(new Color("#6699CC").ToString()));
        Assert.That(colorPicker.GetValue("HexInput"), Is.EqualTo("#6699CC"));

        // Invalid hex is ignored
        colorPicker.EnterValue("HexInput", "Red");
        Assert.That(_GetLayerColor(), Is.EqualTo(new Color("#6699CC").ToString()));

        colorPicker.Close();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ColorPickerSessionIsOneUndoStep()
    {
        var originalColor = _GetLayerColor();
        Assert.That(Pipe.GetValue("$Context.UndoHandler.CanUndo"), Is.EqualTo("False"));

        var colorPicker = _OpenColorPicker();
        colorPicker.ClickPaletteItem("Red 500");
        colorPicker.ClickPaletteItem("Green 500");
        colorPicker.ClickPaletteItem("Blue 500");
        colorPicker.SelectTab("CustomTab");
        colorPicker.EnterValue("HexInput", "#FF00FF");
        colorPicker.EnterValue("RedInput", "128");
        colorPicker.Close();
        Assert.That(_GetLayerColor(), Is.EqualTo(new Color("#8000FF").ToString()));

        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        MainWindow.Ribbon.ClickButton("Undo");
        Assert.That(_GetLayerColor(), Is.EqualTo(originalColor));
        Assert.That(Pipe.GetValue("$Context.UndoHandler.CanUndo"), Is.EqualTo("False"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ColorPickerSessionWithoutChangeHasNoUndoStep()
    {
        // Two applied sessions, so the recent colors have more than one entry
        var colorPicker = _OpenColorPicker();
        colorPicker.ClickPaletteItem("Red 500");
        colorPicker.Close();
        var redColor = _GetLayerColor();
        colorPicker.Open();
        colorPicker.ClickPaletteItem("Green 500");
        colorPicker.Close();

        // Open and close without change
        colorPicker.Open();
        var recentColors = Pipe.GetValue("$Context.RecentUsedColors");
        Assert.That(colorPicker.RecentItems.Count, Is.GreaterThan(1));
        colorPicker.Close();
        Assert.That(Pipe.GetValue("$Context.RecentUsedColors"), Is.EqualTo(recentColors));

        // One undo goes back to the session before
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        MainWindow.Ribbon.ClickButton("Undo");
        Assert.That(_GetLayerColor(), Is.EqualTo(redColor));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ColorPickerEscapeRevertsSession()
    {
        var originalColor = _GetLayerColor();
        var colorPicker = _OpenColorPicker();
        var recentColors = Pipe.GetValue("$Context.RecentUsedColors");

        colorPicker.ClickPaletteItem("Red 500");
        colorPicker.ClickPaletteItem("Green 500");
        Assert.That(_GetLayerColor(), Is.Not.EqualTo(originalColor));

        colorPicker.Cancel();
        Assert.That(colorPicker.IsOpen, Is.False);
        Assert.That(_GetLayerColor(), Is.EqualTo(originalColor));
        Assert.That(Pipe.GetValue("$Context.UndoHandler.CanUndo"), Is.EqualTo("False"));
        Assert.That(Pipe.GetValue("$Context.RecentUsedColors"), Is.EqualTo(recentColors));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ColorPickerRecentColors()
    {
        var colorPicker = _OpenColorPicker();
        var paletteItems = colorPicker.PaletteItems;

        // Apply more colors than the list can hold
        for (int i = 0; i < 27; i++)
        {
            colorPicker.ClickPaletteItem(i);
            colorPicker.Close();
            colorPicker.Open();
        }

        Assert.That(Pipe.GetValue("$Context.RecentUsedColors.Count"), Is.EqualTo("26"));
        var recentItems = colorPicker.RecentItems;
        Assert.That(recentItems.Count, Is.EqualTo(26));

        // Last applied first
        Assert.That(recentItems[0], Is.EqualTo(paletteItems[26]));
        Assert.That(recentItems[25], Is.EqualTo(paletteItems[1]));

        // Selecting a recent color applies it and moves it to the front
        colorPicker.ClickRecentItem(5);
        Assert.That(_GetLayerColor(), Is.EqualTo(new Color(ColorPickerAdaptor.HexOf(paletteItems[21])).ToString()));
        colorPicker.Close();
        colorPicker.Open();
        Assert.That(colorPicker.RecentItems[0], Is.EqualTo(paletteItems[21]));
        colorPicker.Close();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ColorPickerShowsColorName()
    {
        var colorPicker = _OpenColorPicker();
        colorPicker.ClickPaletteItem("Blue 600");
        colorPicker.Close();
        Assert.That(colorPicker.Text, Is.EqualTo("Blue 600"));

        // Close to Gray 300 (#BEBEBE)
        colorPicker.Open();
        colorPicker.SelectTab("CustomTab");
        colorPicker.EnterValue("HexInput", "#BDBDBD");
        colorPicker.Close();
        Assert.That(colorPicker.Text, Is.EqualTo("≈ Gray 300"));

        colorPicker.Open();
        // Far from every palette color, which are capped in saturation
        colorPicker.EnterValue("HexInput", "#FF00FF");
        colorPicker.Close();
        Assert.That(colorPicker.Text, Is.EqualTo("#FF00FF"));
    }

    //--------------------------------------------------------------------------------------------------

    ColorPickerAdaptor _OpenColorPicker()
    {
        // The button toggles the panel, it can still be open from the previous test
        if (!ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "LayerVisualPanel"))
        {
            MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
            MainWindow.Ribbon.ClickButton("ActiveLayerVisual");
        }
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "LayerVisualPanel"), Is.True);
        var visualPanel = new ContextMenuAdaptor(MainWindow, "LayerVisualPanel");
        var colorPicker = new ColorPickerAdaptor(MainWindow, visualPanel, "ColorPicker");
        colorPicker.Open();
        return colorPicker;
    }

    //--------------------------------------------------------------------------------------------------

    string _GetLayerColor()
    {
        return Pipe.GetValue("$Context.Layers.ActiveLayer.Color");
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