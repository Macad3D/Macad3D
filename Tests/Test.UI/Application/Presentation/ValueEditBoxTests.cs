using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Application.Presentation;

[TestFixture]
public class ValueEditBoxTests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RejectMultipleDecimalPointsForValue()
    {
        TestDataGenerator.GenerateBox(MainWindow);

        var bodyPanel = MainWindow.PropertyView.FindPanelByClass("BodyPropertyPanel");
        Assert.That(bodyPanel, Is.Not.Null);

        var boxPanel = MainWindow.PropertyView.FindPanelByClass("BoxPropertyPanel");
        Assert.That(boxPanel, Is.Not.Null);

        // Invalid input is not taken, and kept until it is corrected
        var lengthBefore = Pipe.GetValue<double>("$Selected.Shape.DimensionX");
        boxPanel.EnterValue("BoxLength", "1.5.5", true);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionX"), Is.EqualTo(lengthBefore));
        Assert.That(boxPanel.GetValue<string>("BoxLength"), Is.EqualTo("1.5.5"));

        boxPanel.EnterValue("BoxLength", "1.55", true);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionX"), Is.EqualTo(1.55));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AcceptMultipleDecimalPointsForFormular()
    {
        TestDataGenerator.GenerateBox(MainWindow);

        var bodyPanel = MainWindow.PropertyView.FindPanelByClass("BodyPropertyPanel");
        Assert.That(bodyPanel, Is.Not.Null);

        var boxPanel = MainWindow.PropertyView.FindPanelByClass("BoxPropertyPanel");
        Assert.That(boxPanel, Is.Not.Null);

        boxPanel.EnterValue("BoxLength", "=1.5+1.5+1.5", true);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionX"), Is.EqualTo(4.5));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RejectMultipleMinusForValue()
    {
        TestDataGenerator.GenerateBox(MainWindow);

        var bodyPanel = MainWindow.PropertyView.FindPanelByClass("BodyPropertyPanel");
        Assert.That(bodyPanel, Is.Not.Null);

        var boxPanel = MainWindow.PropertyView.FindPanelByClass("BoxPropertyPanel");
        Assert.That(boxPanel, Is.Not.Null);

        boxPanel.EnterValue("BoxLength", "-1.5", true);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionX"), Is.EqualTo(-1.5));

        // Invalid input is not taken, and kept until it is corrected
        boxPanel.EnterValue("BoxLength", "-2.5-5", true);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionX"), Is.EqualTo(-1.5));
        Assert.That(boxPanel.GetValue<string>("BoxLength"), Is.EqualTo("-2.5-5"));

        boxPanel.EnterValue("BoxLength", "-2.55", true);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionX"), Is.EqualTo(-2.55));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AcceptMultipleMinusForFormular()
    {
        TestDataGenerator.GenerateBox(MainWindow);

        var bodyPanel = MainWindow.PropertyView.FindPanelByClass("BodyPropertyPanel");
        Assert.That(bodyPanel, Is.Not.Null);

        var boxPanel = MainWindow.PropertyView.FindPanelByClass("BoxPropertyPanel");
        Assert.That(boxPanel, Is.Not.Null);

        boxPanel.EnterValue("BoxLength", "=10-5-2", true);
        Assert.That(Pipe.GetValue<double>("$Selected.Shape.DimensionX"), Is.EqualTo(3.0));
    }
}