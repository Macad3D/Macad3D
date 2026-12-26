using System;
using System.Windows;
using System.Windows.Input;
using Macad.Core.Annotations;
using Macad.Occt;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// Moves an annotation beside its point with the mouse: parallel to the screen through its current position, so
/// it stays under the mouse in every view. With <c>Shift</c> it moves straight out from its point, along the
/// normal of the face the point is on, otherwise along the world axis nearest to the mouse. Near its point it
/// snaps back onto it.
/// </summary>
public sealed class PointAnnotationMover
{
    /// <summary>
    /// The distance on screen within which the annotation snaps back onto its point, in pixels at a DPI scale of 1.
    /// </summary>
    public const double SnapPixels = 10.0;

    /// <summary>Directions nearer to the view direction than this sine are not used, the mouse says nothing about them.</summary>
    const double _MinSine = 0.05;

    readonly PointAnnotation _Annotation;
    readonly Dir[] _StraightDirections;
    readonly bool _IsOnFace;
    Vec _FreeOffset; // Where the mouse has moved it, even while it snaps onto its point
    Vector _GrabOffset; // On screen, from the mouse to the annotation

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Starts moving an annotation.
    /// </summary>
    /// <param name="annotation">The annotation.</param>
    public PointAnnotationMover(PointAnnotation annotation)
    {
        _Annotation = annotation;
        _FreeOffset = annotation.Offset;
        var normal = annotation.Point.GetFaceNormal();
        _IsOnFace = normal != null;
        _StraightDirections = normal != null ? [normal.Value] : [Dir.DX, Dir.DY, Dir.DZ];
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Where the annotation moves with <c>Shift</c>, for a hint: "straight out from the face".
    /// </summary>
    public string StraightHint
    {
        get { return _IsOnFace ? "straight out from the face" : "along an axis"; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Keeps the distance on screen between the mouse and the annotation from now on, so an annotation grabbed
    /// beside its center does not jump. Without this call, its center moves to the mouse.
    /// </summary>
    /// <param name="data">The mouse position where the annotation is grabbed, and its viewport.</param>
    public void Grab(MouseEventData data)
    {
        if (data.ViewportController != null
            && data.ViewportController.PointToScreen(_Annotation.Evaluate().Geometry.Anchor, out int x, out int y))
        {
            _GrabOffset = new Point(x, y) - data.ScreenPoint;
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Moves the annotation to the mouse. If the mouse gives no position, the annotation stays.
    /// </summary>
    /// <param name="data">The mouse position, its viewport and the pressed modifier keys.</param>
    public void Move(MouseEventData data)
    {
        if (data.ViewportController == null)
            return;

        _Annotation.Evaluate(); // Updates the position of the point
        var point = _Annotation.Point.LastKnownPosition;
        var target = data.ScreenPoint + _GrabOffset;
        var offset = data.ModifierKeys.HasFlag(ModifierKeys.Shift)
                         ? _GetStraightOffset(point, target, data.ViewportController)
                         : _GetParallelOffset(point, target, data.ViewportController);
        if (offset == null)
            return;

        _FreeOffset = offset.Value;
        _Annotation.Offset = _IsNearPoint(point, offset.Value, data.ViewportController) ? Vec.Zero : offset.Value;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The offset to a position on screen, parallel to the screen. Passing its point, where the annotation
    /// snaps, does not change its depth.
    /// </summary>
    Vec? _GetParallelOffset(Pnt point, Point target, ViewportController viewportController)
    {
        var plane = new Pln(point.Translated(_FreeOffset), viewportController.V3dView.Camera().Direction());
        return viewportController.ScreenToPoint(plane, (int)target.X, (int)target.Y, out var position)
                   ? new Vec(point, position)
                   : null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The offset along the direction passing nearest to a position on screen, up to where it passes it.
    /// </summary>
    Vec? _GetStraightOffset(Pnt point, Point target, ViewportController viewportController)
    {
        var ray = viewportController.ScreenToViewAxis((int)target.X, (int)target.Y);
        var rayDirection = ray.Direction.ToVec();
        var toRay = new Vec(point, ray.Location);

        Vec? best = null;
        double bestDistance = double.MaxValue;
        foreach (var direction in _StraightDirections)
        {
            var axis = direction.ToVec();
            var common = axis.Crossed(rayDirection); // Perpendicular to both lines
            double sine = common.Magnitude();
            if (sine < _MinSine)
                continue; // Seen end-on

            double distance = Math.Abs(toRay.Dot(common)) / sine;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = axis.Multiplied(toRay.Crossed(rayDirection).Dot(common) / (sine * sine));
            }
        }
        return best;
    }

    //--------------------------------------------------------------------------------------------------

    static bool _IsNearPoint(Pnt point, Vec offset, ViewportController viewportController)
    {
        return viewportController.PointToScreen(point, out int pointX, out int pointY)
               && viewportController.PointToScreen(point.Translated(offset), out int x, out int y)
               && new Vector(x - pointX, y - pointY).Length <= SnapPixels * viewportController.DpiScale;
    }
}
