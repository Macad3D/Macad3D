using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using Macad.Common;
using Macad.Core;
using Macad.Core.Measurements;
using Macad.Interaction.Visual;
using Macad.Occt;

namespace Macad.Interaction;

/// <summary>
/// Moves a selected measurement by dragging it in the viewport. A linear dimension changes its distance
/// and the position of its value, which snaps to the middle; with Shift, it turns around its span at its
/// distance, along a guide ring, snapping to face planes, face normals and world axes. Tab steps through
/// these snap targets. An angle changes the radius and the sector of its arc, a leader its direction and
/// length. Each drag, and each Tab, is one undo step.
/// </summary>
public sealed class MeasurementPlacementLiveAction : LiveAction
{
    #region Members

    /// <summary>The angle within which a turned dimension line snaps to a target, in degrees.</summary>
    public const double SnapAngle = 8.0;

    /// <summary>The distance on screen within which the value snaps to the middle of its line, in pixels.</summary>
    const double _MiddleSnapPixels = 8.0;

    /// <summary>How far the mouse moves before a press becomes a drag, in pixels.</summary>
    const double _DragThreshold = 3.0;

    readonly Measurement _Measurement;
    bool _IsPressed;
    bool _IsDragging;
    Point _PressPoint;
    Point _LastPoint;
    Dir _RawDirection;
    SelectionContext _SelectionContext;
    Circle _Ring;
    readonly List<Marker> _SnapMarkers = new();

    #endregion

    #region Properties

    /// <summary>
    /// The measurement moved.
    /// </summary>
    public Measurement Measurement
    {
        get { return _Measurement; }
    }


    /// <summary>
    /// Whether the measurement is being dragged.
    /// </summary>
    public bool IsDragging
    {
        get { return _IsDragging; }
    }

    #endregion

    #region Creation

    /// <summary>
    /// Creates the action for a measurement of a set.
    /// </summary>
    /// <param name="measurement">The measurement.</param>
    public MeasurementPlacementLiveAction(Measurement measurement)
    {
        _Measurement = measurement;
    }

    //--------------------------------------------------------------------------------------------------

    protected override void OnStop()
    {
        _EndDrag(commit: true);
    }

    //--------------------------------------------------------------------------------------------------

    protected override void Cleanup()
    {
        _RemoveRing();
        base.Cleanup();
    }

    #endregion

    #region Mouse

    bool _IsOwnMeasurement(MouseEventData data)
    {
        var set = _Measurement.Set;
        if (set == null || data.DetectedOwner == null)
            return false;

        return (WorkspaceController.VisualObjects.Get(set) as VisualMeasurementSet)?.GetMeasurement(data.DetectedOwner) == _Measurement;
    }

    //--------------------------------------------------------------------------------------------------

    public override bool OnMouseDown(MouseEventData data)
    {
        if (!_IsOwnMeasurement(data))
            return base.OnMouseDown(data);

        _IsPressed = true;
        _PressPoint = data.ScreenPoint;
        _LastPoint = data.ScreenPoint;
        _RawDirection = _Measurement.OffsetDirection;
        _SelectionContext = OpenSelectionContext();
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    public override bool OnMouseMove(MouseEventData data)
    {
        if (!_IsPressed)
        {
            SetCursor(_IsOwnMeasurement(data) ? Cursors.Move : null);
            return base.OnMouseMove(data);
        }

        if (!_IsDragging && (data.ScreenPoint - _PressPoint).Length >= _DragThreshold)
        {
            _IsDragging = true;
        }

        if (_IsDragging)
        {
            _Drag(data);
            data.Return.RemoveHighlighting = true;
        }
        _LastPoint = data.ScreenPoint;
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    public override bool OnMouseUp(MouseEventData data)
    {
        if (!_IsPressed)
            return base.OnMouseUp(data);

        _EndDrag(commit: true);
        data.Return.ForceReDetection = true;
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    void _EndDrag(bool commit)
    {
        if (!_IsPressed)
            return;

        _IsPressed = false;
        _RemoveRing();
        if (_SelectionContext != null)
        {
            CloseSelectionContext(_SelectionContext);
            _SelectionContext = null;
        }

        if (_IsDragging)
        {
            _IsDragging = false;
            if (commit)
            {
                CommitChanges();
            }
        }
    }

    #endregion

    #region Dragging

    void _Drag(MouseEventData data)
    {
        if (data.ViewportController == null)
            return;

        if (_Measurement.GetSpan() is { } span)
        {
            if (data.ModifierKeys.HasFlag(ModifierKeys.Shift))
            {
                _TurnLine(data, span.Start, span.End);
            }
            else
            {
                _RemoveRing();
                _RawDirection = _Measurement.OffsetDirection;
                _MoveLine(data, span.Start, span.End);
            }
        }
        else if (_Measurement.GetArcPlane() is { } arcPlane)
        {
            if (_PickOnPlane(data, arcPlane) is { } point)
            {
                _Measurement.PlaceArcAt(point);
            }
        }
        else if (_Measurement.GetLeaderCircle() is { } leader)
        {
            if (_PickOnPlane(data, new Pln(leader.Circle.Location, leader.Circle.Direction)) is not { } point)
                return;

            var fromCenter = new Vec(leader.Circle.Location, point);
            if (fromCenter.Magnitude() < 1e-7)
                return;

            _Measurement.OffsetDirection = fromCenter.ToDir();
            _Measurement.OffsetDistance = Math.Max(fromCenter.Magnitude() - leader.Radius, Math.Max(leader.Radius, 1.0) * 0.2);
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Changes the distance of the line and the position of the value on it, in the plane the line is in.
    /// Across the span, the line goes to the other side.
    /// </summary>
    void _MoveLine(MouseEventData data, Pnt start, Pnt end)
    {
        var spanVector = new Vec(start, end);
        double length = spanVector.Magnitude();
        if (length < 1e-7)
            return;

        var spanDirection = spanVector.ToDir();
        var offsetDirection = _Measurement.OffsetDirection;
        var normal = MeasurementPlacement.ProjectIntoPlane(spanDirection.ToVec().Crossed(offsetDirection.ToVec()));
        if (normal == null || _PickOnPlane(data, new Pln(start, normal.Value)) is not { } point)
            return;

        var fromStart = new Vec(start, point);
        double distance = fromStart.Dot(offsetDirection.ToVec());
        if (distance < 0)
        {
            offsetDirection = offsetDirection.Reversed();
            distance = -distance;
        }
        distance = Math.Max(distance, length * 0.02);

        double position = Math.Clamp(fromStart.Dot(spanDirection.ToVec()) / length, 0.0, 1.0);
        var offset = offsetDirection.ToVec().Multiplied(distance);
        var atPosition = start.Translated(spanVector.Multiplied(position)).Translated(offset);
        var atMiddle = start.Translated(spanVector.Multiplied(0.5)).Translated(offset);
        if (data.ViewportController.PointToScreen(atPosition, out int x, out int y)
            && data.ViewportController.PointToScreen(atMiddle, out int middleX, out int middleY)
            && Math.Sqrt((x - middleX) * (x - middleX) + (y - middleY) * (y - middleY)) < _MiddleSnapPixels)
        {
            position = 0.5;
        }

        _Measurement.OffsetDirection = offsetDirection;
        _Measurement.OffsetDistance = distance;
        _Measurement.ValuePosition = position;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Turns the line around the span at its distance. Seen from the side, the ring is turned by moving
    /// the mouse horizontally.
    /// </summary>
    void _TurnLine(MouseEventData data, Pnt start, Pnt end)
    {
        var spanVector = new Vec(start, end);
        if (spanVector.Magnitude() < 1e-7)
            return;

        var spanDirection = spanVector.ToDir();
        var middle = start.Translated(spanVector.Multiplied(0.5));
        var viewDirection = data.PickAxis.Direction;

        if (Math.Abs(viewDirection.Dot(spanDirection)) > 0.25)
        {
            if (_PickOnPlane(data, new Pln(middle, spanDirection)) is not { } point)
                return;

            var direction = MeasurementPlacement.ProjectIntoPlane(new Vec(middle, point), spanDirection);
            if (direction == null)
                return;
            _RawDirection = direction.Value;
        }
        else
        {
            double angle = (data.ScreenPoint.X - _LastPoint.X).ToRad() * 0.5;
            _RawDirection = _RawDirection.Rotated(new Ax1(middle, spanDirection), angle);
        }

        _Measurement.OffsetDirection = SnapDirection(_RawDirection, _Measurement.GetOffsetSnapTargets()) ?? _RawDirection;
        _ShowRing(middle, spanDirection);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The snap target nearest to a direction, if it is within <see cref="SnapAngle"/>.
    /// </summary>
    /// <param name="direction">The direction.</param>
    /// <param name="targets">The snap targets.</param>
    /// <returns>The nearest target, or null if none is near enough.</returns>
    public static Dir? SnapDirection(Dir direction, IReadOnlyList<Dir> targets)
    {
        Dir? best = null;
        double bestAngle = SnapAngle.ToRad();
        foreach (var target in targets)
        {
            double angle = direction.Angle(target);
            if (angle <= bestAngle)
            {
                bestAngle = angle;
                best = target;
            }
        }
        return best;
    }

    //--------------------------------------------------------------------------------------------------

    Pnt? _PickOnPlane(MouseEventData data, Pln plane)
    {
        return data.ViewportController.ScreenToPoint(plane, (int)data.ScreenPoint.X, (int)data.ScreenPoint.Y, out var point) ? point : null;
    }

    #endregion

    #region Guide ring

    void _ShowRing(Pnt middle, Dir spanDirection)
    {
        double distance = _Measurement.OffsetDistance;
        if (_Ring == null)
        {
            _Ring = new Circle(WorkspaceController, Circle.Style.Topmost)
            {
                Color = Colors.Auxillary,
                Width = 1.0,
            };
            Add(_Ring);
        }
        _Ring.Radius = distance;
        _Ring.Set(new Ax2(middle, spanDirection));

        var targets = _Measurement.GetOffsetSnapTargets();
        while (_SnapMarkers.Count < targets.Count)
        {
            var marker = new Marker(WorkspaceController, Marker.Styles.Bitmap | Marker.Styles.Topmost, Marker.BallImage)
            {
                Color = Colors.Auxillary
            };
            Add(marker);
            _SnapMarkers.Add(marker);
        }
        while (_SnapMarkers.Count > targets.Count)
        {
            Remove(_SnapMarkers[^1]);
            _SnapMarkers.RemoveAt(_SnapMarkers.Count - 1);
        }
        for (int i = 0; i < targets.Count; i++)
        {
            _SnapMarkers[i].Set(middle.Translated(targets[i].ToVec().Multiplied(distance)));
        }
        WorkspaceController.Invalidate();
    }

    //--------------------------------------------------------------------------------------------------

    void _RemoveRing()
    {
        if (_Ring != null)
        {
            Remove(_Ring);
            _Ring = null;
        }
        foreach (var marker in _SnapMarkers)
        {
            Remove(marker);
        }
        _SnapMarkers.Clear();
    }

    #endregion

    #region Keys

    public override bool OnKeyPressed(Key key, ModifierKeys modifierKeys)
    {
        if (key == Key.Tab && StepSnapTarget())
            return true;

        return base.OnKeyPressed(key, modifierKeys);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Turns a linear dimension to the next snap target, keeping its distance. Outside a drag this is one
    /// undo step.
    /// </summary>
    /// <returns>True if the measurement has snap targets.</returns>
    public bool StepSnapTarget()
    {
        var targets = _Measurement.GetOffsetSnapTargets();
        if (targets.Count == 0)
            return false;

        var current = _Measurement.OffsetDirection;
        int index = -1;
        for (int i = 0; i < targets.Count; i++)
        {
            if (targets[i].Dot(current) > 1.0 - 1e-6)
            {
                index = i;
                break;
            }
        }

        _Measurement.OffsetDirection = targets[(index + 1) % targets.Count];
        _RawDirection = _Measurement.OffsetDirection;
        if (!_IsDragging)
        {
            CommitChanges();
        }
        return true;
    }

    #endregion
}
