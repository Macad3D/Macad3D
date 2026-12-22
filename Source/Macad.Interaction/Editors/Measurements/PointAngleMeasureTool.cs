using System.Collections.Generic;
using Macad.Core.Measurements;
using Macad.Interaction.Visual;
using Macad.Occt;

namespace Macad.Interaction.Editors.Measurements;

/// <summary>
/// Measures the angle at a vertex between the rays to a start and an end point. The vertex is picked
/// first; from then on a leg line runs from it to the start point, and while the end point is picked,
/// a second one to the mouse.
/// </summary>
/// <remarks>
/// While the end point is hovered, the side of the angle follows the sweep of the mouse, like the arc by
/// centre of the sketch: the tool tracks the normal of the start ray and the hovered ray. When it flips
/// while the hovered ray is near the start ray, the sweep has crossed the start ray and inner and reflex
/// angle are swapped; a flip near the opposite ray does not swap them. <c>Tab</c> while placing swaps
/// them too, as does placing the arc on the other side. Picks that would make the angle undefined are
/// refused: a point picked twice, or three points on a line.
/// </remarks>
public sealed class PointAngleMeasureTool : MeasureToolBase
{
    protected override string ToolName => "Angle";

    protected override IReadOnlyList<(MeasureInput Input, string Name)> Steps { get; } =
    [
        (MeasureInput.Point, "vertex"),
        (MeasureInput.Point, "start point"),
        (MeasureInput.Point, "end point")
    ];

    protected override string OptionName => "inner/reflex";

    const double _Tolerance = 1e-6;
    const int _Vertex = 0;
    const int _Start = 1;

    bool _Reflex;
    Vec? _LastNormal;
    HintLine _StartLeg;
    HintLine _EndLeg;

    //--------------------------------------------------------------------------------------------------

    protected override void OnPickingStarted()
    {
        if (Picks.Count == 2)
        {
            // A new sweep starts
            _Reflex = false;
            _LastNormal = null;
        }
        _UpdateLegs(null);
    }

    //--------------------------------------------------------------------------------------------------

    protected override void OnCandidateChanged(MeasurePick candidate)
    {
        _UpdateLegs(candidate);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Shows the leg from the vertex to the start point, picked or hovered, and while the end point is
    /// picked the leg to the hovered end point.
    /// </summary>
    void _UpdateLegs(MeasurePick candidate)
    {
        if (Picks.Count == 0)
        {
            _SetLeg(ref _StartLeg, null, null);
            _SetLeg(ref _EndLeg, null, null);
            return;
        }

        var vertex = Picks[_Vertex].Position;
        if (Picks.Count == 1)
        {
            _SetLeg(ref _StartLeg, vertex, candidate?.Position);
            _SetLeg(ref _EndLeg, null, null);
        }
        else
        {
            _SetLeg(ref _StartLeg, vertex, Picks[_Start].Position);
            if (Picks.Count == 2)
            {
                _SetLeg(ref _EndLeg, vertex, candidate?.Position);
            }
        }
        WorkspaceController.Invalidate();
    }

    //--------------------------------------------------------------------------------------------------

    void _SetLeg(ref HintLine leg, Pnt? from, Pnt? to)
    {
        if (from == null || to == null || from.Value.Distance(to.Value) < _Tolerance)
        {
            if (leg != null)
            {
                Remove(leg);
                leg = null;
            }
            return;
        }

        if (leg == null)
        {
            leg = new HintLine(WorkspaceController, HintStyle.ThinDashed | HintStyle.Topmost);
            Add(leg);
        }
        leg.Set(from.Value, to.Value);
    }

    //--------------------------------------------------------------------------------------------------

    protected override bool AcceptPick(MeasurePick pick)
    {
        foreach (var picked in Picks)
        {
            if (pick.Position.Distance(picked.Position) < _Tolerance)
                return false; // A point picked before
        }

        if (Picks.Count == 2)
        {
            var start = new Vec(Picks[_Vertex].Position, Picks[_Start].Position);
            var end = new Vec(Picks[_Vertex].Position, pick.Position);
            if (start.Crossed(end).Magnitude() < _Tolerance * start.Magnitude() * end.Magnitude())
                return false; // On the line of vertex and start
        }
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    protected override Measurement CreateMeasurement(IReadOnlyList<MeasurePick> picks)
    {
        if (picks[_Vertex].Reference is not MeasurePoint vertex
            || picks[_Start].Reference is not MeasurePoint start
            || picks[2].Reference is not MeasurePoint end)
            return null;

        _FollowSweep(picks[_Start].Position, picks[_Vertex].Position, picks[2].Position);
        return new PointAngleMeasurement(start, vertex, end, _Reflex);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Swaps inner and reflex angle when the hovered ray crosses the start ray.
    /// </summary>
    void _FollowSweep(Pnt start, Pnt vertex, Pnt hovered)
    {
        var startRay = new Vec(vertex, start);
        var hoveredRay = new Vec(vertex, hovered);
        var normal = startRay.Crossed(hoveredRay);
        if (normal.Magnitude() < _Tolerance * startRay.Magnitude() * hoveredRay.Magnitude())
            return; // On the line, the side is not known

        if (_LastNormal is { } lastNormal && lastNormal.Dot(normal) < 0 && startRay.Dot(hoveredRay) > 0)
        {
            _Reflex = !_Reflex;
        }
        _LastNormal = normal;
    }

    //--------------------------------------------------------------------------------------------------

    protected override bool ToggleOption(Measurement measurement)
    {
        if (measurement is not PointAngleMeasurement angle)
            return false;

        angle.Reflex = !angle.Reflex;
        _Reflex = angle.Reflex;
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    protected override void PlaceWithMouse(Measurement measurement, MouseEventData data)
    {
        if (measurement is not PointAngleMeasurement angle
            || angle.GetArcPlane() is not { } plane
            || PickOnPlane(data, plane) is not { } point)
            return;

        angle.PlaceArcAt(point);
        _Reflex = angle.Reflex;
    }
}
