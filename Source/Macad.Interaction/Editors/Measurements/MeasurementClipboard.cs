using System;
using System.Collections.Generic;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Measurements;
using Macad.Core.Topology;

namespace Macad.Interaction.Editors.Measurements;

/// <summary>
/// Copies a single measurement to the clipboard and pastes it into the Active set. The referenced bodies
/// are written in full, like for every other thing that refers to a body: pasted into the same document,
/// the clone dialog decides whether the existing bodies are used or duplicated; pasted into another
/// document, the bodies come along. The formatted value goes along as plain text, like "123.40 mm".
/// </summary>
public static class MeasurementClipboard
{
    /// <summary>
    /// The clipboard format of a copied measurement.
    /// </summary>
    public const string ClipboardContentFormat = "Macad.MeasurementContent.1";

    //--------------------------------------------------------------------------------------------------

    [SerializeType]
    class ClipboardHeader
    {
        [SerializeMember]
        public Guid ModelGuid { get; set; }
    }

    //--------------------------------------------------------------------------------------------------

    static SerializationContext _CreateContext()
    {
        var context = new SerializationContext(SerializationScope.CopyPaste);
        context.SetInstance(InteractiveContext.Current.Document);
        context.SetInstance<IDocument>(InteractiveContext.Current.Document);
        return context;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Puts a copy of a measurement on the clipboard, with its formatted value as plain text.
    /// </summary>
    /// <param name="measurement">The measurement.</param>
    public static void Copy(Measurement measurement)
    {
        if (measurement == null)
            return;

        var context = _CreateContext();
        var writer = new Writer();
        var header = new ClipboardHeader { ModelGuid = InteractiveContext.Current.Document.Guid };
        if (!Serializer.Serialize(writer, header, context)
            || !Serializer.Serialize(writer, measurement, context))
            return;

        InteractiveContext.Current?.Clipboard.SetData(ClipboardContentFormat, writer.ToString(), measurement.FormatValueText());
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether the clipboard holds a copied measurement.
    /// </summary>
    public static bool ContainsMeasurement()
    {
        return InteractiveContext.Current?.Clipboard?.ContainsData(ClipboardContentFormat) ?? false;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Pastes the measurement on the clipboard into the Active set as one undo step, none in the Scratch
    /// set, and selects it.
    /// </summary>
    /// <param name="workspaceController">The workspace to paste into.</param>
    /// <returns>The set the measurement was pasted into, or null if nothing was pasted.</returns>
    public static IEnumerable<InteractiveEntity> Paste(WorkspaceController workspaceController)
    {
        var target = workspaceController.GetActiveMeasurementSet();
        var serialized = InteractiveContext.Current?.Clipboard.GetDataAsString(ClipboardContentFormat);
        if (target == null || serialized == null)
            return null;

        var document = InteractiveContext.Current.Document;
        var context = _CreateContext();
        var reader = new Reader(serialized, ReadOptions.RecreateGuids);
        var header = Serializer.Deserialize<ClipboardHeader>(reader, context);
        if (header == null)
            return null;

        // Same document: ask whether to use the existing bodies; another document: bring them along
        CloneOptions cloneOptions = header.ModelGuid == document.Guid
                                        ? new InteractiveCloneOptions()
                                        : new CloneOptions(true);
        context.SetInstance<CloneOptions>(cloneOptions);

        var measurement = Serializer.Deserialize<Measurement>(reader, context);
        if (measurement == null || ((cloneOptions as InteractiveCloneOptions)?.IsCanceled ?? false))
            return null;

        foreach (var entity in context.GetInstanceList<InteractiveEntity>())
        {
            document.Add(entity);
            entity.RaiseVisualChanged();
        }
        target.Add(measurement);
        InteractiveContext.Current.UndoHandler.Commit();

        workspaceController.Selection.SelectEntity(target);
        (workspaceController.CurrentEditor as MeasurementSetEditor)?.SelectMeasurement(measurement);
        workspaceController.Invalidate();
        return [target];
    }
}
