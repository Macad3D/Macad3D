using FlaUI.Core.WindowsAPI;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Annotations;

[TestFixture]
public class SymbolUITests : UITestBase
{
    const string _Symbol = "$Context.WorkspaceController.CurrentEditor.SelectedItem.Annotation";

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    void _ClickTile(string name)
    {
        MainWindow.FindContextMenu().Click("Symbol-" + name);
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow), Is.False, "Menu is closed again");
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Places a Symbol beside a free point on the working plane with the running tool and ends it.
    /// </summary>
    void _Place()
    {
        Assert.That(MainWindow.Ribbon.IsChecked("AnnotateSymbol"), Is.True);
        MainWindow.Viewport.ClickRelative(0.3, 0.6);
        MainWindow.Viewport.ClickRelative(0.35, 0.4);
        Assert.That(MainWindow.Ribbon.IsChecked("AnnotateSymbol"), Is.True, "The tool repeats");
        Pipe.TypeKey(VirtualKeyShort.ESCAPE);
        Assert.That(MainWindow.Ribbon.IsChecked("AnnotateSymbol"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void StartFromTileAndButton()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Annotate);
        MainWindow.Ribbon.OpenSplitButtonMenu("AnnotateSymbol");
        _ClickTile("Drill");
        _Place();
        Assert.That(Pipe.GetValue<string>(_Symbol + ".SymbolName"), Is.EqualTo("Drill"));

        MainWindow.Ribbon.ClickButton("AnnotateSymbol");
        _Place();
        Assert.That(Pipe.GetValue<string>(_Symbol + ".SymbolName"), Is.EqualTo("Drill"));
        var setPanel = MainWindow.PropertyView.FindPanelByClass("AnnotationSetPropertyPanel");
        Assert.That(setPanel.GetListItemCount("AnnotationList"), Is.EqualTo(2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EditInThePropertyPanel()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Annotate);
        MainWindow.Ribbon.OpenSplitButtonMenu("AnnotateSymbol");
        _ClickTile("Cut");
        _Place();
        var panel = MainWindow.PropertyView.FindPanelByClass("SymbolPropertyPanel");
        Assert.That(panel, Is.Not.Null, "Symbol panel");
        Assert.That(panel.GetText("SymbolSelector"), Is.EqualTo("Cut"));

        panel.Click("SymbolSelector");
        _ClickTile("MountainFold");
        Assert.That(Pipe.GetValue<string>(_Symbol + ".SymbolName"), Is.EqualTo("MountainFold"));
        Assert.That(panel.GetText("SymbolSelector"), Is.EqualTo("Mountain fold"));

        panel.Click("Diamond");
        Assert.That(Pipe.GetValue<string>(_Symbol + ".BorderShapeName"), Is.EqualTo("Diamond"));
        panel.Click("None");
        Assert.That(Pipe.GetValue<string>(_Symbol + ".BorderShapeName"), Is.Empty);
    }
}
