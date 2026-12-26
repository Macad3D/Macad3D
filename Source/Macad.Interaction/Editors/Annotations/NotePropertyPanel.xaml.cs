using System.Windows;
using Macad.Core.Annotations;
using Macad.Presentation;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// The property panel of a Note, below the list of its set: the text, the box and the point.
/// </summary>
public partial class NotePropertyPanel : AnnotationPropertyPanel
{
    #region Properties

    NoteAnnotation _Note
    {
        get { return Item?.Annotation as NoteAnnotation; }
    }


    /// <summary>
    /// The text. An empty one is not accepted, the previous one comes back.
    /// </summary>
    public string Text
    {
        get { return _Note?.Text; }
        set
        {
            var note = _Note;
            if (note == null)
                return;

            var previous = note.Text;
            note.Text = value;
            if (note.Text != previous)
            {
                InteractiveContext.Current.UndoHandler.Commit();
            }
            RaisePropertyChanged(); // The Note may not have taken the text as it was typed
        }
    }


    /// <summary>
    /// Whether the text is in a box. The next Note takes over the choice made here.
    /// </summary>
    public bool HasBox
    {
        get { return _Note?.HasBox ?? false; }
        set
        {
            var note = _Note;
            if (note == null)
                return;

            InteractiveContext.Current.EditorState.LastNoteHasBox = value;
            if (note.HasBox == value)
                return;

            note.HasBox = value;
            InteractiveContext.Current.UndoHandler.Commit();
        }
    }


    /// <summary>
    /// Whether <see cref="EditText"/> was called for this panel.
    /// </summary>
    public bool IsTextRequested { get; private set; }

    #endregion

    #region Initialization and Updates

    /// <inheritdoc/>
    protected override void OnInitialize()
    {
        if (Application.Current != null)
            InitializeComponent();
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override void OnItemChanged()
    {
        RaisePropertyChanged(nameof(Text));
        RaisePropertyChanged(nameof(HasBox));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Gives the focus to the text box with everything selected, as soon as the panel is shown.
    /// </summary>
    public void EditText()
    {
        IsTextRequested = true;
        if (NoteTextBox != null)
        {
            PresentationHelper.FocusAndSelectAll(NoteTextBox);
        }
    }

    #endregion
}
