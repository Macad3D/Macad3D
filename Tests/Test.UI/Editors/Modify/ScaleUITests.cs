using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Modifier;

[TestFixture]
public class ScaleUITests : UITestBase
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
        MainWindow.Ribbon.ClickButton("CreateScale");

        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Scale"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateFromSolid()
    {
        TestDataGenerator.GenerateBox(MainWindow);

        // Create pipe on existing sketch
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateScale");

        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Scale"));
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateFromMesh()
    {
        TestDataGenerator.GenerateMesh(MainWindow);

        // Create pipe on existing sketch
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateScale");

        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Scale"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void PropertyPanelSketchUniform()
    {
        TestDataGenerator.GenerateSketch(MainWindow);
        MainWindow.Ribbon.ClickButton("CloseSketchEditor");

        // Create pipe on existing sketch
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateScale");

        var _Panel = MainWindow.PropertyView.FindPanelByClass("ScalePropertyPanel");
        Assert.That(_Panel, Is.Not.Null);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Factor.X"), Is.EqualTo(1.0));
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.Uniform"), Is.EqualTo(true));
        Assert.That(_Panel.Exists("FactorUniform"), Is.True);
        Assert.That(_Panel.Exists("RatioL"), Is.True);
        Assert.That(_Panel.Exists("RatioR"), Is.True);
        Assert.That(_Panel.Exists("FactorX"), Is.False);
        Assert.That(_Panel.Exists("FactorY"), Is.False);
        Assert.That(_Panel.Exists("FactorZ"), Is.False);

        _Panel.EnterValue("FactorUniform", 200);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Factor.X"), Is.EqualTo(2.0));
        Assert.That(_Panel.GetValue<double>("RatioL"), Is.EqualTo(2.0));
        Assert.That(_Panel.GetValue<double>("RatioR"), Is.EqualTo(1.0));

        _Panel.EnterValue("FactorUniform", 50);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Factor.X"), Is.EqualTo(0.5));
        Assert.That(_Panel.GetValue<double>("RatioL"), Is.EqualTo(1.0));
        Assert.That(_Panel.GetValue<double>("RatioR"), Is.EqualTo(2.0));

        _Panel.EnterValue("RatioR", 4);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Factor.X"), Is.EqualTo(0.25));
        Assert.That(_Panel.GetValue<double>("RatioL"), Is.EqualTo(1.0));
        Assert.That(_Panel.GetValue<double>("RatioR"), Is.EqualTo(4.0));

        _Panel.EnterValue("RatioL", 2);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Factor.X"), Is.EqualTo(0.5));
        Assert.That(_Panel.GetValue<double>("RatioL"), Is.EqualTo(1.0));
        Assert.That(_Panel.GetValue<double>("RatioR"), Is.EqualTo(2.0));
    }
    
    //--------------------------------------------------------------------------------------------------
          
    [Test]
    public void PropertyPanelSketchNonUniform()
    {
        TestDataGenerator.GenerateSketch(MainWindow);
        MainWindow.Ribbon.ClickButton("CloseSketchEditor");

        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateScale");

        var _Panel = MainWindow.PropertyView.FindPanelByClass("ScalePropertyPanel");
        Assert.That(_Panel, Is.Not.Null);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Factor.X"), Is.EqualTo(1.0));
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.Uniform"), Is.EqualTo(true));
        _Panel.Click("IsUniform");
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.Uniform"), Is.EqualTo(false));

        Assert.That(_Panel.Exists("FactorUniform"), Is.False);
        Assert.That(_Panel.Exists("RatioL"), Is.False);
        Assert.That(_Panel.Exists("RatioR"), Is.False);
        Assert.That(_Panel.Exists("FactorX"), Is.True);
        Assert.That(_Panel.Exists("FactorY"), Is.True);
        Assert.That(_Panel.Exists("FactorZ"), Is.False);

        _Panel.EnterValue("FactorX", 200);
        _Panel.EnterValue("FactorY", 300);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Factor.X"), Is.EqualTo(2.0));
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Factor.Y"), Is.EqualTo(3.0));
    }
    
    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void PropertyPanelSolidUniform()
    {
        TestDataGenerator.GenerateBox(MainWindow);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateScale");

        var _Panel = MainWindow.PropertyView.FindPanelByClass("ScalePropertyPanel");
        Assert.That(_Panel, Is.Not.Null);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Factor.X"), Is.EqualTo(1.0));
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.Uniform"), Is.EqualTo(true));
        Assert.That(_Panel.Exists("FactorUniform"), Is.True);
        Assert.That(_Panel.Exists("RatioL"), Is.True);
        Assert.That(_Panel.Exists("RatioR"), Is.True);
        Assert.That(_Panel.Exists("FactorX"), Is.False);
        Assert.That(_Panel.Exists("FactorY"), Is.False);
        Assert.That(_Panel.Exists("FactorZ"), Is.False);

        _Panel.EnterValue("FactorUniform", 200);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Factor.X"), Is.EqualTo(2.0));
        Assert.That(_Panel.GetValue<double>("RatioL"), Is.EqualTo(2.0));
        Assert.That(_Panel.GetValue<double>("RatioR"), Is.EqualTo(1.0));

        _Panel.EnterValue("FactorUniform", 50);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Factor.X"), Is.EqualTo(0.5));
        Assert.That(_Panel.GetValue<double>("RatioL"), Is.EqualTo(1.0));
        Assert.That(_Panel.GetValue<double>("RatioR"), Is.EqualTo(2.0));

        _Panel.EnterValue("RatioR", 4);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Factor.X"), Is.EqualTo(0.25));
        Assert.That(_Panel.GetValue<double>("RatioL"), Is.EqualTo(1.0));
        Assert.That(_Panel.GetValue<double>("RatioR"), Is.EqualTo(4.0));

        _Panel.EnterValue("RatioL", 2);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Factor.X"), Is.EqualTo(0.5));
        Assert.That(_Panel.GetValue<double>("RatioL"), Is.EqualTo(1.0));
        Assert.That(_Panel.GetValue<double>("RatioR"), Is.EqualTo(2.0));
    }
    
    //--------------------------------------------------------------------------------------------------
          
    [Test]
    public void PropertyPanelSolidNonUniform()
    {
        TestDataGenerator.GenerateBox(MainWindow);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateScale");

        var _Panel = MainWindow.PropertyView.FindPanelByClass("ScalePropertyPanel");
        Assert.That(_Panel, Is.Not.Null);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Factor.X"), Is.EqualTo(1.0));
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.Uniform"), Is.EqualTo(true));
        _Panel.Click("IsUniform");
        Assert.That(Pipe.GetValue<bool>("$Selected.Shape.Uniform"), Is.EqualTo(false));

        Assert.That(_Panel.Exists("FactorUniform"), Is.False);
        Assert.That(_Panel.Exists("RatioL"), Is.False);
        Assert.That(_Panel.Exists("RatioR"), Is.False);
        Assert.That(_Panel.Exists("FactorX"), Is.True);
        Assert.That(_Panel.Exists("FactorY"), Is.True);
        Assert.That(_Panel.Exists("FactorZ"), Is.True);

        _Panel.EnterValue("FactorX", 200);
        _Panel.EnterValue("FactorY", 300);
        _Panel.EnterValue("FactorZ", 400);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Factor.X"), Is.EqualTo(2.0));
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Factor.Y"), Is.EqualTo(3.0));
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Factor.Z"), Is.EqualTo(4.0));
    }

    //--------------------------------------------------------------------------------------------------
}