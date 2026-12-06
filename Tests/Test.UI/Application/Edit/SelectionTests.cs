using System.Linq;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Application.Edit;

[TestFixture]
public class SelectionTests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SyncAfterDuplicate()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        Assert.That(MainWindow.Ribbon.IsEnabled("Duplicate"), Is.True);
        MainWindow.Ribbon.ClickButton("Duplicate");

        // Check that box is duplicated
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(2));
        Assert.That(MainWindow.Document.GetSelectedItems().Count(), Is.EqualTo(1));

        // Select first item
        MainWindow.Document.SelectItem("Box_1");

        // Only one item should be selected
        Assert.That(MainWindow.Document.GetSelectedItems().Count(), Is.EqualTo(1));
        Assert.That(Pipe.GetValue<string>("$Selected.Name"), Is.EqualTo("Box_1"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RubberbandMode()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        MainWindow.Ribbon.ClickButton("RubberbandMode");
        var menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("RubberbandModeRectangle");
        Assert.That(Pipe.GetValue("$Context.EditorState.RubberbandSelectionMode"), Is.EqualTo("Rectangle"));

        MainWindow.Ribbon.ClickButton("RubberbandMode");
        menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("RubberbandModeFreehand");
        Assert.That(Pipe.GetValue("$Context.EditorState.RubberbandSelectionMode"), Is.EqualTo("Freehand"));

        var boolState = Pipe.GetValue<bool>("$Context.EditorState.RubberbandIncludeTouched");
        MainWindow.Ribbon.ClickButton("RubberbandMode");
        menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("RubberbandIncludeTouched");
        Assert.That(Pipe.GetValue<bool>("$Context.EditorState.RubberbandIncludeTouched"), Is.EqualTo(!boolState));
        MainWindow.Ribbon.ClickButton("RubberbandMode");
        menu = new ContextMenuAdaptor(MainWindow);
        menu.ClickMenuItem("RubberbandIncludeTouched");
        Assert.That(Pipe.GetValue<bool>("$Context.EditorState.RubberbandIncludeTouched"), Is.EqualTo(boolState));
    }
}