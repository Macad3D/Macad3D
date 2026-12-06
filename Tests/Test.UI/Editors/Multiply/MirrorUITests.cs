using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Multiply;

[TestFixture]
public class MirrorUITests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateFromSketch()
    {
        _CreateSketchBased();
        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Mirror"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateFromSolid()
    {
        _CreateSolidBased();
        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Mirror"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ChangeOffset()
    {
        _CreateSolidBased();
        var panel = MainWindow.PropertyView.FindPanelByClass("MirrorPropertyPanel");
        Assert.That(panel, Is.Not.Null);
        panel.EnterValue("Offset", 5.0);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Offset"), Is.EqualTo(5.0));
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ToggleKeepOriginal()
    {
        _CreateSolidBased();
        var panel = MainWindow.PropertyView.FindPanelByClass("MirrorPropertyPanel");
        Assert.That(panel, Is.Not.Null);
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.KeepOriginal"), Is.EqualTo(true));
        panel.Click("KeepOriginal");
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.KeepOriginal"), Is.EqualTo(false));
        panel.Click("KeepOriginal");
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.KeepOriginal"), Is.EqualTo(true));
    }
    
    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void ReselectReference()
    {
        _CreateSolidBased();
        var panel = MainWindow.PropertyView.FindPanelByClass("MirrorPropertyPanel");
        Assert.That(panel, Is.Not.Null);
        Assert.That(panel.Exists("ReselectReference"), Is.True);
        panel.Click("ReselectReference");
        MainWindow.Viewport.ClickRelative(0.45, 0.45);
        Assert.That(Pipe.GetValue("$Selected.Shape.Mode"), Is.EqualTo("Axis"));
    }
        
    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void MergeFacesOnSketch()
    {
        _CreateSketchBased();
        var panel = MainWindow.PropertyView.FindPanelByClass("MirrorPropertyPanel");
        Assert.That(panel, Is.Not.Null);
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.KeepOriginal"), Is.EqualTo(true));
        Assert.That(panel.Exists("MergeFaces"), Is.False);
        panel.Click("KeepOriginal");
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.KeepOriginal"), Is.EqualTo(false));
        Assert.That(panel.Exists("MergeFaces"), Is.False);
        panel.Click("KeepOriginal");
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.KeepOriginal"), Is.EqualTo(true));
        Assert.That(panel.Exists("MergeFaces"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void MergeFacesOnSolid()
    {
        _CreateSolidBased();
        var panel = MainWindow.PropertyView.FindPanelByClass("MirrorPropertyPanel");
        Assert.That(panel, Is.Not.Null);
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.KeepOriginal"), Is.EqualTo(true));
        Assert.That(panel.Exists("MergeFaces"), Is.True);
        panel.Click("KeepOriginal");
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.KeepOriginal"), Is.EqualTo(false));
        Assert.That(panel.Exists("MergeFaces"), Is.False);
        panel.Click("KeepOriginal");
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.KeepOriginal"), Is.EqualTo(true));
        Assert.That(panel.Exists("MergeFaces"), Is.True);
    }

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void ToggleMergeFaces()
    {
        _CreateSolidBased();
        var panel = MainWindow.PropertyView.FindPanelByClass("MirrorPropertyPanel");
        Assert.That(panel, Is.Not.Null);
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.MergeFaces"), Is.EqualTo(true));
        panel.Click("MergeFaces");
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.MergeFaces"), Is.EqualTo(false));
        panel.Click("MergeFaces");
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.MergeFaces"), Is.EqualTo(true));
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ByAxisMode()
    {
        _CreateSolidBased();
        var panel = MainWindow.PropertyView.FindPanelByClass("MirrorPropertyPanel");
        Assert.That(panel, Is.Not.Null);
        Assert.That(panel.Exists("Offset"), Is.True);
        panel.Click("ReselectReference");
        MainWindow.Viewport.ClickRelative(0.45, 0.45);
        Assert.That(panel.Exists("Offset"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------
    
    void _CreateSketchBased()
    {
        TestDataGenerator.GenerateSketch(MainWindow);
        MainWindow.Ribbon.ClickButton("CloseSketchEditor");

        // Create on existing sketch
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateMirror"), Is.True);
        MainWindow.Ribbon.ClickButton("CreateMirror");

        MainWindow.Viewport.ClickRelative(0.6, 0.41);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateMirror"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    void _CreateSolidBased()
    {
        TestDataGenerator.GenerateBox(MainWindow);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateMirror"), Is.True);
        MainWindow.Ribbon.ClickButton("CreateMirror");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateMirror"), Is.True);

        MainWindow.Viewport.ClickRelative(0.3, 0.33);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateMirror"), Is.False);
    }
}