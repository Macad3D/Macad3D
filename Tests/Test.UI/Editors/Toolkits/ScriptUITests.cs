using System.IO;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Toolkits;

[TestFixture]
public class ScriptUITests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RunScript()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);

        // Abort file window
        MainWindow.Ribbon.ClickButton("RunScript");
        var fileDlg = new FileDialogAdaptor(MainWindow);
        Assert.That(fileDlg.Title, Is.EqualTo("Open Script..."));
        fileDlg.Close();

        // Select
        MainWindow.Ribbon.ClickButton("RunScript");
        fileDlg = new FileDialogAdaptor(MainWindow);
        Assert.That(fileDlg.Title, Is.EqualTo("Open Script..."));
        fileDlg.Load(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UnitTests\SourceData\Scripts\CreateBoxBody.csx"));

        // Check for body
        Assert.That(Pipe.GetValue<int>("$Context.Document.EntityCount"), Is.EqualTo(1));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RunScriptError()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);

        MainWindow.Ribbon.ClickButton("RunScript");
        var fileDlg = new FileDialogAdaptor(MainWindow);
        Assert.That(fileDlg.Title, Is.EqualTo("Open Script..."));
        fileDlg.Load(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UnitTests\SourceData\Scripts\CompilerError.csx"));

        Assert.That(TaskDialogAdaptor.IsTaskDialogOpen(MainWindow), Is.True);
        var errordlg = new TaskDialogAdaptor(MainWindow);
        Assert.That(errordlg.Title, Is.EqualTo("Run script failed"));
        errordlg.Close();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ScriptAddToMru()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        MainWindow.Ribbon.ClickButton("RunScript");
        var fileDlg = new FileDialogAdaptor(MainWindow);
        Assert.That(fileDlg.Title, Is.EqualTo("Open Script..."));
        fileDlg.Load(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UnitTests\SourceData\Scripts\CreateBoxBody.csx"));
        Assert.That(Pipe.GetValue<int>("$Context.Document.EntityCount"), Is.EqualTo(1));
            
        MainWindow.Ribbon.OpenSplitButtonMenu("RunScript");
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow), Is.True);
        var context = new ContextMenuAdaptor(MainWindow);
        context.ClickMenuItem("CreateBoxBody");
        Assert.That(Pipe.GetValue<int>("$Context.Document.EntityCount"), Is.EqualTo(2));
    }

}