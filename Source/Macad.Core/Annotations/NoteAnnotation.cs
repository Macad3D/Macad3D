using System;
using System.Collections.Generic;
using Macad.Common.Serialization;

namespace Macad.Core.Annotations;

/// <summary>
/// What a Note shows: its text, with or without a box.
/// </summary>
/// <param name="Text">The text, with <c>\n</c> between its lines.</param>
/// <param name="HasBox">Whether there is a rectangular box around it.</param>
public sealed record NoteContent(string Text, bool HasBox) : AnnotationContent
{
    /// <summary>
    /// The lines of the text, from top to bottom. There is at least one, and some can be empty.
    /// </summary>
    public IReadOnlyList<string> Lines
    {
        get { return Text.Split('\n'); }
    }
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Free text written by the user, of one or several lines, with or without a rectangular box.
/// </summary>
[SerializeType]
public sealed class NoteAnnotation : PointAnnotation
{
    #region Properties

    /// <summary>
    /// The text a new Note starts with.
    /// </summary>
    public const string DefaultText = "Note";

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The text, with <c>\n</c> between its lines and without spaces or empty lines around it. Other line
    /// breaks are converted, and control characters except tabs removed. It is never empty: setting an empty text keeps the current one. Recorded for undo.
    /// </summary>
    [SerializeMember]
    public string Text
    {
        get { return _Text; }
        set
        {
            var text = AnnotationText.CleanLines(value)?.Trim();
            if (string.IsNullOrEmpty(text) || text == _Text)
                return;

            ChangeProperty(() => _Text = text);
        }
    }

    string _Text = DefaultText;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether there is a rectangular box around the text. Recorded for undo.
    /// </summary>
    [SerializeMember]
    public bool HasBox
    {
        get { return _HasBox; }
        set
        {
            if (value == _HasBox)
                return;

            ChangeProperty(() => _HasBox = value);
        }
    }

    bool _HasBox = true;

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Creation

    /// <summary>
    /// Creates a Note on a point, with a box and without an offset.
    /// </summary>
    /// <param name="point">The point.</param>
    /// <param name="text">The text. An empty one becomes <see cref="DefaultText"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="point"/> is <c>null</c>.</exception>
    public NoteAnnotation(MeasurePoint point, string text = DefaultText)
        : base(point)
    {
        Text = text;
    }

    //--------------------------------------------------------------------------------------------------

    NoteAnnotation()
    {
        // needed for serialization
    }

    //--------------------------------------------------------------------------------------------------

    protected override AnnotationContent CreateContent()
    {
        return new NoteContent(_Text, _HasBox);
    }

    #endregion
}
