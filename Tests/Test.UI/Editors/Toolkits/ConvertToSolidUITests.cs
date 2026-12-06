using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Toolkits;

[TestFixture]
public class ConvertToSolidUITests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ConvertSolid()
    {
        TestDataGenerator.GenerateBox(MainWindow);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateMirror");
        MainWindow.Viewport.ClickRelative(0.3, 0.33);
        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Mirror"));

        // Do convert
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        Assert.That(MainWindow.Ribbon.IsEnabled("ConvertToSolid"), Is.True);
        MainWindow.Ribbon.ClickButton("ConvertToSolid");
        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Solid"));
    }

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void ConvertMesh()
    {
        TestDataGenerator.GenerateMesh(MainWindow);
        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Mesh"));

        // Do convert
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        Assert.That(MainWindow.Ribbon.IsEnabled("ConvertToSolid"), Is.True);
        MainWindow.Ribbon.ClickButton("ConvertToSolid");
        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Solid"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DoNotConvertSketch()
    {
        TestDataGenerator.GenerateSketch(MainWindow);
        MainWindow.Ribbon.ClickButton("CloseSketchEditor");
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateMirror");
        MainWindow.Viewport.ClickRelative(0.6, 0.41);
        Assert.That(Pipe.GetValue<string>("$Selected.Shape.Name"), Is.EqualTo("Mirror"));

        // Do NOT convert
        MainWindow.Ribbon.SelectTab(RibbonTabs.Toolbox);
        Assert.That(MainWindow.Ribbon.IsEnabled("ConvertToSolid"), Is.False);
    }
}