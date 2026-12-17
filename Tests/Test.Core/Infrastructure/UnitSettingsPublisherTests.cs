using System;
using Macad.Common;
using Macad.Core;
using Macad.Core.Topology;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Infrastructure;

[TestFixture]
public class UnitSettingsPublisherTests
{
    int _ChangedCount;

    void _OnCurrentChanged(object sender, EventArgs e) => _ChangedCount++;

    [SetUp]
    public void SetUp()
    {
        _ChangedCount = 0;
        UnitSettings.CurrentChanged += _OnCurrentChanged;
    }

    [TearDown]
    public void TearDown()
    {
        UnitSettings.CurrentChanged -= _OnCurrentChanged;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NewDocumentUsesDefaults()
    {
        Context.InitWithDefault();
        Assert.That(UnitSettings.Current, Is.EqualTo(UnitSettings.Default));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FollowsDocumentSettings()
    {
        var ctx = Context.InitWithDefault();
        _ChangedCount = 0;

        ctx.Document.Settings.Scale = 87;
        Assert.That(UnitSettings.Current.Scale, Is.EqualTo(87));
        Assert.That(_ChangedCount, Is.EqualTo(1));

        ctx.Document.Settings.SetModelLengthUnit(LengthUnit.Inch);
        Assert.That(UnitSettings.Current.Model, Is.EqualTo(new LengthSettings(LengthUnit.Inch, Resolution.Fraction(64))));
        Assert.That(_ChangedCount, Is.EqualTo(2));

        ctx.Document.Settings.Description = "Only the description";
        Assert.That(_ChangedCount, Is.EqualTo(2), "a change that doesn't affect formatting raises no event");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FollowsDisplayMode()
    {
        var ctx = Context.InitWithDefault();
        ctx.Workspace.DisplayMode = DisplayMode.Original;
        Assert.That(UnitSettings.Current.DisplayMode, Is.EqualTo(DisplayMode.Model), "no original size without a scale");

        ctx.Document.Settings.Scale = 87;
        Assert.That(UnitSettings.Current.DisplayMode, Is.EqualTo(DisplayMode.Original));

        ctx.Workspace.DisplayMode = DisplayMode.Model;
        Assert.That(UnitSettings.Current.DisplayMode, Is.EqualTo(DisplayMode.Model));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UndefinedGroupsFollowDefaults()
    {
        var ctx = Context.InitWithDefault();
        var units = ctx.Parameters.Get<UnitsParameterSet>();

        units.ModelLength = new LengthSettings(LengthUnit.Inch, Resolution.Fraction(16));
        Assert.That(UnitSettings.Current.Model, Is.EqualTo(new LengthSettings(LengthUnit.Inch, Resolution.Fraction(16))));

        units.OriginalLength = new LengthSettings(LengthUnit.FootInch, Resolution.Auto);
        Assert.That(UnitSettings.Current.Original.Unit, Is.EqualTo(LengthUnit.FootInch));

        units.AngleResolution = 1.0;
        Assert.That(UnitSettings.Current.AngleResolution, Is.EqualTo(1.0));

        Assert.That(UnitSettings.Current.ShowLengthUnits, Is.True);
        units.HideUnits = true;
        Assert.That(UnitSettings.Current.ShowLengthUnits, Is.False);
        Assert.That(UnitSettings.Current.WithDisplayMode(DisplayMode.Original).ShowLengthUnits, Is.False, "kept by derived snapshots");
        units.HideUnits = false;

        // A group the document defines wins over the default
        ctx.Document.Settings.SetModelLengthUnit(LengthUnit.Millimeter);
        Assert.That(UnitSettings.Current.Model.Unit, Is.EqualTo(LengthUnit.Millimeter));
        units.ModelLength = new LengthSettings(LengthUnit.Inch, Resolution.Decimal(0.01));
        Assert.That(UnitSettings.Current.Model.Unit, Is.EqualTo(LengthUnit.Millimeter));

        // "Use default" again
        ctx.Document.Settings.ModelLength = null;
        Assert.That(UnitSettings.Current.Model, Is.EqualTo(new LengthSettings(LengthUnit.Inch, Resolution.Decimal(0.01))));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AutoResolutionIsResolved()
    {
        var ctx = Context.InitWithDefault();
        ctx.Document.Settings.Scale = 87;
        Assert.That(UnitSettings.Current.EffectiveOriginalResolution, Is.EqualTo(Resolution.Decimal(0.0005)));

        ctx.Document.Settings.Scale = 10;
        Assert.That(UnitSettings.Current.EffectiveOriginalResolution, Is.EqualTo(Resolution.Decimal(0.0001)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FollowsActiveDocument()
    {
        var ctx = Context.InitWithDefault();
        ctx.Document.Settings.Scale = 87;
        var withScale = ctx.Document;

        ctx.DocumentController.NewModel();
        Assert.That(UnitSettings.Current.Scale, Is.Null);

        // Settings of a document that is no longer active don't change Current
        _ChangedCount = 0;
        withScale.Settings.Scale = 45;
        Assert.That(_ChangedCount, Is.EqualTo(0));
        Assert.That(UnitSettings.Current.Scale, Is.Null);

        ctx.Document = withScale;
        Assert.That(UnitSettings.Current.Scale, Is.EqualTo(45));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DisposedContextResetsCurrent()
    {
        var ctx = Context.InitWithDefault();
        ctx.Document.Settings.Scale = 87;
        Assert.That(UnitSettings.Current.Scale, Is.EqualTo(87));

        Context.InitEmpty();
        Assert.That(UnitSettings.Current, Is.EqualTo(UnitSettings.Default));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void InvalidDefaultsFallBackToBuiltIn()
    {
        var ctx = Context.InitWithDefault();
        var units = ctx.Parameters.Get<UnitsParameterSet>();
        units.ModelLength = new LengthSettings(LengthUnit.Millimeter, Resolution.Auto); // Auto is not allowed for model sizes
        units.AngleResolution = 0;

        Assert.That(UnitSettings.Current.Model, Is.EqualTo(UnitSettings.Default.Model));
        Assert.That(UnitSettings.Current.AngleResolution, Is.EqualTo(UnitSettings.Default.AngleResolution));
    }
}
