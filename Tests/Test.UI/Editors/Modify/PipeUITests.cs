using FlaUI.Core.WindowsAPI;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Modifier;

[TestFixture]
public class PipeUITests : UITestBase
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
        _CreatePipe();

        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Pipe"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PropertyPanel()
    {
        _CreatePipe();

        var _Panel = MainWindow.PropertyView.FindPanelByClass("PipePropertyPanel");
        Assert.That(_Panel, Is.Not.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void InitCustomProfileSketch()
    {
        _CreatePipe();

        var _Panel = MainWindow.PropertyView.FindPanelByClass("PipePropertyPanel");
        Assert.That(_Panel, Is.Not.Null);

        _Panel.Click("ProfileCustom");
        Assert.That(Pipe.GetValue<string>("$Context.EditorState.ActiveTool"), Is.EqualTo("SketchEditorTool"));
        Assert.That(Pipe.GetValue<string>("$Sketch.Name"), Is.EqualTo("Profile"));
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("CloseSketchEditor");

        Assert.That(Pipe.GetValue("$Selected.Shape.Profile"), Is.EqualTo("Custom"));
        Assert.That(Pipe.GetValue<int>("$Selected.Shape.Operands.Count"), Is.EqualTo(2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void StartSketchEditor()
    {
        _CreatePipe();
        Pipe.TypeKey(VirtualKeyShort.KEY_E);

        Assert.That(Pipe.GetValue<string>("$Context.EditorState.ActiveTool"), Is.EqualTo("SketchEditorTool"));
        var sketchPanel = MainWindow.PropertyView.FindPanelByClass("SketchPointsPropertyPanel");
        Assert.That(sketchPanel, Is.Not.Null);
    }

    //--------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------

    void _CreatePipe()
    {
        TestDataGenerator.GenerateSketch(MainWindow);
        MainWindow.Ribbon.ClickButton("CloseSketchEditor");

        // Create pipe on existing sketch
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreatePipe");
    }
}