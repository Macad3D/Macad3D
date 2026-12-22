using System.Collections.Generic;
using System.Windows;

namespace Macad.Interaction.Dialogs;

/// <summary>
/// Answer to the question whether unsaved changes should be saved.
/// </summary>
public enum SaveChangesAnswer
{
    Save,
    Discard,
    Cancel
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Answer to the question where an imported file should go.
/// </summary>
public enum ImportTarget
{
    NewModel,
    MergeIntoCurrent,
    Cancel
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Answer to the question how references to foreign bodies are handled when cloning.
/// </summary>
public enum ReferencedBodiesAnswer
{
    UseExisting,
    Duplicate,
    Cancel
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Answer to the question what happens to the measurements referring to bodies that are deleted.
/// </summary>
public enum ReferringMeasurementsAnswer
{
    /// <summary>The measurements are deleted with the bodies.</summary>
    Delete,
    /// <summary>The measurements are kept; they are Broken until the bodies are back.</summary>
    Keep,
    /// <summary>Nothing is deleted.</summary>
    Cancel
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Answer to the notification that an update is available.
/// </summary>
/// <param name="UpdateNow">True if the user wants to go to the download page now.</param>
/// <param name="DisableAutoCheck">True if the user disabled the automatic update check.</param>
public readonly record struct UpdateAnswer(bool UpdateNow, bool DisableAutoCheck);

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Options for a file open or save dialog.
/// </summary>
public sealed class FileDialogOptions
{
    public string Title { get; init; }
    /// <summary>Filter string in the format of the Windows file dialogs, e.g. "Text files|*.txt|All files|*.*".</summary>
    public string Filter { get; init; }
    /// <summary>One-based index of the preselected filter.</summary>
    public int FilterIndex { get; init; } = 1;
    public string InitialDirectory { get; init; }
    public string FileName { get; init; }
    /// <summary>Default extension without point.</summary>
    public string DefaultExt { get; init; }
    /// <summary>Owner window of the dialog. If null, the main window is used.</summary>
    public Window Owner { get; init; }
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Result of a file open or save dialog. A cancelled dialog returns null instead of a result.
/// </summary>
/// <param name="FileName">The selected file path.</param>
/// <param name="FilterIndex">One-based index of the selected filter, or null if unknown.</param>
public sealed record FileDialogResult(string FileName, int? FilterIndex = null);

//--------------------------------------------------------------------------------------------------

/// <summary>
/// All message boxes, questions and file pickers shown to the user. The instance is available
/// at <see cref="InteractiveContext.Dialogs"/>.
/// </summary>
public interface IDialogs
{
    #region Questions

    SaveChangesAnswer AskForSavingChanges();
    SaveChangesAnswer AskForSavingModelChanges();
    ImportTarget AskDropImportBehaviour();
    ReferencedBodiesAnswer AskBodyCloneBehaviour();
    /// <summary>
    /// Asks whether the measurements referring to bodies about to be deleted are deleted too.
    /// </summary>
    /// <param name="count">The number of measurements referring to the bodies.</param>
    ReferringMeasurementsAnswer AskDeleteReferringMeasurements(int count);
    bool AssureComponentDeletion(string componentName);
    bool AssureAssetDeletion(bool multiple);
    bool AssureLayerDeletion(IReadOnlyCollection<string> names);
    bool AssureFolderRemoval(IReadOnlyCollection<string> names);
    UpdateAnswer InformUpdateAvailable(string updateVersion, string updateUrl, bool autoCheckDisabled);
    bool AskUseAspectRatioFromImageFile();
    bool AskUseDimensionsFromImageFile(double dimX, double dimY);
    bool AskSketchPointMerge(string pointList);
    bool AskMcpAlreadyStarted();
    /// <summary>
    /// Tells that a recent file does no longer exist, and asks if it should be removed from the recent file list.
    /// </summary>
    bool AskRemoveMissingRecentFile(string filePath);

    #endregion

    #region Notifications

    void PathNotRelativeToProject();
    void CannotLoadFile(string filePath);
    void FileVersionIsNewer(string filePath);
    void FileLoadedWithErrors(string filePath);
    void CannotSaveFile(string filePath);
    void CannotDelete(string name, string message);
    void CannotRename(string name, string message);
    void CannotMove(string name, string message);
    void CannotCopy(string name, string message);
    void CannotRunScript(string scriptName);
    void CannotExport(string filePath);
    void CannotExportToClipboard();
    void CannotImport(string filePath);
    void CannotImportFromClipboard();
    void CannotLoadImage(string filePath);
    void CommandExecutionFailed(string detail);
    void CannotStartTool(string message);

    #endregion

    #region File Pickers

    /// <summary>
    /// Asks for an existing file to open. Returns null if cancelled.
    /// </summary>
    FileDialogResult AskOpenFile(FileDialogOptions options);

    /// <summary>
    /// Asks for a file path to save to. Returns null if cancelled.
    /// </summary>
    FileDialogResult AskSaveFile(FileDialogOptions options);

    #endregion
}
