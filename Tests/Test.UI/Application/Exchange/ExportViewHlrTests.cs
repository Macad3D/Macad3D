using System.IO;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Application.Exchange;

[TestFixture]
public class ExportViewHlrTests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
        TestDataGenerator.GenerateBox(MainWindow);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExportHlrAsSvg()
    {
        var path = Path.Combine(FileDialogAdaptor.GetTempPath(), "hlr.svg");

        // Do Export
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        MainWindow.Ribbon.ClickButton("ExportViewHlr");
        var dlg = new WindowAdaptor(MainWindow, "ExportDrawingDialog");

        _SaveSvgFromExportDialog(dlg, path);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExportHlrCancelSettings()
    {
        var path = Path.Combine(FileDialogAdaptor.GetTempPath(), "hlr.svg");

        // Cancel export settings
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        MainWindow.Ribbon.ClickButton("ExportViewHlr");
        var dlg = new WindowAdaptor(MainWindow, "ExportDrawingDialog");
        dlg.Click("Ok");

        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.SelectFileType("*.svg");
        fileDlg.Save(path, checkFile:false);
        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.False);

        var settingsDlg = new WindowAdaptor(MainWindow, "ExchangerSettings");
        settingsDlg.Click("Cancel");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExportDrawingDialog"), Is.True);
        dlg.Click("Cancel");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExportDrawingDialog"), Is.False);

        Assert.That(File.Exists(path), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExportHlrCancelFileDlg()
    {
        // Cancel FileDlg
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        MainWindow.Ribbon.ClickButton("ExportViewHlr");
        var dlg = new WindowAdaptor(MainWindow, "ExportDrawingDialog");
        dlg.Click("Ok");

        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.ClickButton(FileDialogAdaptor.Button.Cancel);

        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.False);
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExportDrawingDialog"), Is.True);
        dlg.Click("Cancel");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExportDrawingDialog"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExportHlrCancel()
    {
        // Cancel dialog
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        MainWindow.Ribbon.ClickButton("ExportViewHlr");
        var dlg = new WindowAdaptor(MainWindow, "ExportDrawingDialog");
        dlg.Click("Cancel");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExportDrawingDialog"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExportHlrAsDxf()
    {
        var path = Path.Combine(FileDialogAdaptor.GetTempPath(), "hlr.dxf");

        // Do Export
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        MainWindow.Ribbon.ClickButton("ExportViewHlr");
        var dlg = new WindowAdaptor(MainWindow, "ExportDrawingDialog");
        dlg.Click("Ok");

        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.SelectFileType("*.dxf");
        fileDlg.Save(path, checkFile:false);
        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.False);

        dlg = new WindowAdaptor(MainWindow, "ExchangerSettings");
        dlg.Click("Ok");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExportDrawingDialog"), Is.False);

        FileDialogAdaptor.CheckFileExists(path);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExportSelectionOption()
    {
        TestDataGenerator.GenerateCylinder(MainWindow);
        var path1 = Path.Combine(FileDialogAdaptor.GetTempPath(), "hlr1.svg");
        var path2 = Path.Combine(FileDialogAdaptor.GetTempPath(), "hlr2.svg");
        var path3 = Path.Combine(FileDialogAdaptor.GetTempPath(), "hlr3.svg");

        // Box selected
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        MainWindow.Ribbon.ClickButton("ExportViewHlr");
        var dlg = new WindowAdaptor(MainWindow, "ExportDrawingDialog");
        Assert.That(dlg.Exists("IncludeSelectedElementsOnly"), Is.True);
        Assert.That(dlg.IsChecked("IncludeSelectedElementsOnly"), Is.True);
        _SaveSvgFromExportDialog(dlg, path1);

        // Box selected, option disabled
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        MainWindow.Ribbon.ClickButton("ExportViewHlr");
        dlg = new WindowAdaptor(MainWindow, "ExportDrawingDialog");
        Assert.That(dlg.Exists("IncludeSelectedElementsOnly"), Is.True);
        dlg.Click("IncludeSelectedElementsOnly");
        Assert.That(dlg.IsChecked("IncludeSelectedElementsOnly"), Is.False);
        _SaveSvgFromExportDialog(dlg, path2);
        Assert.That(new FileInfo(path1).Length, Is.LessThan(new FileInfo(path2).Length));

        // Box unselected
        MainWindow.Viewport.ClickRelative(0.1, 0.1);
        MainWindow.Ribbon.ClickButton("ExportViewHlr");
        dlg = new WindowAdaptor(MainWindow, "ExportDrawingDialog");
        Assert.That(dlg.Exists("IncludeSelectedElementsOnly"), Is.False);
        _SaveSvgFromExportDialog(dlg, path3);
        Assert.That(new FileInfo(path3).Length, Is.EqualTo(new FileInfo(path2).Length));
    }

    //--------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------

    void _SaveSvgFromExportDialog(WindowAdaptor dlg, string path1)
    {
        dlg.Click("Ok");
        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.SelectFileType("*.svg");
        fileDlg.Save(path1, checkFile: false);
        dlg = new WindowAdaptor(MainWindow, "ExchangerSettings");
        dlg.Click("Ok");
        FileDialogAdaptor.CheckFileExists(path1);
    }

    //--------------------------------------------------------------------------------------------------

}