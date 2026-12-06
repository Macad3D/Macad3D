using System.IO;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Application.Exchange;

[TestFixture]
public class SketchExchangerTests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExportSketchCancelFileDlg()
    {
        var path = Path.Combine(FileDialogAdaptor.GetTempPath(), "sketch.svg");
        System.IO.File.Delete(path);
        TestDataGenerator.GenerateSketch(MainWindow);

        // Do Export
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("SketchExchange");
        var menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("ExportAllToFile");

        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.Cancel();
        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.False);
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);

        Assert.That(System.IO.File.Exists(path), Is.False);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExportSketchToSvgCancelExchangerSettings()
    {
        var path = Path.Combine(FileDialogAdaptor.GetTempPath(), "sketch.svg");
        TestDataGenerator.GenerateSketch(MainWindow);

        // Do Export
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("SketchExchange");
        var menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("ExportAllToFile");

        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.SelectFileType("*.svg");
        fileDlg.Save(path, checkFile:false);
        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.False);

        var dlg = new WindowAdaptor(MainWindow, "ExchangerSettings");
        Assert.That(dlg, Is.Not.Null);
        dlg.Click("Cancel");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);

        Assert.That(System.IO.File.Exists(path), Is.False);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExportSketchToSvg()
    {
        var path = Path.Combine(FileDialogAdaptor.GetTempPath(), "sketch.svg");
        TestDataGenerator.GenerateSketch(MainWindow);

        // Do Export
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("SketchExchange");
        var menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("ExportAllToFile");

        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.SelectFileType("*.svg");
        fileDlg.Save(path, checkFile:false);
        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.False);

        var dlg = new WindowAdaptor(MainWindow, "ExchangerSettings");
        Assert.That(dlg, Is.Not.Null);
        dlg.Click("Ok");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);

        FileDialogAdaptor.CheckFileExists(path);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExportSketchToDxf()
    {
        var path = Path.Combine(FileDialogAdaptor.GetTempPath(), "sketch.dxf");
        TestDataGenerator.GenerateSketch(MainWindow);

        // Do Export
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("SketchExchange");
        var menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("ExportAllToFile");

        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.SelectFileType("*.dxf");
        fileDlg.Save(path, checkFile:false);
        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.False);

        var dlg = new WindowAdaptor(MainWindow, "ExchangerSettings");
        Assert.That(dlg, Is.Not.Null);
        dlg.Click("Ok");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);

        FileDialogAdaptor.CheckFileExists(path);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ImportSketchCancelFileDlg()
    {
        TestDataGenerator.GenerateSketch(MainWindow);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("SketchExchange");
        var menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("ImportFromFile");

        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.Cancel();
        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.False);
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);

        Assert.That(Pipe.GetValue<int>("$Sketch.Segments.Count"), Is.EqualTo(4));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ImportSketchCancelExchangerSettings()
    {
        string path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UITests\SourceData\ImportSketch.svg"));
        TestDataGenerator.GenerateSketch(MainWindow);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("SketchExchange");
        var menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("ImportFromFile");

        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.SelectFileType("*.svg");
        fileDlg.Load(path);
        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.False);

        var dlg = new WindowAdaptor(MainWindow, "ExchangerSettings");
        Assert.That(dlg, Is.Not.Null);
        dlg.Click("Cancel");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);

        Assert.That(Pipe.GetValue<int>("$Sketch.Segments.Count"), Is.EqualTo(4));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ImportSketchFromSvg()
    {
        string path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UITests\SourceData\ImportSketch.svg"));
        TestDataGenerator.GenerateSketch(MainWindow);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("SketchExchange");
        var menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("ImportFromFile");

        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.SelectFileType("*.svg");
        fileDlg.Load(path);
        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.False);

        var dlg = new WindowAdaptor(MainWindow, "ExchangerSettings");
        Assert.That(dlg, Is.Not.Null);
        dlg.Click("Ok");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);

        Assert.That(Pipe.GetValue<int>("$Sketch.Segments.Count"), Is.EqualTo(5));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReplaceSketchFromSvg()
    {
        string path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UITests\SourceData\ImportSketch.svg"));
        TestDataGenerator.GenerateSketch(MainWindow);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("SketchExchange");
        var menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("ReplaceFromFile");

        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.SelectFileType("*.svg");
        fileDlg.Load(path);
        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.False);

        var dlg = new WindowAdaptor(MainWindow, "ExchangerSettings");
        Assert.That(dlg, Is.Not.Null);
        dlg.Click("Ok");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);

        Assert.That(Pipe.GetValue<int>("$Sketch.Segments.Count"), Is.EqualTo(1));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ImportSketchFromDxf()
    {
        string path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UITests\SourceData\ImportSketch.dxf"));
        TestDataGenerator.GenerateSketch(MainWindow);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("SketchExchange");
        var menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("ImportFromFile");

        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.SelectFileType("*.dxf");
        fileDlg.Load(path);
        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.False);

        var dlg = new WindowAdaptor(MainWindow, "ExchangerSettings");
        Assert.That(dlg, Is.Not.Null);
        dlg.Click("Ok");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);

        Assert.That(Pipe.GetValue<int>("$Sketch.Segments.Count"), Is.EqualTo(5));
    }
                                       
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ImportIntoNewSketchSvg()
    {
        string path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UITests\SourceData\ImportSketch.svg"));

        MainWindow.Ribbon.ClickFileMenuItem("Exchange", "ImportFileToSketch");

        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.SelectFileType(".svg");
        fileDlg.Load(path);
        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.False);

        var dlg = new WindowAdaptor(MainWindow, "ExchangerSettings");
        Assert.That(dlg, Is.Not.Null);
        dlg.Click("Ok");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);

        Assert.That(Pipe.GetValue<int>("$Context.Document.EntityCount") > 0);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ImportIntoNewSketchDxf()
    {
        string path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UITests\SourceData\ImportSketch.dxf"));

        MainWindow.Ribbon.ClickFileMenuItem("Exchange", "ImportFileToSketch");

        var fileDlg = new FileDialogAdaptor(MainWindow);
        fileDlg.SelectFileType(".dxf");
        fileDlg.Load(path);
        Assert.That(FileDialogAdaptor.IsDialogOpen(MainWindow), Is.False);

        var dlg = new WindowAdaptor(MainWindow, "ExchangerSettings");
        Assert.That(dlg, Is.Not.Null);
        dlg.Click("Ok");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);

        Assert.That(Pipe.GetValue<int>("$Context.Document.EntityCount") > 0);
    }
}