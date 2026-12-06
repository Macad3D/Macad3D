using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Modify2D;

[TestFixture]
public class CrossSectionUITests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Create()
    {
        _CreateCrossSection();

        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("CrossSection"));
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DisableForSketch()
    {
        // Create box
        TestDataGenerator.GenerateSketch(MainWindow);

        // Create imprint on any face
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateCrossSection"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PropertyPanel()
    {
        _CreateCrossSection();

        var panel = MainWindow.PropertyView.FindPanelByClass("CrossSectionPropertyPanel");
        Assert.That(panel, Is.Not.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PropPanelFilter()
    {
        _CreateCrossSection();

        var panel = MainWindow.PropertyView.FindPanelByClass("CrossSectionPropertyPanel");
        Assert.That(panel, Is.Not.Null);

        panel.Click("FilterOuter");
        Assert.That(Pipe.GetValue("$Selected.Shape.Filter"), Is.EqualTo("Outer"));

        panel.Click("FilterInner");
        Assert.That(Pipe.GetValue("$Selected.Shape.Filter"), Is.EqualTo("Inner"));

        panel.Click("FilterAll");
        Assert.That(Pipe.GetValue("$Selected.Shape.Filter"), Is.EqualTo("All"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase("OrientationY")]
    [TestCase("OrientationP")]
    [TestCase("OrientationR")]
    [TestCase("Offset")]
    public void PropPanelValues(string valueId)
    {
        _CreateCrossSection();

        var panel = MainWindow.PropertyView.FindPanelByClass("CrossSectionPropertyPanel");
        Assert.That(panel, Is.Not.Null);

        Assert.That(panel.GetValue<double>(valueId), Is.EqualTo(0.0));

        panel.SetValue(valueId, 10.0);

        // Deselect, Reselect
        MainWindow.Viewport.ClickRelative(0.1, 0.1);
        MainWindow.Document.SelectItem("Box_1");
        panel = MainWindow.PropertyView.FindPanelByClass("CrossSectionPropertyPanel");
        Assert.That(panel, Is.Not.Null);
        Assert.That(panel.GetValue<double>(valueId), Is.EqualTo(10.0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PropPanelTakeWorkingPlane()
    {
        // Create reference object for aligning working plane
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateCylinder");
        var viewport = MainWindow.Viewport;
        viewport.ClickRelative(0.1, 0.1);
        viewport.ClickRelative(0.3, 0.3);
        viewport.ClickRelative(0.3, 0.25);

        _CreateCrossSection();

        // Select new working plane
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        MainWindow.Ribbon.ClickButton("AlignWorkingPlane");
        viewport.ClickRelative(0.1, 0.1);
        var wpln = Pipe.GetValue("$Context.Workspace.WorkingPlane");

        var panel = MainWindow.PropertyView.FindPanelByClass("CrossSectionPropertyPanel");
        Assert.That(panel, Is.Not.Null);
        panel.Click("TakeWorkingPlane");
        Assert.That(Pipe.GetValue("$Selected.Shape.Plane"), Is.Not.EqualTo(wpln));
    }

    //--------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------

    void _CreateCrossSection()
    {
        // Create box
        TestDataGenerator.GenerateBox(MainWindow);

        // Create imprint on any face
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateCrossSection"), Is.True);
        MainWindow.Ribbon.ClickButton("CreateCrossSection");
    }
}