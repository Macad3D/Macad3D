using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using Macad.Core.Measurements;
using Macad.Core.Topology;
using Macad.Interaction.Panels;
using Macad.Interaction.Visual;

namespace Macad.Interaction.Editors.Measurements;

/// <summary>
/// The editor of a selected measurement set. Its property panel lists the measurements; selecting one,
/// there or by clicking it in the viewport, starts that measurement's own editor. Single measurements can
/// be hovered and clicked only while the set is selected: the first click selects the set, the next one a
/// measurement. A hidden set, or a set
/// on a hidden layer, is shown as a ghost while it is selected, without changing its visibility.
/// </summary>
public sealed class MeasurementSetEditor : Editor<MeasurementSet>
{
    #region Properties

    /// <summary>
    /// The measurements of the set, in the order of the set.
    /// </summary>
    public ObservableCollection<MeasurementItem> Items { get; } = new();

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The selected measurement, or null if none is selected. Selecting one starts its editor.
    /// </summary>
    public MeasurementItem SelectedItem
    {
        get { return _SelectedItem; }
        set
        {
            if (_SelectedItem == value || _IsUpdatingItems)
                return; // While the list is rebuilt, the list box deselects its removed items

            _MeasurementEditor?.Stop();
            _MeasurementEditor = null;

            _SelectedItem = value != null && Items.Contains(value) ? value : null;
            if (_SelectedItem != null && Active)
            {
                _MeasurementEditor = new MeasurementEditor(WorkspaceController, _SelectedItem);
                _MeasurementEditor.Start();
                if (ToolsActive)
                {
                    _MeasurementEditor.StartTools();
                }
            }

            _UpdateFocus();
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(MeasurementEditor));
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The editor of the selected measurement, or null if none is selected.
    /// </summary>
    public MeasurementEditor MeasurementEditor
    {
        get { return _MeasurementEditor; }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    VisualMeasurementSet _GhostVisual;
    MeasurementItem _SelectedItem;
    MeasurementEditor _MeasurementEditor;
    VisualMeasurementSet _FocusedVisual;
    bool _IsUpdatingItems;

    #endregion

    #region Start and Stop

    /// <inheritdoc/>
    protected override void OnStart()
    {
        _UpdateItems();
        _UpdateFocus();

        Entity.PropertyChanged += _Entity_PropertyChanged;
        Entity.MeasurementsInvalidated += _Entity_MeasurementsInvalidated;
        InteractiveEntity.VisualChanged += _InteractiveEntity_VisualChanged;
        Layer.InteractivityChanged += _Layer_InteractivityChanged;
        Layer.PresentationChanged += _Layer_InteractivityChanged;

        CreatePanel<MeasurementSetPropertyPanel>(this, PropertyPanelSortingKey.Body);
        _UpdateGhost();
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override void OnStop()
    {
        Layer.PresentationChanged -= _Layer_InteractivityChanged;
        Layer.InteractivityChanged -= _Layer_InteractivityChanged;
        InteractiveEntity.VisualChanged -= _InteractiveEntity_VisualChanged;
        Entity.MeasurementsInvalidated -= _Entity_MeasurementsInvalidated;
        Entity.PropertyChanged -= _Entity_PropertyChanged;

        SelectedItem = null;
        if (_FocusedVisual != null)
        {
            _FocusedVisual.FocusedMeasurement = null;
            _FocusedVisual.MeasurementsSelectable = false;
            _FocusedVisual = null;
        }

        _GhostVisual?.Remove();
        _GhostVisual = null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override IEnumerable<WorkspaceControl> GetChildren()
    {
        if (_MeasurementEditor != null)
        {
            yield return _MeasurementEditor;
        }

        foreach (var child in base.GetChildren())
        {
            yield return child;
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Selecting a measurement

    /// <summary>
    /// Selects a measurement of the set.
    /// </summary>
    /// <param name="measurement">The measurement, or null to select none.</param>
    public void SelectMeasurement(Measurement measurement)
    {
        SelectedItem = Items.FirstOrDefault(item => item.Measurement == measurement);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The measurement of this set under the mouse, or null if there is none.
    /// </summary>
    Measurement _GetClickedMeasurement(MouseEventData data)
    {
        if (data.DetectedOwner == null)
            return null;

        return (WorkspaceController.VisualObjects.Get(Entity) as VisualMeasurementSet)?.GetMeasurement(data.DetectedOwner);
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    /// <remarks>
    /// A click on a measurement of this set selects it, whatever modifier keys are held: Ctrl+click does
    /// not toggle the set off. Dragging the selected measurement is handled by its editor first.
    /// </remarks>
    public override bool OnMouseDown(MouseEventData data)
    {
        if (base.OnMouseDown(data))
            return true;

        return _GetClickedMeasurement(data) != null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override bool OnMouseUp(MouseEventData data)
    {
        if (base.OnMouseUp(data))
            return true;

        var measurement = _GetClickedMeasurement(data);
        if (measurement == null)
            return false;

        SelectMeasurement(measurement);
        data.Return.ForceReDetection = true;
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateFocus()
    {
        var visual = WorkspaceController.VisualObjects.Get(Entity) as VisualMeasurementSet;
        if (_FocusedVisual != null && _FocusedVisual != visual)
        {
            _FocusedVisual.FocusedMeasurement = null;
            _FocusedVisual.MeasurementsSelectable = false;
        }
        _FocusedVisual = visual;
        if (_FocusedVisual != null)
        {
            _FocusedVisual.FocusedMeasurement = _SelectedItem?.Measurement;
            _FocusedVisual.MeasurementsSelectable = Active;
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Updates

    void _UpdateItems()
    {
        var measurements = Entity.Measurements;
        if (Items.Select(item => item.Measurement).SequenceEqual(measurements))
        {
            // Only values or placements changed
            _RefreshItems();
            return;
        }

        var keptItems = Items.Where(item => measurements.Contains(item.Measurement)).ToDictionary(item => item.Measurement);
        int selectedIndex = _SelectedItem != null ? Items.IndexOf(_SelectedItem) : -1;
        int oldCount = Items.Count;

        _IsUpdatingItems = true;
        try
        {
            Items.Clear();
            foreach (var measurement in measurements)
            {
                var item = keptItems.GetValueOrDefault(measurement) ?? new MeasurementItem(measurement);
                item.Refresh();
                Items.Add(item);
            }
        }
        finally
        {
            _IsUpdatingItems = false;
        }

        if (_SelectedItem != null && !Items.Contains(_SelectedItem))
        {
            // Undo restores copies of the measurements: if the list kept its length, the copy is at the same position
            SelectedItem = Items.Count == oldCount && selectedIndex >= 0 ? Items[selectedIndex] : null;
        }
        else
        {
            RaisePropertyChanged(nameof(SelectedItem)); // Selects it in the rebuilt list again
        }
        _UpdateFocus();
    }

    //--------------------------------------------------------------------------------------------------

    void _RefreshItems()
    {
        foreach (var item in Items)
        {
            item.Refresh();
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _Entity_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MeasurementSet.Measurements))
        {
            _UpdateItems();
        }
        else if (e.PropertyName is nameof(MeasurementSet.IsVisible) or nameof(MeasurementSet.Layer))
        {
            _UpdateGhost();
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _Entity_MeasurementsInvalidated(MeasurementSet set)
    {
        _RefreshItems();
    }

    //--------------------------------------------------------------------------------------------------

    void _InteractiveEntity_VisualChanged(InteractiveEntity entity)
    {
        if (entity == Entity)
        {
            _GhostVisual?.Update();
            _UpdateFocus();
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _Layer_InteractivityChanged(Layer layer)
    {
        if (Entity?.Layer == layer)
        {
            _UpdateGhost();
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateGhost()
    {
        bool showGhost = !(Entity.IsVisible && (Entity.Layer?.IsVisible ?? true));
        if (showGhost)
        {
            _GhostVisual ??= new VisualMeasurementSet(WorkspaceController, Entity, isGhost: true);
        }
        else
        {
            _GhostVisual?.Remove();
            _GhostVisual = null;
        }
        WorkspaceController.Invalidate();
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Keys

    /// <inheritdoc/>
    /// <remarks>
    /// Esc clears the measurement selection, so Delete, Copy and Duplicate act on the set again.
    /// </remarks>
    public override bool OnKeyPressed(Key key, ModifierKeys modifierKeys)
    {
        if (base.OnKeyPressed(key, modifierKeys))
            return true;

        // While a tool runs, Esc ends the tool
        if (key == Key.Escape && modifierKeys == ModifierKeys.None && _SelectedItem != null && WorkspaceController.CurrentTool == null)
        {
            SelectedItem = null;
            return true;
        }
        return false;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Context menu

    /// <inheritdoc/>
    /// <remarks>
    /// Over model geometry, "Measure from here" offers the tools that can start from the element under
    /// the cursor, with it as their first input.
    /// </remarks>
    public override void EnrichContextMenu(ContextMenuItems itemList)
    {
        if (Entity.IsScratch)
        {
            itemList.AddCommand(MeasurementCommands.CreateSetFromScratchSet);
        }

        _MeasurementEditor?.EnrichContextMenu(itemList);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    [AutoRegister]
    internal static void Register()
    {
        RegisterEditor<MeasurementSetEditor>();
    }

    //--------------------------------------------------------------------------------------------------

}
