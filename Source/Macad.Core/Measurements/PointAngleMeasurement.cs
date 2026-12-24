using System;
using System.Collections.Generic;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Occt;

namespace Macad.Core.Measurements;

/// <summary>
/// The angle at a vertex between the rays to a start and an end point: the inner angle, or with
/// <see cref="Reflex"/> the reflex angle, 360° minus the inner angle.
/// </summary>
/// <remarks>
/// It is drawn as an arc around the vertex in the plane of the three points, with the radius
/// <see cref="Measurement.OffsetDistance"/>. If the three points lie on a line, the arc is drawn in the
/// plane holding the line and <see cref="Measurement.OffsetDirection"/>.
/// </remarks>
[SerializeType]
public sealed class PointAngleMeasurement : Measurement
{
    /// <summary>The point the start ray goes through.</summary>
    [SerializeMember]
    public MeasurePoint Start { get; private set; } // Setter needed for serialization

    /// <summary>The vertex of the angle.</summary>
    [SerializeMember]
    public MeasurePoint Vertex { get; private set; } // Setter needed for serialization

    /// <summary>The point the end ray goes through.</summary>
    [SerializeMember]
    public MeasurePoint End { get; private set; } // Setter needed for serialization

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether the reflex angle is measured, 360° minus the inner angle, instead of the inner angle.
    /// </summary>
    [SerializeMember]
    public bool Reflex
    {
        get { return _Reflex; }
        set
        {
            if (_Reflex != value)
            {
                ChangeProperty(() => _Reflex = value);
            }
        }
    }

    bool _Reflex;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether the legs are drawn: thin solid lines from the vertex to the start and the end point, as in
    /// ISO 129, with a dot where they meet.
    /// </summary>
    [SerializeMember]
    public bool ShowLegs
    {
        get { return _ShowLegs; }
        set
        {
            if (_ShowLegs != value)
            {
                ChangeProperty(() => _ShowLegs = value);
            }
        }
    }

    bool _ShowLegs;

    //--------------------------------------------------------------------------------------------------

    public override IEnumerable<MeasureReference> References
    {
        get { return [Start, Vertex, End]; }
    }

    //--------------------------------------------------------------------------------------------------

    protected override void SetReference(int index, MeasureReference reference)
    {
        switch (index)
        {
            case 0:
                Start = (MeasurePoint)reference;
                break;
            case 1:
                Vertex = (MeasurePoint)reference;
                break;
            default:
                End = (MeasurePoint)reference;
                break;
        }
    }

    //--------------------------------------------------------------------------------------------------

    public override QuantityKind Quantity
    {
        get { return QuantityKind.Angle; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the angle at a vertex between the rays to a start and an end point. Place it with
    /// <see cref="Measurement.PlaceAutomatically"/> or set its placement before adding it to a set.
    /// </summary>
    /// <param name="start">The point the start ray goes through.</param>
    /// <param name="vertex">The vertex of the angle.</param>
    /// <param name="end">The point the end ray goes through.</param>
    /// <param name="reflex">Whether the reflex angle is measured instead of the inner angle.</param>
    /// <exception cref="ArgumentNullException">A point is <c>null</c>.</exception>
    public PointAngleMeasurement(MeasurePoint start, MeasurePoint vertex, MeasurePoint end, bool reflex = false)
    {
        Start = start ?? throw new ArgumentNullException(nameof(start));
        Vertex = vertex ?? throw new ArgumentNullException(nameof(vertex));
        End = end ?? throw new ArgumentNullException(nameof(end));
        _Reflex = reflex;
    }

    //--------------------------------------------------------------------------------------------------

    PointAngleMeasurement()
    {
        // needed for serialization
    }

    //--------------------------------------------------------------------------------------------------

    protected override (MeasurementState State, MeasureReferenceState Reason) ReadReferences()
    {
        return CombineStates(Start.Resolve(out Pnt _), Vertex.Resolve(out Pnt _), End.Resolve(out Pnt _));
    }

    //--------------------------------------------------------------------------------------------------

    protected override MeasurementResult CreateResult(MeasurementState state, MeasureReferenceState reason)
    {
        // A Broken point keeps its last known position, so this is the last angle
        var start = Start.LastKnownPosition;
        var vertex = Vertex.LastKnownPosition;
        var end = End.LastKnownPosition;
        if (!_TryGetFrame(start, vertex, end, out var frame))
        {
            // Coinciding points: no angle, the label sits at the vertex
            var undefinedState = state == MeasurementState.Ok ? MeasurementState.Undefined : state;
            return new MeasurementResult(undefinedState, reason, LastValue, null, new DimensionGeometry([], [], vertex));
        }

        double sweep = _Reflex ? -(2 * Math.PI - frame.Inner) : frame.Inner;
        var radius = OffsetDistance > 0 ? OffsetDistance : MeasurementPlacement.DefaultOffsetDistance(Math.Min(frame.StartLength, frame.EndLength));
        DimensionSegment[] legs = _ShowLegs ? [new(vertex, start, DimensionLineKind.Extension), new(vertex, end, DimensionLineKind.Extension)] : null;
        Pnt[] legsDot = _ShowLegs ? [vertex] : null;
        var geometry = DimensionGeometry.CreateAngle(vertex, frame.StartArm, frame.Normal, sweep, radius, frame.StartLength, frame.EndLength, legs, legsDot);
        return new MeasurementResult(state, reason, Math.Abs(sweep).ToDeg(), null, geometry);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The positions of the points when they were last resolved; resolves them first if a referenced
    /// body changed since.
    /// </summary>
    (Pnt Start, Pnt Vertex, Pnt End) _GetPositions()
    {
        Evaluate();
        return (Start.LastKnownPosition, Vertex.LastKnownPosition, End.LastKnownPosition);
    }

    //--------------------------------------------------------------------------------------------------

    readonly record struct Frame(Dir StartArm, Dir Normal, double Inner, double StartLength, double EndLength);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The plane and inner angle of the arms. The normal is oriented so the inner angle turns
    /// counterclockwise from the start arm to the end arm.
    /// </summary>
    bool _TryGetFrame(Pnt start, Pnt vertex, Pnt end, out Frame frame)
    {
        frame = default;
        var startVector = new Vec(vertex, start);
        var endVector = new Vec(vertex, end);
        double startLength = startVector.Magnitude();
        double endLength = endVector.Magnitude();
        if (startLength < 1e-7 || endLength < 1e-7)
            return false;

        var startArm = startVector.ToDir();
        var endArm = endVector.ToDir();
        double inner = startArm.Angle(endArm);
        var normal = MeasurementPlacement.ProjectIntoPlane(startArm.ToVec().Crossed(endArm.ToVec()))
                     ?? MeasurementPlacement.ProjectIntoPlane(startArm.ToVec().Crossed(OffsetDirection.ToVec()))
                     ?? MeasurementPlacement.ProjectIntoPlane(Dir.DZ, startArm)
                     ?? MeasurementPlacement.ProjectIntoPlane(Dir.DX, startArm)
                     ?? Dir.DY;
        frame = new Frame(startArm, normal, inner, startLength, endLength);
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    public override void PlaceAutomatically(Dir towardsViewer)
    {
        Start.Resolve(out Pnt start);
        Vertex.Resolve(out Pnt vertex);
        End.Resolve(out Pnt end);
        double shorterArm = Math.Min(start.Distance(vertex), end.Distance(vertex));
        SetPlacement(OffsetDirection, MeasurementPlacement.DefaultArcRadius(shorterArm));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The plane the arc is drawn in: through the vertex, perpendicular to the normal of the arms.
    /// </summary>
    /// <returns>The plane, or null if two points coincide.</returns>
    public override Pln? GetArcPlane()
    {
        var (start, vertex, end) = _GetPositions();
        return _TryGetFrame(start, vertex, end, out var frame) ? new Pln(vertex, frame.Normal) : null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The arc from the start to the end ray, the outer one for a reflex angle.
    /// </summary>
    /// <returns>The arms, or null if two points coincide.</returns>
    public override AngleArms? GetAngleArms()
    {
        var (start, vertex, end) = _GetPositions();
        if (!_TryGetFrame(start, vertex, end, out var frame))
            return null;

        var radius = OffsetDistance > 0 ? OffsetDistance : MeasurementPlacement.DefaultOffsetDistance(Math.Min(frame.StartLength, frame.EndLength));
        var endArm = new Vec(vertex, end).ToDir();

        // The reflex angle turns clockwise around the normal from the start ray
        return _Reflex
                   ? new AngleArms(vertex, frame.StartArm, endArm, frame.Normal.Reversed(), 2 * Math.PI - frame.Inner, radius, frame.StartLength, frame.EndLength)
                   : new AngleArms(vertex, frame.StartArm, endArm, frame.Normal, frame.Inner, radius, frame.StartLength, frame.EndLength);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Places the arc through a point: its radius is the distance of the point from the vertex, in the
    /// plane of the angle. A point outside the inner angle switches to the reflex angle, a point inside
    /// back to the inner angle. Recorded for undo.
    /// </summary>
    /// <param name="point">The point the arc goes through, in world coordinates.</param>
    public override void PlaceArcAt(Pnt point)
    {
        var (start, vertex, end) = _GetPositions();
        if (!_TryGetFrame(start, vertex, end, out var frame))
            return;

        var (radius, angle) = MeasurementPlacement.PolarInPlane(vertex, frame.StartArm, frame.Normal, point);
        if (radius < 1e-7)
            return;

        bool reflex = !(angle >= 0 && angle <= frame.Inner);
        ChangeProperty(() =>
        {
            _Reflex = reflex;
            SetPlacementQuietly(OffsetDirection, radius);
        });
    }
}
