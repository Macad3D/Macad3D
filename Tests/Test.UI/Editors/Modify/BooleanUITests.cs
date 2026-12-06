using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Modifier;

[TestFixture]
public class BooleanUITests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateCommon()
    {
        _CreateCommon();
        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Boolean Common"));
    }

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void CreateCut()
    {
        _CreateCut();
        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Boolean Cut"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateFuse()
    {
        _CreateFuse();
        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Boolean Fuse"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FuseMergeFaces()
    {
        _CreateFuse();

        var panel = MainWindow.PropertyView.FindPanelByClass("BooleanPropertyPanel");
        Assert.That(panel, Is.Not.Null);
        Assert.That(panel.Exists("MergeFaces"), Is.True);

        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.MergeFaces"), Is.EqualTo(true));
        panel.Click("MergeFaces");
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.MergeFaces"), Is.EqualTo(false));
        panel.Click("MergeFaces");
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.MergeFaces"), Is.EqualTo(true));
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CommonMergeFaces()
    {
        _CreateCommon();

        var panel = MainWindow.PropertyView.FindPanelByClass("BooleanPropertyPanel");
        Assert.That(panel, Is.Not.Null);
        Assert.That(panel.Exists("MergeFaces"), Is.False);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CutMergeFaces()
    {
        _CreateCut();

        var panel = MainWindow.PropertyView.FindPanelByClass("BooleanPropertyPanel");
        Assert.That(panel, Is.Not.Null);
        Assert.That(panel.Exists("MergeFaces"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------

    void _CreateCommon()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        TestDataGenerator.GenerateCylinder(MainWindow);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateBooleanCommon"), Is.True);
        MainWindow.Ribbon.ClickButton("CreateBooleanCommon");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBooleanCommon"), Is.True);

        MainWindow.Viewport.ClickRelative(0.4, 0.1);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBooleanCommon"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------
    
    void _CreateFuse()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        TestDataGenerator.GenerateCylinder(MainWindow);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateBooleanFuse"), Is.True);
        MainWindow.Ribbon.ClickButton("CreateBooleanFuse");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBooleanFuse"), Is.True);

        MainWindow.Viewport.ClickRelative(0.4, 0.1);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBooleanFuse"), Is.False);
    }
    
    //--------------------------------------------------------------------------------------------------
    
    void _CreateCut()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        TestDataGenerator.GenerateCylinder(MainWindow);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateBooleanCut"), Is.True);
        MainWindow.Ribbon.ClickButton("CreateBooleanCut");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBooleanCut"), Is.True);

        MainWindow.Viewport.ClickRelative(0.4, 0.1);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBooleanCut"), Is.False);
    }
}