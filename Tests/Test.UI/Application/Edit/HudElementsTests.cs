using FlaUI.Core.WindowsAPI;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Application.Edit;

[TestFixture]
public class HudElementsTests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ValueElement_EnterValues()
    {
        // Init
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateBox");

        Assert.That(MainWindow.Ribbon.IsChecked("CreateBox"), Is.True);
        MainWindow.Viewport.ClickRelative(0.3, 0.3);
        MainWindow.Viewport.MoveRelative(0.55, 0.6);

        // Enter numbers
        Pipe.TypeText("2");
        Pipe.TypeKey(VirtualKeyShort.ENTER);
        Pipe.TypeText("4");
        Pipe.TypeKey(VirtualKeyShort.ENTER);
        Pipe.TypeText("1");
        Pipe.TypeKey(VirtualKeyShort.ENTER);

        Assert.That(MainWindow.Ribbon.IsChecked("CreateBox"), Is.False);
        Assert.That(Pipe.GetValue<string>("$Selected.Name"), Is.EqualTo("Box_1"));
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionX"), Is.EqualTo(2));
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionY"), Is.EqualTo(4));
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionZ"), Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ValueElement_Periods()
    {
        // Init
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateBox");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBox"), Is.True);
        MainWindow.Viewport.ClickRelative(0.3, 0.3);
        MainWindow.Viewport.MoveRelative(0.55, 0.6);

        // Enter numbers
        Pipe.TypeText("2.4");
        Pipe.TypeKey(VirtualKeyShort.ENTER);
        Pipe.TypeText("4..5");
        Pipe.TypeKey(VirtualKeyShort.ENTER);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBox"), Is.True, "Invalid input is not taken");
        _DeleteTypedText(4);
        Pipe.TypeText("4.5");
        Pipe.TypeKey(VirtualKeyShort.ENTER);
        Pipe.TypeText(".8");
        Pipe.TypeKey(VirtualKeyShort.ENTER);

        Assert.That(MainWindow.Ribbon.IsChecked("CreateBox"), Is.False);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionX"), Is.EqualTo(2.4));
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionY"), Is.EqualTo(4.5));
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionZ"), Is.EqualTo(0.8));
    }

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void ValueElement_Minus()
    {
        // Init
        MainWindow.Ribbon.SelectTab(RibbonTabs.Edit);
        MainWindow.Ribbon.SetButtonChecked("SnapEnable", true);
        MainWindow.Ribbon.SetButtonChecked("SnapToGrid", true);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateBox");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBox"), Is.True);
        MainWindow.Viewport.ClickRelative(0.5, 0.5);
        MainWindow.Viewport.MoveRelative(0.55, 0.6);

        // Enter numbers
        Pipe.TypeText("-2.4");
        Pipe.TypeKey(VirtualKeyShort.ENTER);
        Pipe.TypeText("4-.5");
        Pipe.TypeKey(VirtualKeyShort.ENTER);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBox"), Is.True, "Invalid input is not taken");
        _DeleteTypedText(4);
        Pipe.TypeText("4.5");
        Pipe.TypeKey(VirtualKeyShort.ENTER);
        Pipe.TypeText("2");
        Pipe.TypeKey(VirtualKeyShort.BACK);
        Pipe.TypeText("-1");
        Pipe.TypeKey(VirtualKeyShort.ENTER);

        Assert.That(MainWindow.Ribbon.IsChecked("CreateBox"), Is.False);
        Assert.That(Pipe.GetValue<double>("$Selected.Position.X"), Is.EqualTo(-2.4));
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionY"), Is.EqualTo(4.5));
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionZ"), Is.EqualTo(-1));
    }

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void ValueElement_Formular()
    {
        // Init
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateBox");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBox"), Is.True);
        MainWindow.Viewport.ClickRelative(0.3, 0.3);
        MainWindow.Viewport.MoveRelative(0.55, 0.6);

        // Enter numbers
        Pipe.TypeText("=10/2.5");
        Pipe.TypeKey(VirtualKeyShort.ENTER);
        Pipe.TypeText("4==5");
        Pipe.TypeKey(VirtualKeyShort.ENTER);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBox"), Is.True, "Invalid input is not taken");
        _DeleteTypedText(4);
        Pipe.TypeText("45");
        Pipe.TypeKey(VirtualKeyShort.ENTER);
        Pipe.TypeText("=.8");
        Pipe.TypeKey(VirtualKeyShort.ENTER);

        Assert.That(MainWindow.Ribbon.IsChecked("CreateBox"), Is.False);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionX"), Is.EqualTo(4.0));
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionY"), Is.EqualTo(45));
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionZ"), Is.EqualTo(0.8));
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ValueElement_EnterSubsequentValues()
    {
        // Init
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateCylinder");

        Assert.That(MainWindow.Ribbon.IsChecked("CreateCylinder"), Is.True);
        MainWindow.Viewport.ClickRelative(0.3, 0.3);
        MainWindow.Viewport.MoveRelative(0.55, 0.6);

        // Enter numbers
        Pipe.TypeText("2");
        Pipe.TypeKey(VirtualKeyShort.ENTER);
        Pipe.TypeText("4");
        Pipe.TypeKey(VirtualKeyShort.ENTER);

        Assert.That(MainWindow.Ribbon.IsChecked("CreateCylinder"), Is.False);
        Assert.That(Pipe.GetValue<string>("$Selected.Name"), Is.EqualTo("Cylinder_1"));
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Radius"), Is.EqualTo(2));
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.Height"), Is.EqualTo(4));
    }

    //--------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------

    #region Helper

    void _DeleteTypedText(int length)
    {
        // Invalid input is kept until it is corrected
        for (int i = 0; i < length; i++)
        {
            Pipe.TypeKey(VirtualKeyShort.BACK);
        }
    }

    #endregion
}
