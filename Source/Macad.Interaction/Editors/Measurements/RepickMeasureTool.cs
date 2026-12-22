using Macad.Core.Measurements;

namespace Macad.Interaction.Editors.Measurements;

/// <summary>
/// Picks one reference of a measurement again, e.g. to heal a Broken measurement. Runs the pick step of
/// the measurement's tool for that one reference; the other references and the placement stay.
/// </summary>
public sealed class RepickMeasureTool : Tool
{
    readonly MeasureReferenceSlot _Slot;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the tool for one reference of a measurement.
    /// </summary>
    /// <param name="slot">The reference to pick again. Its measurement must belong to a set.</param>
    public RepickMeasureTool(MeasureReferenceSlot slot)
    {
        _Slot = slot;
    }


    Measurement _Measurement
    {
        get { return _Slot?.Measurement; }
    }

    //--------------------------------------------------------------------------------------------------

    protected override bool OnStart()
    {
        if (_Measurement?.Set == null || _Slot == null)
            return false;

        var pickAction = new MeasurePickAction(_Slot.Input)
        {
            Accept = _AcceptPick
        };
        if (!StartAction(pickAction))
            return false;

        pickAction.Finished += _PickAction_Finished;
        SetHintMessage($"__Reselect:__ Pick the new {_Slot.Name.ToLowerInvariant()}. `k:Esc` cancels.");
        SetCursor(_Slot.Input == MeasureInput.Point ? Cursors.SetPoint : Cursors.SelectEdge);
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    bool _AcceptPick(MeasurePick pick)
    {
        // The same edge or face as another reference would make the measurement undefined
        if (pick.Reference is MeasurePoint)
            return true;

        int index = 0;
        foreach (var reference in _Measurement.References)
        {
            if (index++ != _Slot.Index
                && reference != null
                && reference.Body == pick.Reference.Body
                && reference.Subshape?.Equals(pick.Reference.Subshape) == true)
                return false;
        }
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    void _PickAction_Finished(MeasurePickAction action, MeasurePick pick, MouseEventData data)
    {
        _Measurement.ReplaceReference(_Slot.Index, pick.Reference);
        CommitChanges();
        Stop();
    }
}
