using Macad.Core.Annotations;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// Picks one reference of an annotation again, e.g. to heal a Broken annotation. Runs the pick step of
/// the annotation's tool for that one reference; the other references and the placement stay.
/// </summary>
public sealed class RepickMeasureTool : Tool
{
    readonly MeasureReferenceSlot _Slot;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the tool for one reference of an annotation.
    /// </summary>
    /// <param name="slot">The reference to pick again. Its annotation must belong to a set.</param>
    public RepickMeasureTool(MeasureReferenceSlot slot)
    {
        _Slot = slot;
    }


    Annotation _Annotation
    {
        get { return _Slot?.Annotation; }
    }

    //--------------------------------------------------------------------------------------------------

    protected override bool OnStart()
    {
        if (_Annotation?.Set == null || _Slot == null)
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
        // The same edge or face as another reference would make a measurement undefined
        if (pick.Reference is MeasurePoint)
            return true;

        int index = 0;
        foreach (var reference in _Annotation.References)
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
        _Annotation.ReplaceReference(_Slot.Index, pick.Reference);
        CommitChanges();
        Stop();
    }
}
