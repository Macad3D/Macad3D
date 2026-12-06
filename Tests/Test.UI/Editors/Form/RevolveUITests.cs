using FlaUI.Core.WindowsAPI;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Form;

[TestFixture]
public class RevolveUITests : UITestBase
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
        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Revolve"));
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
        MainWindow.Ribbon.ClickButton("CreateRevolve");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateRevolve"), Is.True);

        MainWindow.Viewport.ClickRelative(0.5, 0.4);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateRevolve"), Is.False);
    }
}