using System.IO;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Application.Exchange;

[TestFixture]
public class ExportPipeDrawingTests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DisableWithoutPipeModifier()
    {
        TestDataGenerator.GenerateBox(MainWindow);
            
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        Assert.That(MainWindow.Ribbon.IsEnabled("ExportPipeDrawing"), Is.False);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Export()
    {
        var path = Path.Combine(FileDialogAdaptor.GetTempPath(), "pipe.svg");

        TestDataGenerator.GenerateSketch(MainWindow);
        MainWindow.Ribbon.ClickButton("CloseSketchEditor");

        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreatePipe"));
        MainWindow.Ribbon.ClickButton("CreatePipe");
            
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        Assert.That(MainWindow.Ribbon.IsEnabled("ExportPipeDrawing"), Is.True);
        MainWindow.Ribbon.ClickButton("ExportPipeDrawing");
        
        var exportDlg = new WindowAdaptor(MainWindow, "ExportDrawingDialog");
        exportDlg.Click("Ok");

        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.SelectFileType("*.svg");
        fileDlg.Save(path, checkFile:false);
        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.False);

        var dlg = new WindowAdaptor(MainWindow, "ExchangerSettings");
        dlg.Click("Ok");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExportDrawingDialog"), Is.False);

        Assert.That(File.Exists(path), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExportCancelSettings()
    {
        var path = Path.Combine(FileDialogAdaptor.GetTempPath(), "pipe.svg");

        TestDataGenerator.GenerateSketch(MainWindow);
        MainWindow.Ribbon.ClickButton("CloseSketchEditor");

        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreatePipe"));
        MainWindow.Ribbon.ClickButton("CreatePipe");
            
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        Assert.That(MainWindow.Ribbon.IsEnabled("ExportPipeDrawing"), Is.True);
        MainWindow.Ribbon.ClickButton("ExportPipeDrawing");

        var exportDlg = new WindowAdaptor(MainWindow, "ExportDrawingDialog");
        exportDlg.Click("Ok");

        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.SelectFileType("*.svg");
        fileDlg.Save(path, checkFile:false);
        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.False);

        var dlg = new WindowAdaptor(MainWindow, "ExchangerSettings");
        dlg.Click("Cancel");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExportDrawingDialog"), Is.True);
        exportDlg.Click("Cancel");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExportDrawingDialog"), Is.False);

        Assert.That(File.Exists(path), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExportCancelFileDlg()
    {
        TestDataGenerator.GenerateSketch(MainWindow);
        MainWindow.Ribbon.ClickButton("CloseSketchEditor");

        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreatePipe"));
        MainWindow.Ribbon.ClickButton("CreatePipe");
            
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        Assert.That(MainWindow.Ribbon.IsEnabled("ExportPipeDrawing"), Is.True);
        MainWindow.Ribbon.ClickButton("ExportPipeDrawing");

        var exportDlg = new WindowAdaptor(MainWindow, "ExportDrawingDialog");
        exportDlg.Click("Ok");

        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.ClickButton(FileDialogAdaptor.Button.Cancel);
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExportDrawingDialog"), Is.True);
        exportDlg.Click("Cancel");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExportDrawingDialog"), Is.False);
        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

}