using FlaUI.Core.WindowsAPI;
using Macad.Test.UI.Framework;
using NUnit.Framework;
using System;
using System.IO;

namespace Macad.Test.UI.Editors.Toolkits;

[TestFixture]
public class EtchingMaskUITests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    public void GenerateBox()
    {
        // Start tool
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateBox");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBox"), Is.True);

        // Three point creation
        var viewport = MainWindow.Viewport;
        viewport.ClickRelative(0.2, 0.2);
        viewport.ClickRelative(0.8, 0.8);
        viewport.ClickRelative(0.8, 0.7);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ToolStartAndStop()
    {
        var viewport = MainWindow.Viewport;

        // Create box
        GenerateBox();

        // Click button to start tool
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        MainWindow.Ribbon.ClickButton("CreateEtchingMask");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateEtchingMask"), Is.True);

        Assert.That(Pipe.GetValue("$Context.WorkspaceController.CurrentTool.Id"), Is.EqualTo("\"EtchingMaskEditTool\""));
        var propPanel = MainWindow.PropertyView.FindPanelByClass("EtchingMaskPropertyPanel");
        Assert.That(propPanel, Is.Not.Null);

        // Click button to stop tool
        MainWindow.Ribbon.ClickButton("CreateEtchingMask");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateEtchingMask"), Is.False);

        Assert.That(Pipe.GetValue("$Context.WorkspaceController.CurrentTool"), Is.EqualTo("?null"));
        propPanel = MainWindow.PropertyView.FindPanelByClass("EtchingMaskPropertyPanel");
        Assert.That(propPanel, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Export()
    {
        // Create box
        GenerateBox();

        // Click button to start tool
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        MainWindow.Ribbon.ClickButton("CreateEtchingMask");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateEtchingMask"), Is.True);

        Assert.That(Pipe.GetValue("$Context.WorkspaceController.CurrentTool.Id"), Is.EqualTo("\"EtchingMaskEditTool\""));
        var propPanel = MainWindow.PropertyView.FindPanelByClass("EtchingMaskPropertyPanel");
        Assert.That(propPanel, Is.Not.Null);

        propPanel.Click("ExportVectorFile");
            
        var fileDlg = new FileDialogAdaptor(MainWindow);
        Assert.That(fileDlg.Title, Is.EqualTo("Export..."));

        var path = Path.Combine(FileDialogAdaptor.GetTempPath(), "ExportedEtchingMask.svg");
        fileDlg.Save(path, checkFile: false);

        var settingsDlg = new WindowAdaptor(MainWindow, "ExchangerSettings");
        settingsDlg.Click("Ok");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);
        FileDialogAdaptor.CheckFileExists(path);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReselectBaseFace()
    {
        var viewport = MainWindow.Viewport;

        // Create box
        GenerateBox();

        // Click button to start tool
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        MainWindow.Ribbon.ClickButton("CreateEtchingMask");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateEtchingMask"), Is.True);

        Assert.That(Pipe.GetValue("$Context.WorkspaceController.CurrentTool.Id"), Is.EqualTo("\"EtchingMaskEditTool\""));
        var propPanel = MainWindow.PropertyView.FindPanelByClass("EtchingMaskPropertyPanel");
        Assert.That(propPanel, Is.Not.Null);
        Assert.That(MainWindow.PropertyView.GetPanelCount(), Is.EqualTo(4));

        // Complete reselection
        propPanel.Click("ReselectBaseFace");
        Assert.That(propPanel.IsChecked("ReselectBaseFace"), Is.True);
        viewport.ClickRelative(0.5, 0.5);
        Assert.That(propPanel.IsChecked("ReselectBaseFace"), Is.False);
        Assert.That(MainWindow.PropertyView.GetPanelCount(), Is.EqualTo(4));

        // Cancel by button
        propPanel.Click("ReselectBaseFace");
        Assert.That(propPanel.IsChecked("ReselectBaseFace"), Is.True);
        propPanel.Click("ReselectBaseFace");
        Assert.That(propPanel.IsChecked("ReselectBaseFace"), Is.False);
        Assert.That(MainWindow.PropertyView.GetPanelCount(), Is.EqualTo(4));

        // Cancel by Escape, tool should still be active
        propPanel.Click("ReselectBaseFace");
        Assert.That(propPanel.IsChecked("ReselectBaseFace"), Is.True);
        viewport.ClickRelative(0.1, 0.1);
        Pipe.TypeKey(VirtualKeyShort.ESCAPE);
        Assert.That(Pipe.GetValue("$Context.WorkspaceController.CurrentTool.Id"), Is.EqualTo("\"EtchingMaskEditTool\""));
        Assert.That(propPanel.IsChecked("ReselectBaseFace"), Is.False);
        Assert.That(MainWindow.PropertyView.GetPanelCount(), Is.EqualTo(4));

        // Second Escape cancels tool
        Pipe.TypeKey(VirtualKeyShort.ESCAPE);
        Assert.That(Pipe.GetValue("$Context.WorkspaceController.CurrentTool"), Is.EqualTo("?null"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void HidePanels()
    {
        // Create box
        GenerateBox();

        // Click button to start tool
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        MainWindow.Ribbon.ClickButton("CreateEtchingMask");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateEtchingMask"), Is.True);

        Assert.That(Pipe.GetValue("$Context.WorkspaceController.CurrentTool.Id"), Is.EqualTo("\"EtchingMaskEditTool\""));
        var propPanel = MainWindow.PropertyView.FindPanelByClass("EtchingMaskPropertyPanel");
        Assert.That(propPanel, Is.Not.Null);
        Assert.That(propPanel.IsCollapsed(), Is.False);

        var boxPropPanel = MainWindow.PropertyView.FindPanelByClass("BoxPropertyPanel");
        Assert.That(boxPropPanel, Is.Null);
            
        var bodyShapePropPanel = MainWindow.PropertyView.FindPanelByClass("BodyShapePropertyPanel");
        Assert.That(bodyShapePropPanel, Is.Null);

        var bodyPropPanel = MainWindow.PropertyView.FindPanelByClass("BodyPropertyPanel");
        Assert.That(bodyPropPanel, Is.Not.Null);
        Assert.That(bodyPropPanel.IsCollapsed(), Is.False);

        // Cancel tool
        Pipe.TypeKey(VirtualKeyShort.ESCAPE);
        Assert.That(Pipe.GetValue("$Context.WorkspaceController.CurrentTool"), Is.EqualTo("?null"));

        boxPropPanel = MainWindow.PropertyView.FindPanelByClass("BoxPropertyPanel");
        Assert.That(boxPropPanel, Is.Not.Null);
        Assert.That(boxPropPanel.IsCollapsed(), Is.False);

        bodyShapePropPanel = MainWindow.PropertyView.FindPanelByClass("BodyShapePropertyPanel");
        Assert.That(bodyShapePropPanel, Is.Not.Null);
        Assert.That(bodyShapePropPanel.IsCollapsed(), Is.False);

        Assert.That(bodyPropPanel.IsCollapsed(), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ChangeReferencedShape()
    {
        // Create box
        GenerateBox();
        Guid boxGuid = Pipe.GetValue<Guid>("$Selected.Shape.Guid");

        // Click button to start tool
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        MainWindow.Ribbon.ClickButton("CreateEtchingMask");

        var propPanel = MainWindow.PropertyView.FindPanelByClass("EtchingMaskPropertyPanel");
        Assert.That(propPanel, Is.Not.Null);
        propPanel.Click("ShapeGuidSelectButton");
        var buttonMenu = MainWindow.FindContextMenu();
        Assert.That(buttonMenu, Is.Not.Null);
        buttonMenu.ClickMenuItem("SelectCurrent");
        Assert.That(Pipe.GetValue<Guid>("$Selected.Components.[0].ShapeGuid"), Is.EqualTo(boxGuid));

        propPanel.Click("ShapeGuidSelectButton");
        buttonMenu = MainWindow.FindContextMenu();
        Assert.That(buttonMenu, Is.Not.Null);
        buttonMenu.ClickMenuItem("SelectTop");
        Assert.That(Pipe.GetValue("$Selected.Components.[0].ShapeGuid"), Is.EqualTo("?null"));
    }

    //--------------------------------------------------------------------------------------------------

}