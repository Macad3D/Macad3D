using System.Linq;
using FlaUI.Core.WindowsAPI;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Application.Edit;

[TestFixture]
public class TopologyEditTests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DeleteBodyTest()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        Pipe.TypeKey(VirtualKeyShort.DELETE);

        // Check that box is away
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void DeleteBodyViaRibbon()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        Assert.That(MainWindow.Ribbon.IsEnabled("Delete"), Is.True);
        MainWindow.Ribbon.ClickButton("Delete");

        // Check that box is away
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(0));
        Assert.That(MainWindow.Ribbon.IsEnabled("Delete"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Duplicate()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        Assert.That(MainWindow.Ribbon.IsEnabled("Duplicate"), Is.True);
        MainWindow.Ribbon.ClickButton("Duplicate");

        // Check that box is duplicated
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(2));
        Assert.That(MainWindow.Document.GetSelectedItems().Count(), Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void DuplicateReuseBodyReference()
    {
        TestDataGenerator.GenerateBodyReference(MainWindow);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        Assert.That(MainWindow.Ribbon.IsEnabled("Duplicate"), Is.True);
        MainWindow.Ribbon.ClickButton("Duplicate");

        var dlg = new TaskDialogAdaptor(MainWindow);
        Assert.That(dlg, Is.Not.Null);
        Assert.That(dlg.Title,  Is.EqualTo("Foreign Body References") );
        dlg.ClickButton(TaskDialogAdaptor.Button.Command1);

        // Check that box is duplicated
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(3));
        Assert.That(MainWindow.Document.GetSelectedItems().Count(), Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void DuplicateCloneBodyReference()
    {
        TestDataGenerator.GenerateBodyReference(MainWindow);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        Assert.That(MainWindow.Ribbon.IsEnabled("Duplicate"), Is.True);
        MainWindow.Ribbon.ClickButton("Duplicate");

        var dlg = new TaskDialogAdaptor(MainWindow);
        Assert.That(dlg, Is.Not.Null);
        Assert.That(dlg.Title,  Is.EqualTo("Foreign Body References") );
        dlg.ClickButton(TaskDialogAdaptor.Button.Command2);

        // Check that box is duplicated
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(4));
        Assert.That(MainWindow.Document.GetSelectedItems().Count(), Is.EqualTo(1));
    }
        
    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void DuplicateCancelBodyReferenceDialog()
    {
        TestDataGenerator.GenerateBodyReference(MainWindow);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        Assert.That(MainWindow.Ribbon.IsEnabled("Duplicate"), Is.True);
        MainWindow.Ribbon.ClickButton("Duplicate");

        var dlg = new TaskDialogAdaptor(MainWindow);
        Assert.That(dlg, Is.Not.Null);
        Assert.That(dlg.Title,  Is.EqualTo("Foreign Body References") );
        dlg.Close();

        // Check that box is not duplicated
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CopyToAndPasteFromClipboard()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        Assert.That(MainWindow.Ribbon.IsEnabled("CopyClipboard"), Is.True);
        MainWindow.Ribbon.ClickButton("CopyClipboard");
        Assert.That(MainWindow.Ribbon.IsEnabled("PasteClipboard"), Is.True);
        MainWindow.Ribbon.ClickButton("PasteClipboard");

        // Check that box is duplicated
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(2));
        Assert.That(MainWindow.Document.GetSelectedItems().Count(), Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CutToAndPasteFromClipboard()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        Assert.That(MainWindow.Ribbon.IsEnabled("CutClipboard"), Is.True);
        MainWindow.Ribbon.ClickButton("CutClipboard");
        Assert.That(MainWindow.Ribbon.IsEnabled("PasteClipboard"), Is.True);
        MainWindow.Ribbon.ClickButton("PasteClipboard");

        // Check that box exists only once
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(1));
        Assert.That(MainWindow.Document.GetSelectedItems().Count(), Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CopyPasteWithBodyReference()
    {
        TestDataGenerator.GenerateBodyReference(MainWindow);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        Assert.That(MainWindow.Ribbon.IsEnabled("CopyClipboard"), Is.True);
        MainWindow.Ribbon.ClickButton("CopyClipboard");
        Assert.That(MainWindow.Ribbon.IsEnabled("PasteClipboard"), Is.True);
        MainWindow.Ribbon.ClickButton("PasteClipboard");

        var dlg = new TaskDialogAdaptor(MainWindow);
        Assert.That(dlg, Is.Not.Null);
        Assert.That(dlg.Title,  Is.EqualTo("Foreign Body References") );
        dlg.ClickButton(TaskDialogAdaptor.Button.Command1);

        // Check that box is duplicated
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(3));
        Assert.That(MainWindow.Document.GetSelectedItems().Count(), Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CutPasteWithBodyReference()
    {
        TestDataGenerator.GenerateBodyReference(MainWindow);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        Assert.That(MainWindow.Ribbon.IsEnabled("CutClipboard"), Is.True);
        MainWindow.Ribbon.ClickButton("CutClipboard");

        MainWindow.Document.SelectItem("Box_1");
        MainWindow.Ribbon.ClickButton("Delete");

        Assert.That(MainWindow.Ribbon.IsEnabled("PasteClipboard"), Is.True);
        MainWindow.Ribbon.ClickButton("PasteClipboard");

        Assert.That(TaskDialogAdaptor.IsTaskDialogOpen(MainWindow), Is.False);

        // Check that box is duplicated
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(2));
        Assert.That(MainWindow.Document.GetSelectedItems().Count(), Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void CopyWithBodyReferenceToNewModel()
    {
        TestDataGenerator.GenerateBodyReference(MainWindow);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        Assert.That(MainWindow.Ribbon.IsEnabled("CutClipboard"), Is.True);
        MainWindow.Ribbon.ClickButton("CutClipboard");

        Reset(); // Creates new model

        Assert.That(MainWindow.Ribbon.IsEnabled("PasteClipboard"), Is.True);
        MainWindow.Ribbon.ClickButton("PasteClipboard");

        Assert.That(TaskDialogAdaptor.IsTaskDialogOpen(MainWindow), Is.False);

        // Check that box is duplicated
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(2));
        Assert.That(MainWindow.Document.GetSelectedItems().Count(), Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

}