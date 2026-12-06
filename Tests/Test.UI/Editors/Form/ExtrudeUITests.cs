using FlaUI.Core.WindowsAPI;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Form;

[TestFixture]
public class ExtrudeUITests: UITestBase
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
        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Extrude"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateFromSolid()
    {
        _CreateSolidBased();
        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Extrude"));
    }
    
    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void SymmetricOnSketch()
    {
        _CreateSketchBased();
        var panel = MainWindow.PropertyView.FindPanelByClass("ExtrudePropertyPanel");
        Assert.That(panel, Is.Not.Null);
        Assert.That(panel.Exists("Symmetric"), Is.True);
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.Symmetric"), Is.EqualTo(false));
        panel.Click("Symmetric");
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.Symmetric"), Is.EqualTo(true));
        panel.Click("Symmetric");
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.Symmetric"), Is.EqualTo(false));
    }

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void SymmetricOnSolid()
    {
        _CreateSolidBased();
        var panel = MainWindow.PropertyView.FindPanelByClass("ExtrudePropertyPanel");
        Assert.That(panel, Is.Not.Null);
        Assert.That(panel.Exists("Symmetric"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void MergeFacesOnSketch()
    {
        _CreateSketchBased();
        var panel = MainWindow.PropertyView.FindPanelByClass("ExtrudePropertyPanel");
        Assert.That(panel, Is.Not.Null);
        Assert.That(panel.Exists("MergeFaces"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void MergeFacesOnSolid()
    {
        _CreateSolidBased();
        var panel = MainWindow.PropertyView.FindPanelByClass("ExtrudePropertyPanel");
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
    public void StartSketchEditor()
    {
        _CreateSketchBased();
        Pipe.TypeKey(VirtualKeyShort.KEY_E);

        Assert.That(Pipe.GetValue<string>("$Context.EditorState.ActiveTool"), Is.EqualTo("SketchEditorTool"));
        var sketchPanel = MainWindow.PropertyView.FindPanelByClass("SketchPointsPropertyPanel");
        Assert.That(sketchPanel, Is.Not.Null);
    }

    //--------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------
    
    void _CreateSketchBased()
    {
        TestDataGenerator.GenerateSketch(MainWindow);
        MainWindow.Ribbon.ClickButton("CloseSketchEditor");

        // Create on existing sketch
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateExtrude"), Is.True);
        MainWindow.Ribbon.ClickButton("CreateExtrude");
    }

    //--------------------------------------------------------------------------------------------------

    void _CreateSolidBased()
    {
        TestDataGenerator.GenerateBox(MainWindow);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateExtrude"), Is.True);
        MainWindow.Ribbon.ClickButton("CreateExtrude");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateExtrude"), Is.True);

        MainWindow.Viewport.ClickRelative(0.3, 0.33);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateExtrude"), Is.False);
    }
}