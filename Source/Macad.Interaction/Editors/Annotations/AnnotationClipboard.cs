using System;
using System.Collections.Generic;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Core.Topology;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// Copies a single annotation to the clipboard and pastes it into the Active set. The referenced bodies
/// are written in full, like for every other thing that refers to a body: pasted into the same document,
/// the clone dialog decides whether the existing bodies are used or duplicated; pasted into another
/// document, the bodies come along. The formatted value of a measurement, like "123.40 mm", or the
/// label of a Number, the name of a Symbol or the text of a Note goes along as plain text.
/// </summary>
public static class AnnotationClipboard
{
    /// <summary>
    /// The clipboard format of a copied annotation.
    /// </summary>
    public const string ClipboardContentFormat = "Macad.AnnotationContent.1";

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
    /// Puts a copy of an annotation on the clipboard, together with the text it shows.
    /// </summary>
    /// <param name="annotation">The annotation.</param>
    public static void Copy(Annotation annotation)
    {
        if (annotation == null)
            return;

        var context = _CreateContext();
        var writer = new Writer();
        var header = new ClipboardHeader { ModelGuid = InteractiveContext.Current.Document.Guid };
        if (!Serializer.Serialize(writer, header, context)
            || !Serializer.Serialize(writer, annotation, context))
            return;

        var clipboard = InteractiveContext.Current?.Clipboard;
        if (_GetPlainText(annotation) is { } text)
        {
            clipboard?.SetData(ClipboardContentFormat, writer.ToString(), text);
        }
        else
        {
            clipboard?.SetData(ClipboardContentFormat, writer.ToString());
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The plain text for the clipboard, or null for an annotation without text.
    /// </summary>
    static string _GetPlainText(Annotation annotation)
    {
        return annotation switch
        {
            Measurement measurement => measurement.FormatValueText(),
            NumberAnnotation number => number.Label,
            SymbolAnnotation symbol => symbol.Title,
            NoteAnnotation note => note.Text.ReplaceLineEndings(), // Of Windows, for other programs
            _ => null
        };
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether the clipboard holds a copied annotation.
    /// </summary>
    public static bool ContainsAnnotation()
    {
        return InteractiveContext.Current?.Clipboard?.ContainsData(ClipboardContentFormat) ?? false;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Pastes the annotation on the clipboard into the Active set as one undo step, none in the Scratch
    /// set, and selects it.
    /// </summary>
    /// <param name="workspaceController">The workspace to paste into.</param>
    /// <returns>The set the annotation was pasted into, or null if nothing was pasted.</returns>
    public static IEnumerable<InteractiveEntity> Paste(WorkspaceController workspaceController)
    {
        var target = workspaceController.GetActiveAnnotationSet();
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

        var annotation = Serializer.Deserialize<Annotation>(reader, context);
        if (annotation == null || ((cloneOptions as InteractiveCloneOptions)?.IsCanceled ?? false))
            return null;

        foreach (var entity in context.GetInstanceList<InteractiveEntity>())
        {
            document.Add(entity);
            entity.RaiseVisualChanged();
        }
        target.Add(annotation);
        InteractiveContext.Current.UndoHandler.Commit();

        workspaceController.Selection.SelectEntity(target);
        (workspaceController.CurrentEditor as AnnotationSetEditor)?.SelectAnnotation(annotation);
        workspaceController.Invalidate();
        return [target];
    }
}
