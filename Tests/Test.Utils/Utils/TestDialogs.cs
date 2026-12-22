using System.Collections.Generic;
using System.Linq;
using Macad.Interaction.Dialogs;
using NUnit.Framework;

namespace Macad.Test.Utils;

/// <summary>
/// Dialogs for unit tests. Answers can be preset per dialog with <see cref="Answer"/> or
/// <see cref="AnswerOnce"/>, keyed by the method name, e.g. <c>nameof(IDialogs.AssureLayerDeletion)</c>.
/// Questions without a preset answer return a default answer. All calls are recorded.
/// </summary>
public sealed class TestDialogs : IDialogs
{
    public record Call(string Name, object[] Arguments);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// All dialog calls in the order they occurred.
    /// </summary>
    public IReadOnlyList<Call> Calls => _Calls;

    readonly List<Call> _Calls = new();
    readonly Dictionary<string, object> _Answers = new();
    readonly Dictionary<string, Queue<object>> _QueuedAnswers = new();

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Sets the answer for all following calls of the dialog.
    /// </summary>
    public void Answer(string dialogName, object answer)
    {
        _Answers[dialogName] = answer;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Queues the answer for the next call of the dialog. Queued answers are used before the persistent answer.
    /// </summary>
    public void AnswerOnce(string dialogName, object answer)
    {
        if (!_QueuedAnswers.TryGetValue(dialogName, out var queue))
        {
            queue = new Queue<object>();
            _QueuedAnswers[dialogName] = queue;
        }
        queue.Enqueue(answer);
    }

    //--------------------------------------------------------------------------------------------------

    public bool WasShown(string dialogName)
    {
        return _Calls.Any(call => call.Name == dialogName);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Takes the next queued answer, or else the persistent answer. Returns false if neither is preset.
    /// </summary>
    bool _TryGetAnswer(string name, out object answer)
    {
        if (_QueuedAnswers.TryGetValue(name, out var queue) && queue.Count > 0)
        {
            answer = queue.Dequeue();
            return true;
        }

        return _Answers.TryGetValue(name, out answer);
    }

    //--------------------------------------------------------------------------------------------------

    T _Ask<T>(string name, T defaultAnswer, params object[] arguments)
    {
        _Record(name, arguments);

        if (!_TryGetAnswer(name, out var answer))
            return defaultAnswer;

        if (answer is T typedAnswer)
            return typedAnswer;
        if (answer == null && default(T) == null)
            return default;

        Assert.Fail($"The preset answer for dialog {name} is of type {answer?.GetType().Name ?? "null"}, but {typeof(T).Name} is needed.");
        return defaultAnswer;
    }

    //--------------------------------------------------------------------------------------------------

    FileDialogResult _AskFile(string name, FileDialogOptions options)
    {
        _Record(name, [options]);

        if (!_TryGetAnswer(name, out var answer))
            return null; // Cancelled

        switch (answer)
        {
            case null:
                return null;
            case string path:
                return new FileDialogResult(path);
            case FileDialogResult result:
                return result;
        }

        Assert.Fail($"The preset answer for dialog {name} is of type {answer.GetType().Name}, but a string or {nameof(FileDialogResult)} is needed.");
        return null;
    }

    //--------------------------------------------------------------------------------------------------

    void _Notify(string name, params object[] arguments)
    {
        _Record(name, arguments);
        TestContext.Out.WriteLine($"Dialog shown: {name}({string.Join(", ", arguments)})");
        TestContext.Out.Flush();
    }

    //--------------------------------------------------------------------------------------------------

    void _Record(string name, object[] arguments)
    {
        _Calls.Add(new Call(name, arguments));
    }

    //--------------------------------------------------------------------------------------------------

    #region Questions

    public SaveChangesAnswer AskForSavingChanges()
        => _Ask(nameof(AskForSavingChanges), SaveChangesAnswer.Discard);

    //--------------------------------------------------------------------------------------------------

    public SaveChangesAnswer AskForSavingModelChanges()
        => _Ask(nameof(AskForSavingModelChanges), SaveChangesAnswer.Discard);

    //--------------------------------------------------------------------------------------------------

    public ImportTarget AskDropImportBehaviour()
        => _Ask(nameof(AskDropImportBehaviour), ImportTarget.Cancel);

    //--------------------------------------------------------------------------------------------------

    public ReferencedBodiesAnswer AskBodyCloneBehaviour()
        => _Ask(nameof(AskBodyCloneBehaviour), ReferencedBodiesAnswer.Cancel);

    //--------------------------------------------------------------------------------------------------

    public ReferringMeasurementsAnswer AskDeleteReferringMeasurements(int count)
        => _Ask(nameof(AskDeleteReferringMeasurements), ReferringMeasurementsAnswer.Cancel, count);

    //--------------------------------------------------------------------------------------------------

    public bool AssureComponentDeletion(string componentName)
        => _Ask(nameof(AssureComponentDeletion), true, componentName);

    //--------------------------------------------------------------------------------------------------

    public bool AssureAssetDeletion(bool multiple)
        => _Ask(nameof(AssureAssetDeletion), true, multiple);

    //--------------------------------------------------------------------------------------------------

    public bool AssureLayerDeletion(IReadOnlyCollection<string> names)
        => _Ask(nameof(AssureLayerDeletion), true, names);

    //--------------------------------------------------------------------------------------------------

    public bool AssureFolderRemoval(IReadOnlyCollection<string> names)
        => _Ask(nameof(AssureFolderRemoval), true, names);

    //--------------------------------------------------------------------------------------------------

    public UpdateAnswer InformUpdateAvailable(string updateVersion, string updateUrl, bool autoCheckDisabled)
        => _Ask(nameof(InformUpdateAvailable), new UpdateAnswer(false, autoCheckDisabled), updateVersion, updateUrl, autoCheckDisabled);

    //--------------------------------------------------------------------------------------------------

    public bool AskUseAspectRatioFromImageFile()
        => _Ask(nameof(AskUseAspectRatioFromImageFile), false);

    //--------------------------------------------------------------------------------------------------

    public bool AskUseDimensionsFromImageFile(double dimX, double dimY)
        => _Ask(nameof(AskUseDimensionsFromImageFile), false, dimX, dimY);

    //--------------------------------------------------------------------------------------------------

    public bool AskSketchPointMerge(string pointList)
        => _Ask(nameof(AskSketchPointMerge), false, pointList);

    //--------------------------------------------------------------------------------------------------

    public bool AskMcpAlreadyStarted()
        => _Ask(nameof(AskMcpAlreadyStarted), false);

    //--------------------------------------------------------------------------------------------------

    public bool AskRemoveMissingRecentFile(string filePath)
        => _Ask(nameof(AskRemoveMissingRecentFile), false, filePath);

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Notifications

    public void PathNotRelativeToProject() => _Notify(nameof(PathNotRelativeToProject));

    //--------------------------------------------------------------------------------------------------

    public void CannotLoadFile(string filePath) => _Notify(nameof(CannotLoadFile), filePath);

    //--------------------------------------------------------------------------------------------------

    public void FileVersionIsNewer(string filePath) => _Notify(nameof(FileVersionIsNewer), filePath);

    //--------------------------------------------------------------------------------------------------

    public void FileLoadedWithErrors(string filePath) => _Notify(nameof(FileLoadedWithErrors), filePath);

    //--------------------------------------------------------------------------------------------------

    public void CannotSaveFile(string filePath) => _Notify(nameof(CannotSaveFile), filePath);

    //--------------------------------------------------------------------------------------------------

    public void CannotDelete(string name, string message) => _Notify(nameof(CannotDelete), name, message);

    //--------------------------------------------------------------------------------------------------

    public void CannotRename(string name, string message) => _Notify(nameof(CannotRename), name, message);

    //--------------------------------------------------------------------------------------------------

    public void CannotMove(string name, string message) => _Notify(nameof(CannotMove), name, message);

    //--------------------------------------------------------------------------------------------------

    public void CannotCopy(string name, string message) => _Notify(nameof(CannotCopy), name, message);

    //--------------------------------------------------------------------------------------------------

    public void CannotRunScript(string scriptName) => _Notify(nameof(CannotRunScript), scriptName);

    //--------------------------------------------------------------------------------------------------

    public void CannotExport(string filePath) => _Notify(nameof(CannotExport), filePath);

    //--------------------------------------------------------------------------------------------------

    public void CannotExportToClipboard() => _Notify(nameof(CannotExportToClipboard));

    //--------------------------------------------------------------------------------------------------

    public void CannotImport(string filePath) => _Notify(nameof(CannotImport), filePath);

    //--------------------------------------------------------------------------------------------------

    public void CannotImportFromClipboard() => _Notify(nameof(CannotImportFromClipboard));

    //--------------------------------------------------------------------------------------------------

    public void CannotLoadImage(string filePath) => _Notify(nameof(CannotLoadImage), filePath);

    //--------------------------------------------------------------------------------------------------

    public void CommandExecutionFailed(string detail) => _Notify(nameof(CommandExecutionFailed), detail);

    //--------------------------------------------------------------------------------------------------

    public void CannotStartTool(string message) => _Notify(nameof(CannotStartTool), message);

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region File Pickers

    public FileDialogResult AskOpenFile(FileDialogOptions options) => _AskFile(nameof(AskOpenFile), options);

    //--------------------------------------------------------------------------------------------------

    public FileDialogResult AskSaveFile(FileDialogOptions options) => _AskFile(nameof(AskSaveFile), options);

    //--------------------------------------------------------------------------------------------------

    #endregion
}
