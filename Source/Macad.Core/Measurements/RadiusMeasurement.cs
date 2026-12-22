using System;
using System.Collections.Generic;
using Macad.Common.Serialization;
using Macad.Core.Shapes;
using Macad.Occt;

namespace Macad.Core.Measurements;

/// <summary>
/// Whether a <see cref="RadiusMeasurement"/> shows the radius or the diameter.
/// </summary>
public enum RadiusMode
{
    /// <summary>The radius is shown, prefixed with "R".</summary>
    Radius,
    /// <summary>The diameter is shown, prefixed with "Ø".</summary>
    Diameter,
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// The radius or diameter of a circular edge, a full circle or an arc, shown with a leader.
/// </summary>
[SerializeType]
public sealed class RadiusMeasurement : Measurement
{
    /// <summary>The measured circular edge.</summary>
    [SerializeMember]
    public MeasureReference Edge { get; private set; } // Setter needed for serialization

    //--------------------------------------------------------------------------------------------------

    /// <summary>Whether the radius or the diameter is shown.</summary>
    [SerializeMember]
    public RadiusMode Mode
    {
        get { return _Mode; }
        set
        {
            if (_Mode != value)
            {
                ChangeProperty(() => _Mode = value);
            }
        }
    }

    // The position of the circle when last resolved: its centre and the normal of its plane;
    // drawn from here while the measurement is Broken
    [SerializeMember]
    Ax2 LastCircle { get; set; } = new(Pnt.Origin, Dir.DZ);

    // The radius of the circle when last resolved
    [SerializeMember]
    double LastRadius { get; set; }

    RadiusMode _Mode;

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

    public override string ValuePrefix
    {
        get { return _Mode == RadiusMode.Diameter ? "Ø" : "R"; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the radius or diameter of a circular edge. Place it with
    /// <see cref="Measurement.PlaceAutomatically"/> or set its placement before adding it to a set.
    /// </summary>
    /// <param name="edge">The reference to the edge. Its subshape must be of type <see cref="SubshapeType.Edge"/>.</param>
    /// <param name="mode">Whether the radius or the diameter is shown.</param>
    /// <exception cref="ArgumentNullException"><paramref name="edge"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="edge"/> does not refer to an edge.</exception>
    public RadiusMeasurement(MeasureReference edge, RadiusMode mode = RadiusMode.Radius)
    {
        if (edge == null)
            throw new ArgumentNullException(nameof(edge));
        if (edge.Subshape?.Type != SubshapeType.Edge)
            throw new ArgumentException("The reference must refer to an edge.", nameof(edge));
        Edge = edge;
        _Mode = mode;
    }

    //--------------------------------------------------------------------------------------------------

    RadiusMeasurement()
    {
        // needed for serialization
    }

    //--------------------------------------------------------------------------------------------------

    protected override (MeasurementState State, MeasureReferenceState Reason) ReadReferences()
    {
        var referenceState = Edge.Resolve(out var shape);
        var (state, reason) = CombineStates(referenceState);
        if (referenceState == MeasureReferenceState.Resolved)
        {
            var adaptor = new BRepAdaptor_Curve(shape.ToEdge());
            if (adaptor.GetCurveType() == GeomAbs_CurveType.Circle)
            {
                var circle = adaptor.Circle();
                LastCircle = circle.Position();
                LastRadius = circle.Radius();
            }
            else
            {
                // The edge is no longer circular
                state = MeasurementState.Undefined;
            }
        }
        return (state, reason);
    }

    //--------------------------------------------------------------------------------------------------

    protected override MeasurementResult CreateResult(MeasurementState state, MeasureReferenceState reason)
    {
        var factor = _Mode == RadiusMode.Diameter ? 2.0 : 1.0;
        var geometry = LastRadius > 0 ? DimensionGeometry.CreateLeader(LastCircle, LastRadius, OffsetDirection, OffsetDistance) : null;
        return new MeasurementResult(state, reason, LastRadius * factor, null, geometry);
    }

    //--------------------------------------------------------------------------------------------------

    public override (Ax2 Circle, double Radius)? GetLeaderCircle()
    {
        Evaluate();
        return LastRadius > 0 ? (LastCircle, LastRadius) : null;
    }

    //--------------------------------------------------------------------------------------------------

    public override void PlaceAutomatically(Dir towardsViewer)
    {
        Evaluate();
        SetPlacement(MeasurementPlacement.LeaderDirection(LastCircle, towardsViewer),
                     MeasurementPlacement.DefaultOffsetDistance(LastRadius * 5));
    }
}
