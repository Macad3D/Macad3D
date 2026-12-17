using System;
using System.IO;
using System.IO.Compression;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Topology;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Infrastructure;

[TestFixture]
public class DocumentSettingsTests
{
    [Test]
    public void SaveAndLoad()
    {
        var fileName = TestData.GetTempFilePath("DocumentSettings_SaveAndLoad.model");
        var ctx = Context.InitWithDefault();
        _DefineSettings(ctx.Document);
        ctx.Workspace.DisplayMode = DisplayMode.Original;
        Assert.That(ctx.Document.SaveToFile(fileName), Is.True);

        var loaded = Model.CreateFromFile(fileName, new SerializationContext());
        Assert.That(loaded, Is.Not.Null);
        Assert.That(loaded.Settings.Description, Is.EqualTo("BR 01 steam locomotive, H0 gauge."));
        Assert.That(loaded.Settings.Scale, Is.EqualTo(87));
        Assert.That(loaded.Settings.ModelLength, Is.EqualTo(new LengthSettings(LengthUnit.Inch, Resolution.Fraction(64))));
        Assert.That(loaded.Settings.OriginalLength, Is.EqualTo(new LengthSettings(LengthUnit.FootInch, Resolution.Fraction(16))));
        Assert.That(loaded.Workspaces[0].DisplayMode, Is.EqualTo(DisplayMode.Original));
        Assert.That(loaded.HasUnsavedChanges, Is.False);

        // Changes to the loaded settings mark the loaded document, not the old one
        loaded.Settings.Description = "Changed";
        Assert.That(loaded.HasUnsavedChanges, Is.True);

        File.Delete(fileName);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SaveAndLoadUndefinedGroups()
    {
        var fileName = TestData.GetTempFilePath("DocumentSettings_Undefined.model");
        var ctx = Context.InitWithDefault();
        ctx.Document.Settings.Scale = 22.5;
        Assert.That(ctx.Document.SaveToFile(fileName), Is.True);

        var loaded = Model.CreateFromFile(fileName, new SerializationContext());
        Assert.That(loaded.Settings.Scale, Is.EqualTo(22.5));
        Assert.That(loaded.Settings.ModelLength, Is.Null);
        Assert.That(loaded.Settings.OriginalLength, Is.Null);
        Assert.That(loaded.Settings.Description, Is.Empty);

        File.Delete(fileName);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FileWithoutEntryLoadsEmptySettings()
    {
        var fileName = TestData.GetTempFilePath("DocumentSettings_NoEntry.model");
        var ctx = Context.InitWithDefault();
        _DefineSettings(ctx.Document);
        Assert.That(ctx.Document.SaveToFile(fileName), Is.True);

        // Files written before document settings existed have no entry
        using (var archive = ZipFile.Open(fileName, ZipArchiveMode.Update))
        {
            archive.GetEntry(DocumentSettings.FileEntryName)!.Delete();
        }

        var loaded = Model.CreateFromFile(fileName, new SerializationContext());
        Assert.That(loaded, Is.Not.Null);
        Assert.That(loaded.Settings.Scale, Is.Null);
        Assert.That(loaded.Settings.ModelLength, Is.Null);
        Assert.That(loaded.Settings.OriginalLength, Is.Null);
        Assert.That(loaded.Settings.Description, Is.Empty);

        // The settings of the loaded model still mark it unsaved
        loaded.Settings.Scale = 87;
        Assert.That(loaded.HasUnsavedChanges, Is.True);

        File.Delete(fileName);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReadFromFileWithoutLoadingModel()
    {
        var fileName = TestData.GetTempFilePath("DocumentSettings_ReadOnly.model");
        var ctx = Context.InitWithDefault();
        _DefineSettings(ctx.Document);
        Assert.That(ctx.Document.SaveToFile(fileName), Is.True);

        var settings = DocumentSettings.ReadFromFile(fileName);
        Assert.That(settings, Is.Not.Null);
        Assert.That(settings.Description, Is.EqualTo("BR 01 steam locomotive, H0 gauge."));
        Assert.That(settings.Scale, Is.EqualTo(87));

        // The active document is untouched
        Assert.That(ctx.Document.Settings.Description, Is.EqualTo("BR 01 steam locomotive, H0 gauge."));
        File.Delete(fileName);

        Assert.That(DocumentSettings.ReadFromFile(fileName), Is.Null, "a missing file can't be read");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UnitChangeResetsResolution()
    {
        var settings = new DocumentSettings();
        settings.ModelLength = new LengthSettings(LengthUnit.Millimeter, Resolution.Decimal(0.5));

        settings.SetModelLengthUnit(LengthUnit.Inch);
        Assert.That(settings.ModelLength, Is.EqualTo(new LengthSettings(LengthUnit.Inch, Resolution.Fraction(64))));

        settings.SetModelLengthUnit(LengthUnit.Millimeter);
        Assert.That(settings.ModelLength, Is.EqualTo(new LengthSettings(LengthUnit.Millimeter, Resolution.Decimal(0.01))));

        settings.OriginalLength = new LengthSettings(LengthUnit.Meter, Resolution.Decimal(0.01));
        settings.SetOriginalLengthUnit(LengthUnit.FootInch);
        Assert.That(settings.OriginalLength, Is.EqualTo(new LengthSettings(LengthUnit.FootInch, Resolution.Auto)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AcceptsEveryUnitForBothGroups()
    {
        var settings = new DocumentSettings();
        settings.ModelLength = new LengthSettings(LengthUnit.Meter, Resolution.Decimal(0.001));
        settings.ModelLength = new LengthSettings(LengthUnit.FootInch, Resolution.Fraction(16));
        settings.OriginalLength = new LengthSettings(LengthUnit.Inch, Resolution.Fraction(16));
        settings.OriginalLength = new LengthSettings(LengthUnit.Inch, Resolution.Auto);
        Assert.That(settings.ModelLength, Is.EqualTo(new LengthSettings(LengthUnit.FootInch, Resolution.Fraction(16))));
        Assert.That(settings.OriginalLength, Is.EqualTo(new LengthSettings(LengthUnit.Inch, Resolution.Auto)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RejectsInvalidValues()
    {
        var settings = new DocumentSettings();
        Assert.Throws<ArgumentOutOfRangeException>(() => settings.Scale = 0);
        Assert.Throws<ArgumentOutOfRangeException>(() => settings.Scale = -87);
        Assert.Throws<ArgumentException>(() => settings.ModelLength = new LengthSettings(LengthUnit.Millimeter, Resolution.Auto), "no Auto for model size");
        Assert.Throws<ArgumentException>(() => settings.OriginalLength = new LengthSettings(LengthUnit.Meter, Resolution.Fraction(16)), "fractions only for inches");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ChangesMarkUnsavedButAreNotUndoable()
    {
        var ctx = Context.InitWithDefault();
        ctx.DocumentController.NewModel();
        Assert.That(ctx.Document.HasUnsavedChanges, Is.False);

        ctx.Document.Settings.Scale = 87;
        ctx.UndoHandler.Commit();
        Assert.That(ctx.Document.HasUnsavedChanges, Is.True);
        Assert.That(ctx.UndoHandler.CanUndo, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DisplayModeMarksUnsaved()
    {
        var ctx = Context.InitWithDefault();
        ctx.DocumentController.NewModel();
        Assert.That(ctx.Document.HasUnsavedChanges, Is.False);

        ctx.Workspace.DisplayMode = DisplayMode.Original;
        Assert.That(ctx.Document.HasUnsavedChanges, Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UnitsParameterSetSurvivesSerialization()
    {
        var ctx = Context.InitWithDefault();
        var units = ctx.Parameters.Get<UnitsParameterSet>();
        units.ModelLength = new LengthSettings(LengthUnit.Inch, Resolution.Decimal(0.01));
        units.OriginalLength = new LengthSettings(LengthUnit.FootInch, Resolution.Foot);
        units.AngleResolution = 0.5;
        units.HideUnits = true;

        var data = Serializer.Serialize(ctx.Parameters, new SerializationContext(SerializationScope.Storage));
        var loaded = Serializer.Deserialize<ParameterSets>(data, new SerializationContext(SerializationScope.Storage));
        var loadedUnits = loaded.Get<UnitsParameterSet>();
        Assert.That(loadedUnits.ModelLength, Is.EqualTo(new LengthSettings(LengthUnit.Inch, Resolution.Decimal(0.01))));
        Assert.That(loadedUnits.OriginalLength, Is.EqualTo(new LengthSettings(LengthUnit.FootInch, Resolution.Foot)));
        Assert.That(loadedUnits.AngleResolution, Is.EqualTo(0.5));
        Assert.That(loadedUnits.HideUnits, Is.True);
    }

    [Test]
    public void CentimeterSurvivesSerialization()
    {
        var settings = new LengthSettings(LengthUnit.Centimeter, Resolution.Decimal(0.001));
        var data = Serializer.Serialize(settings, new SerializationContext(SerializationScope.Storage));
        Assert.That(Serializer.Deserialize<LengthSettings>(data, new SerializationContext(SerializationScope.Storage)), Is.EqualTo(settings));
    }

    //--------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------

    #region Helper

    static void _DefineSettings(Model model)
    {
        model.Settings.Description = "BR 01 steam locomotive, H0 gauge.";
        model.Settings.Scale = 87;
        model.Settings.SetModelLengthUnit(LengthUnit.Inch);
        model.Settings.OriginalLength = new LengthSettings(LengthUnit.FootInch, Resolution.Fraction(16));
    }

    #endregion
}
