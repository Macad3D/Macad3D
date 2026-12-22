using System.Collections.Generic;
using Macad.Core;
using Macad.Core.Measurements;
using Macad.Occt;

namespace Macad.Interaction.Editors.Measurements;

/// <summary>
/// Measures the angle between two straight edges or two planar faces. The second pick must be of the
/// kind of the first. Placing the arc in another sector between the lines measures that sector.
/// </summary>
public sealed class EdgeAngleMeasureTool : MeasureToolBase
{
    protected override string ToolName => "Edge Angle";

    protected override IReadOnlyList<(MeasureInput Input, string Name)> Steps
    {
        get
        {
            (MeasureInput, string) second = Picks.Count == 0 ? (MeasureInput.LineOrPlane, "second straight edge or planar face")
                                            : _IsFace(Picks[0]) ? (MeasureInput.Plane, "second planar face")
                                            : (MeasureInput.Line, "second straight edge");
            return [(MeasureInput.LineOrPlane, "first straight edge or planar face"), second];
        }
    }

    //--------------------------------------------------------------------------------------------------

    protected override bool AcceptPick(MeasurePick pick)
    {
        if (!_IsFace(pick) && _IsZeroLength(pick.Reference))
            return false;

        if (Picks.Count == 1)
        {
            var first = Picks[0].Reference;
            if (_IsFace(Picks[0]) != _IsFace(pick))
                return false; // No mix of edges and faces

            if (first.Body == pick.Reference.Body && Equals(first.Subshape, pick.Reference.Subshape))
                return false; // The same element again
        }
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    protected override Measurement CreateMeasurement(IReadOnlyList<MeasurePick> picks)
    {
        return new EdgeAngleMeasurement(picks[0].Reference, picks[1].Reference);
    }

    //--------------------------------------------------------------------------------------------------

    protected override void PlaceWithMouse(Measurement measurement, MouseEventData data)
    {
        if (measurement is not EdgeAngleMeasurement angle
            || angle.GetArcPlane() is not { } plane
            || PickOnPlane(data, plane) is not { } point)
            return;

        angle.PlaceArcAt(point);
    }

    //--------------------------------------------------------------------------------------------------

    static bool _IsFace(MeasurePick pick)
    {
        return pick.Reference.Subshape?.Type == SubshapeType.Face;
    }

    //--------------------------------------------------------------------------------------------------

    static bool _IsZeroLength(MeasureReference reference)
    {
        if (reference.Resolve(out var shape) != MeasureReferenceState.Resolved)
            return true;

        var adaptor = new BRepAdaptor_Curve(shape.ToEdge());
        return adaptor.Value(adaptor.FirstParameter()).Distance(adaptor.Value(adaptor.LastParameter())) < 1e-7;
    }
}
