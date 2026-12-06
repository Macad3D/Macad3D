using System.Linq;
using System.Threading;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Application.Window;

[TestFixture]
public class DocumentExplorerTests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        _ClearFilterSettings();
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FilterByName()
    {
        TestDataGenerator.GenerateBodyReference(MainWindow);
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(2));

        MainWindow.Document.EnterValue("FilterStringBox", "box", true);
        Thread.Sleep(500); // Filter string is processed deferred
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(2));

        MainWindow.Document.EnterValue("FilterStringBox", "_1", true);
        Thread.Sleep(500); // Filter string is processed deferred
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(1));
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FilterByName_Reset()
    {
        TestDataGenerator.GenerateBodyReference(MainWindow);
        MainWindow.Document.EnterValue("FilterStringBox", "_1", true);
        Thread.Sleep(500); // Filter string is processed deferred
        Assert.That(MainWindow.Document.GetItems().Count() == 1);

        MainWindow.Document.Click("ResetNameFilter");
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(2));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FilterByName_ChangeName()
    {
        TestDataGenerator.GenerateBodyReference(MainWindow);
        MainWindow.Document.EnterValue("FilterStringBox", "_1", true);
        Thread.Sleep(500); // Filter string is processed deferred
        Assert.That(MainWindow.Document.GetItems().Count() == 1);

        var bodyPanel = MainWindow.PropertyView.FindPanelByClass("BodyPropertyPanel");
        Assert.That(bodyPanel, Is.Not.Null);
        bodyPanel.EnterValue("EntityName", "_1", true);

        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(2));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FilterVisible()
    {
        TestDataGenerator.GenerateBodyReference(MainWindow);

        var menu = _GetFilterMenu();
        menu.ClickMenuItem("FilterVisible");
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(1));

        menu = _GetFilterMenu();
        menu.ClickMenuItem("FilterVisible");
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(2));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FilterVisible_ChangeVisibility()
    {
        TestDataGenerator.GenerateBodyReference(MainWindow);
        MainWindow.Document.SelectItem("Box_1");

        var menu = _GetFilterMenu();
        menu.ClickMenuItem("FilterVisible");
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(1));

        var bodyPanel = MainWindow.PropertyView.FindPanelByClass("BodyPropertyPanel");
        Assert.That(bodyPanel, Is.Not.Null);
        bodyPanel.Click("VisibilityToggle");
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FilterActiveLayer()
    {
        TestDataGenerator.GenerateBodyReference(MainWindow);
        MainWindow.Layers.AddLayer();
        
        var bodyPanel = MainWindow.PropertyView.FindPanelByClass("BodyPropertyPanel");
        Assert.That(bodyPanel, Is.Not.Null);
        bodyPanel.SelectComboBoxItem("LayerBox", "Unnamed");
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(2));

        var menu = _GetFilterMenu();
        menu.ClickMenuItem("FilterActiveLayer");
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(1));
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FilterActiveLayer_ChangeActiveLayer()
    {
        TestDataGenerator.GenerateBodyReference(MainWindow);
        MainWindow.Layers.AddLayer();

        var menu = _GetFilterMenu();
        menu.ClickMenuItem("FilterActiveLayer");
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(0));

        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        MainWindow.Ribbon.SelectComboBoxItem("ActiveLayerSelect", "0");
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(2));

        var bodyPanel = MainWindow.PropertyView.FindPanelByClass("BodyPropertyPanel");
        Assert.That(bodyPanel, Is.Not.Null);
        bodyPanel.SelectComboBoxItem("LayerBox", "Unnamed");
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SortByName()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        var bodyPanel = MainWindow.PropertyView.FindPanelByClass("BodyPropertyPanel");
        Assert.That(bodyPanel, Is.Not.Null);
        bodyPanel.SetValue("EntityName", "Second");

        TestDataGenerator.GenerateBox(MainWindow);
        bodyPanel = MainWindow.PropertyView.FindPanelByClass("BodyPropertyPanel");
        Assert.That(bodyPanel, Is.Not.Null);
        bodyPanel.SetValue("EntityName", "Third");

        TestDataGenerator.GenerateBox(MainWindow);
        bodyPanel = MainWindow.PropertyView.FindPanelByClass("BodyPropertyPanel");
        Assert.That(bodyPanel, Is.Not.Null);
        bodyPanel.SetValue("EntityName", "First");

        MainWindow.Viewport.ClickRelative(0.1, 0.1); // Deselect
        Assert.That(MainWindow.Document.GetItems().Select(ti => ti.Text), Is.EqualTo(new []{"Second", "Third", "First"}).AsCollection);
        
        var menu = _GetFilterMenu();
        menu.ClickMenuItem("SortByName");
        Assert.That(MainWindow.Document.GetItems().Select(ti => ti.Text), Is.EqualTo(new []{"First", "Second", "Third"}).AsCollection);
        
        menu = _GetFilterMenu();
        menu.ClickMenuItem("SortDescending");
        Assert.That(MainWindow.Document.GetItems().Select(ti => ti.Text), Is.EqualTo(new []{"Third", "Second", "First"}).AsCollection);
    }

    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SortByType()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        TestDataGenerator.GenerateDatumPlane(MainWindow);
        TestDataGenerator.GenerateBox(MainWindow);
        MainWindow.Viewport.ClickRelative(0.1, 0.1); // Deselect

        Assert.That(MainWindow.Document.GetItems().Select(ti => ti.Text), Is.EqualTo(new []{"Box_1", "DatumPlane_1", "Box_2"}).AsCollection);
        
        var menu = _GetFilterMenu();
        menu.ClickMenuItem("SortByType");
        Assert.That(MainWindow.Document.GetItems().Select(ti => ti.Text), Is.EqualTo(new []{"Box_1", "Box_2", "DatumPlane_1"}).AsCollection);
        
        menu = _GetFilterMenu();
        menu.ClickMenuItem("SortDescending");
        Assert.That(MainWindow.Document.GetItems().Select(ti => ti.Text), Is.EqualTo(new []{"DatumPlane_1", "Box_2", "Box_1"}).AsCollection);
    }

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void SortByType_Exclusive()
    {
        var menu = _GetFilterMenu();
        Assert.That(menu.IsMenuItemChecked("SortByName"), Is.False);
        Assert.That(menu.IsMenuItemChecked("SortByType"), Is.False);
        menu.ClickMenuItem("SortByName");
        menu = _GetFilterMenu();
        Assert.That(menu.IsMenuItemChecked("SortByName"), Is.True);
        Assert.That(menu.IsMenuItemChecked("SortByType"), Is.False);
        menu.ClickMenuItem("SortByType");
        menu = _GetFilterMenu();
        Assert.That(menu.IsMenuItemChecked("SortByName"), Is.False);
        Assert.That(menu.IsMenuItemChecked("SortByType"), Is.True);
        menu.ClickMenuItem("SortByType");
        menu = _GetFilterMenu();
        Assert.That(menu.IsMenuItemChecked("SortByName"), Is.False);
        Assert.That(menu.IsMenuItemChecked("SortByType"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ZoomToFitOnBodyDoubleClick()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        var bodyPanel = MainWindow.PropertyView.FindPanelByClass("BodyPropertyPanel");
        Assert.That(bodyPanel, Is.Not.Null);
        bodyPanel.EnterValue("PositionX", 5.0);
        TestDataGenerator.GenerateCylinder(MainWindow);

        var lastX = Pipe.GetValue<double>("$Context.ViewportController.Viewport.EyePoint.X");
        var lastY = Pipe.GetValue<double>("$Context.ViewportController.Viewport.EyePoint.Y");
        var lastZ = Pipe.GetValue<double>("$Context.ViewportController.Viewport.EyePoint.Z");

        MainWindow.Document.Click("Box_1", doubleClick: true);

        Assert.That(Pipe.GetValue<double>("$Context.ViewportController.Viewport.EyePoint.X"), Is.Not.EqualTo(lastX));
        Assert.That(Pipe.GetValue<double>("$Context.ViewportController.Viewport.EyePoint.Y"), Is.Not.EqualTo(lastY));
        Assert.That(Pipe.GetValue<double>("$Context.ViewportController.Viewport.EyePoint.Z"), Is.Not.EqualTo(lastZ));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PanToCenterOnEntityDoubleClick()
    {
        TestDataGenerator.GenerateDatumPlane(MainWindow);
        var datumPlanePanel = MainWindow.PropertyView.FindPanelByClass("DatumPlanePropertyPanel");
        Assert.That(datumPlanePanel, Is.Not.Null);
        datumPlanePanel.EnterValue("PositionX", 5.0);
        TestDataGenerator.GenerateCylinder(MainWindow);

        var lastX = Pipe.GetValue<double>("$Context.ViewportController.Viewport.EyePoint.X");

        MainWindow.Document.Click("DatumPlane_1", doubleClick: true);

        Assert.That(Pipe.GetValue<double>("$Context.ViewportController.Viewport.EyePoint.X"), Is.Not.EqualTo(lastX));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MultiSelectFilteredEntity()
    {
        // Scenario: Select a body in the viewport, which is in a not active filter. Then select another body additionally
        // in the Document Explorer. Filter by layer must be active.
        var menu = _GetFilterMenu();
        menu.ClickMenuItem("FilterActiveLayer");
        
        TestDataGenerator.GenerateBox(MainWindow);
        var layerPanel = MainWindow.Layers;
        var layerItem = layerPanel.AddLayer();
        layerItem.Click(true);
        TestDataGenerator.GenerateCylinder(MainWindow);

        MainWindow.Viewport.ClickRelative(0.3, 0.1);
        Keyboard.Press(VirtualKeyShort.SHIFT);
        MainWindow.Document.SelectItem(0);
        Keyboard.Release(VirtualKeyShort.SHIFT);
        Assert.That(Pipe.GetValue<int>("$Context.WorkspaceController.Selection.SelectedEntities.Count"), Is.EqualTo(1));

        MainWindow.Viewport.ClickRelative(0.3, 0.1);
        Keyboard.Press(VirtualKeyShort.CONTROL);
        MainWindow.Document.SelectItem(0);
        Keyboard.Release(VirtualKeyShort.CONTROL);
        Assert.That(Pipe.GetValue<int>("$Context.WorkspaceController.Selection.SelectedEntities.Count"), Is.EqualTo(2));
    }

    //--------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------

    #region Helper

    ContextMenuAdaptor _GetFilterMenu()
    {
        MainWindow.Document.Click("FilterMenu");
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "DocumentFilterContextMenu"), Is.True);
        var menu = new ContextMenuAdaptor(MainWindow, "DocumentFilterContextMenu");
        return menu;
    }

    //--------------------------------------------------------------------------------------------------

    void _ClearFilterSettings()
    {
        var menu = _GetFilterMenu();
        if (menu.IsMenuItemChecked("SortByName"))
        {
            menu.ClickMenuItem("SortByName");
            menu = _GetFilterMenu();
        }
        if (menu.IsMenuItemChecked("SortByType"))
        {
            menu.ClickMenuItem("SortByType");
            menu = _GetFilterMenu();
        }
        if (menu.IsMenuItemChecked("SortDescending"))
        {
            menu.ClickMenuItem("SortDescending");
            menu = _GetFilterMenu();
        }
        if (menu.IsMenuItemChecked("FilterVisible"))
        {
            menu.ClickMenuItem("FilterVisible");
            menu = _GetFilterMenu();
        }
        if (menu.IsMenuItemChecked("FilterActiveLayer"))
        {
            menu.ClickMenuItem("FilterActiveLayer");
            menu = _GetFilterMenu();
        }
        Pipe.TypeKey(VirtualKeyShort.ESCAPE); // Close menu
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

}