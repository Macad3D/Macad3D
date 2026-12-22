using System.Collections.Generic;
using System.Linq;
using Macad.Common.Serialization;
using Macad.Core.Geom;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;

namespace Macad.Core.Measurements;

/// <summary>
/// The result of resolving a measure reference. Anything but <see cref="Resolved"/> means the reference is Broken.
/// </summary>
public enum MeasureReferenceState
{
    /// <summary>The reference was found.</summary>
    Resolved,
    /// <summary>There is no body, or the body was deleted.</summary>
    BodyMissing,
    /// <summary>The shape pinned in the shape stack is gone.</summary>
    PinnedShapeMissing,
    /// <summary>The subshape cannot be found in the referenced shape.</summary>
    NotFound,
    /// <summary>The subshape resolves to more than one subshape.</summary>
    Ambiguous,
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Refers to a vertex, an edge or a face of a body, for a measurement.
/// </summary>
/// <remarks>
/// The subshape reference is always resolved in the shape named by the body reference (by default the
/// body's current shape), whatever shape gave the subshape its name. Unlike <see cref="BodyShapeOperand"/>,
/// a pinned shape that is gone does not fall back to the current shape: the reference is broken instead.
/// Broken is not part of the reference; resolving again heals it when its geometry is back. A measurement
/// resolves its references again only after a referenced body changed, see <see cref="Measurement.Evaluate"/>.
/// </remarks>
[SerializeType]
public class MeasureReference : BodyShapeReference
{
    /// <summary>
    /// The referenced vertex, edge or face. Resolved in <see cref="BodyShapeReference.ReferencedShape"/>,
    /// whatever shape its <see cref="SubshapeReference.ShapeId"/> names.
    /// </summary>
    [SerializeMember]
    public SubshapeReference Subshape { get; private set; } // Setter needed for serialization

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The normalized parameter (0..1) on an edge where it was picked, if needed.
    /// </summary>
    [SerializeMember]
    public double? EdgeParameter { get; private set; } // Setter needed for serialization

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates a reference to a vertex, an edge or a face of a body.
    /// </summary>
    /// <param name="body">The body the subshape belongs to.</param>
    /// <param name="subshape">The reference to the vertex, edge or face.</param>
    /// <param name="pinnedShape">The shape in the body's shape stack the subshape is resolved in,
    /// or <c>null</c> to always use the body's current shape.</param>
    /// <param name="edgeParameter">For an edge, the normalized parameter (0..1) where it was picked,
    /// if the measurement needs it; otherwise <c>null</c>.</param>
    public MeasureReference(Body body, SubshapeReference subshape, Shape pinnedShape = null, double? edgeParameter = null)
        : base(body, pinnedShape?.Guid ?? System.Guid.Empty)
    {
        Subshape = subshape;
        EdgeParameter = edgeParameter;
    }

    //--------------------------------------------------------------------------------------------------

    protected MeasureReference()
    {
        // needed for serialization
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// A copy of a reference to a deleted body refers to no body, so it stays Broken: the body does
    /// not come back with the copy.
    /// </summary>
    protected override bool SerializeBody(Writer writer, SerializationContext context)
    {
        if (context.Scope != SerializationScope.CopyPaste || Body == null || Body.Model != null)
            return false;

        writer.WriteNullReference();
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// A copy of this reference that is resolved in another shape of the body's shape stack.
    /// References are not changed, since undo shares them; replace the reference with the copy.
    /// </summary>
    /// <param name="shapeId">The guid of the shape to pin, or <see cref="System.Guid.Empty"/> to always
    /// use the body's current shape.</param>
    public MeasureReference WithPinnedShape(System.Guid shapeId)
    {
        var copy = (MeasureReference)MemberwiseClone();
        copy.ShapeId = shapeId;
        return copy;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Finds the referenced subshape, in world coordinates.
    /// </summary>
    /// <param name="subshape">The vertex, edge or face, moved into world coordinates by the body's
    /// placement; <c>null</c> if the reference is Broken.</param>
    /// <returns><see cref="MeasureReferenceState.Resolved"/>, or the reason why the reference is Broken.</returns>
    public MeasureReferenceState Resolve(out TopoDS_Shape subshape)
    {
        var state = ResolveLocal(out subshape);
        if (state == MeasureReferenceState.Resolved)
        {
            subshape = subshape.Moved(new TopLoc_Location(Body.GetTransformation()));
        }
        return state;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Finds the faces of the referenced shape that touch the referenced subshape: the face itself,
    /// the faces sharing an edge, or the faces meeting at a vertex.
    /// </summary>
    /// <returns>The faces in world coordinates; empty if the reference is Broken or has no subshape.</returns>
    public IReadOnlyList<TopoDS_Face> GetAdjacentFaces()
    {
        if (ResolveLocal(out var subshape) != MeasureReferenceState.Resolved)
            return [];

        var brep = ReferencedShape.GetBRep();
        IEnumerable<TopoDS_Face> faces;
        switch (Subshape.Type)
        {
            case SubshapeType.Face:
                faces = [subshape.ToFace()];
                break;
            case SubshapeType.Edge:
                var (face1, face2) = EdgeAlgo.FindAdjacentFaces(brep, subshape.ToEdge());
                faces = new[] { face1, face2 }.Where(face => face != null);
                break;
            case SubshapeType.Vertex:
                faces = brep.Faces().Where(face => face.Vertices().Any(vertex => vertex.IsSame(subshape)));
                break;
            default:
                return [];
        }

        var location = new TopLoc_Location(Body.GetTransformation());
        var distinct = new List<TopoDS_Face>();
        foreach (var face in faces)
        {
            // A seam edge has the same face on both sides
            if (!distinct.Any(f => f.IsSame(face)))
                distinct.Add(face);
        }
        return distinct.ConvertAll(face => face.Moved(location).ToFace());
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Finds the referenced subshape, in the body's coordinates.
    /// </summary>
    /// <param name="subshape">The vertex, edge or face in the body's coordinates;
    /// <c>null</c> if the reference is Broken.</param>
    /// <returns><see cref="MeasureReferenceState.Resolved"/>, or the reason why the reference is Broken.</returns>
    protected MeasureReferenceState ResolveLocal(out TopoDS_Shape subshape)
    {
        subshape = null;

        if (Body?.Shape == null)
            return MeasureReferenceState.BodyMissing;

        var shape = ReferencedShape;
        if (shape == null)
            return MeasureReferenceState.PinnedShapeMissing;

        if (Subshape == null)
            return MeasureReferenceState.NotFound;

        var found = shape.FindSubshape(Subshape, null);
        if (found == null || found.Count == 0)
            return MeasureReferenceState.NotFound;

        if (found.Count > 1)
            return MeasureReferenceState.Ambiguous;

        subshape = found[0];
        return MeasureReferenceState.Resolved;
    }

    //--------------------------------------------------------------------------------------------------
}
