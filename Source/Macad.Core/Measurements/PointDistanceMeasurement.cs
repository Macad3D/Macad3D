using System;
using System.Collections.Generic;
using System.Linq;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Occt;

namespace Macad.Core.Measurements;

/// <summary>
/// The distance between two measure points, with dX, dY and dZ as secondary values.
/// </summary>
[SerializeType]
public sealed class PointDistanceMeasurement : Measurement
{
    /// <summary>The first point.</summary>
    [SerializeMember]
    public MeasurePoint Start { get; private set; } // Setter needed for serialization

    /// <summary>The second point.</summary>
    [SerializeMember]
    public MeasurePoint End { get; private set; } // Setter needed for serialization

    //--------------------------------------------------------------------------------------------------

    public override IEnumerable<MeasureReference> References
    {
        get { return [Start, End]; }
    }

    //--------------------------------------------------------------------------------------------------

    protected override void SetReference(int index, MeasureReference reference)
    {
        if (index == 0)
            Start = (MeasurePoint)reference;
        else
            End = (MeasurePoint)reference;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates a distance between two points. Place it with <see cref="Measurement.PlaceAutomatically"/>
    /// or set its placement before adding it to a set.
    /// </summary>
    /// <param name="start">The first point.</param>
    /// <param name="end">The second point.</param>
    /// <exception cref="ArgumentNullException">A point is <c>null</c>.</exception>
    public PointDistanceMeasurement(MeasurePoint start, MeasurePoint end)
    {
        Start = start ?? throw new ArgumentNullException(nameof(start));
        End = end ?? throw new ArgumentNullException(nameof(end));
    }

    //--------------------------------------------------------------------------------------------------

    PointDistanceMeasurement()
    {
        // needed for serialization
    }

    //--------------------------------------------------------------------------------------------------

    protected override (MeasurementState State, MeasureReferenceState Reason) ReadReferences()
    {
        return CombineStates(Start.Resolve(out Pnt _), End.Resolve(out Pnt _));
    }

    //--------------------------------------------------------------------------------------------------

    protected override MeasurementResult CreateResult(MeasurementState state, MeasureReferenceState reason)
    {
        // A Broken point keeps its last known position, so this is the last distance
        var start = Start.LastKnownPosition;
        var end = End.LastKnownPosition;
        var delta = new Vec(start, end);
        SecondaryValue[] secondaryValues =
        [
            new("ΔX", Math.Abs(delta.X), QuantityKind.ScalableLength),
            new("ΔY", Math.Abs(delta.Y), QuantityKind.ScalableLength),
            new("ΔZ", Math.Abs(delta.Z), QuantityKind.ScalableLength),
        ];
        var geometry = DimensionGeometry.CreateLinear(start, end, OffsetDirection, OffsetDistance, ValuePosition);
        return new MeasurementResult(state, reason, delta.Magnitude(), secondaryValues, geometry);
    }

    //--------------------------------------------------------------------------------------------------

    public override void PlaceAutomatically(Dir towardsViewer)
    {
        Start.Resolve(out Pnt start);
        End.Resolve(out Pnt end);
        SetPlacement(MeasurementPlacement.LinearOffsetDirection(start, end, _GetCommonFaces(), towardsViewer),
                     MeasurementPlacement.DefaultOffsetDistance(start.Distance(end)));
    }

    //--------------------------------------------------------------------------------------------------

    public override (Pnt Start, Pnt End)? GetSpan()
    {
        Evaluate();
        return (Start.LastKnownPosition, End.LastKnownPosition);
    }

    //--------------------------------------------------------------------------------------------------

    public override IReadOnlyList<Dir> GetOffsetCandidates()
    {
        Start.Resolve(out Pnt start);
        End.Resolve(out Pnt end);
        return MeasurementPlacement.LinearOffsetCandidates(start, end, _GetCommonFaces());
    }

    //--------------------------------------------------------------------------------------------------

    public override IReadOnlyList<Dir> GetOffsetSnapTargets()
    {
        Start.Resolve(out Pnt start);
        End.Resolve(out Pnt end);
        return MeasurementPlacement.LinearOffsetSnapTargets(start, end, _GetCommonFaces());
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The faces touching both points; the same body gives the same faces.
    /// </summary>
    IEnumerable<TopoDS_Face> _GetCommonFaces()
    {
        var endFaces = End.GetAdjacentFaces();
        return Start.GetAdjacentFaces().Where(face => endFaces.Any(other => other.IsPartner(face)));
    }
}
