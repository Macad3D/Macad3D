using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Modifier;

[TestFixture]
public class OffsetUITests : UITestBase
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
        TestDataGenerator.GenerateSketch(MainWindow);
        MainWindow.Ribbon.ClickButton("CloseSketchEditor");

        // Create pipe on existing sketch
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateOffset");

        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Offset"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateFromSolid()
    {
        TestDataGenerator.GenerateBox(MainWindow);

        // Create pipe on existing sketch
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateOffset");

        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Offset"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PropertyPanelSketch()
    {
        TestDataGenerator.GenerateSketch(MainWindow);
        MainWindow.Ribbon.ClickButton("CloseSketchEditor");

        // Create pipe on existing sketch
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateOffset");

        var _Panel = MainWindow.PropertyView.FindPanelByClass("OffsetPropertyPanel");
        Assert.That(_Panel, Is.Not.Null);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Distance"), Is.EqualTo(1.0));
        Assert.That(Pipe.GetValue("$Selected.Shape.Corner"), Is.EqualTo("Round"));
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.KeepOriginal"), Is.EqualTo(false));

        _Panel.SetValue("Distance", 2.0);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Distance"), Is.EqualTo(1.0));

        _Panel.Click("CornerAngularBtn");
        Assert.That(Pipe.GetValue("$Selected.Shape.Corner"), Is.EqualTo("Angular"));

        _Panel.Click("CornerRoundBtn");
        Assert.That(Pipe.GetValue("$Selected.Shape.Corner"), Is.EqualTo("Round"));

        Assert.That(_Panel.Exists("KeepOriginal"), Is.True);
        _Panel.Click("KeepOriginal");
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.KeepOriginal"), Is.EqualTo(true));
    }

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void PropertyPanelSolid()
    {
        TestDataGenerator.GenerateBox(MainWindow);

        // Create pipe on existing sketch
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateOffset");

        var _Panel = MainWindow.PropertyView.FindPanelByClass("OffsetPropertyPanel");
        Assert.That(_Panel, Is.Not.Null);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Distance"), Is.EqualTo(1.0));
        Assert.That(Pipe.GetValue("$Selected.Shape.Corner"), Is.EqualTo("Round"));
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.KeepOriginal"), Is.EqualTo(false));

        _Panel.SetValue("Distance", 2.0);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Distance"), Is.EqualTo(1.0));

        _Panel.Click("CornerAngularBtn");
        Assert.That(Pipe.GetValue("$Selected.Shape.Corner"), Is.EqualTo("Angular"));

        _Panel.Click("CornerRoundBtn");
        Assert.That(Pipe.GetValue("$Selected.Shape.Corner"), Is.EqualTo("Round"));

        Assert.That(_Panel.Exists("KeepOriginal"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------
}