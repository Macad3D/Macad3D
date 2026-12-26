using System.Windows;
using System.Windows.Input;
using Macad.Core.Annotations;
using Macad.Interaction.Visual;

namespace Macad.Interaction;

/// <summary>
/// Moves the selected annotation by dragging it in the viewport. Each drag is one undo step. What the mouse
/// changes depends on the kind of annotation and is up to the subclass.
/// </summary>
public abstract class AnnotationPlacementLiveAction : LiveAction
{
    #region Members

    /// <summary>How far the mouse moves before a press becomes a drag, in pixels.</summary>
    const double _DragThreshold = 3.0;

    readonly Annotation _Annotation;
    bool _IsPressed;
    Point _PressPoint;
    SelectionContext _SelectionContext;

    #endregion

    #region Properties

    /// <summary>
    /// Whether the annotation is being dragged.
    /// </summary>
    public bool IsDragging { get; private set; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Where the mouse was before the current move, while the button is pressed.
    /// </summary>
    protected Point LastPoint { get; private set; }

    #endregion

    #region Creation

    /// <summary>
    /// Creates the action for an annotation of a set.
    /// </summary>
    /// <param name="annotation">The annotation.</param>
    protected AnnotationPlacementLiveAction(Annotation annotation)
    {
        _Annotation = annotation;
    }

    //--------------------------------------------------------------------------------------------------

    protected override void OnStop()
    {
        _EndPress();
    }

    #endregion

    #region To override

    /// <summary>
    /// The mouse button was pressed on the annotation, which may become a drag.
    /// </summary>
    /// <param name="data">The mouse position.</param>
    protected abstract void OnPressed(MouseEventData data);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The mouse was moved while dragging.
    /// </summary>
    /// <param name="data">The mouse position; its viewport is never null.</param>
    protected abstract void OnDrag(MouseEventData data);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The mouse button was released or the action stops, before the changes of a drag are committed.
    /// </summary>
    protected virtual void OnReleased()
    {
    }

    #endregion

    #region Mouse

    bool _IsOwnAnnotation(MouseEventData data)
    {
        var set = _Annotation.Set;
        if (set == null || data.DetectedOwner == null)
            return false;

        return (WorkspaceController.VisualObjects.Get(set) as VisualAnnotationSet)?.GetAnnotation(data.DetectedOwner) == _Annotation;
    }

    //--------------------------------------------------------------------------------------------------

    public override bool OnMouseDown(MouseEventData data)
    {
        if (!_IsOwnAnnotation(data))
            return base.OnMouseDown(data);

        _IsPressed = true;
        _PressPoint = data.ScreenPoint;
        LastPoint = data.ScreenPoint;
        OnPressed(data);
        _SelectionContext = OpenSelectionContext();
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    public override bool OnMouseMove(MouseEventData data)
    {
        if (!_IsPressed)
        {
            SetCursor(_IsOwnAnnotation(data) ? Cursors.Move : null);
            return base.OnMouseMove(data);
        }

        if (!IsDragging && (data.ScreenPoint - _PressPoint).Length >= _DragThreshold)
        {
            IsDragging = true;
        }

        if (IsDragging)
        {
            if (data.ViewportController != null)
            {
                OnDrag(data);
            }
            data.Return.RemoveHighlighting = true;
        }
        LastPoint = data.ScreenPoint;
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    public override bool OnMouseUp(MouseEventData data)
    {
        if (!_IsPressed)
            return base.OnMouseUp(data);

        _EndPress();
        data.Return.ForceReDetection = true;
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    void _EndPress()
    {
        if (!_IsPressed)
            return;

        _IsPressed = false;
        OnReleased();
        if (_SelectionContext != null)
        {
            CloseSelectionContext(_SelectionContext);
            _SelectionContext = null;
        }

        if (IsDragging)
        {
            IsDragging = false;
            CommitChanges();
        }
    }

    #endregion
}
