using Macad.Core.Annotations;
using Macad.Core.Topology;
using Macad.Interaction.Panels;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// The editor of the annotation selected in a set's property panel or in the viewport: Reselect in the
/// context menu while it is Broken, its own property panel below the set's and dragging it in
/// the viewport. Started by the <see cref="AnnotationSetEditor"/>.
/// </summary>
public sealed class AnnotationEditor : Editor
{
    #region Properties

    /// <summary>
    /// The item of the edited annotation.
    /// </summary>
    public AnnotationItem Item { get; }


    /// <summary>
    /// The edited annotation.
    /// </summary>
    public Annotation Annotation
    {
        get { return Item.Annotation; }
    }


    /// <summary>
    /// Moves the annotation when it is dragged in the viewport, while the tools of the editor are active; null
    /// for a kind of annotation that cannot be dragged.
    /// </summary>
    public AnnotationPlacementLiveAction PlacementAction { get; private set; }

    //--------------------------------------------------------------------------------------------------

    NotePropertyPanel _NotePanel;

    #endregion

    #region Creation

    /// <summary>
    /// Creates the editor of an annotation.
    /// </summary>
    /// <param name="workspaceController">The workspace the annotation is shown in.</param>
    /// <param name="item">The item of the annotation. Its annotation must belong to a set.</param>
    public AnnotationEditor(WorkspaceController workspaceController, AnnotationItem item)
    {
        WorkspaceController = workspaceController;
        Item = item;
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override Entity GetEntity()
    {
        return Annotation.Set;
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override void OnStart()
    {
        switch (Annotation)
        {
            case Measurement:
                CreatePanel<MeasurementPropertyPanel>(Item, PropertyPanelSortingKey.Shapes);
                break;

            case NumberAnnotation:
                CreatePanel<NumberPropertyPanel>(Item, PropertyPanelSortingKey.Shapes);
                break;

            case SymbolAnnotation:
                CreatePanel<SymbolPropertyPanel>(Item, PropertyPanelSortingKey.Shapes);
                break;

            case NoteAnnotation:
                _NotePanel = CreatePanel<NotePropertyPanel>(Item, PropertyPanelSortingKey.Shapes);
                break;

            case PointReference:
                CreatePanel<PointReferencePropertyPanel>(Item, PropertyPanelSortingKey.Shapes);
                break;
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override void OnToolsStart()
    {
        PlacementAction = Annotation switch
        {
            Measurement measurement => new MeasurementPlacementLiveAction(measurement),
            PointAnnotation { CanBeMoved: true } pointAnnotation => new PointAnnotationPlacementLiveAction(pointAnnotation),
            _ => null
        };
        if (PlacementAction != null && !StartAction(PlacementAction))
        {
            PlacementAction = null;
        }
        base.OnToolsStart();
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override void OnToolsStop()
    {
        PlacementAction = null;
        base.OnToolsStop();
    }

    #endregion

    #region Text

    /// <summary>
    /// Gives the focus to the text box of a Note in its property panel, with everything selected, so typing
    /// replaces its text. Does nothing for other annotations.
    /// </summary>
    public void EditText()
    {
        _NotePanel?.EditText();
    }

    #endregion

    #region Delete, Duplicate, Clipboard

    /// <inheritdoc/>
    /// <remarks>Delete and Copy are about the annotation, not its set; Duplicate is disabled.</remarks>
    public override bool HandlesEditCommands
    {
        get { return true; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override bool CanDelete()
    {
        return Annotation.Set != null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Removes the annotation from its set; recorded for undo, except in the Scratch set.
    /// </summary>
    public override void Delete()
    {
        Annotation.Set?.Remove(Annotation);
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override bool CanDuplicate()
    {
        return false;
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override bool CanCopyToClipboard()
    {
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override void CopyToClipboard()
    {
        AnnotationClipboard.Copy(Annotation);
    }

    #endregion

    #region Context menu

    /// <inheritdoc/>
    public override void EnrichContextMenu(ContextMenuItems itemList)
    {
        if (Item.IsBroken)
        {
            var slots = Item.ReferenceSlots;
            itemList.AddGroup("Reselect");
            foreach (var slot in slots)
            {
                itemList.AddCommand(AnnotationCommands.RepickReference, slot);
            }
            itemList.CloseGroup();
        }
        base.EnrichContextMenu(itemList);
    }

    #endregion
}
