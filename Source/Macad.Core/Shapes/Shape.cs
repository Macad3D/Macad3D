using Macad.Common;
using Macad.Common.Serialization;
using Macad.Core.Topology;
using Macad.Occt;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;

namespace Macad.Core.Shapes;

public enum ShapeType
{
    Unknown,
    Sketch,
    Solid,
    Mesh,
}

//--------------------------------------------------------------------------------------------------

[SerializeType]
public abstract class Shape : Entity, IShapeOperand, IShapeDependent
{
    #region Enums

    [Flags]
    public enum MakeFlags
    {
        None = 0,
        DebugOutput = 1 << 1,
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Properties

    //--------------------------------------------------------------------------------------------------

    [SerializeMember(SortKey = -900)]
    public override string Name
    {
        get { return _Name; }
        set
        {
            if (_Name != value)
            {
                SaveUndo();
                _Name = value;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public bool IsSkipped
    {
        get { return _IsSkipped; }
        set
        {
            if (_IsSkipped != value)
            {
                SaveUndo();
                _IsSkipped = value;
                Invalidate();
                RaisePropertyChanged();
                RaisePropertyChanged(nameof(ShapeType));
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    public Body Body
    {
        get { return _Body; }
        set
        {
            if (_Body != value)
            {
                _Body = value;
                Document = _Body?.Model;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    public virtual IShapeOperand Predecessor
    {
        get { return null; }
        set { throw new NotImplementedException(); }
    }

    //--------------------------------------------------------------------------------------------------

    public abstract ShapeType ShapeType { get; }

    //--------------------------------------------------------------------------------------------------

    public override bool HasErrors
    {
        get
        {
            return base.HasErrors;
        }
        set
        {
            base.HasErrors = value;
            Body?.UpdateErrorState();
        }
    }

    //--------------------------------------------------------------------------------------------------

    public bool IsVisible
    {
        get
        {
            return _Body?.Shape == this;
        }
    }

    //--------------------------------------------------------------------------------------------------

    public virtual bool IsValid
    {
        get { return BRep != null; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether the BRep was read from the document's cache and not made since, so the shape has no history.
    /// </summary>
    internal bool IsLoadedFromCache
    {
        get { return _IsLoadedFromCache; }
    }

    //--------------------------------------------------------------------------------------------------

    protected TopoDS_Shape BRep
    {
        get { return _BRep; }
        set
        {
            _BRep = value;
            _TransformedBRep = BRep?.Moved(new TopLoc_Location(GetTransformation()));                
            RaisePropertyChanged();
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    bool _IsSkipped;
    bool _IsLoadedFromCache;
    bool _IsInvalidating;
    bool _IsMaking;
    Body _Body;
    string _Name;
    TopoDS_Shape _BRep;
    TopoDS_Shape _TransformedBRep;
    protected readonly NamedSubshapes NamedSubshapes = new();

    #endregion

    #region Initialization

    //--------------------------------------------------------------------------------------------------

    protected Shape()
    {
        _IsSkipped = false;
        _Name = GetType().Name;
    }

    //--------------------------------------------------------------------------------------------------

    public override void Remove()
    {
        _Body?.RaiseVisualChanged();
        Body = null;
        base.Remove();
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Make
 
    public TopoDS_Shape GetBRep()
    {
        if (_EnsureBRep())
        {
            return BRep;
        }

        return null;
    }

    //--------------------------------------------------------------------------------------------------

    public TopoDS_Shape GetTransformedBRep()
    {
        if (_EnsureBRep())
        {
            return _TransformedBRep;
        }

        return null;
    }

    //--------------------------------------------------------------------------------------------------

    bool _EnsureBRep()
    {
        try
        {
            if (!IsValid)
            {
                if (!Make(MakeFlags.None))
                {
                    return false;
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    public virtual bool EnsureHistory()
    {
        try
        {
            if (!IsValid || _IsLoadedFromCache)
            {
                if (HasErrors || !Make(MakeFlags.None))
                {
                    return false;
                }
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return false;
        }
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    public virtual Trsf GetTransformation()
    {
        return (Body != null) ? new Trsf(Body.Rotation, Body.Position.ToVec()) : Trsf.Identity;
    }

    //--------------------------------------------------------------------------------------------------

    public virtual Ax3 GetCoordinateSystem()
    {
        if (Body != null)
            return Body.GetCoordinateSystem();
        return new Ax3(Pnt.Origin, Dir.DX);
    }

    //--------------------------------------------------------------------------------------------------

    public virtual void Invalidate()
    {
        if (_IsInvalidating)
            return;
        _IsInvalidating = true;

        CoreContext.Current.MessageHandler.ClearEntityMessages(this);
        HasErrors = false;

        BRep = null;
        InvalidateDependents();

        if (IsVisible)
            Body?.RaiseVisualChanged();

        _IsInvalidating = false;
    }

    //--------------------------------------------------------------------------------------------------

    public virtual void InvalidateTransformation()
    {
        if (_TransformedBRep != null)
        {
            _TransformedBRep.Location(new TopLoc_Location(GetTransformation()).Multiplied(_BRep.Location()));
            RaiseShapeChanged();
            if(IsVisible)
                Body?.RaiseVisualChanged();
        }
        foreach (var dependent in GetDependents())
        {
            dependent.OnTransformInvalidated(_Body);
        }
    }

    //--------------------------------------------------------------------------------------------------

    public bool Make(MakeFlags flags)
    {
        CoreContext.Current.MessageHandler.ClearEntityMessages(this);

        if (_IsSkipped)
        {
            if (Skip())
                return true;
        }

        if (IsValid)
        {
            Invalidate();
            if (IsValid)
            {
                // This is the case when triggering invalidation leads to recursively remaking the shape
                return true;
            }
        }

        if (_IsMaking)
        {
            Messages.Error("Circular dependency detected. Please check your dependencies between different bodies.");
            return false;
        }
        _IsMaking = true;

        bool result = ProcessingScope.ExecuteWithGuards(this, "Making Shape", () =>
        {
            // Names of subshapes which do not exist anymore must not be found again
            ClearSubshapeLists();

            bool result = MakeInternal(flags);
            if (result)
            {
                _IsLoadedFromCache = false;
                RaiseShapeChanged();
            }
            else
            {
                Messages.Error("Shape making failed.");
            }

            return result;
        });

        _IsMaking = false;
        HasErrors = !result;

        return result;
    }

    //--------------------------------------------------------------------------------------------------

    protected virtual bool Skip()
    {
        // Skip not supported
        return false;
    }

    //--------------------------------------------------------------------------------------------------

    protected virtual bool MakeInternal(MakeFlags flags)
    {
        if (BRep != null)
        {
            return true;
        }
        return false;
    }

    //--------------------------------------------------------------------------------------------------
        
    public delegate void ShapeEventHandler(Shape shape);
    public static event ShapeEventHandler ShapeChanged;

    public void RaiseShapeChanged()
    {
        if (!IsDeserializing)
            ShapeChanged?.Invoke(this);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region IShapeOperand

    TopoDS_Shape IShapeOperand.GetBRep(Ax3 targetFrame)
    {
        // We're not transforming if we are referenced directly by another shape
        // since we have the same body
        return GetBRep();
    }

    //--------------------------------------------------------------------------------------------------

    public virtual bool BindToPlane(Ax3 targetFrame, Entity boundTo, Pln? plane)
    {
        return false;
    }

    //--------------------------------------------------------------------------------------------------

    SubshapeReference IShapeOperand.GetSubshapeReference(TopoDS_Shape ocSubshape, Ax3? sourceFrame)
    {
        return GetSubshapeReference(ocSubshape);
    }

    //--------------------------------------------------------------------------------------------------

    public virtual void GetReferencedBodies(List<Body> bodyList)
    {
        // Implementation is empty, because we have no operands.
        // This function is implemented in ModifierBase.
    }

    //--------------------------------------------------------------------------------------------------
        
    public virtual void GetLinkedBodies(List<Body> bodyList)
    {
        // Default implementation
        GetReferencedBodies(bodyList);
    }

    //--------------------------------------------------------------------------------------------------

    ShapeType IShapeOperand.GetShapeType()
    {
        return ShapeType;
    }

    //--------------------------------------------------------------------------------------------------
        
    Shape IShapeOperand.Collapse(Ax3 targetFrame)
    {
        var collapsedBRep = ((IShapeOperand)this).GetBRep(targetFrame);
        if (collapsedBRep == null)
            return null;

        return Solid.Create(collapsedBRep);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
            
    #region IShapeDependent

    void IShapeDependent.OnShapeInvalidated(IShapeOperand operand)
    {
        OnOperandShapeInvalidated(operand);
    }

    //--------------------------------------------------------------------------------------------------

    protected virtual void OnOperandShapeInvalidated(IShapeOperand operand)
    {
        Invalidate();
    }

    //--------------------------------------------------------------------------------------------------

    void IShapeDependent.OnTransformInvalidated(Body body)
    {
        OnOperandTransformInvalidated(body);
    }
        
    //--------------------------------------------------------------------------------------------------

    protected virtual void OnOperandTransformInvalidated(Body body)
    {
        if(body != _Body)
            Invalidate();
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Dependents

    readonly List<WeakReference<IShapeDependent>> _Dependents = new();

    //--------------------------------------------------------------------------------------------------

    public void AddDependent(IShapeDependent dependent)
    {
        _Dependents.Add(new(dependent));
    }

    //--------------------------------------------------------------------------------------------------

    public void RemoveDependent(IShapeDependent dependent)
    {
        var index = _Dependents.FindIndex(wr => wr.TryGetTarget(out var target) && ReferenceEquals(target, dependent));
        if (index >= 0)
        {
            _Dependents.RemoveAt(index);
        }
    }

    //--------------------------------------------------------------------------------------------------

    public void InvalidateDependents()
    {
        foreach (var dependent in GetDependents())
        {
            dependent.OnShapeInvalidated(this);
        }

        Body?.InvalidateDependents();
    }

    //--------------------------------------------------------------------------------------------------

    public IEnumerable<IShapeDependent> GetDependents()
    {
        foreach (var reference in _Dependents)
        {
            if (reference.TryGetTarget(out var dependent))
            {
                yield return dependent;
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Property and Undo handling

    protected override void RaisePropertyChanged([CallerMemberName] string propertyName = "")
    {
        base.RaisePropertyChanged(propertyName);
        if (!IsDeserializing)
        {
            CoreContext.Current?.Document?.MarkAsUnsaved();
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Subshapes

    protected virtual void ClearSubshapeLists()
    {
        NamedSubshapes.Clear();
    }

    //--------------------------------------------------------------------------------------------------

    public virtual SubshapeReference GetSubshapeReference(SubshapeType type, int index)
    {
        EnsureHistory();

        // Search in freshly built shape
        TopoDS_Shape subshape = null;
        switch (type)
        {
            case SubshapeType.Face:
                var faces = GetBRep()?.Faces();
                if (faces == null || index >= faces.Count)
                    return null;
                subshape = faces[index];
                break;

            case SubshapeType.Edge:
                var edges = GetBRep()?.Edges();
                if (edges == null || index >= edges.Count)
                    return null;
                subshape = edges[index];
                break;

            case SubshapeType.Vertex:
                var vertices = GetBRep()?.Vertices();
                if (vertices == null || index >= vertices.Count)
                    return null;
                subshape = vertices[index];
                break;
        }

        if (subshape == null)
        {
            return null;
        }

        return GetSubshapeReference(subshape) ?? new SubshapeReference(type, Guid, index);
    }

    //--------------------------------------------------------------------------------------------------

    public SubshapeReference GetSubshapeReference(TopoDS_Shape referenceShape, TopoDS_Shape subShape)
    {
        switch (subShape.ShapeType())
        {
            case TopAbs_ShapeEnum.FACE:
                var faceIndex = referenceShape.Faces().IndexOf(subShape.ToFace());
                if (faceIndex >= 0)
                    return GetSubshapeReference(SubshapeType.Face, faceIndex);
                break;

            case TopAbs_ShapeEnum.EDGE:
                var edgeIndex = referenceShape.Edges().IndexOf(subShape.ToEdge());
                if (edgeIndex >= 0)
                    return GetSubshapeReference(SubshapeType.Edge, edgeIndex);
                break;

            case TopAbs_ShapeEnum.VERTEX:
                var vertexIndex = referenceShape.Vertices().IndexOf(subShape.ToVertex());
                if (vertexIndex >= 0)
                    return GetSubshapeReference(SubshapeType.Vertex, vertexIndex);
                break;

            default:
                throw new NotImplementedException();
        }
        return null;
    }

    //--------------------------------------------------------------------------------------------------

    public virtual SubshapeReference GetSubshapeReference(TopoDS_Shape ocSubshape)
    {
        var reference = GetOwnSubshapeReference(ocSubshape);
        return IsOwnIndexReference(reference) ? GetVertexReferenceByEdges(ocSubshape) ?? reference : reference;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Returns true if the reference consists only of the index in this shape, which is not stable.
    /// </summary>
    protected bool IsOwnIndexReference(SubshapeReference reference)
    {
        return reference != null && reference.ShapeId.Equals(Guid) && reference.Name.IsNullOrEmpty();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Returns the reference by the name given by this shape, or by the index if there is no name.
    /// </summary>
    protected SubshapeReference GetOwnSubshapeReference(TopoDS_Shape ocSubshape)
    {
        EnsureHistory();

        var type = SubshapeTypeHelper.GetType(ocSubshape);

        // Is this a named subshape?
        var namedSubshape = NamedSubshapes.FindByShape(ocSubshape);
        if (namedSubshape is { Sources: null })
        {
            return new(type, Guid, namedSubshape.Name, namedSubshape.Index);
        }

        // Search in shape
        var ocShape = GetBRep();
        if (ocShape == null)
            return null;

        switch (type)
        {
            case SubshapeType.Edge:
                return __FindReferenceInList(ocShape.Edges());

            case SubshapeType.Face:
                return __FindReferenceInList(ocShape.Faces());

            case SubshapeType.Vertex:
                return __FindReferenceInList(ocShape.Vertices());

            default:
                throw new NotImplementedException();
        }

        //----

        SubshapeReference __FindReferenceInList(IList shapes)
        {
            TopoDS_Shape shape = null;
            var sameShapes = shapes.Cast<TopoDS_Shape>().Where(e => e.IsSame(ocSubshape)).ToArray();
            if (sameShapes.Length == 1)
            {
                shape = sameShapes[0];
            }
            else if (sameShapes.Length > 1)
            {
                // Found more than one candidate.
                // This can be the case when two subshapes are generated by using the same underlying TShape
                // The only way to differentiate is to check the (localSpace!) location, this can be done
                // using the hash code
                var referenceHash = ocSubshape.GetHashCode();
                shape = sameShapes.FirstOrDefault(e => e.GetHashCode() == referenceHash);
            }

            if (shape != null)
                return new SubshapeReference(type, Guid, shapes.IndexOf(shape));
            return null;
        }
    }

    //--------------------------------------------------------------------------------------------------

    public virtual List<TopoDS_Shape> FindSubshape(SubshapeReference reference, Ax3? targetFrame)
    {
        if (reference.Index < 0)
            return null;

        if (!Guid.Equals(reference.ShapeId))
            return null;

        EnsureHistory();

        if (IsVertexReferenceByEdges(reference))
        {
            return FindVertexByEdges(reference, targetFrame);
        }

        // Named subshape?
        if (!reference.Name.IsNullOrEmpty())
        {
            if (reference.Sources == null)
            {
                var namedSubshape = NamedSubshapes.FindByName(reference.Type, reference.Name, reference.Index);
                if (namedSubshape != null)
                {
                    var resultSubshape = GetResultSubshape(namedSubshape.Shape);
                    return resultSubshape != null ? [resultSubshape] : null;
                }
            }
            return null;
        }

        // Search in shape
        var ocShape = GetBRep();
        if (ocShape == null)
            return null;

        switch (reference.Type)
        {
            case SubshapeType.Edge:
                var edges = BRep.Edges(); // Get oriented one
                if (reference.Index < edges.Count)
                {
                    return [edges[reference.Index]];
                }
                break;

            case SubshapeType.Face:
                var faces = BRep.Faces();
                if (reference.Index < faces.Count)
                {
                    return [faces[reference.Index]];
                }
                break;

            case SubshapeType.Vertex:
                var vertices = BRep.Vertices();
                if (reference.Index < vertices.Count)
                {
                    return [vertices[reference.Index]];
                }
                break;
        }

        return null;
    }

    //--------------------------------------------------------------------------------------------------

    const string _VertexName = "Vertex";

    //--------------------------------------------------------------------------------------------------

    static Dictionary<TopoDS_Shape, HashSet<TopoDS_Shape>> _GetEdgesOfVertices(TopoDS_Shape shape)
    {
        var edgesOfVertices = new Dictionary<TopoDS_Shape, HashSet<TopoDS_Shape>>();
        foreach (var edge in shape.Edges())
        {
            foreach (var vertex in edge.Vertices())
            {
                if (!edgesOfVertices.TryGetValue(vertex, out var edges))
                {
                    edges = new();
                    edgesOfVertices.Add(vertex, edges);
                }
                edges.Add(edge);
            }
        }
        return edgesOfVertices;
    }

    //--------------------------------------------------------------------------------------------------

    static bool _IsVertexAtEnd(TopoDS_Shape edge, TopoDS_Shape vertex, bool last)
    {
        TopoDS_Vertex firstVertex = new(), lastVertex = new();
        TopExp.Vertices(edge.ToEdge(), firstVertex, lastVertex);
        return (last ? lastVertex : firstVertex).IsSame(vertex);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates a reference for a vertex with all edges connected to it as sources. If there are two vertices with the same edges,
    /// index 0 is the start and index 1 the end of the first edge, in the order of their references.
    /// </summary>
    /// <returns>Null if the subshape is not a vertex, or if one of the edges can only be referenced by its index.</returns>
    protected SubshapeReference GetVertexReferenceByEdges(TopoDS_Shape vertex)
    {
        var brep = GetBRep();
        if (brep == null || vertex.ShapeType() != TopAbs_ShapeEnum.VERTEX)
            return null;

        var edgesOfVertices = _GetEdgesOfVertices(brep);
        if (!edgesOfVertices.TryGetValue(vertex, out var edges))
            return null;

        var sources = edges.Select(edge => (Edge: edge, Reference: GetSubshapeReference(edge)))
                           .OrderBy(source => source.Reference?.ToString(), StringComparer.Ordinal)
                           .ToList();
        if (sources.Any(source => source.Reference == null || IsOwnIndexReference(source.Reference)))
            return null;

        int index = 0;
        if (edgesOfVertices.Values.Count(edges.SetEquals) > 1 && !_IsVertexAtEnd(sources[0].Edge, vertex, false))
        {
            index = 1;
        }

        return new(SubshapeType.Vertex, Guid, _VertexName, index, sources.Select(source => source.Reference).ToArray());
    }

    //--------------------------------------------------------------------------------------------------

    protected static bool IsVertexReferenceByEdges(SubshapeReference reference)
    {
        return reference is { Type: SubshapeType.Vertex, Name: _VertexName, Sources.Length: > 0 };
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Finds the vertex which connects the referenced edges. If some of these edges don't exist anymore, or if other edges
    /// have been connected to the vertex, it is still found as long as the remaining edges have exactly one vertex in common.
    /// </summary>
    protected List<TopoDS_Shape> FindVertexByEdges(SubshapeReference reference, Ax3? targetFrame)
    {
        var brep = GetBRep();
        if (brep == null)
            return null;

        // An edge can be split into multiple ones
        var sources = reference.Sources
                               .OrderBy(source => source.ToString(), StringComparer.Ordinal)
                               .Select(source => FindSubshape(source, targetFrame) ?? [])
                               .ToList();
        var foundSources = sources.Where(edges => edges.Count > 0).ToList();
        if (foundSources.Count == 0)
            return null;

        var candidates = _GetEdgesOfVertices(brep).Where(kvp => foundSources.All(edges => edges.Any(kvp.Value.Contains)))
                                                  .ToList();
        if (foundSources.Count == sources.Count)
        {
            var exactMatches = candidates.Where(kvp => kvp.Value.All(edge => foundSources.Any(edges => edges.Contains(edge))))
                                         .Select(kvp => kvp.Key)
                                         .ToList();
            if (exactMatches.Count > 1)
            {
                exactMatches = exactMatches.Where(vertex => sources[0].Any(edge => _IsVertexAtEnd(edge, vertex, reference.Index == 1)))
                                           .ToList();
            }
            if (exactMatches.Count == 1)
            {
                return [GetResultSubshape(exactMatches[0])];
            }
        }

        return foundSources.Count > 1 && candidates.Count == 1 ? [GetResultSubshape(candidates[0].Key)] : null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Returns the subshape as it is contained in the resulting shape. The algorithms report subshapes with an
    /// orientation which may differ from that. Returns null if the subshape isn't part of the result.
    /// </summary>
    protected TopoDS_Shape GetResultSubshape(TopoDS_Shape subshape)
    {
        if (BRep == null)
            return null;

        return subshape.ShapeType() switch
        {
            TopAbs_ShapeEnum.FACE => BRep.Faces().FirstSameOrDefault(subshape),
            TopAbs_ShapeEnum.EDGE => BRep.Edges().FirstSameOrDefault(subshape),
            TopAbs_ShapeEnum.VERTEX => BRep.Vertices().FirstSameOrDefault(subshape),
            _ => null
        };
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Serialization

    public override void OnBeginDeserializing(SerializationContext context)
    {
        Body = context.GetInstance<Body>();
        context.GetInstanceList<Shape>().Add(this);

        base.OnBeginDeserializing(context);
    }

    //--------------------------------------------------------------------------------------------------

    public virtual void SaveShapeCache(FileSystem fileSystem)
    {
        if (!IsValid)
            return;

        var bytes = Occt.Helper.BRepExchange.WriteBinary(BRep, false);
        if (bytes == null)
            return;

        fileSystem.Write($"ShapeCache\\{Guid}.brep", bytes);
    }

    //--------------------------------------------------------------------------------------------------

    public virtual void LoadShapeCache(FileSystem fileSystem)
    {
        try
        {
            var bytes = fileSystem.Read($"ShapeCache\\{Guid}.brep");
            if ((bytes == null) || (bytes.Length == 0))
                return;

            BRep = Occt.Helper.BRepExchange.ReadBinary(bytes);
            _IsLoadedFromCache = true;
        }
        catch (Exception)
        {
            BRep = null;
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

}