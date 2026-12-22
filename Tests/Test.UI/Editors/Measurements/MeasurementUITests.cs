using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Measurements;

[TestFixture]
public class MeasurementUITests : UITestBase
{
    const string _Editor = "$Context.WorkspaceController.CurrentEditor";
    const string _Measurement = _Editor + ".SelectedItem.Measurement";

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    /// <summary>
    /// Measures a distance between two free points on the working plane. It goes into the Scratch set
    /// and is selected, so the panels of the set and of the measurement are shown.
    /// </summary>
    void _MeasureDistance()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Measure);
        MainWindow.Ribbon.ClickButton("MeasureDistance");
        Assert.That(MainWindow.Ribbon.IsChecked("MeasureDistance"), Is.True);

        var viewport = MainWindow.Viewport;
        viewport.ClickRelative(0.3, 0.6);
        viewport.ClickRelative(0.7, 0.6);
        viewport.ClickRelative(0.5, 0.4); // Placement
        Assert.That(MainWindow.Ribbon.IsChecked("MeasureDistance"), Is.False, "The tool ends after the measurement");
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Measures an angle from three free points on the working plane.
    /// </summary>
    void _MeasurePointAngle()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Measure);
        MainWindow.Ribbon.ClickButton("MeasurePointAngle");
        Assert.That(MainWindow.Ribbon.IsChecked("MeasurePointAngle"), Is.True);

        var viewport = MainWindow.Viewport;
        viewport.ClickRelative(0.4, 0.6); // Vertex
        viewport.ClickRelative(0.7, 0.6); // Start
        viewport.ClickRelative(0.5, 0.3); // End
        viewport.ClickRelative(0.6, 0.5); // Placement
        Assert.That(MainWindow.Ribbon.IsChecked("MeasurePointAngle"), Is.False, "The tool ends after the measurement");
    }

    //--------------------------------------------------------------------------------------------------

    FormAdaptor _SetPanel()
    {
        var panel = MainWindow.PropertyView.FindPanelByClass("MeasurementSetPropertyPanel");
        Assert.That(panel, Is.Not.Null, "Set panel");
        return panel;
    }

    //--------------------------------------------------------------------------------------------------

    FormAdaptor _MeasurementPanel()
    {
        var panel = MainWindow.PropertyView.FindPanelByClass("MeasurementPropertyPanel");
        Assert.That(panel, Is.Not.Null, "Measurement panel");
        return panel;
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Set panel

    [Test]
    public void ScratchSetPanel()
    {
        _MeasureDistance();

        var setPanel = _SetPanel();
        Assert.That(setPanel.IsVisible("CreateSetFromScratchSet"), Is.True);
        Assert.That(setPanel.IsVisible("HasOwnColor"), Is.False, "A Scratch set has no colour of its own");
        Assert.That(setPanel.GetListItemCount("MeasurementList"), Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateSetFromTheScratchSetPanel()
    {
        _MeasureDistance();

        _SetPanel().Click("CreateSetFromScratchSet");

        Assert.That(Pipe.GetValue<bool>("$Selected.IsScratch"), Is.False);
        var setPanel = _SetPanel();
        Assert.That(setPanel.GetValue<string>("EntityName"), Is.EqualTo("Measurements_1"));
        Assert.That(setPanel.IsVisible("CreateSetFromScratchSet"), Is.False);
        Assert.That(setPanel.GetListItemCount("MeasurementList"), Is.EqualTo(1), "The measurement moved");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SetColor()
    {
        _MeasureDistance();
        _SetPanel().Click("CreateSetFromScratchSet");

        var setPanel = _SetPanel();
        Assert.That(setPanel.IsChecked("HasOwnColor"), Is.False);
        Assert.That(setPanel.IsEnabled("SetColorPicker"), Is.False);

        setPanel.Click("HasOwnColor");
        Assert.That(setPanel.IsChecked("HasOwnColor"), Is.True);
        Assert.That(setPanel.IsEnabled("SetColorPicker"), Is.True);
        Assert.That(Pipe.GetValue("$Selected.Color"), Is.Not.EqualTo("?null"));

        setPanel.Click("HasOwnColor");
        Assert.That(setPanel.IsEnabled("SetColorPicker"), Is.False);
        Assert.That(Pipe.GetValue("$Selected.Color"), Is.EqualTo("?null"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SelectingInTheListShowsTheMeasurement()
    {
        _MeasureDistance();
        _MeasurePointAngle();

        var setPanel = _SetPanel();
        Assert.That(setPanel.GetListItemCount("MeasurementList"), Is.EqualTo(2));
        Assert.That(setPanel.GetListSelectedIndex("MeasurementList"), Is.EqualTo(1), "The new one is selected");
        Assert.That(_MeasurementPanel().IsVisible("ShowLegs"), Is.True);

        setPanel.SelectListItem("MeasurementList", 0);
        Assert.That(_MeasurementPanel().IsVisible("ShowLegs"), Is.False, "The panel shows the distance");
        Assert.That(_MeasurementPanel().IsVisible("ShowSecondaryValues"), Is.True);
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Measurement panel

    [Test]
    public void MeasuredValue()
    {
        _MeasureDistance();

        var panel = _MeasurementPanel();
        Assert.That(panel.GetText("MeasuredValue"), Does.EndWith("mm"));
        Assert.That(panel.IsVisible("ShowSecondaryValues"), Is.True, "A distance has components");
        Assert.That(panel.IsVisible("IsDiameter"), Is.False);
        Assert.That(panel.IsVisible("IsMajorArc"), Is.False);
        Assert.That(panel.IsVisible("ShowLegs"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OverrideValue()
    {
        _MeasureDistance();

        var panel = _MeasurementPanel();
        Assert.That(panel.IsChecked("HasOverride"), Is.False);
        Assert.That(panel.IsEnabled("OverrideValue"), Is.False);

        panel.Click("HasOverride");
        Assert.That(panel.IsEnabled("OverrideValue"), Is.True);
        Assert.That(Pipe.GetValue(_Measurement + ".ValueOverride"), Is.Not.EqualTo("?null"));

        panel.EnterValue("OverrideValue", 42.0);
        Assert.That(Pipe.GetValue<double>(_Measurement + ".ValueOverride"), Is.EqualTo(42.0));

        panel.Click("HasOverride");
        Assert.That(panel.IsEnabled("OverrideValue"), Is.False);
        Assert.That(Pipe.GetValue(_Measurement + ".ValueOverride"), Is.EqualTo("?null"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShowComponents()
    {
        _MeasureDistance();

        var panel = _MeasurementPanel();
        Assert.That(panel.IsChecked("ShowSecondaryValues"), Is.False);

        panel.Click("ShowSecondaryValues");
        Assert.That(panel.IsChecked("ShowSecondaryValues"), Is.True);
        Assert.That(Pipe.GetValue<bool>(_Measurement + ".ShowSecondaryValues"), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PointAngleOptions()
    {
        _MeasurePointAngle();

        var panel = _MeasurementPanel();
        Assert.That(panel.IsVisible("ShowSecondaryValues"), Is.False);
        Assert.That(panel.IsChecked("IsMinorArc"), Is.True);
        Assert.That(panel.IsChecked("IsMajorArc"), Is.False);
        Assert.That(panel.IsChecked("ShowLegs"), Is.False);

        panel.Click("IsMajorArc");
        Assert.That(panel.IsChecked("IsMajorArc"), Is.True);
        Assert.That(panel.IsChecked("IsMinorArc"), Is.False);
        Assert.That(Pipe.GetValue<bool>(_Measurement + ".Reflex"), Is.True);

        panel.Click("ShowLegs");
        Assert.That(panel.IsChecked("ShowLegs"), Is.True);
        Assert.That(Pipe.GetValue<bool>(_Measurement + ".ShowLegs"), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReselectReference()
    {
        _MeasureDistance();

        var panel = _MeasurementPanel();
        Assert.That(panel.Exists("ReselectStart Point"), Is.True);
        Assert.That(panel.Exists("ReselectEnd Point"), Is.True);

        panel.Click("ReselectEnd Point");
        Assert.That(Pipe.GetValue<string>("$Tool.Id"), Does.Contain("Repick"));

        // A new free point replaces the reference, the measurement stays selected
        MainWindow.Viewport.ClickRelative(0.8, 0.7);
        Assert.That(Pipe.GetValue("$Tool"), Is.EqualTo("?null"));
        Assert.That(_MeasurementPanel().Exists("ReselectEnd Point"), Is.True);
    }

    #endregion
}
