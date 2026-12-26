using System;
using System.Collections.Generic;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Core.Geom;
using Macad.Core.Shapes;
using Macad.Occt;

namespace Macad.Core.Annotations;

/// <summary>
/// How the two lines or planes of an <see cref="EdgeAngleMeasurement"/> meet.
/// </summary>
public enum EdgeAngleConfiguration
{
    /// <summary>Not evaluated yet.</summary>
    None,
    /// <summary>The lines meet on the edges, or the planes meet.</summary>
    Intersecting,
    /// <summary>The lines meet outside of at least one edge; the vertex is computed.</summary>
    VirtualIntersection,
    /// <summary>The lines do not meet and are not parallel; drawn at the point on A closest to B.</summary>
    Skew,
    /// <summary>The lines or planes are parallel: 0° or 180°.</summary>
    Parallel,
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// The angle between two straight edges or two planar faces. Of the four sectors between the two lines,
/// the one holding the edges is measured by default; <see cref="ReverseA"/> and <see cref="ReverseB"/>
/// switch to another sector. Between faces, the angle is measured through the material, so a square
/// edge has 90° and a 45° bevel 135°.
/// </summary>
/// <remarks>
/// It is drawn as an arc around the vertex with the radius <see cref="Measurement.OffsetDistance"/>.
/// Parallel lines or planes give 0° or 180° with the distance as secondary value, skew lines the angle
/// between their directions with the shortest distance as secondary value.
/// </remarks>
[SerializeType]
public sealed class EdgeAngleMeasurement : Measurement
{
    #region Properties

    /// <summary>The first edge or face.</summary>
    [SerializeMember]
    public MeasureReference A { get; private set; } // Setter needed for serialization

    /// <summary>The second edge or face.</summary>
    [SerializeMember]
    public MeasureReference B { get; private set; } // Setter needed for serialization

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether the arm on A points away from the edge or face instead of along it, selecting another
    /// sector between the two lines.
    /// </summary>
    [SerializeMember]
    public bool ReverseA
    {
        get { return _ReverseA; }
        set
        {
            if (_ReverseA != value)
            {
                ChangeProperty(() => _ReverseA = value);
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether the arm on B points away from the edge or face instead of along it, selecting another
    /// sector between the two lines.
    /// </summary>
    [SerializeMember]
    public bool ReverseB
    {
        get { return _ReverseB; }
        set
        {
            if (_ReverseB != value)
            {
                ChangeProperty(() => _ReverseB = value);
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// How the lines or planes met when the measurement was last evaluated.
    /// </summary>
    public EdgeAngleConfiguration Configuration
    {
        get { return LastConfiguration; }
    }

    //--------------------------------------------------------------------------------------------------

    public override IEnumerable<MeasureReference> References
    {
        get { return [A, B]; }
    }

    //--------------------------------------------------------------------------------------------------

    protected override void SetReference(int index, MeasureReference reference)
    {
        if (index == 0)
            A = reference;
        else
            B = reference;
    }

    //--------------------------------------------------------------------------------------------------

    public override QuantityKind Quantity
    {
        get { return QuantityKind.Angle; }
    }

    //--------------------------------------------------------------------------------------------------

    public override string ValueSymbol
    {
        get { return LastConfiguration == EdgeAngleConfiguration.Parallel ? "∥" : null; }
    }

    //--------------------------------------------------------------------------------------------------

    public override string ValueSuffix
    {
        get { return LastConfiguration == EdgeAngleConfiguration.Skew ? " skew" : string.Empty; }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    const double _Tolerance = 1e-7;
    const double _SkewTolerance = 1e-5;

    bool _ReverseA;
    bool _ReverseB;

    // How the lines or planes met; the last frame is drawn while the measurement is Broken
    [SerializeMember]
    EdgeAngleConfiguration LastConfiguration { get; set; }

    // The vertex of the angle
    [SerializeMember]
    Pnt LastVertex { get; set; }

    // The default arm on A, before ReverseA
    [SerializeMember]
    Dir LastArmA { get; set; } = Dir.DX;

    // The default arm on B, before ReverseB
    [SerializeMember]
    Dir LastArmB { get; set; } = Dir.DY;

    // Where A starts along its arm, measured from the vertex
    [SerializeMember]
    double LastStartA { get; set; }

    // Where A ends along its arm, measured from the vertex
    [SerializeMember]
    double LastEndA { get; set; }

    // Where B starts along its arm, measured from the vertex, or for skew lines from LastPointB
    [SerializeMember]
    double LastStartB { get; set; }

    // Where B ends along its arm, measured from the vertex, or for skew lines from LastPointB
    [SerializeMember]
    double LastEndB { get; set; }

    // Skew: the point on B closest to A; parallel: the foot of the vertex on B
    [SerializeMember]
    Pnt LastPointB { get; set; }

    // Skew: the shortest distance; parallel: the perpendicular distance
    [SerializeMember]
    double LastDistance { get; set; }

    // The shorter of the two edges, or for faces the shorter distance from the vertex to their centres
    [SerializeMember]
    double LastArmLength { get; set; } = 10.0;

    #endregion

    #region Initialization

    /// <summary>
    /// Creates the angle between two straight edges or two planar faces. Place it with
    /// <see cref="Measurement.PlaceAutomatically"/> or set its placement before adding it to a set.
    /// </summary>
    /// <param name="a">The first edge or face. For an edge crossing the intersection, its
    /// <see cref="MeasureReference.EdgeParameter"/> tells the side it was picked on.</param>
    /// <param name="b">The second edge or face, of the same type as <paramref name="a"/>.</param>
    /// <exception cref="ArgumentNullException">A reference is <c>null</c>.</exception>
    /// <exception cref="ArgumentException">The references do not refer to two edges or two faces.</exception>
    public EdgeAngleMeasurement(MeasureReference a, MeasureReference b)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a));
        if (b == null)
            throw new ArgumentNullException(nameof(b));
        var type = a.Subshape?.Type;
        if (type is not (SubshapeType.Edge or SubshapeType.Face) || b.Subshape?.Type != type)
            throw new ArgumentException("The references must refer to two edges or to two faces.");
        A = a;
        B = b;
    }

    //--------------------------------------------------------------------------------------------------

    EdgeAngleMeasurement()
    {
        // needed for serialization
    }

    #endregion

    #region Evaluation

    protected override (AnnotationState State, MeasureReferenceState Reason) ReadReferences()
    {
        var stateA = A.Resolve(out var shapeA);
        var stateB = B.Resolve(out var shapeB);
        var (state, reason) = CombineStates(stateA, stateB);
        if (state == AnnotationState.Ok)
        {
            bool found = A.Subshape.Type == SubshapeType.Edge
                             ? _ReadEdges(shapeA.ToEdge(), shapeB.ToEdge())
                             : _ReadFaces(shapeA.ToFace(), shapeB.ToFace());
            if (!found)
            {
                state = AnnotationState.Undefined;
            }
        }
        return (state, reason);
    }

    //--------------------------------------------------------------------------------------------------

    protected override MeasurementResult CreateResult(AnnotationState state, MeasureReferenceState reason)
    {
        if (LastConfiguration == EdgeAngleConfiguration.None)
            return new MeasurementResult(state, reason, LastValue, null, null);

        var armA = _ReverseA ? LastArmA.Reversed() : LastArmA;
        var armB = _ReverseB ? LastArmB.Reversed() : LastArmB;
        double value = armA.Angle(armB).ToDeg();

        SecondaryValue[] secondaryValues = LastConfiguration is EdgeAngleConfiguration.Parallel or EdgeAngleConfiguration.Skew
                                               ? [new("Distance", LastDistance, QuantityKind.ScalableLength)]
                                               : null;
        return new MeasurementResult(state, reason, value, secondaryValues, _CreateGeometry(armA, armB));
    }

    //--------------------------------------------------------------------------------------------------

    AnnotationGeometry _CreateGeometry(Dir armA, Dir armB)
    {
        if (LastConfiguration == EdgeAngleConfiguration.Parallel)
        {
            // A small label between the two lines, on the perpendicular from A to B
            var middle = LastVertex.Translated(new Vec(LastVertex, LastPointB).Multiplied(0.5));
            AnnotationSegment[] segments = LastDistance > _Tolerance ? [new(LastVertex, LastPointB, AnnotationLineKind.Construction)] : [];
            return new AnnotationGeometry(segments, [], middle);
        }

        var normal = MeasurementPlacement.ProjectIntoPlane(armA.ToVec().Crossed(armB.ToVec())) ?? _AnyNormal(armA);
        double sweep = armA.Angle(armB);
        double radius = OffsetDistance > 0 ? OffsetDistance : MeasurementPlacement.DefaultArcRadius(_ShorterArmLength());

        var extraSegments = new List<AnnotationSegment>();
        var extraDots = new List<Pnt>();
        if (LastConfiguration == EdgeAngleConfiguration.VirtualIntersection)
        {
            // Like ISO 129: thin solid lines from the vertex to the nearest end of each edge that does not
            // reach it, and a dot where they meet
            _AddConstruction(extraSegments, LastVertex, LastArmA, LastStartA, LastEndA, AnnotationLineKind.Extension);
            _AddConstruction(extraSegments, LastVertex, LastArmB, LastStartB, LastEndB, AnnotationLineKind.Extension);
            extraDots.Add(LastVertex);
        }
        else if (LastConfiguration == EdgeAngleConfiguration.Skew)
        {
            // Dashed along the shortest distance, B's direction is carried to the vertex
            extraSegments.Add(new(LastVertex, LastPointB, AnnotationLineKind.Construction));
            _AddConstruction(extraSegments, LastPointB, LastArmB, LastStartB, LastEndB, AnnotationLineKind.Construction);
            _AddConstruction(extraSegments, LastVertex, LastArmA, LastStartA, LastEndA, AnnotationLineKind.Construction);
        }

        double lengthA = _ArmLength(_ReverseA, LastStartA, LastEndA);
        double lengthB = LastConfiguration == EdgeAngleConfiguration.Skew ? 0 : _ArmLength(_ReverseB, LastStartB, LastEndB);
        return AnnotationGeometry.CreateAngle(LastVertex, armA, normal, sweep, radius, lengthA, lengthB, extraSegments, extraDots);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// How far an edge reaches from the vertex along its arm: to the farther end, or not at all.
    /// Faces reach without end.
    /// </summary>
    static double _ArmLength(bool reverse, double start, double end)
    {
        return Math.Max(0.0, reverse ? -Math.Min(start, end) : Math.Max(start, end));
    }

    //--------------------------------------------------------------------------------------------------

    static void _AddConstruction(List<AnnotationSegment> segments, Pnt origin, Dir arm, double start, double end, AnnotationLineKind kind)
    {
        // The extent does not hold the origin: a line from the origin to the nearer end
        if (start > _Tolerance && end > _Tolerance)
        {
            segments.Add(new(origin, origin.Translated(arm.ToVec().Multiplied(Math.Min(start, end))), kind));
        }
        else if (start < -_Tolerance && end < -_Tolerance)
        {
            segments.Add(new(origin, origin.Translated(arm.ToVec().Multiplied(Math.Max(start, end))), kind));
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The shorter of the two edges, or for faces the shorter distance from the vertex to their centres;
    /// sizes the default arc.
    /// </summary>
    double _ShorterArmLength()
    {
        return LastArmLength;
    }

    //--------------------------------------------------------------------------------------------------

    static Dir _AnyNormal(Dir direction)
    {
        return MeasurementPlacement.ProjectIntoPlane(Dir.DZ, direction)
               ?? MeasurementPlacement.ProjectIntoPlane(Dir.DX, direction)
               ?? Dir.DY;
    }

    #endregion

    #region Edges

    bool _ReadEdges(TopoDS_Edge edgeA, TopoDS_Edge edgeB)
    {
        if (!_ReadLine(edgeA, out var a0, out var a1) || !_ReadLine(edgeB, out var b0, out var b1))
            return false;

        var dirA = new Vec(a0, a1).ToDir();
        var dirB = new Vec(b0, b1).ToDir();
        var cross = dirA.ToVec().Crossed(dirB.ToVec());
        if (cross.Magnitude() < _Tolerance)
        {
            _SetParallel(a0, a1, dirA, b0, dirB);
            return true;
        }

        // The points of the lines closest to each other
        var w0 = new Vec(b0, a0);
        double b = dirA.Dot(dirB);
        double d = dirA.ToVec().Dot(w0);
        double e = dirB.ToVec().Dot(w0);
        double denominator = 1 - b * b;
        double tA = (b * e - d) / denominator;
        double tB = (e - b * d) / denominator;
        var onA = a0.Translated(dirA.ToVec().Multiplied(tA));
        var onB = b0.Translated(dirB.ToVec().Multiplied(tB));

        var armA = _DefaultArm(dirA, tA, a0.Distance(a1), A.EdgeParameter);
        var armB = _DefaultArm(dirB, tB, b0.Distance(b1), B.EdgeParameter);
        _SetExtents(onA, armA, a0, a1, out var startA, out var endA);
        _SetExtents(onB, armB, b0, b1, out var startB, out var endB);

        LastArmLength = Math.Min(a0.Distance(a1), b0.Distance(b1));
        LastDistance = onA.Distance(onB);
        LastVertex = onA;
        LastPointB = onB;
        LastArmA = armA;
        LastArmB = armB;
        LastStartA = startA;
        LastEndA = endA;
        LastStartB = startB;
        LastEndB = endB;

        bool onEdgeA = Math.Min(startA, endA) <= _SkewTolerance && Math.Max(startA, endA) >= -_SkewTolerance;
        bool onEdgeB = Math.Min(startB, endB) <= _SkewTolerance && Math.Max(startB, endB) >= -_SkewTolerance;
        LastConfiguration = LastDistance > _SkewTolerance ? EdgeAngleConfiguration.Skew
                            : onEdgeA && onEdgeB ? EdgeAngleConfiguration.Intersecting
                            : EdgeAngleConfiguration.VirtualIntersection;
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    static bool _ReadLine(TopoDS_Edge edge, out Pnt start, out Pnt end)
    {
        var adaptor = new BRepAdaptor_Curve(edge);
        start = adaptor.Value(adaptor.FirstParameter());
        end = adaptor.Value(adaptor.LastParameter());
        return adaptor.GetCurveType() == GeomAbs_CurveType.Line && start.Distance(end) > _Tolerance;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The arm along an edge, from the vertex towards the middle of the edge. An edge crossing the vertex
    /// points to the side it was picked on.
    /// </summary>
    /// <param name="direction">The direction of the edge, from its start to its end.</param>
    /// <param name="vertexParameter">Where the vertex is along the edge's line, in mm from the start.</param>
    /// <param name="length">The length of the edge.</param>
    /// <param name="pickParameter">Where the edge was picked, from 0 (start) to 1 (end), or null.</param>
    static Dir _DefaultArm(Dir direction, double vertexParameter, double length, double? pickParameter)
    {
        double target = length * 0.5;
        bool crosses = vertexParameter > _SkewTolerance && vertexParameter < length - _SkewTolerance;
        if (crosses)
        {
            target = pickParameter is { } pick && Math.Abs(pick * length - vertexParameter) > _Tolerance
                         ? pick * length
                         : (vertexParameter < length * 0.5 ? length : 0.0);
        }
        return target >= vertexParameter ? direction : direction.Reversed();
    }

    //--------------------------------------------------------------------------------------------------

    static void _SetExtents(Pnt origin, Dir arm, Pnt start, Pnt end, out double startParameter, out double endParameter)
    {
        startParameter = new Vec(origin, start).Dot(arm.ToVec());
        endParameter = new Vec(origin, end).Dot(arm.ToVec());
    }

    //--------------------------------------------------------------------------------------------------

    void _SetParallel(Pnt a0, Pnt a1, Dir dirA, Pnt b0, Dir dirB)
    {
        var middleA = a0.Translated(new Vec(a0, a1).Multiplied(0.5));
        var foot = b0.Translated(dirB.ToVec().Multiplied(new Vec(b0, middleA).Dot(dirB.ToVec())));

        LastArmLength = a0.Distance(a1);
        LastConfiguration = EdgeAngleConfiguration.Parallel;
        LastVertex = middleA;
        LastPointB = foot;
        LastDistance = middleA.Distance(foot);
        LastArmA = dirA;
        LastArmB = dirA; // Same direction: 0° by default
        LastStartA = LastEndA = LastStartB = LastEndB = 0;
    }

    #endregion

    #region Faces

    bool _ReadFaces(TopoDS_Face faceA, TopoDS_Face faceB)
    {
        if (!_ReadPlane(faceA, out var centerA, out var normalA) || !_ReadPlane(faceB, out var centerB, out var normalB))
            return false;

        var line = normalA.ToVec().Crossed(normalB.ToVec());
        if (line.Magnitude() < _Tolerance)
        {
            // Through the material: facing away from each other is 0°, facing the same way 180°
            var foot = centerA.Translated(normalB.ToVec().Multiplied(new Vec(centerA, centerB).Dot(normalB.ToVec())));
            LastConfiguration = EdgeAngleConfiguration.Parallel;
            LastVertex = centerA;
            LastPointB = foot;
            LastDistance = centerA.Distance(foot);
            var inPlane = _AnyNormal(normalA);
            LastArmA = inPlane;
            LastArmB = normalA.Dot(normalB) < 0 ? inPlane : inPlane.Reversed();
            LastStartA = LastEndA = LastStartB = LastEndB = 0;
            return true;
        }

        // A point on the intersection line: n1·p = d1 and n2·p = d2
        double d1 = normalA.ToVec().Dot(centerA.ToVec());
        double d2 = normalB.ToVec().Dot(centerB.ToVec());
        var onLine = normalB.ToVec().Crossed(line).Multiplied(d1)
                            .Added(line.Crossed(normalA.ToVec()).Multiplied(d2))
                            .Divided(line.SquareMagnitude())
                            .ToPnt();

        // The vertex is on the line next to the middle of the faces
        var lineDirection = line.ToDir();
        var middle = centerA.Translated(new Vec(centerA, centerB).Multiplied(0.5));
        var vertex = onLine.Translated(lineDirection.ToVec().Multiplied(new Vec(onLine, middle).Dot(lineDirection.ToVec())));

        // The arms run in the faces, perpendicular to the line, towards the faces
        var armA = MeasurementPlacement.ProjectIntoPlane(new Vec(vertex, centerA), lineDirection, normalA);
        var armB = MeasurementPlacement.ProjectIntoPlane(new Vec(vertex, centerB), lineDirection, normalB);
        if (armA == null || armB == null)
            return false;

        LastArmLength = Math.Min(vertex.Distance(centerA), vertex.Distance(centerB));
        LastConfiguration = EdgeAngleConfiguration.Intersecting;
        LastVertex = vertex;
        LastPointB = vertex;
        LastDistance = 0;
        LastArmA = armA.Value;
        LastArmB = armB.Value;

        // Faces reach on without end along their arms
        LastStartA = LastStartB = 0;
        LastEndA = LastEndB = double.MaxValue;
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    static bool _ReadPlane(TopoDS_Face face, out Pnt center, out Dir normal)
    {
        center = face.CenterOfMass();
        normal = Dir.DZ;
        return new BRepAdaptor_Surface(face).GetSurfaceType() == GeomAbs_SurfaceType.Plane
               && FaceAlgo.GetFaceNormal(face, center, out normal);
    }

    #endregion

    #region Placement

    public override void PlaceAutomatically(Dir towardsViewer)
    {
        Evaluate();
        SetPlacement(OffsetDirection, MeasurementPlacement.DefaultArcRadius(_ShorterArmLength()));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The plane the arc is drawn in: through the vertex, holding both arms.
    /// </summary>
    /// <returns>The plane, or null if the measurement was never evaluated successfully.</returns>
    public override Pln? GetArcPlane()
    {
        Evaluate();
        if (LastConfiguration == EdgeAngleConfiguration.None)
            return null;

        var normal = MeasurementPlacement.ProjectIntoPlane(LastArmA.ToVec().Crossed(LastArmB.ToVec())) ?? _AnyNormal(LastArmA);
        return new Pln(LastVertex, normal);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The arc between the arms of the measured sector. Skew lines are measured around the vertex on A,
    /// with B's direction carried to it; B does not reach along its arm there.
    /// </summary>
    /// <returns>The arms, or null for parallel lines or planes, or if the measurement was never evaluated
    /// successfully.</returns>
    public override AngleArms? GetAngleArms()
    {
        Evaluate();
        if (LastConfiguration is EdgeAngleConfiguration.None or EdgeAngleConfiguration.Parallel)
            return null;

        var armA = _ReverseA ? LastArmA.Reversed() : LastArmA;
        var armB = _ReverseB ? LastArmB.Reversed() : LastArmB;
        var normal = MeasurementPlacement.ProjectIntoPlane(armA.ToVec().Crossed(armB.ToVec())) ?? _AnyNormal(armA);
        double radius = OffsetDistance > 0 ? OffsetDistance : MeasurementPlacement.DefaultArcRadius(_ShorterArmLength());
        double reachA = _ArmLength(_ReverseA, LastStartA, LastEndA);
        double reachB = LastConfiguration == EdgeAngleConfiguration.Skew ? 0 : _ArmLength(_ReverseB, LastStartB, LastEndB);
        return new AngleArms(LastVertex, armA, armB, normal, armA.Angle(armB), radius, reachA, reachB);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The ends of the edges nearest to a vertex the lines meet at outside an edge, one for each edge that
    /// does not reach the vertex.
    /// </summary>
    /// <returns>The ends, empty unless the configuration is <see cref="EdgeAngleConfiguration.VirtualIntersection"/>.</returns>
    public IReadOnlyList<Pnt> GetNearEdgeEnds()
    {
        Evaluate();
        if (LastConfiguration != EdgeAngleConfiguration.VirtualIntersection)
            return [];

        var segments = new List<AnnotationSegment>();
        _AddConstruction(segments, LastVertex, LastArmA, LastStartA, LastEndA, AnnotationLineKind.Extension);
        _AddConstruction(segments, LastVertex, LastArmB, LastStartB, LastEndB, AnnotationLineKind.Extension);
        return segments.ConvertAll(segment => segment.End);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Places the arc through a point: its radius is the distance of the point from the vertex, in the
    /// plane of the arms, and the sector the point lies in becomes the measured sector. Recorded for undo.
    /// Parallel lines have no sectors; only the radius is set.
    /// </summary>
    /// <param name="point">The point the arc goes through, in world coordinates.</param>
    public override void PlaceArcAt(Pnt point)
    {
        Evaluate();
        if (LastConfiguration == EdgeAngleConfiguration.None)
            return;

        var normal = MeasurementPlacement.ProjectIntoPlane(LastArmA.ToVec().Crossed(LastArmB.ToVec())) ?? _AnyNormal(LastArmA);
        var (radius, angle) = MeasurementPlacement.PolarInPlane(LastVertex, LastArmA, normal, point);
        if (radius < _Tolerance)
            return;

        bool reverseA = _ReverseA;
        bool reverseB = _ReverseB;
        if (LastConfiguration != EdgeAngleConfiguration.Parallel)
        {
            // Write the point as x·ArmA + y·ArmB; the signs tell the sector
            double armAngle = LastArmA.Angle(LastArmB);
            double x = radius * Math.Cos(angle) - radius * Math.Sin(angle) / Math.Tan(armAngle);
            double y = radius * Math.Sin(angle) / Math.Sin(armAngle);
            reverseA = x < 0;
            reverseB = y < 0;
        }

        ChangeProperty(() =>
        {
            _ReverseA = reverseA;
            _ReverseB = reverseB;
            SetPlacementQuietly(OffsetDirection, radius);
        });
    }

    #endregion
}
