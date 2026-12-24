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

    // The position of the edge's circle, closed or an arc: its centre and the normal of its plane
    [SerializeMember]
    Ax2 LastCircle { get; set; } = new(Pnt.Origin, Dir.DZ);

    // The radius of the edge's circle, or 0 for an edge that is no circle
    [SerializeMember]
    double LastRadius { get; set; }

    // The point halfway along an open edge; null if closed, or in files written before it was kept
    [SerializeMember]
    Pnt? LastMiddle { get; set; }

    // The direction of an open edge at its middle
    [SerializeMember]
    Dir LastMiddleTangent { get; set; } = Dir.DX;

    // The direction of a closed edge at its start, where its leader stands; null for a circle
    [SerializeMember]
    Dir? LastStartTangent { get; set; }

    // The segments an edge is divided into to find its middle
    const int _MiddleSegments = 256;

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
        LastRadius = 0;
        LastStartTangent = null;
        if (adaptor.GetCurveType() == GeomAbs_CurveType.Circle)
        {
            var circle = adaptor.Circle();
            LastCircle = circle.Position();
            LastRadius = circle.Radius();
        }
        else if (LastIsClosed)
        {
            // Leader from the start of the curve
            LastCircle = new Ax2(LastStart, MeasurementPlacement.ProjectIntoPlane(Dir.DZ, OffsetDirection) ?? Dir.DX);

            var start = new Pnt();
            var tangent = new Vec();
            adaptor.D1(adaptor.FirstParameter(), ref start, ref tangent);
            LastStartTangent = tangent.Magnitude() < 1e-9 ? null : tangent.ToDir();
        }

        LastMiddle = null;
        if (!LastIsClosed)
        {
            _ReadMiddle(adaptor);
        }

        return edge.GetLinearProperties().Mass();
    }

    //--------------------------------------------------------------------------------------------------

    void _ReadMiddle(BRepAdaptor_Curve adaptor)
    {
        // Halfway along the polyline through points of the curve
        var first = adaptor.FirstParameter();
        var step = (adaptor.LastParameter() - first) / _MiddleSegments;
        var lengths = new double[_MiddleSegments + 1];
        var previous = LastStart;
        for (int i = 1; i <= _MiddleSegments; i++)
        {
            var point = adaptor.Value(first + step * i);
            lengths[i] = lengths[i - 1] + previous.Distance(point);
            previous = point;
        }
        var half = lengths[^1] / 2;
        var segment = 1;
        while (segment < _MiddleSegments && lengths[segment] < half)
        {
            segment++;
        }
        var segmentLength = lengths[segment] - lengths[segment - 1];
        var part = segmentLength > 0 ? (half - lengths[segment - 1]) / segmentLength : 0;

        var middle = new Pnt();
        var tangent = new Vec();
        adaptor.D1(first + step * (segment - 1 + part), ref middle, ref tangent);
        LastMiddle = middle;
        if (tangent.Magnitude() < 1e-9)
        {
            tangent = new Vec(LastStart, LastEnd); // A cusp
        }
        LastMiddleTangent = tangent.ToDir();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The curve of an open edge, as last resolved. A Broken measurement gives its last positions.
    /// </summary>
    /// <returns>The curve, or null if the edge is closed, see <see cref="GetLeaderCircle"/>.</returns>
    public OpenCurve? GetOpenCurve()
    {
        Evaluate();
        if (!LastIsClosed && LastMiddle == null && Edge.Resolve(out var shape) == MeasureReferenceState.Resolved)
        {
            // Read from a file written before the middle was kept
            _ReadEdge(shape.ToEdge());
        }
        return LastIsClosed || LastMiddle == null
                   ? null
                   : new OpenCurve(LastStart, LastEnd, LastMiddle.Value, LastMiddleTangent, LastCircle, LastRadius);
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

    /// <summary>
    /// The direction of a closed edge where its leader stands, as last resolved.
    /// </summary>
    /// <returns>The direction, or null if the edge is open, is a circle, or has no direction there.</returns>
    public Dir? GetLeaderTangent()
    {
        Evaluate();
        return LastIsClosed ? LastStartTangent : null;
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
