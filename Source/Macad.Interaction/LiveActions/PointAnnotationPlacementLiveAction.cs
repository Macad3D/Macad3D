using Macad.Core.Annotations;
using Macad.Interaction.Editors.Annotations;

namespace Macad.Interaction;

/// <summary>
/// Moves a selected annotation with a point by dragging it in the viewport, with the same rules as while
/// placing it, see <see cref="PointAnnotationMover"/>. Each drag is one undo step.
/// </summary>
public sealed class PointAnnotationPlacementLiveAction : AnnotationPlacementLiveAction
{
    readonly PointAnnotation _Annotation;
    PointAnnotationMover _Mover;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the action for an annotation of a set.
    /// </summary>
    /// <param name="annotation">The annotation.</param>
    public PointAnnotationPlacementLiveAction(PointAnnotation annotation)
        : base(annotation)
    {
        _Annotation = annotation;
    }

    //--------------------------------------------------------------------------------------------------

    protected override void OnPressed(MouseEventData data)
    {
        _Mover = new PointAnnotationMover(_Annotation);
        _Mover.Grab(data);
    }

    //--------------------------------------------------------------------------------------------------

    protected override void OnDrag(MouseEventData data)
    {
        _Mover.Move(data);
    }

    //--------------------------------------------------------------------------------------------------

    protected override void OnReleased()
    {
        _Mover = null;
    }
}
