using System.Linq;
using System.Threading;
using Macad.Common;
using Macad.Core;
using Macad.Interaction.Dialogs;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Project;

[TestFixture, Apartment(ApartmentState.STA)]
public class DocumentSettingsDialogTests
{
    [Test]
    public void StartsWithDocumentOrDefaultValues()
    {
        var ctx = Context.InitWithDefault();
        ctx.Document.Settings.Description = "Locomotive";
        ctx.Document.Settings.Scale = 87;
        ctx.Document.Settings.SetModelLengthUnit(LengthUnit.Inch);

        var model = _CreateModel(ctx);
        Assert.That(model.Description, Is.EqualTo("Locomotive"));
        Assert.That(model.ScaleValue, Is.EqualTo(87));
        Assert.That(model.HasScale, Is.True);
        Assert.That(model.ModelLengthUsesDefault, Is.False);
        Assert.That(model.ModelLength, Is.EqualTo(new LengthSettings(LengthUnit.Inch, Resolution.Fraction(64))));
        Assert.That(model.OriginalLengthUsesDefault, Is.True);
        Assert.That(model.OriginalLength, Is.EqualTo(new LengthSettings(LengthUnit.Meter, Resolution.Auto)), "starts with the default");
        Assert.That(model.ModelLengthDefaultText, Is.EqualTo("mm, 0.01 mm"));
        Assert.That(model.OriginalLengthDefaultText, Is.EqualTo("m, Auto"));
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(87.0, 87.0)]
    [TestCase(22.5, 22.5)]
    [TestCase(0.5, 0.5)]
    [TestCase(1.0, null)]
    public void ScaleFromValue(double value, double? expected)
    {
        var model = _CreateModel(Context.InitWithDefault());
        Assert.That(model.ScaleValue, Is.EqualTo(1.0), "no scale is 1:1");
        Assert.That(model.HasScale, Is.False);

        model.ScaleValue = value;
        Assert.That(model.IsScaleInvalid, Is.False);
        Assert.That(model.Scale, Is.EqualTo(expected));
        Assert.That(model.HasScale, Is.EqualTo(expected.HasValue), "1:1 is unscaled");
        Assert.That(model.CanApply, Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(0.0)]
    [TestCase(-87.0)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    public void RejectsInvalidScale(double value)
    {
        var model = _CreateModel(Context.InitWithDefault());
        model.ScaleValue = value;
        Assert.That(model.IsScaleInvalid, Is.True);
        Assert.That(model.Scale, Is.Null);
        Assert.That(model.CanApply, Is.False);
        Assert.That(model.Apply(), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ApplyWritesSettings()
    {
        var ctx = Context.InitWithDefault();
        ctx.DocumentController.NewModel();
        var model = _CreateModel(ctx);
        model.Description = "Steam locomotive";
        model.ScaleValue = 87;
        model.ModelLengthIsOwn = true;
        model.ModelLength = LengthSettingsOptions.ForUnit(LengthGroupKind.Model, LengthUnit.Inch);
        model.OriginalLengthIsOwn = true;
        model.OriginalLength = new LengthSettings(LengthUnit.FootInch, Resolution.Fraction(16));

        Assert.That(ctx.Document.Settings.Scale, Is.Null, "nothing changes before OK");
        Assert.That(model.Apply(), Is.True);

        var settings = ctx.Document.Settings;
        Assert.That(settings.Description, Is.EqualTo("Steam locomotive"));
        Assert.That(settings.Scale, Is.EqualTo(87));
        Assert.That(settings.ModelLength, Is.EqualTo(new LengthSettings(LengthUnit.Inch, Resolution.Fraction(64))));
        Assert.That(settings.OriginalLength, Is.EqualTo(new LengthSettings(LengthUnit.FootInch, Resolution.Fraction(16))));
        Assert.That(ctx.Document.HasUnsavedChanges, Is.True);
        Assert.That(UnitSettings.Current.Scale, Is.EqualTo(87));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WithoutApplyNothingChanges()
    {
        var ctx = Context.InitWithDefault();
        ctx.DocumentController.NewModel();
        var model = _CreateModel(ctx);
        model.ScaleValue = 87;
        model.ModelLengthIsOwn = true;
        model.Description = "Cancelled";

        // The dialog was cancelled: Apply is not called
        Assert.That(ctx.Document.Settings.Scale, Is.Null);
        Assert.That(ctx.Document.Settings.ModelLength, Is.Null);
        Assert.That(ctx.Document.Settings.Description, Is.Empty);
        Assert.That(ctx.Document.HasUnsavedChanges, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UseDefaultMakesGroupUndefined()
    {
        var ctx = Context.InitWithDefault();
        ctx.Document.Settings.SetModelLengthUnit(LengthUnit.Inch);

        var model = _CreateModel(ctx);
        model.ModelLengthUsesDefault = true;
        Assert.That(model.Apply(), Is.True);
        Assert.That(ctx.Document.Settings.ModelLength, Is.Null);

        // The undefined group follows the preferences
        ctx.Parameters.Get<UnitsParameterSet>().ModelLength = new LengthSettings(LengthUnit.Inch, Resolution.Fraction(16));
        Assert.That(UnitSettings.Current.Model, Is.EqualTo(new LengthSettings(LengthUnit.Inch, Resolution.Fraction(16))));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShowsAutoResolution()
    {
        var model = _CreateModel(Context.InitWithDefault());
        Assert.That(model.OriginalAutoInfo, Is.Null, "no scale");

        model.ScaleValue = 87;
        Assert.That(model.OriginalAutoInfo, Is.EqualTo("Auto: 0.0005 m"));

        model.OriginalLengthIsOwn = true;
        model.OriginalLength = LengthSettingsOptions.ForUnit(LengthGroupKind.Original, LengthUnit.Millimeter);
        Assert.That(model.OriginalAutoInfo, Is.EqualTo("Auto: 0.5 mm"));

        model.OriginalLength = new LengthSettings(LengthUnit.Millimeter, Resolution.Decimal(1));
        Assert.That(model.OriginalAutoInfo, Is.Null, "not Auto");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EditorResetsResolutionOnUnitChange()
    {
        var editor = new LengthSettingsEditor
        {
            GroupKind = LengthGroupKind.Model,
            Settings = new LengthSettings(LengthUnit.Millimeter, Resolution.Decimal(0.5))
        };
        Assert.That(((LengthOption<Resolution>)editor.ResolutionBox.SelectedItem).Label, Is.EqualTo("0.5 mm"));

        editor.UnitBox.SelectedItem = ((LengthOption<LengthUnit>[])editor.UnitBox.ItemsSource).First(o => o.Value == LengthUnit.Inch);
        Assert.That(editor.Settings, Is.EqualTo(new LengthSettings(LengthUnit.Inch, Resolution.Fraction(64))));
        Assert.That(((LengthOption<Resolution>)editor.ResolutionBox.SelectedItem).Label, Is.EqualTo("1/64\""));

        editor.ResolutionBox.SelectedItem = editor.ResolutionBox.Items.Cast<LengthOption<Resolution>>().First(o => o.Label == "0.01\"");
        Assert.That(editor.Settings, Is.EqualTo(new LengthSettings(LengthUnit.Inch, Resolution.Decimal(0.01))));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EditorOffersEveryUnitAndAutoOnlyForOriginalSize()
    {
        var modelEditor = new LengthSettingsEditor { GroupKind = LengthGroupKind.Model, Settings = new LengthSettings(LengthUnit.Millimeter, Resolution.Decimal(0.01)) };
        Assert.That(modelEditor.ResolutionBox.Items.Cast<LengthOption<Resolution>>().Select(o => o.Label), Has.No.Member("Auto"));
        Assert.That(modelEditor.UnitBox.Items.Cast<LengthOption<LengthUnit>>().Select(o => o.Label), Is.EqualTo(new[] { "mm", "cm", "m", "in", "ft-in" }));

        var originalEditor = new LengthSettingsEditor { GroupKind = LengthGroupKind.Original, Settings = new LengthSettings(LengthUnit.Meter, Resolution.Auto) };
        Assert.That(((LengthOption<Resolution>)originalEditor.ResolutionBox.SelectedItem).Label, Is.EqualTo("Auto"));
        Assert.That(originalEditor.UnitBox.Items.Cast<LengthOption<LengthUnit>>().Select(o => o.Label), Is.EqualTo(new[] { "mm", "cm", "m", "in", "ft-in" }));

        originalEditor.UnitBox.SelectedItem = originalEditor.UnitBox.Items.Cast<LengthOption<LengthUnit>>().First(o => o.Value == LengthUnit.FootInch);
        Assert.That(originalEditor.Settings, Is.EqualTo(new LengthSettings(LengthUnit.FootInch, Resolution.Auto)), "an original unit change resets to Auto");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EditorKeepsResolutionThatIsNotOffered()
    {
        var editor = new LengthSettingsEditor { GroupKind = LengthGroupKind.Model, Settings = new LengthSettings(LengthUnit.Millimeter, Resolution.Decimal(0.2)) };
        Assert.That(((LengthOption<Resolution>)editor.ResolutionBox.SelectedItem).Label, Is.EqualTo("0.2 mm"));
        Assert.That(editor.Settings.Resolution, Is.EqualTo(Resolution.Decimal(0.2)));
    }

    //--------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------

    #region Helper

    static DocumentSettingsDialogModel _CreateModel(Context ctx)
    {
        return new DocumentSettingsDialogModel(ctx.Document.Settings, ctx.Parameters.Get<UnitsParameterSet>());
    }

    #endregion
}
