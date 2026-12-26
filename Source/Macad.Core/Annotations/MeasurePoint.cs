using System;
using Macad.Common.Serialization;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;

namespace Macad.Core.Annotations;

public enum MeasurePointKind
{
    /// <summary>A vertex of a body.</summary>
    Vertex,
    /// <summary>A point on an edge of a body, at a normalized parameter.</summary>
    OnEdge,
    /// <summary>A point on a face of a body, kept as a body-local position and projected onto the face.</summary>
    OnFace,
    /// <summary>A point in space, without a body.</summary>
    Free,
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// A point a measurement refers to: on a vertex, an edge or a face of a body, or a free point in space.
/// </summary>
/// <remarks>
/// Every measure point keeps its last known world position. It is updated whenever the point resolves,
/// and it is what a Broken point is drawn and measured from. A free point is its last known position.
/// </remarks>
[SerializeType]
public sealed class MeasurePoint : MeasureReference
{
    /// <summary>
    /// What the point refers to: a vertex, a point on an edge or a face, or a free point.
    /// </summary>
    [SerializeMember]
    public MeasurePointKind Kind { get; private set; } // Setter needed for serialization

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// For <see cref="MeasurePointKind.OnEdge"/>: the position on the edge's parameter range, from 0 to 1.
    /// </summary>
    [SerializeMember]
    public double Parameter { get; private set; } // Setter needed for serialization

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// For <see cref="MeasurePointKind.OnFace"/>: the picked position in the body's coordinates.
    /// </summary>
    [SerializeMember]
    public Pnt LocalPosition { get; private set; } // Setter needed for serialization

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The world position of the point when it was last resolved. A Broken point is drawn and measured
    /// from here; for a free point, this is the point itself.
    /// </summary>
    [SerializeMember]
    public Pnt LastKnownPosition { get; private set; } // Setter needed for serialization

    //--------------------------------------------------------------------------------------------------

    MeasurePoint(Body body, SubshapeReference subshape, Shape pinnedShape, MeasurePointKind kind)
        : base(body, subshape, pinnedShape)
    {
        Kind = kind;
    }

    //--------------------------------------------------------------------------------------------------

    MeasurePoint()
    {
        // needed for serialization
    }

    //--------------------------------------------------------------------------------------------------

    #region Creation

    /// <summary>
    /// Creates a free point in space that does not refer to any body.
    /// </summary>
    /// <param name="position">The position of the point, in world coordinates.</param>
    /// <returns>The new measure point. It always resolves to <paramref name="position"/>.</returns>
    public static MeasurePoint CreateFree(Pnt position)
    {
        return new MeasurePoint(null, null, null, MeasurePointKind.Free)
        {
            LastKnownPosition = position
        };
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates a point at a vertex of a body.
    /// </summary>
    /// <param name="body">The body the vertex belongs to.</param>
    /// <param name="vertex">The reference to the vertex. It must be of type <see cref="SubshapeType.Vertex"/>.</param>
    /// <param name="pinnedShape">The shape in the body's shape stack the vertex is resolved in,
    /// or <c>null</c> to always use the body's current shape.</param>
    /// <returns>The new measure point, already resolved once to set its last known position.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="vertex"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="vertex"/> is not a vertex reference.</exception>
    public static MeasurePoint CreateAtVertex(Body body, SubshapeReference vertex, Shape pinnedShape = null)
    {
        _CheckSubshapeType(vertex, SubshapeType.Vertex);
        var point = new MeasurePoint(body, vertex, pinnedShape, MeasurePointKind.Vertex);
        point.Resolve(out Pnt _);
        return point;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates a point on an edge of a body, at a share of the edge's parameter range.
    /// </summary>
    /// <param name="body">The body the edge belongs to.</param>
    /// <param name="edge">The reference to the edge. It must be of type <see cref="SubshapeType.Edge"/>.</param>
    /// <param name="parameter">The position on the edge's parameter range, from 0 (start) to 1 (end).
    /// Values outside this range are clamped.</param>
    /// <param name="pinnedShape">The shape in the body's shape stack the edge is resolved in,
    /// or <c>null</c> to always use the body's current shape.</param>
    /// <returns>The new measure point, already resolved once to set its last known position.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="edge"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="edge"/> is not an edge reference.</exception>
    public static MeasurePoint CreateOnEdge(Body body, SubshapeReference edge, double parameter, Shape pinnedShape = null)
    {
        _CheckSubshapeType(edge, SubshapeType.Edge);
        var point = new MeasurePoint(body, edge, pinnedShape, MeasurePointKind.OnEdge)
        {
            Parameter = Math.Clamp(parameter, 0.0, 1.0)
        };
        point.Resolve(out Pnt _);
        return point;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates a point on an edge of a body, at the point of the edge nearest to a given position.
    /// The position is converted into a share of the edge's parameter range, so the point keeps its share
    /// when the edge changes.
    /// </summary>
    /// <param name="body">The body the edge belongs to.</param>
    /// <param name="edge">The reference to the edge. It must be of type <see cref="SubshapeType.Edge"/>.</param>
    /// <param name="position">A position on or near the edge in world coordinates, e.g. where it was picked.</param>
    /// <param name="pinnedShape">The shape in the body's shape stack the edge is resolved in,
    /// or <c>null</c> to always use the body's current shape.</param>
    /// <returns>The new measure point, already resolved once to set its last known position. If the edge
    /// cannot be resolved, the point is placed at the start of the edge.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="edge"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="edge"/> is not an edge reference.</exception>
    public static MeasurePoint CreateOnEdge(Body body, SubshapeReference edge, Pnt position, Shape pinnedShape = null)
    {
        _CheckSubshapeType(edge, SubshapeType.Edge);
        var point = new MeasurePoint(body, edge, pinnedShape, MeasurePointKind.OnEdge);
        if (point.ResolveLocal(out var localEdge) == MeasureReferenceState.Resolved)
        {
            var localPosition = position.Transformed(body.GetTransformation().Inverted());
            point.Parameter = _ParameterOnEdge(localEdge.ToEdge(), localPosition);
        }
        point.Resolve(out Pnt _);
        return point;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates a point on a face of a body. The position is kept in the body's coordinates and projected
    /// onto the face whenever the point is resolved, so the point stays on the face when the face moves.
    /// </summary>
    /// <param name="body">The body the face belongs to.</param>
    /// <param name="face">The reference to the face. It must be of type <see cref="SubshapeType.Face"/>.</param>
    /// <param name="position">A position on or near the face in world coordinates, e.g. where it was picked.</param>
    /// <param name="pinnedShape">The shape in the body's shape stack the face is resolved in,
    /// or <c>null</c> to always use the body's current shape.</param>
    /// <returns>The new measure point, already resolved once to set its last known position.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="face"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="face"/> is not a face reference.</exception>
    public static MeasurePoint CreateOnFace(Body body, SubshapeReference face, Pnt position, Shape pinnedShape = null)
    {
        _CheckSubshapeType(face, SubshapeType.Face);
        var point = new MeasurePoint(body, face, pinnedShape, MeasurePointKind.OnFace)
        {
            LocalPosition = position.Transformed(body.GetTransformation().Inverted())
        };
        point.Resolve(out Pnt _);
        return point;
    }

    //--------------------------------------------------------------------------------------------------

    static void _CheckSubshapeType(SubshapeReference subshape, SubshapeType type)
    {
        if (subshape == null)
            throw new ArgumentNullException(nameof(subshape));
        if (subshape.Type != type)
            throw new ArgumentException($"The subshape must be of type {type}.", nameof(subshape));
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Resolving

    /// <summary>
    /// Finds the world position of the point and updates <see cref="LastKnownPosition"/> on success.
    /// </summary>
    /// <param name="position">The position of the point in world coordinates. If the point is Broken,
    /// this is the last known position.</param>
    /// <returns><see cref="MeasureReferenceState.Resolved"/>, or the reason why the point is Broken.
    /// A free point is always resolved.</returns>
    public MeasureReferenceState Resolve(out Pnt position)
    {
        if (Kind == MeasurePointKind.Free)
        {
            position = LastKnownPosition;
            return MeasureReferenceState.Resolved;
        }

        var state = ResolveLocal(out var localSubshape);
        if (state == MeasureReferenceState.Resolved)
        {
            LastKnownPosition = _LocalPoint(localSubshape).Transformed(Body.GetTransformation());
        }

        position = LastKnownPosition;
        return state;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The outward normal of the face the point is on, at the point.
    /// </summary>
    /// <returns>The normal in world coordinates, or <c>null</c> if the point is not on a face, is Broken, or
    /// the face has no normal there.</returns>
    public Dir? GetFaceNormal()
    {
        if (Kind != MeasurePointKind.OnFace || ResolveLocal(out var localSubshape) != MeasureReferenceState.Resolved)
            return null;

        var face = localSubshape.ToFace();
        var projection = new GeomAPI_ProjectPointOnSurf(_LocalPoint(face), face.Surface());
        if (projection.NbPoints() < 1)
            return null;

        double u = 0, v = 0;
        projection.LowerDistanceParameters(ref u, ref v);
        var position = Pnt.Origin;
        var normal = Vec.Zero;
        new BRepGProp_Face(face).Normal(u, v, ref position, ref normal);
        if (normal.Magnitude() < 1e-12)
            return null; // E.g. the tip of a cone

        return normal.ToDir().Transformed(Body.GetTransformation());
    }

    //--------------------------------------------------------------------------------------------------

    Pnt _LocalPoint(TopoDS_Shape subshape)
    {
        switch (Kind)
        {
            case MeasurePointKind.Vertex:
                return subshape.ToVertex().Pnt();

            case MeasurePointKind.OnEdge:
                var adaptor = subshape.ToEdge().Adaptor();
                var first = adaptor.FirstParameter();
                var last = adaptor.LastParameter();
                return adaptor.Value(first + (last - first) * Parameter);

            case MeasurePointKind.OnFace:
                var vertex = new BRepBuilderAPI_MakeVertex(LocalPosition).Vertex();
                var dist = new BRepExtrema_DistShapeShape(vertex, subshape);
                return dist.IsDone() && dist.NbSolution() > 0 ? dist.PointOnShape2(1) : LocalPosition;

            default:
                throw new NotSupportedException();
        }
    }

    //--------------------------------------------------------------------------------------------------

    static double _ParameterOnEdge(TopoDS_Edge edge, Pnt position)
    {
        var adaptor = edge.Adaptor();
        var first = adaptor.FirstParameter();
        var last = adaptor.LastParameter();
        if (Math.Abs(last - first) < double.Epsilon)
            return 0.0;

        var vertex = new BRepBuilderAPI_MakeVertex(position).Vertex();
        var dist = new BRepExtrema_DistShapeShape(vertex, edge);
        if (!dist.IsDone() || dist.NbSolution() == 0)
            return 0.0;

        double u;
        if (dist.SupportTypeShape2(1) == BRepExtrema_SupportType.IsOnEdge)
        {
            u = 0.0;
            dist.ParOnEdgeS2(1, ref u);
        }
        else
        {
            // Nearest is an end vertex of the edge
            var nearest = dist.PointOnShape2(1);
            u = nearest.Distance(adaptor.Value(first)) <= nearest.Distance(adaptor.Value(last)) ? first : last;
        }

        return Math.Clamp((u - first) / (last - first), 0.0, 1.0);
    }

    #endregion
}
