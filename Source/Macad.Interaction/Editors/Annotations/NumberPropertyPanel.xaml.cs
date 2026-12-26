using System.Windows;
using Macad.Core.Annotations;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// The property panel of a Number, below the list of its set: the label, the border shape and the point.
/// </summary>
public partial class NumberPropertyPanel : AnnotationPropertyPanel
{
    #region Properties

    NumberAnnotation _Number
    {
        get { return Item?.Annotation as NumberAnnotation; }
    }


    /// <summary>
    /// The label. An empty one is not accepted, the previous one comes back.
    /// </summary>
    public string Label
    {
        get { return _Number?.Label; }
        set
        {
            var number = _Number;
            if (number == null)
                return;

            var previous = number.Label;
            number.Label = value;
            if (number.Label != previous)
            {
                InteractiveContext.Current.UndoHandler.Commit();
            }
            RaisePropertyChanged(); // The number may not have taken the text as it was typed
        }
    }


    /// <summary>
    /// The stored name of the border shape. The next Number takes over the one set here.
    /// </summary>
    public string BorderShapeName
    {
        get { return _Number?.BorderShapeName; }
        set
        {
            var number = _Number;
            if (number == null || value == null)
                return;

            InteractiveContext.Current.EditorState.LastNumberBorderShape = value;
            if (number.BorderShapeName == value)
                return;

            number.BorderShapeName = value;
            InteractiveContext.Current.UndoHandler.Commit();
        }
    }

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
        RaisePropertyChanged(nameof(Label));
        RaisePropertyChanged(nameof(BorderShapeName));
    }

    #endregion
}
