using System.IO;
using System.Linq;
using Macad.Core.Topology;
using Macad.Exchange;
using Macad.Interaction;
using Macad.Interaction.Dialogs;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Infrastructure;

[TestFixture]
public class DialogTests
{
    [SetUp]
    public void SetUp()
    {
        Context.InitWithView(500);
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        Context.Current.Deinit();
    }

    //--------------------------------------------------------------------------------------------------

    #region Layers and Folders

    [Test]
    public void DeleteLayerCancelled()
    {
        var ctx = Context.Current;
        var layer = new Layer { Name = "ToDelete" };
        ctx.Layers.Add(layer);
        ctx.Dialogs.Answer(nameof(IDialogs.AssureLayerDeletion), false);

        LayerCommands.DeleteLayer.Execute(layer);

        Assert.That(ctx.Dialogs.WasShown(nameof(IDialogs.AssureLayerDeletion)));
        Assert.That(ctx.Layers.Contains(layer), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DeleteLayerConfirmedByDefault()
    {
        var ctx = Context.Current;
        var layer = new Layer { Name = "ToDelete" };
        ctx.Layers.Add(layer);

        LayerCommands.DeleteLayer.Execute(layer);

        Assert.That(ctx.Dialogs.Calls, Has.Count.EqualTo(1));
        Assert.That(ctx.Dialogs.Calls[0].Arguments[0], Is.EqualTo(new[] { "ToDelete" }));
        Assert.That(ctx.Layers.Contains(layer), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemoveFolderCancelled()
    {
        var ctx = Context.Current;
        var folder = FolderUtils.AddFolder(null);
        ctx.Dialogs.Answer(nameof(IDialogs.AssureFolderRemoval), false);

        Assert.That(FolderUtils.RemoveFolders([folder]), Is.False);

        Assert.That(ctx.Dialogs.WasShown(nameof(IDialogs.AssureFolderRemoval)));
        Assert.That(ctx.Document.Folders, Does.Contain(folder));
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Unsaved Changes

    [Test]
    public void NewModelWithUnsavedChangesCancelled()
    {
        var ctx = Context.Current;
        var oldModel = ctx.Document;
        oldModel.MarkAsUnsaved();
        ctx.Dialogs.Answer(nameof(IDialogs.AskForSavingModelChanges), SaveChangesAnswer.Cancel);

        DocumentCommands.CreateNewModel.Execute();

        Assert.That(ctx.Dialogs.WasShown(nameof(IDialogs.AskForSavingModelChanges)));
        Assert.That(ctx.Document, Is.SameAs(oldModel));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NewModelWithUnsavedChangesDiscarded()
    {
        var ctx = Context.Current;
        var oldModel = ctx.Document;
        oldModel.MarkAsUnsaved();
        ctx.Dialogs.Answer(nameof(IDialogs.AskForSavingModelChanges), SaveChangesAnswer.Discard);

        DocumentCommands.CreateNewModel.Execute();

        Assert.That(ctx.Document, Is.Not.SameAs(oldModel));
        Assert.That(ctx.Dialogs.WasShown(nameof(IDialogs.AskSaveFile)), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NewModelWithUnsavedChangesSaved()
    {
        var ctx = Context.Current;
        var oldModel = ctx.Document;
        oldModel.MarkAsUnsaved();
        var filePath = Path.Combine(TestData.TempDirectory, "DialogTests_Saved." + Model.FileExtension);
        File.Delete(filePath);
        ctx.Dialogs.Answer(nameof(IDialogs.AskForSavingModelChanges), SaveChangesAnswer.Save);
        ctx.Dialogs.AnswerOnce(nameof(IDialogs.AskSaveFile), filePath);

        DocumentCommands.CreateNewModel.Execute();

        Assert.That(File.Exists(filePath), Is.True);
        Assert.That(ctx.Document, Is.Not.SameAs(oldModel));
        File.Delete(filePath);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NewModelWithUnsavedChangesSaveCancelled()
    {
        var ctx = Context.Current;
        var oldModel = ctx.Document;
        oldModel.MarkAsUnsaved();
        ctx.Dialogs.Answer(nameof(IDialogs.AskForSavingModelChanges), SaveChangesAnswer.Save);

        // The file picker is cancelled by default
        DocumentCommands.CreateNewModel.Execute();

        Assert.That(ctx.Dialogs.WasShown(nameof(IDialogs.AskSaveFile)));
        Assert.That(ctx.Document, Is.SameAs(oldModel));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OpenModelWithUnsavedChangesCancelled()
    {
        var ctx = Context.Current;
        var oldModel = ctx.Document;
        oldModel.MarkAsUnsaved();
        ctx.Dialogs.Answer(nameof(IDialogs.AskForSavingModelChanges), SaveChangesAnswer.Cancel);

        DocumentCommands.OpenModelFrom.Execute();

        Assert.That(ctx.Dialogs.WasShown(nameof(IDialogs.AskForSavingModelChanges)));
        Assert.That(ctx.Dialogs.WasShown(nameof(IDialogs.AskOpenFile)), Is.False);
        Assert.That(ctx.Document, Is.SameAs(oldModel));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OpenModelWithUnsavedChangesDiscarded()
    {
        var ctx = Context.Current;
        var oldModel = ctx.Document;
        oldModel.MarkAsUnsaved();
        ctx.Dialogs.Answer(nameof(IDialogs.AskForSavingModelChanges), SaveChangesAnswer.Discard);

        // The file picker is cancelled by default
        DocumentCommands.OpenModelFrom.Execute();

        Assert.That(ctx.Dialogs.WasShown(nameof(IDialogs.AskSaveFile)), Is.False);
        Assert.That(ctx.Dialogs.WasShown(nameof(IDialogs.AskOpenFile)));
        Assert.That(ctx.Document, Is.SameAs(oldModel));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OpenModelWithUnsavedChangesSaved()
    {
        var ctx = Context.Current;
        var oldModel = ctx.Document;
        oldModel.MarkAsUnsaved();
        var filePath = Path.Combine(TestData.TempDirectory, "DialogTests_SavedBeforeOpen." + Model.FileExtension);
        File.Delete(filePath);
        ctx.Dialogs.Answer(nameof(IDialogs.AskForSavingModelChanges), SaveChangesAnswer.Save);
        ctx.Dialogs.AnswerOnce(nameof(IDialogs.AskSaveFile), filePath);
        ctx.Dialogs.AnswerOnce(nameof(IDialogs.AskOpenFile), filePath);

        DocumentCommands.OpenModelFrom.Execute();

        Assert.That(File.Exists(filePath), Is.True);
        Assert.That(ctx.Document, Is.Not.SameAs(oldModel));
        Assert.That(ctx.Document.FilePath, Is.EqualTo(filePath));
        File.Delete(filePath);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OpenBrokenModelFile()
    {
        var ctx = Context.Current;
        var filePath = Path.Combine(TestData.TempDirectory, "DialogTests_Broken." + Model.FileExtension);
        File.WriteAllText(filePath, "This is not a model.");

        Assert.That(ctx.DocumentController.OpenModel(filePath), Is.False);

        Assert.That(ctx.Dialogs.WasShown(nameof(IDialogs.CannotLoadFile)));
        File.Delete(filePath);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Import and Export

    [Test]
    public void ImportCancelled()
    {
        ExchangeModule.Initialize();
        var ctx = Context.Current;
        var entityCount = ctx.Document.EntityCount;

        ExchangeCommands.ImportFileToModel.Execute();

        Assert.That(ctx.Dialogs.WasShown(nameof(IDialogs.AskOpenFile)));
        Assert.That(ctx.Document.EntityCount, Is.EqualTo(entityCount));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExportCancelled()
    {
        ExchangeModule.Initialize();
        var ctx = Context.Current;
        TestGeomGenerator.CreateBox();

        ExchangeCommands.ExportVisibleBrep.Execute();

        Assert.That(ctx.Dialogs.WasShown(nameof(IDialogs.AskSaveFile)));
        Assert.That(ctx.Dialogs.WasShown(nameof(IDialogs.CannotExport)), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region TestDialogs

    [Test]
    public void QueuedAnswerIsUsedBeforePersistentAnswer()
    {
        var dialogs = Context.Current.Dialogs;
        dialogs.Answer(nameof(IDialogs.AskSketchPointMerge), false);
        dialogs.AnswerOnce(nameof(IDialogs.AskSketchPointMerge), true);

        Assert.That(dialogs.AskSketchPointMerge("p"), Is.True);
        Assert.That(dialogs.AskSketchPointMerge("p"), Is.False);
        Assert.That(dialogs.Calls, Has.Count.EqualTo(2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ContextStartsWithFreshDialogs()
    {
        Context.Current.Dialogs.Answer(nameof(IDialogs.AskSketchPointMerge), true);
        Context.Current.Dialogs.AskSketchPointMerge("p");

        Context.InitWithView(500);

        Assert.That(Context.Current.Dialogs.Calls, Is.Empty);
        Assert.That(Context.Current.Dialogs.AskSketchPointMerge("p"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}
