using Macad.Core.Measurements;
using Macad.Core.Topology;
using Macad.Interaction.Panels;

namespace Macad.Interaction.Editors.Measurements;

/// <summary>
/// The editor of the measurement selected in a set's property panel or in the viewport: its own property
/// panel below the set's, its drag handles in the viewport, and Reselect in the context menu while it is
/// Broken. Started by the <see cref="MeasurementSetEditor"/>.
/// </summary>
public sealed class MeasurementEditor : Editor
{
    #region Properties

    /// <summary>
    /// The item of the edited measurement.
    /// </summary>
    public MeasurementItem Item { get; }


    /// <summary>
    /// The edited measurement.
    /// </summary>
    public Measurement Measurement
    {
        get { return Item.Measurement; }
    }


    /// <summary>
    /// The drag handles, while they are shown.
    /// </summary>
    public MeasurementPlacementLiveAction PlacementAction { get; private set; }

    #endregion

    #region Creation

    /// <summary>
    /// Creates the editor of a measurement.
    /// </summary>
    /// <param name="workspaceController">The workspace the measurement is shown in.</param>
    /// <param name="item">The item of the measurement. Its measurement must belong to a set.</param>
    public MeasurementEditor(WorkspaceController workspaceController, MeasurementItem item)
    {
        WorkspaceController = workspaceController;
        Item = item;
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override Entity GetEntity()
    {
        return Measurement.Set;
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override void OnStart()
    {
        CreatePanel<MeasurementPropertyPanel>(Item, PropertyPanelSortingKey.Shapes);
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override void OnToolsStart()
    {
        PlacementAction = new MeasurementPlacementLiveAction(Measurement);
        if (!StartAction(PlacementAction))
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

    #region Delete, Duplicate, Clipboard

    /// <inheritdoc/>
    /// <remarks>Delete and Copy are about the measurement, not its set; Duplicate is disabled.</remarks>
    public override bool HandlesEditCommands
    {
        get { return true; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override bool CanDelete()
    {
        return Measurement.Set != null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Removes the measurement from its set; recorded for undo, except in the Scratch set.
    /// </summary>
    public override void Delete()
    {
        Measurement.Set?.Remove(Measurement);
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
        MeasurementClipboard.Copy(Measurement);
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
                itemList.AddCommand(MeasurementCommands.RepickReference, slot);
            }
            itemList.CloseGroup();
        }
        base.EnrichContextMenu(itemList);
    }

    #endregion
}
