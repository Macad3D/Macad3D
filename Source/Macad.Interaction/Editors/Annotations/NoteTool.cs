using Macad.Core.Annotations;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// Places one Note and ends, since its text is typed next: the text box in the property panel gets the focus.
/// The Note takes over the last choice of the box.
/// </summary>
public sealed class NoteTool : PointAnnotationTool
{
    protected override string ToolName => "Note";

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override bool RepeatsAfterCreation
    {
        get { return false; }
    }

    //--------------------------------------------------------------------------------------------------

    protected override PointAnnotation CreateAnnotation(MeasurePoint point)
    {
        return new NoteAnnotation(point)
        {
            HasBox = InteractiveContext.Current.EditorState.LastNoteHasBox
        };
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override void OnCreatedSelected(AnnotationEditor editor)
    {
        editor.EditText();
    }
}
