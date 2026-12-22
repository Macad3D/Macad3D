using System;
using System.Collections.Generic;
using Macad.Common.Serialization;
using Macad.Core.Shapes;
using Macad.Occt;

namespace Macad.Core.Measurements;

/// <summary>
/// The length of an edge along its curve. An open edge is dimensioned between its ends; a closed edge,
/// like a full circle, gets a leader and shows its circumference.
/// </summary>
[SerializeType]
public sealed class EdgeLengthMeasurement : Measurement
{
    /// <summary>The measured edge.</summary>
    [SerializeMember]
    public MeasureReference Edge { get; private set; } // Setter needed for serialization

    // The start of the edge when last resolved; the geometry is drawn from here while Broken
    [SerializeMember]
    Pnt LastStart { get; set; }

    // The end of the edge when last resolved
    [SerializeMember]
    Pnt LastEnd { get; set; }

    // Whether the edge was closed, like a full circle, and is drawn with a leader
    [SerializeMember]
    bool LastIsClosed { get; set; }

    // The position of the closed edge's circle: its centre and the normal of its plane
    [SerializeMember]
    Ax2 LastCircle { get; set; } = new(Pnt.Origin, Dir.DZ);

    // The radius of the closed edge's circle, or 0 for a closed edge that is no circle
    [SerializeMember]
    double LastRadius { get; set; }

    //--------------------------------------------------------------------------------------------------

    public override IEnumerable<MeasureReference> References
    {
        get { return [Edge]; }
    }

    //--------------------------------------------------------------------------------------------------

    protected override void SetReference(int index, MeasureReference reference)
    {
        Edge = reference;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the length of an edge. Place it with <see cref="Measurement.PlaceAutomatically"/>
    /// or set its placement before adding it to a set.
    /// </summary>
    /// <param name="edge">The reference to the edge. Its subshape must be of type <see cref="SubshapeType.Edge"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="edge"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="edge"/> does not refer to an edge.</exception>
    public EdgeLengthMeasurement(MeasureReference edge)
    {
        if (edge == null)
            throw new ArgumentNullException(nameof(edge));
        if (edge.Subshape?.Type != SubshapeType.Edge)
            throw new ArgumentException("The reference must refer to an edge.", nameof(edge));
        Edge = edge;
    }

    //--------------------------------------------------------------------------------------------------

    EdgeLengthMeasurement()
    {
        // needed for serialization
    }

    //--------------------------------------------------------------------------------------------------

    protected override (MeasurementState State, MeasureReferenceState Reason) ReadReferences()
    {
        var state = Edge.Resolve(out var shape);
        if (state == MeasureReferenceState.Resolved)
        {
            LastValue = _ReadEdge(shape.ToEdge());
        }
        return CombineStates(state);
    }

    //--------------------------------------------------------------------------------------------------

    protected override MeasurementResult CreateResult(MeasurementState state, MeasureReferenceState reason)
    {
        var geometry = LastIsClosed
                           ? DimensionGeometry.CreateLeader(LastCircle, LastRadius, OffsetDirection, OffsetDistance)
                           : DimensionGeometry.CreateLinear(LastStart, LastEnd, OffsetDirection, OffsetDistance, ValuePosition);
        return new MeasurementResult(state, reason, LastValue, null, geometry);
    }

    //--------------------------------------------------------------------------------------------------

    double _ReadEdge(TopoDS_Edge edge)
    {
        var adaptor = new BRepAdaptor_Curve(edge);
        LastStart = adaptor.Value(adaptor.FirstParameter());
        LastEnd = adaptor.Value(adaptor.LastParameter());
        LastIsClosed = BRep_Tool.IsClosed(edge) || LastStart.Distance(LastEnd) < 1e-7;
        if (LastIsClosed)
        {
            if (adaptor.GetCurveType() == GeomAbs_CurveType.Circle)
            {
                var circle = adaptor.Circle();
                LastCircle = circle.Position();
                LastRadius = circle.Radius();
            }
            else
            {
                // Leader from the start of the curve
                LastCircle = new Ax2(LastStart, MeasurementPlacement.ProjectIntoPlane(Dir.DZ, OffsetDirection) ?? Dir.DX);
                LastRadius = 0;
            }
        }

        var properties = new GProp_GProps();
        BRepGProp.LinearProperties(edge, properties);
        return properties.Mass();
    }

    //--------------------------------------------------------------------------------------------------

    public override (Pnt Start, Pnt End)? GetSpan()
    {
        Evaluate();
        return LastIsClosed ? null : (LastStart, LastEnd);
    }

    //--------------------------------------------------------------------------------------------------

    public override IReadOnlyList<Dir> GetOffsetCandidates()
    {
        Evaluate();
        return LastIsClosed ? [] : MeasurementPlacement.LinearOffsetCandidates(LastStart, LastEnd, Edge.GetAdjacentFaces());
    }

    //--------------------------------------------------------------------------------------------------

    public override IReadOnlyList<Dir> GetOffsetSnapTargets()
    {
        Evaluate();
        return LastIsClosed ? [] : MeasurementPlacement.LinearOffsetSnapTargets(LastStart, LastEnd, Edge.GetAdjacentFaces());
    }

    //--------------------------------------------------------------------------------------------------

    public override (Ax2 Circle, double Radius)? GetLeaderCircle()
    {
        Evaluate();
        return LastIsClosed ? (LastCircle, LastRadius) : null;
    }

    //--------------------------------------------------------------------------------------------------

    public override void PlaceAutomatically(Dir towardsViewer)
    {
        var length = Evaluate().Value;
        if (LastIsClosed)
        {
            SetPlacement(MeasurementPlacement.LeaderDirection(LastCircle, towardsViewer),
                         MeasurementPlacement.DefaultOffsetDistance(LastRadius * 5));
        }
        else
        {
            SetPlacement(MeasurementPlacement.LinearOffsetDirection(LastStart, LastEnd, Edge.GetAdjacentFaces(), towardsViewer),
                         MeasurementPlacement.DefaultOffsetDistance(Math.Max(length, LastStart.Distance(LastEnd))));
        }
    }
}
