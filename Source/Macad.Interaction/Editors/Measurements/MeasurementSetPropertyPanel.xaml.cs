using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using Macad.Common;
using Macad.Core;
using Macad.Core.Measurements;
using Macad.Interaction.Panels;
using Macad.Presentation;

namespace Macad.Interaction.Editors.Measurements;

/// <summary>
/// The property panel of a measurement set: name, visibility, layer and color of a saved set, or for the
/// Scratch set, which has none of these, a hint and the command to keep its measurements as a set. Below,
/// the list of the measurements; the selected one shows its own panel below this one.
/// </summary>
public partial class MeasurementSetPropertyPanel : PropertyPanel
{
    #region Properties

    /// <summary>
    /// The editor of the set shown, which holds the list and the selected measurement.
    /// </summary>
    public MeasurementSetEditor Editor
    {
        get { return _Editor; }
        private set
        {
            if (_Editor != value)
            {
                _Editor = value;
                RaisePropertyChanged();
                RaisePropertyChanged(nameof(MeasurementSet));
                RaisePropertyChanged(nameof(PanelHeader));
            }
        }
    }

    MeasurementSetEditor _Editor;


    /// <summary>
    /// The set shown.
    /// </summary>
    public MeasurementSet MeasurementSet
    {
        get { return _Editor?.Entity; }
    }


    /// <summary>
    /// The header of the panel, which tells the Scratch set from a saved set.
    /// </summary>
    public string PanelHeader
    {
        get { return MeasurementSet?.IsScratch ?? false ? "Scratch Set" : "Measurement Set"; }
    }


    /// <summary>
    /// Whether the set is drawn in its own color instead of the default measurement color.
    /// </summary>
    public bool HasOwnColor
    {
        get { return MeasurementSet?.Color != null; }
        set
        {
            var set = MeasurementSet;
            if (set == null || HasOwnColor == value)
                return;

            set.Color = value ? Colors.Measurement : null;
            InteractiveContext.Current.UndoHandler.Commit();
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(OwnColor));
        }
    }


    /// <summary>
    /// The own color of the set; the default measurement color if it has none.
    /// </summary>
    public Color OwnColor
    {
        get { return MeasurementSet?.Color ?? Colors.Measurement; }
        set
        {
            var set = MeasurementSet;
            if (set == null || set.Color == value)
                return;

            // Committed when the picker session ends
            set.Color = value;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(HasOwnColor));
        }
    }

    #endregion

    #region Initialization

    /// <inheritdoc/>
    public override void Initialize(BaseObject instance)
    {
        Editor = instance as MeasurementSetEditor;
        Debug.Assert(Editor != null);

        if (MeasurementSet != null)
        {
            MeasurementSet.PropertyChanged += _MeasurementSet_PropertyChanged;
        }

        if (Application.Current != null)
            InitializeComponent();
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override void Cleanup()
    {
        if (MeasurementSet != null)
        {
            MeasurementSet.PropertyChanged -= _MeasurementSet_PropertyChanged;
        }
        Editor = null;
    }

    #endregion

    #region Events

    void _MeasurementSet_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MeasurementSet.Color))
        {
            RaisePropertyChanged(nameof(HasOwnColor));
            RaisePropertyChanged(nameof(OwnColor));
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _ColorPicker_SessionEnded(object sender, PickerSessionEndedEventArgs e)
    {
        var undoHandler = InteractiveContext.Current.UndoHandler;
        if (e.IsChanged)
        {
            undoHandler.Commit();
        }
        else
        {
            // Reverted, or the color is the same as before: no undo step
            undoHandler.Revert();
        }
        InteractiveContext.Current.WorkspaceController.Invalidate();
    }

    #endregion
}
