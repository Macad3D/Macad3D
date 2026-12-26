using FlaUI.Core.WindowsAPI;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Annotations;

[TestFixture]
public class NumberUITests : UITestBase
{
    const string _Number = "$Context.WorkspaceController.CurrentEditor.SelectedItem.Annotation";

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Places two Numbers beside free points on the working plane and ends the tool. They go into the Scratch
    /// set, the second one is selected.
    /// </summary>
    void _PlaceTwoNumbers()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Annotate);
        MainWindow.Ribbon.ClickButton("AnnotateNumber");
        Assert.That(MainWindow.Ribbon.IsChecked("AnnotateNumber"), Is.True);

        var viewport = MainWindow.Viewport;
        viewport.ClickRelative(0.3, 0.6);
        viewport.ClickRelative(0.35, 0.4);
        viewport.ClickRelative(0.6, 0.6);
        viewport.ClickRelative(0.65, 0.4);
        Assert.That(MainWindow.Ribbon.IsChecked("AnnotateNumber"), Is.True, "The tool repeats");
        Pipe.TypeKey(VirtualKeyShort.ESCAPE);
        Assert.That(MainWindow.Ribbon.IsChecked("AnnotateNumber"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    FormAdaptor _Panel()
    {
        var panel = MainWindow.PropertyView.FindPanelByClass("NumberPropertyPanel");
        Assert.That(panel, Is.Not.Null, "Number panel");
        return panel;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PlaceAndSelectInTheList()
    {
        _PlaceTwoNumbers();
        var setPanel = MainWindow.PropertyView.FindPanelByClass("AnnotationSetPropertyPanel");
        Assert.That(setPanel.GetListItemCount("AnnotationList"), Is.EqualTo(2));
        Assert.That(_Panel().GetValue<string>("NumberLabel"), Is.EqualTo("2"));

        setPanel.SelectListItem("AnnotationList", 0);
        Assert.That(_Panel().GetValue<string>("NumberLabel"), Is.EqualTo("1"));
        Assert.That(_Panel().Exists("ReselectPoint"), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EditLabel()
    {
        _PlaceTwoNumbers();
        var panel = _Panel();
        panel.EnterValue("NumberLabel", "12a");
        Assert.That(Pipe.GetValue<string>(_Number + ".Label"), Is.EqualTo("12a"));

        // Not accepted, the previous label comes back
        panel.EnterValue("NumberLabel", " ");
        Assert.That(Pipe.GetValue<string>(_Number + ".Label"), Is.EqualTo("12a"));
        Assert.That(panel.GetValue<string>("NumberLabel"), Is.EqualTo("12a"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SelectBorderShape()
    {
        _PlaceTwoNumbers();
        _Panel().Click("Hexagon");
        Assert.That(Pipe.GetValue<string>(_Number + ".BorderShapeName"), Is.EqualTo("Hexagon"));
    }
}
