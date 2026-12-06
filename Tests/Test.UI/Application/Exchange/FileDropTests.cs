using System.IO;
using System.Linq;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Application.Exchange;

[TestFixture]
public class FileDropTests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
        TestDataGenerator.GenerateBox(MainWindow);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CancelTaskDialog()
    {
        string path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UITests\SourceData\ImprintRingFace.brep"));
        Assert.That(MainWindow.SendFileDrop(path));

        var dlg = new TaskDialogAdaptor(MainWindow);
        Assert.That(dlg, Is.Not.Null);
        Assert.That(dlg.Title,  Is.EqualTo("Import Data") );

        dlg.ClickButton(TaskDialogAdaptor.Button.Cancel);

        // Check that box is still there
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(1));
        Assert.That(MainWindow.Document.GetItems().First().Name, Is.EqualTo("Box_1"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ImportMerged()
    {
        string path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UITests\SourceData\ImprintRingFace.brep"));
        Assert.That(MainWindow.SendFileDrop(path));

        var dlg = new TaskDialogAdaptor(MainWindow);
        Assert.That(dlg, Is.Not.Null);
        Assert.That(dlg.Title, Is.EqualTo("Import Data"));

        dlg.ClickButton(TaskDialogAdaptor.Button.Command2);

        // Check that data was imported
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(2));

        // Undo action
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        MainWindow.Ribbon.ClickButton("Undo");
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(1));
        Assert.That(MainWindow.Document.GetItems().First().Name, Is.EqualTo("Box_1"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ImportToNewModel()
    {
        string path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UITests\SourceData\ImprintRingFace.brep"));
        Assert.That(MainWindow.SendFileDrop(path));

        var dlg = new TaskDialogAdaptor(MainWindow);
        Assert.That(dlg, Is.Not.Null);
        Assert.That(dlg.Title, Is.EqualTo("Import Data"));

        dlg.ClickButton(TaskDialogAdaptor.Button.Command1);

        // Save model?
        dlg = new TaskDialogAdaptor(MainWindow);
        Assert.That(dlg, Is.Not.Null);
        Assert.That(dlg.Title, Is.EqualTo("Unsaved Changes"));
        dlg.ClickButton(TaskDialogAdaptor.Button.No);

        // Check that button box is not there
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(1));
        Assert.That(MainWindow.Document.GetItems().First().Name, Is.EqualTo("ImprintRingFace"));

        // Undo action not available, box is not there
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        MainWindow.Ribbon.ClickButton("Undo");
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ImportToNewModelCancelSave()
    {
        string path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UITests\SourceData\ImprintRingFace.brep"));
        Assert.That(MainWindow.SendFileDrop(path));

        var dlg = new TaskDialogAdaptor(MainWindow);
        Assert.That(dlg, Is.Not.Null);
        Assert.That(dlg.Title, Is.EqualTo("Import Data"));

        dlg.ClickButton(TaskDialogAdaptor.Button.Command1);

        // Save model?
        dlg = new TaskDialogAdaptor(MainWindow);
        Assert.That(dlg, Is.Not.Null);
        Assert.That(dlg.Title, Is.EqualTo("Unsaved Changes"));

        dlg.ClickButton(TaskDialogAdaptor.Button.Cancel, false);

        // Check that box is still there
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(1));
        Assert.That(MainWindow.Document.GetItems().First().Name, Is.EqualTo("Box_1"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LoadModel()
    {
        string path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UITests\SourceData\Cylinder.model"));
        Assert.That(MainWindow.SendFileDrop(path));

        // Save model?
        var dlg = new TaskDialogAdaptor(MainWindow);
        Assert.That(dlg, Is.Not.Null);
        Assert.That(dlg.Title, Is.EqualTo("Unsaved Changes"));
        dlg.ClickButton(TaskDialogAdaptor.Button.No);

        // Check that box is not selectable anymore
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(1));
        Assert.That(MainWindow.Document.GetItems().First().Name, Is.EqualTo("Cylinder"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LoadModelCancelSave()
    {
        string path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UITests\SourceData\Cylinder.model"));
        Assert.That(MainWindow.SendFileDrop(path));

        // Save model?
        var dlg = new TaskDialogAdaptor(MainWindow);
        Assert.That(dlg, Is.Not.Null);
        Assert.That(dlg.Title, Is.EqualTo("Unsaved Changes"));
        dlg.ClickButton(TaskDialogAdaptor.Button.Cancel);

        // Check that box is still here
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(1));
        Assert.That(MainWindow.Document.GetItems().First().Name, Is.EqualTo("Box_1"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ImportToSketch()
    {
        string path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UITests\SourceData\ImportSketch.dxf"));
        Assert.That(MainWindow.SendFileDrop(path));
            
        var dlg = new WindowAdaptor(MainWindow, "ExchangerSettings");
        Assert.That(dlg, Is.Not.Null);
        dlg.Click("Ok");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);

        // Check that data was imported
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(2));

        // Undo action
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        MainWindow.Ribbon.ClickButton("Undo");

        // Check that box is still here
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(1));
        Assert.That(MainWindow.Document.GetItems().First().Name, Is.EqualTo("Box_1"));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ImportToSketchCanceled()
    {
        string path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UITests\SourceData\ImportSketch.dxf"));
        Assert.That(MainWindow.SendFileDrop(path));
            
        var dlg = new WindowAdaptor(MainWindow, "ExchangerSettings");
        Assert.That(dlg, Is.Not.Null);
        dlg.Click("Cancel");
        Assert.That(WindowAdaptor.IsWindowOpen(MainWindow, "ExchangerSettings"), Is.False);

        // Check that box is still alone
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(1));
        Assert.That(MainWindow.Document.GetItems().First().Name, Is.EqualTo("Box_1"));
    }
}