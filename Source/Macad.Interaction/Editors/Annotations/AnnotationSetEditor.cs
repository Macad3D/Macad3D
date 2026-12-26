using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows.Input;
using Macad.Core.Annotations;
using Macad.Core.Topology;
using Macad.Interaction.Panels;
using Macad.Interaction.Visual;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// The editor of a selected annotation set. Its property panel lists the annotations; selecting one,
/// there or by clicking it in the viewport, starts that annotation's own editor. Single annotations can
/// be hovered and clicked only while the set is selected: the first click selects the set, the next one a
/// annotation. A hidden set, or a set
/// on a hidden layer, is shown as a ghost while it is selected, without changing its visibility.
/// </summary>
public sealed class AnnotationSetEditor : Editor<AnnotationSet>
{
    #region Properties

    /// <summary>
    /// The annotations of the set, in the order of the set.
    /// </summary>
    public ObservableCollection<AnnotationItem> Items { get; } = new();

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The selected annotation, or null if none is selected. Selecting one starts its editor.
    /// </summary>
    public AnnotationItem SelectedItem
    {
        get { return _SelectedItem; }
        set
        {
            if (_SelectedItem == value || _IsUpdatingItems)
                return; // While the list is rebuilt, the list box deselects its removed items

            _AnnotationEditor?.Stop();
            _AnnotationEditor = null;

            _SelectedItem = value != null && Items.Contains(value) ? value : null;
            if (_SelectedItem != null && Active)
            {
                _AnnotationEditor = new AnnotationEditor(WorkspaceController, _SelectedItem);
                _AnnotationEditor.Start();
                if (ToolsActive)
                {
                    _AnnotationEditor.StartTools();
                }
            }

            _UpdateFocus();
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(AnnotationEditor));
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The editor of the selected annotation, or null if none is selected.
    /// </summary>
    public AnnotationEditor AnnotationEditor
    {
        get { return _AnnotationEditor; }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    VisualAnnotationSet _GhostVisual;
    AnnotationItem _SelectedItem;
    AnnotationEditor _AnnotationEditor;
    VisualAnnotationSet _FocusedVisual;
    bool _IsUpdatingItems;

    #endregion

    #region Start and Stop

    /// <inheritdoc/>
    protected override void OnStart()
    {
        _UpdateItems();
        _UpdateFocus();

        Entity.PropertyChanged += _Entity_PropertyChanged;
        Entity.AnnotationsInvalidated += _Entity_AnnotationsInvalidated;
        InteractiveEntity.VisualChanged += _InteractiveEntity_VisualChanged;
        Layer.InteractivityChanged += _Layer_InteractivityChanged;
        Layer.PresentationChanged += _Layer_InteractivityChanged;

        CreatePanel<AnnotationSetPropertyPanel>(this, PropertyPanelSortingKey.Body);
        _UpdateGhost();
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override void OnStop()
    {
        Layer.PresentationChanged -= _Layer_InteractivityChanged;
        Layer.InteractivityChanged -= _Layer_InteractivityChanged;
        InteractiveEntity.VisualChanged -= _InteractiveEntity_VisualChanged;
        Entity.AnnotationsInvalidated -= _Entity_AnnotationsInvalidated;
        Entity.PropertyChanged -= _Entity_PropertyChanged;

        SelectedItem = null;
        if (_FocusedVisual != null)
        {
            _FocusedVisual.FocusedAnnotation = null;
            _FocusedVisual.AnnotationsSelectable = false;
            _FocusedVisual = null;
        }

        _GhostVisual?.Remove();
        _GhostVisual = null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override IEnumerable<WorkspaceControl> GetChildren()
    {
        if (_AnnotationEditor != null)
        {
            yield return _AnnotationEditor;
        }

        foreach (var child in base.GetChildren())
        {
            yield return child;
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Selecting an annotation

    /// <summary>
    /// Selects an annotation of the set.
    /// </summary>
    /// <param name="annotation">The annotation, or null to select none.</param>
    public void SelectAnnotation(Annotation annotation)
    {
        SelectedItem = Items.FirstOrDefault(item => item.Annotation == annotation);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The annotation of this set under the mouse, or null if there is none.
    /// </summary>
    Annotation _GetClickedAnnotation(MouseEventData data)
    {
        if (data.DetectedOwner == null)
            return null;

        return (WorkspaceController.VisualObjects.Get(Entity) as VisualAnnotationSet)?.GetAnnotation(data.DetectedOwner);
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    /// <remarks>
    /// A click on an annotation of this set selects it, whatever modifier keys are held: Ctrl+click does
    /// not toggle the set off. Dragging the selected annotation is handled by its editor first.
    /// </remarks>
    public override bool OnMouseDown(MouseEventData data)
    {
        if (base.OnMouseDown(data))
            return true;

        return _GetClickedAnnotation(data) != null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override bool OnMouseUp(MouseEventData data)
    {
        if (base.OnMouseUp(data))
            return true;

        var annotation = _GetClickedAnnotation(data);
        if (annotation == null)
            return false;

        SelectAnnotation(annotation);
        data.Return.ForceReDetection = true;
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateFocus()
    {
        var visual = WorkspaceController.VisualObjects.Get(Entity) as VisualAnnotationSet;
        if (_FocusedVisual != null && _FocusedVisual != visual)
        {
            _FocusedVisual.FocusedAnnotation = null;
            _FocusedVisual.AnnotationsSelectable = false;
        }
        _FocusedVisual = visual;
        if (_FocusedVisual != null)
        {
            _FocusedVisual.FocusedAnnotation = _SelectedItem?.Annotation;
            _FocusedVisual.AnnotationsSelectable = Active;
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Updates

    void _UpdateItems()
    {
        var annotations = Entity.Annotations;
        if (Items.Select(item => item.Annotation).SequenceEqual(annotations))
        {
            // Only values or placements changed
            _RefreshItems();
            return;
        }

        var keptItems = Items.Where(item => annotations.Contains(item.Annotation)).ToDictionary(item => item.Annotation);
        int selectedIndex = _SelectedItem != null ? Items.IndexOf(_SelectedItem) : -1;
        int oldCount = Items.Count;

        _IsUpdatingItems = true;
        try
        {
            Items.Clear();
            foreach (var annotation in annotations)
            {
                var item = keptItems.GetValueOrDefault(annotation) ?? new AnnotationItem(annotation);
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
            // Undo restores copies of the annotations: if the list kept its length, the copy is at the same position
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
        if (e.PropertyName == nameof(AnnotationSet.Annotations))
        {
            _UpdateItems();
        }
        else if (e.PropertyName is nameof(AnnotationSet.IsVisible) or nameof(AnnotationSet.Layer))
        {
            _UpdateGhost();
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _Entity_AnnotationsInvalidated(AnnotationSet set)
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
            _GhostVisual ??= new VisualAnnotationSet(WorkspaceController, Entity, isGhost: true);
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
    /// Esc clears the annotation selection, so Delete, Copy and Duplicate act on the set again.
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
            itemList.AddCommand(AnnotationCommands.CreateSetFromScratchSet);
        }

        _AnnotationEditor?.EnrichContextMenu(itemList);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    [AutoRegister]
    internal static void Register()
    {
        RegisterEditor<AnnotationSetEditor>();
    }

    //--------------------------------------------------------------------------------------------------

}
