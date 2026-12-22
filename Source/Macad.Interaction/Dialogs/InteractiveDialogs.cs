using System.Collections.Generic;
using System.IO;
using System.Windows;
using Microsoft.Win32;
using Macad.Common;
using Macad.Presentation;

namespace Macad.Interaction.Dialogs;

/// <summary>
/// Shows the dialogs to the user. If no main window exists yet, e.g. while the welcome dialog
/// is shown on startup, the dialogs are shown without owner.
/// </summary>
public sealed class InteractiveDialogs : IDialogs
{
    static Window _Owner => Application.Current?.MainWindow;

    //--------------------------------------------------------------------------------------------------

    #region Questions

    public SaveChangesAnswer AskForSavingChanges()
    {
        return _ToSaveChangesAnswer(TaskDialog.ShowMessage(_Owner,
                                                           "Save changes?",
                                                           "There are unsaved changes left. Do you want to save them before exit?",
                                                           "Unsaved Changes",
                                                           TaskDialogCommonButtons.YesNoCancel, TaskDialogIcon.Warning));
    }

    //--------------------------------------------------------------------------------------------------

    public SaveChangesAnswer AskForSavingModelChanges()
    {
        return _ToSaveChangesAnswer(TaskDialog.ShowMessage(_Owner,
                                                           "Save current model?",
                                                           "The current model has unsaved changes, which will be discarded. Do you want to save the changes before proceeding?",
                                                           "Unsaved Changes",
                                                           TaskDialogCommonButtons.YesNoCancel, TaskDialogIcon.Warning));
    }

    //--------------------------------------------------------------------------------------------------

    static SaveChangesAnswer _ToSaveChangesAnswer(TaskDialogResults result)
    {
        return result switch
        {
            TaskDialogResults.Yes => SaveChangesAnswer.Save,
            TaskDialogResults.No => SaveChangesAnswer.Discard,
            _ => SaveChangesAnswer.Cancel
        };
    }

    //--------------------------------------------------------------------------------------------------

    public ImportTarget AskDropImportBehaviour()
    {
        var options = new TaskDialogOptions()
        {
            Owner = _Owner,
            MainIcon = TaskDialogIcon.Question,
            AllowDialogCancellation = true,
            Title = "Import Data",
            MainInstruction = "Where shall the file be imported to?",
            CommandButtons = new[]
            {
                "Create new model\nThe file will be imported into a new model.",
                "Merge into current\nThe file will be imported into the current model."
            },
            CommonButtons = TaskDialogCommonButtons.Cancel
        };

        var result = TaskDialog.Show(options);
        if (result.Result == TaskDialogResults.Command)
        {
            return result.CommandButtonResult == 1 ? ImportTarget.MergeIntoCurrent : ImportTarget.NewModel;
        }
        return ImportTarget.Cancel;
    }

    //--------------------------------------------------------------------------------------------------

    public ReferencedBodiesAnswer AskBodyCloneBehaviour()
    {
        var options = new TaskDialogOptions()
        {
            Owner = _Owner,
            MainIcon = TaskDialogIcon.Question,
            AllowDialogCancellation = true,
            Title = "Foreign Body References",
            MainInstruction = "The pasted content references bodies that already exist in this document.",
            CommandButtons = new[]
            {
                "Use existing bodies\nThe pasted content refers to the bodies already in the model.",
                "Duplicate referenced bodies\nThe referenced bodies are duplicated, and the pasted content refers to the duplicates."
            },
            DefaultButtonIndex = 0,
            CommonButtons = TaskDialogCommonButtons.None
        };

        var result = TaskDialog.Show(options);
        if (result.Result == TaskDialogResults.Command)
        {
            return result.CommandButtonResult == 1 ? ReferencedBodiesAnswer.Duplicate : ReferencedBodiesAnswer.UseExisting;
        }
        return ReferencedBodiesAnswer.Cancel;
    }

    //--------------------------------------------------------------------------------------------------

    public ReferringMeasurementsAnswer AskDeleteReferringMeasurements(int count)
    {
        var plural = count == 1 ? "" : "s";
        var options = new TaskDialogOptions()
        {
            Owner = _Owner,
            MainIcon = TaskDialogIcon.Question,
            AllowDialogCancellation = true,
            Title = "Delete Bodies",
            MainInstruction = $"{count} measurement{plural} refer{(count == 1 ? "s" : "")} to the bodies being deleted.",
            CommandButtons = new[]
            {
                $"Delete {count} measurement{plural} too\nThey can be restored with undo.",
                $"Keep {(count == 1 ? "it" : "them")} (broken)\nShown with a warning until the bodies are back."
            },
            CommonButtons = TaskDialogCommonButtons.Cancel
        };

        var result = TaskDialog.Show(options);
        if (result.Result == TaskDialogResults.Command)
        {
            return result.CommandButtonResult == 0 ? ReferringMeasurementsAnswer.Delete : ReferringMeasurementsAnswer.Keep;
        }
        return ReferringMeasurementsAnswer.Cancel;
    }

    //--------------------------------------------------------------------------------------------------

    public bool AssureComponentDeletion(string componentName)
    {
        return TaskDialog.ShowMessage(_Owner,
                                      $"Remove {componentName} component?",
                                      $"Do you really want to remove the {componentName} component from this entity?",
                                      "Remove Component",
                                      TaskDialogCommonButtons.OKCancel, TaskDialogIcon.Warning) == TaskDialogResults.Ok;
    }

    //--------------------------------------------------------------------------------------------------

    public bool AssureAssetDeletion(bool multiple)
    {
        var s = multiple ? "s" : "";
        return TaskDialog.ShowMessage(_Owner,
                                      $"Permanently delete asset{s}?",
                                      $"The file{s} of the selected asset{s} will be deleted permanently. This action cannot be reverted. The asset file is moved to the recycle bin of your drive, if enabled.",
                                      $"Delete Asset{s}",
                                      TaskDialogCommonButtons.OKCancel, TaskDialogIcon.Warning) == TaskDialogResults.Ok;
    }

    //--------------------------------------------------------------------------------------------------

    public bool AssureLayerDeletion(IReadOnlyCollection<string> names)
    {
        var s = names.Count > 1 ? "s" : "";
        return TaskDialog.ShowMessage(_Owner,
                                      $"Delete selected layer{s}?",
                                      $"The layer{s} '{string.Join(", ", names)}' will be deleted permanently. This action cannot be reverted. All entities assigned to this layer will be reassigned to the default layer.",
                                      $"Delete Layer{s}",
                                      TaskDialogCommonButtons.OKCancel, TaskDialogIcon.Warning) == TaskDialogResults.Ok;
    }

    //--------------------------------------------------------------------------------------------------

    public bool AssureFolderRemoval(IReadOnlyCollection<string> names)
    {
        var s = names.Count > 1 ? "s" : "";
        return TaskDialog.ShowMessage(_Owner,
                                      $"Remove selected folder{s}?",
                                      $"The folder{s} '{string.Join(", ", names)}' will be removed. All entities and folders inside will be moved to the parent folder.",
                                      $"Remove Folder{s}",
                                      TaskDialogCommonButtons.OKCancel, TaskDialogIcon.Warning) == TaskDialogResults.Ok;
    }

    //--------------------------------------------------------------------------------------------------

    public UpdateAnswer InformUpdateAvailable(string updateVersion, string updateUrl, bool autoCheckDisabled)
    {
        var options = new TaskDialogOptions()
        {
            Owner = _Owner,
            MainIcon = TaskDialogIcon.Information,
            AllowDialogCancellation = true,
            Title = "Update available",
            MainInstruction = $"A new version is available for download.",
            VerificationText = "Disable update check",
            VerificationByDefault = autoCheckDisabled,
            CommandButtons = new[]
            {
                $"Update now to {updateVersion}\nYou will be forwarded to the download page where you can load and install the update.",
                $"Update later\nYou can download the update later by navigating to the address {updateUrl}."
            },
            CommonButtons = TaskDialogCommonButtons.None
        };

        var result = TaskDialog.Show(options);
        var updateNow = result.Result == TaskDialogResults.Command && result.CommandButtonResult == 0;
        return new UpdateAnswer(updateNow, result.VerificationChecked ?? false);
    }

    //--------------------------------------------------------------------------------------------------

    public bool AskUseAspectRatioFromImageFile()
    {
        return TaskDialog.ShowMessage(_Owner,
                                      $"Use Aspect Ratio from image?",
                                      $"The loaded image file has a different aspect ratio than the plane it will be assigned to. Should the Y-dimension of the plane adjusted to match the aspect ratio of the image?",
                                      $"Aspect Ratio",
                                      TaskDialogCommonButtons.YesNo, TaskDialogIcon.Question) == TaskDialogResults.Yes;
    }

    //--------------------------------------------------------------------------------------------------

    public bool AskUseDimensionsFromImageFile(double dimX, double dimY)
    {
        return TaskDialog.ShowMessage(_Owner,
                                      $"Use dimensions from image?",
                                      $"The loaded image file has different dimensions than the plane it will be assigned to. Should the dimensions of the plane adjusted to match the image?\n\nImage dimensions: {dimX.ToRoundedString()} mm x {dimY.ToRoundedString()} mm.",
                                      $"Dimensions",
                                      TaskDialogCommonButtons.YesNo, TaskDialogIcon.Question) == TaskDialogResults.Yes;
    }

    //--------------------------------------------------------------------------------------------------

    public bool AskSketchPointMerge(string pointList)
    {
        return TaskDialog.ShowMessage(_Owner,
                                      $"Merge coincident points?",
                                      $"The following points are very close in position. These could be combined into one point if they should be coincident.\n Points: {pointList}",
                                      $"Merge Points",
                                      TaskDialogCommonButtons.YesNo, TaskDialogIcon.Question) == TaskDialogResults.Yes;
    }

    //--------------------------------------------------------------------------------------------------

    public bool AskMcpAlreadyStarted()
    {
        return TaskDialog.ShowMessage(_Owner,
                                      "Shut down the other server instance?",
                                      "The MCP server of another Macad|3D instance is already running. Stop it there and start it in this instance? "
                                      + "The agents connected to the other instance will connect to this one.",
                                      "MCP server already started.",
                                      TaskDialogCommonButtons.YesNo, TaskDialogIcon.Question) == TaskDialogResults.Yes;
    }

    //--------------------------------------------------------------------------------------------------

    public bool AskRemoveMissingRecentFile(string filePath)
    {
        return TaskDialog.ShowMessage(_Owner,
                                      $"Recent file {Path.GetFileName(filePath)} not found.",
                                      $"The selected file {filePath} does no longer exist. Should it be removed from the recent file list?",
                                      "Recent file not found",
                                      TaskDialogCommonButtons.YesNo, TaskDialogIcon.Error) == TaskDialogResults.Yes;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Notifications

    static void _ShowError(string mainInstruction, string content, string title, TaskDialogIcon icon = TaskDialogIcon.Error)
    {
        TaskDialog.ShowMessage(_Owner, mainInstruction, content, title, TaskDialogCommonButtons.Close, icon);
    }

    //--------------------------------------------------------------------------------------------------

    public void PathNotRelativeToProject()
    {
        _ShowError("Path not in project directory.",
                   "The selected path is not part of the project directory or any subdirectory of the project directory. This is needed for correct reference.",
                   "Path not valid");
    }

    //--------------------------------------------------------------------------------------------------

    public void CannotLoadFile(string filePath)
    {
        _ShowError($"Loading file {Path.GetFileName(filePath)} failed.",
                   $"The selected file {filePath} could not be loaded. This maybe because it is not found or has an invalid format.",
                   "File loading failed");
    }

    //--------------------------------------------------------------------------------------------------

    public void FileVersionIsNewer(string filePath)
    {
        _ShowError($"File format of {Path.GetFileName(filePath)} is newer.",
                   $"The selected file {filePath} was saved in a newer file format version, and can not safely be loaded. Please consider updating the program version.",
                   "File loading failed");
    }

    //--------------------------------------------------------------------------------------------------

    public void FileLoadedWithErrors(string filePath)
    {
        _ShowError($"File {Path.GetFileName(filePath)} loaded with errors.",
                   $"The selected file {filePath} has been loaded, but errors occurred. See log for details. It is recommended to check the content and save to a new file.",
                   "File loading",
                   TaskDialogIcon.Warning);
    }

    //--------------------------------------------------------------------------------------------------

    public void CannotSaveFile(string filePath)
    {
        _ShowError($"Saving file {Path.GetFileName(filePath)} failed.",
                   $"The selected file {filePath} could not be saved. This maybe because it is read-only or the path does not exists.",
                   "File saving failed");
    }

    //--------------------------------------------------------------------------------------------------

    public void CannotDelete(string name, string message)
    {
        _ShowError($"Deleting asset {Path.GetFileName(name)} failed.", message, "Asset deletion failed");
    }

    //--------------------------------------------------------------------------------------------------

    public void CannotRename(string name, string message)
    {
        _ShowError($"Renaming asset {Path.GetFileName(name)} failed.", message, "Asset renaming failed");
    }

    //--------------------------------------------------------------------------------------------------

    public void CannotMove(string name, string message)
    {
        _ShowError($"Moving asset {Path.GetFileName(name)} failed.", message, "Asset moving failed");
    }

    //--------------------------------------------------------------------------------------------------

    public void CannotCopy(string name, string message)
    {
        _ShowError($"Copying asset {Path.GetFileName(name)} failed.", message, "Asset copy failed");
    }

    //--------------------------------------------------------------------------------------------------

    public void CannotRunScript(string scriptName)
    {
        _ShowError($"Running script {Path.GetFileName(scriptName)} failed.",
                   $"The script {scriptName} cannot be compiled or failed to run. Please check log for details.",
                   "Run script failed");
    }

    //--------------------------------------------------------------------------------------------------

    public void CannotExport(string filePath)
    {
        _ShowError($"Export to file {Path.GetFileName(filePath)} failed.",
                   $"The export to {filePath} has failed. This maybe because it is read-only, the path does not exists or the exporter itself threw an error. Please check log for details.",
                   "Export failed");
    }

    //--------------------------------------------------------------------------------------------------

    public void CannotExportToClipboard()
    {
        _ShowError($"Export to clipboard failed.",
                   $"The export to clipboard has failed. This maybe because the export format does not support this or the exporter itself threw an error. Please check log for details.",
                   "Export failed");
    }

    //--------------------------------------------------------------------------------------------------

    public void CannotImport(string filePath)
    {
        _ShowError($"Import of file {Path.GetFileName(filePath)} failed.",
                   $"The import from {filePath} has failed. This maybe because the path does not exists or the importer itself threw an error. Please check log for details.",
                   "Import failed");
    }

    //--------------------------------------------------------------------------------------------------

    public void CannotImportFromClipboard()
    {
        _ShowError($"Import from clipboard failed.",
                   $"The import from clipboard has failed. This maybe because the import format does not support this or the importer itself threw an error. Please check log for details.",
                   "Import failed");
    }

    //--------------------------------------------------------------------------------------------------

    public void CannotLoadImage(string filePath)
    {
        _ShowError($"Loading image from file {Path.GetFileName(filePath)} failed.",
                   $"The file {filePath} does not contain valid image data or the image format is not supported.",
                   "Image loading failed");
    }

    //--------------------------------------------------------------------------------------------------

    public void CommandExecutionFailed(string detail)
    {
        _ShowError("Command execution failed.",
                   $"The selected command did not execute successfully. {detail} Please check log for details.",
                   "Command failed");
    }

    //--------------------------------------------------------------------------------------------------

    public void CannotStartTool(string message)
    {
        _ShowError("This Tool cannot be started.", message, "Tool failed");
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region File Pickers

    public FileDialogResult AskOpenFile(FileDialogOptions options)
    {
        var dlg = new OpenFileDialog()
        {
            CheckFileExists = true,
        };
        return _ShowFileDialog(dlg, options);
    }

    //--------------------------------------------------------------------------------------------------

    public FileDialogResult AskSaveFile(FileDialogOptions options)
    {
        var dlg = new SaveFileDialog()
        {
            CheckPathExists = true,
            OverwritePrompt = true,
        };
        return _ShowFileDialog(dlg, options);
    }

    //--------------------------------------------------------------------------------------------------

    static FileDialogResult _ShowFileDialog(FileDialog dlg, FileDialogOptions options)
    {
        if (options.Title != null)
            dlg.Title = options.Title;
        if (options.Filter != null)
            dlg.Filter = options.Filter;
        dlg.FilterIndex = options.FilterIndex;
        if (options.InitialDirectory != null)
            dlg.InitialDirectory = options.InitialDirectory;
        if (options.FileName != null)
            dlg.FileName = options.FileName;
        if (options.DefaultExt != null)
            dlg.DefaultExt = options.DefaultExt;

        var owner = options.Owner ?? _Owner;
        var result = owner != null ? dlg.ShowDialog(owner) : dlg.ShowDialog();
        if (!(result ?? false))
            return null;

        return new FileDialogResult(dlg.FileName, dlg.FilterIndex);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}
