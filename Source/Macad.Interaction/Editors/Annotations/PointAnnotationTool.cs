using Macad.Core.Annotations;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// The common workflow of the tools for annotations with a point and a position beside it: the first click picks
/// the point, then the annotation follows the mouse until a second click confirms its position. Clicking near
/// the point again leaves it on the point. An annotation that is always on its point is done with the first
/// click. The new annotation is selected, and the tool starts over for
/// the next one until <c>Esc</c>, unless a derived tool ends after one.
/// </summary>
public abstract class PointAnnotationTool : AnnotationToolBase
{
    #region Properties

    /// <inheritdoc/>
    protected override bool RepeatsAfterCreation
    {
        get { return true; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether the point is picked and the mouse moves the annotation.
    /// </summary>
    public bool IsPlacing
    {
        get { return _Mover != null; }
    }

    PointAnnotationMover _Mover;

    #endregion

    #region To override

    /// <summary>
    /// Creates the annotation on a point, without an offset.
    /// </summary>
    /// <param name="point">The picked point.</param>
    protected abstract PointAnnotation CreateAnnotation(MeasurePoint point);

    #endregion

    #region Picking the point

    protected override bool OnStart()
    {
        if (!base.OnStart())
            return false;

        StartOver();
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override void StartOver()
    {
        _Mover = null;
        SetCurrentAnnotation(null);

        var pickAction = new MeasurePickAction(MeasureInput.Point);
        if (!StartAction(pickAction))
        {
            Stop();
            return;
        }
        pickAction.Finished += _PickAction_Finished;

        SetHintMessage($"__{ToolName}:__ Pick the point. `k:Esc` ends the tool.");
        SetCursor(Cursors.SetPoint);
    }

    //--------------------------------------------------------------------------------------------------

    void _PickAction_Finished(MeasurePickAction action, MeasurePick pick, MouseEventData data)
    {
        StopAction(action);

        var annotation = CreateAnnotation((MeasurePoint)pick.Reference);
        if (!annotation.CanBeMoved)
        {
            SetCurrentAnnotation(annotation);
            AddCurrentAnnotation();
            return;
        }

        _Mover = new PointAnnotationMover(annotation);
        SetCurrentAnnotation(annotation);

        SetHintMessage($"__{ToolName}:__ Move the mouse to place it, click to confirm. `k:Shift` moves it {_Mover.StraightHint}. `k:Esc` ends the tool.");
        SetCursor(Cursors.Move);
    }

    #endregion

    #region Placing

    public override bool OnMouseMove(MouseEventData data)
    {
        if (!IsPlacing)
            return base.OnMouseMove(data);

        // Nothing is picked while placing
        data.Return.RemoveHighlighting = true;
        _Mover.Move(data);
        UpdatePreview();
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    public override bool OnMouseDown(MouseEventData data)
    {
        return IsPlacing || base.OnMouseDown(data);
    }

    //--------------------------------------------------------------------------------------------------

    public override bool OnMouseUp(MouseEventData data)
    {
        if (!IsPlacing)
            return base.OnMouseUp(data);

        AddCurrentAnnotation();
        return true;
    }

    #endregion
}
