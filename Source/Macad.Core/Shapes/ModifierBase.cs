using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Macad.Common;
using Macad.Core.Geom;
using Macad.Core.Topology;
using Macad.Common.Serialization;
using Macad.Occt;

namespace Macad.Core.Shapes;

[SerializeType]
public abstract class ModifierBase : Shape
{
    #region Properties
        
    [SerializeMember(SortKey = 900)]
    public List<IShapeOperand> Operands { get; }

    //--------------------------------------------------------------------------------------------------

    public override IShapeOperand Predecessor
    {
        get { return Operands.FirstOrDefault();}
        set
        {
            if (Operands.Count > 0)
                ReplaceOperand(0, value);
            else
                AddOperand(value);
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Initialization

    protected ModifierBase()
    {
        // Init with placeholder for predecessor shape
        Operands = new List<IShapeOperand>() { null };
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Topology

    public override void Remove()
    {
        Operands.ForEach(operand =>
        {
            if (operand != null)
            {
                operand.RemoveDependent(this);
                operand.Remove();
            }
        });
        Operands.Clear();
        base.Remove();
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Operands

    public bool AddOperand(IShapeOperand operandShape)
    {
        if(operandShape is Shape { Body: not null } shape 
           && shape.Body != Body)
        {
            // Wrap to ensure transformation between different local spaces
            Body foreignBody = shape.Body;
            Shape foreignShape = foreignBody.Shape != shape ? shape : null;
            operandShape = new BodyShapeOperand(foreignBody, foreignShape);
        }
        Operands.Add(operandShape);
        operandShape.AddDependent(this);

        RaisePropertyChanged("ChildCount");
        Body?.RaiseShapeTopologyChanged();
        Invalidate();

        return true;
    }

    //--------------------------------------------------------------------------------------------------

    public virtual bool ReplaceOperand(int operandIndex, IShapeOperand operandShape)
    {
        Debug.Assert(operandIndex < Operands.Count);
        Debug.Assert(operandShape != null);

        if (!CanReplaceOperand(operandIndex))
            return false;

        var oldOp = Operands[operandIndex];
        oldOp?.RemoveDependent(this);

        Operands[operandIndex] = operandShape;
        operandShape.AddDependent(this);

        RaisePropertyChanged("ChildCount");
        Body?.RaiseShapeTopologyChanged();
        Invalidate();
        return true;
    }
        
    //--------------------------------------------------------------------------------------------------

    public bool ReplaceOperand(IShapeOperand oldOperand, IShapeOperand newOperand)
    {
        var operandIndex = Operands.IndexOf(oldOperand);
        return ReplaceOperand(operandIndex, newOperand);
    }

    //--------------------------------------------------------------------------------------------------

    public virtual bool CanReplaceOperand(int operandIndex)
    {
        Debug.Assert(operandIndex < Operands.Count);
        return true;
    }
        
    //--------------------------------------------------------------------------------------------------

    public bool CanReplaceOperand(IShapeOperand oldOperand)
    {
        var operandIndex = Operands.IndexOf(oldOperand);
        return CanReplaceOperand(operandIndex);
    }

    //--------------------------------------------------------------------------------------------------

    public void RemoveOperand(int operandIndex)
    {
        var oldOp = Operands[operandIndex];
        oldOp?.RemoveDependent(this);

        Operands.RemoveAt(operandIndex);

        RaisePropertyChanged("ChildCount");
        Body?.RaiseShapeTopologyChanged();
        Invalidate();
    }

    //--------------------------------------------------------------------------------------------------

    protected IShapeOperand GetOperand(int operandIndex)
    {
        if ((operandIndex < 0) || (operandIndex >= Operands.Count))
        {
            Messages.Error("Not enough operands for this modifier.");
            return null;
        }
        return Operands[operandIndex];
    }

    //--------------------------------------------------------------------------------------------------

    protected TopoDS_Shape GetOperandBRep(int operandIndex)
    {
        if ((operandIndex < 0) || (operandIndex >= Operands.Count))
        {
            Messages.Error("Not enough operands for this modifier.");
            return null;
        }

        return Operands[operandIndex].GetBRep(GetCoordinateSystem());
    }

    //--------------------------------------------------------------------------------------------------

    protected enum ForeignOperand2DPlacement
    {
        // The 2D shape of another body is placed onto the plane by its local coordinates, like an embedded one.
        // Its body placement is ignored. E.g. a pipe profile, whose origin is placed at the path start.
        PlaceByLocalCoordinates,
        // The 2D shape of another body keeps its world placement and is projected along the plane normal onto
        // the plane. It must be parallel to the plane. E.g. a sketch to imprint on a face.
        ProjectOntoPlane
    }

    //--------------------------------------------------------------------------------------------------

    protected TopoDS_Shape GetOperand2DFaces(int operandIndex, Pln? boundToPlane,
                                             ForeignOperand2DPlacement foreignPlacement = ForeignOperand2DPlacement.PlaceByLocalCoordinates)
    {
        var operand = GetOperand(operandIndex);
        if (operand == null)
        {
            return null;
        }

        // A 2D shape of another body is never bound to the plane, this would move that body. Its faces are
        // built from its local BRep, then placed onto the plane.
        Trsf? foreignToLocal = null;
        TopoDS_Shape sourceBrep;
        if (boundToPlane.HasValue && operand is BodyShapeOperand bodyOperand)
        {
            if (foreignPlacement == ForeignOperand2DPlacement.ProjectOntoPlane && bodyOperand.Body != null)
            {
                // Transformed once from its body system into ours, then projected
                foreignToLocal = new Trsf(bodyOperand.Body.GetCoordinateSystem(), GetCoordinateSystem());
            }
            sourceBrep = bodyOperand.Shape?.GetBRep();
        }
        else
        {
            if (boundToPlane.HasValue)
            {
                operand.BindToPlane(GetCoordinateSystem(), this, boundToPlane);
            }
            sourceBrep = GetOperandBRep(operandIndex);
        }
        if (sourceBrep == null)
        {
            return null;
        }

        // Check if we already have faces
        var exp = new TopExp_Explorer(sourceBrep, TopAbs_ShapeEnum.FACE, TopAbs_ShapeEnum.SHAPE);
        if (exp.More())
        {
            return sourceBrep;
        }

        // Check if we have any wire at all
        exp = new TopExp_Explorer(sourceBrep, TopAbs_ShapeEnum.WIRE, TopAbs_ShapeEnum.SHAPE);
        if (!exp.More())
        {
            TopoDS_Shape shape = new();
            return shape;
        }

        if (!Topo2dUtils.GetPlaneOfEdges(sourceBrep, out var geomPlane))
        {
            return null;
        }
        var baseFacesShape = TopoUtils.CreateFacesFromWires(sourceBrep, geomPlane.Pln(), out var history);
        if (baseFacesShape != null && baseFacesShape.Faces().Any())
        {
            History.Merge(history);

            if (boundToPlane != null)
            {
                Trsf trsf;
                if (foreignToLocal.HasValue)
                {
                    var targetPlane = boundToPlane.Value;
                    var sketchPlane = geomPlane.Pln().Transformed(foreignToLocal.Value);
                    if (!sketchPlane.Axis.Direction.IsParallel(targetPlane.Axis.Direction, 1e-6))
                    {
                        Messages.Error("The sketch must be parallel to the target plane.");
                        return null;
                    }
                    var normal = targetPlane.Axis.Direction.ToVec();
                    var distance = new Vec(sketchPlane.Location, targetPlane.Location).Dot(normal);
                    trsf = new Trsf(normal.Multiplied(distance)).Multiplied(foreignToLocal.Value);
                }
                else
                {
                    trsf = new Trsf(boundToPlane.Value.Rotation(), boundToPlane.Value.Location.ToVec());
                }
                BRepBuilderAPI_Transform transformer = new(baseFacesShape, trsf, true);
                History.Merge(baseFacesShape, transformer);
                baseFacesShape = transformer.Shape();
            }
        }

        return baseFacesShape;
    }

    //--------------------------------------------------------------------------------------------------

    protected TopoDS_Face GetOperandFace(int operandIndex, SubshapeReference faceRef)
    {
        var operand = GetOperand(operandIndex);
        if (operand == null)
            return null;

        // Find target face
        var faces = operand.FindSubshape(faceRef, GetCoordinateSystem());
        if (faces == null || faces.Count == 0 || faces.Any(face => face.ShapeType() != TopAbs_ShapeEnum.FACE))
        {
            Messages.Error("The face index is invalid and must be re-selected.");
            return null;
        }

        return faces[0].ToFace();
    }

    //--------------------------------------------------------------------------------------------------

    protected TopoDS_Edge GetOperandEdge(int operandIndex, SubshapeReference edgeRef, TopoDS_Face forFace = null)
    {
        var operand = GetOperand(operandIndex);
        if (operand == null)
            return null;

        // Find target edge
        var edges = operand.FindSubshape(edgeRef, GetCoordinateSystem());
        if (edges == null || edges.Count == 0 || edges.Any(edge => edge.ShapeType() != TopAbs_ShapeEnum.EDGE))
        {
            Messages.Error("The edge index is invalid and must be re-selected.");
            return null;
        }

        if (forFace == null)
        {
            return edges[0].ToEdge();
        }

        // Find the proper oriented for the given face
        return forFace.Edges().Find(e => e.IsSame(edges[0]));
    }
        
    //--------------------------------------------------------------------------------------------------

    protected TopoDS_Vertex GetOperandVertex(int operandIndex, SubshapeReference vertexRef)
    {
        var operand = GetOperand(operandIndex);
        if (operand == null)
            return null;

        // Find target vertex
        var vertices = operand.FindSubshape(vertexRef, GetCoordinateSystem());
        if (vertices == null || vertices.Count == 0 || vertices.Any(vertex => vertex.ShapeType() != TopAbs_ShapeEnum.VERTEX))
        {
            Messages.Error("The vertex index is invalid and must be re-selected.");
            return null;
        }

        return vertices[0].ToVertex();
    }

    //--------------------------------------------------------------------------------------------------

    public override void GetReferencedBodies(List<Body> bodyList)
    {
        foreach (var op in Operands)
        {
            op?.GetReferencedBodies(bodyList);
        }
    }

    #endregion

    #region Serialization

    //--------------------------------------------------------------------------------------------------

    public override void OnDeserialized(SerializationContext context)
    {
        foreach (var operand in Operands)
        {
            operand?.AddDependent(this);
        }
        base.OnDeserialized(context);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Make

    protected override bool Skip()
    {
        ClearSubshapeLists();

        if (Operands.Any())
        {
            var baseBRep = GetOperandBRep(0);
            if (baseBRep != null)
            {
                // Transform to local space if needed
                BRep = baseBRep;
                HasErrors = false;
                return base.MakeInternal(MakeFlags.None);
            }
            HasErrors = true;
            return true;
        }
        return base.Skip();
    }

    //--------------------------------------------------------------------------------------------------

    public override void InvalidateTransformation()
    {
        bool mustInvalidate = false;
        base.InvalidateTransformation();
        foreach (var operand in Operands)
        {
            if (operand is Shape shape)
                shape.InvalidateTransformation();
            else
                mustInvalidate = true;
        }

        if (mustInvalidate)
            Invalidate();
    }
        
    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Subshapes

    protected readonly BRepHistory History = new();

    //--------------------------------------------------------------------------------------------------

    // The shapes visited by the running EnsureHistory. Shapes can share operands, and the bodies of a joint refer to each other.
    [ThreadStatic]
    static HashSet<ModifierBase> _EnsuredShapes;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The operands come first: an operand loaded from the cache is made again as soon as one of its subshapes is
    /// looked up. This would invalidate this shape, and its history and names, while they are being used.
    /// </summary>
    public override bool EnsureHistory()
    {
        bool isOutermost = _EnsuredShapes == null;
        _EnsuredShapes ??= new();
        try
        {
            if (_EnsuredShapes.Add(this))
            {
                foreach (var operand in Operands)
                {
                    var shape = operand as Shape ?? (operand as BodyShapeOperand)?.Shape;
                    shape?.EnsureHistory();
                }
            }
            return base.EnsureHistory();
        }
        finally
        {
            if (isOutermost)
            {
                _EnsuredShapes = null;
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    protected override void ClearSubshapeLists()
    {
        History.Clear();
        base.ClearSubshapeLists();
    }

    //--------------------------------------------------------------------------------------------------

    public override SubshapeReference GetSubshapeReference(TopoDS_Shape ocSubshape)
    {
        var namedRef = _FindNamedSubshape(ocSubshape);
        if (namedRef != null)
            return namedRef;

        // Get from base and take it if it is a named subshape
        var original = ocSubshape;
        var baseRef = GetOwnSubshapeReference(original);
        if (baseRef != null && !IsOwnIndexReference(baseRef))
            return baseRef;

        // Do we have modified this shape?
        // Only redirect if there is exactly one original and the original was not split.
        var originals = History.GetOriginals(ocSubshape).ToList();
        if (originals.Count == 1)
        {
            var shapeType = ocSubshape.ShapeType();
            var sameTypeModCount = History.GetModifiedOfSameType(originals[0])?.Count(shape => shape.ShapeType() == shapeType) ?? 0;
            if (sameTypeModCount == 1)
            {
                ocSubshape = originals[0];
            }
        }

        // Crawl operands
        foreach (var operand in Operands)
        {
            var res = operand.GetSubshapeReference(ocSubshape, GetCoordinateSystem());
            if (res != null)
                return res;
        }

        return GetVertexReferenceByEdges(original) ?? baseRef;
    }

    //--------------------------------------------------------------------------------------------------

    readonly HashSet<TopoDS_Shape> _visitedSourceShapes = new();

    SubshapeReference _FindNamedSubshape(TopoDS_Shape ocSubshape)
    {
        SubshapeReference result = null;
        bool setWasEmpty = _visitedSourceShapes.Count == 0;

        // Try to find named subshape
        var namedSubshape = NamedSubshapes.FindByShape(ocSubshape);
        if (namedSubshape is not { Sources: not null })
        {
            // Do we have modified this shape?
            var originals = History.GetOriginals(ocSubshape).ToList();
            if (originals.Count == 1)
            {
                return _FindNamedSubshape(originals[0]);
            }

            return null;
        }

        // Check sources of found reference
        SubshapeReference[] sources =
        [
            .. namedSubshape.Sources.Select(shape =>
                            {
                                if (shape.IsSame(ocSubshape))
                                    return null;

                                if (!_visitedSourceShapes.Add(shape))
                                {
                                    Messages.Trace("Circular reference detected while searching for subshape names.", null, this);
                                    return null; // Circular reference detected
                                }

                                try
                                {
                                    return GetSubshapeReference(shape);
                                }
                                finally
                                {
                                    _visitedSourceShapes.Remove(shape);
                                }
                            })
                            .WhereNotNull()
        ];

        if (sources.Length == namedSubshape.Sources.Length)
        {
            var type = SubshapeTypeHelper.GetType(ocSubshape);
            result = new(type, Guid, namedSubshape.Name, namedSubshape.Index, sources);
        }

        if (setWasEmpty)
        {
            _visitedSourceShapes.Clear();
        }
        return result;
    }

    //--------------------------------------------------------------------------------------------------

    public override List<TopoDS_Shape> FindSubshape(SubshapeReference reference, Ax3? targetFrame)
    {
        if (reference.Index < 0)
            return null;

        if (Guid.Equals(reference.ShapeId))
        {
            EnsureHistory();

            if (IsVertexReferenceByEdges(reference))
            {
                return FindVertexByEdges(reference, targetFrame);
            }

            // Named subshape?
            if (!reference.Name.IsNullOrEmpty() && reference.Sources != null)
            {
                return _GetResultSubshapes(_FindNamedShape(reference, targetFrame));
            }

            return base.FindSubshape(reference, targetFrame);
        }
        
        foreach (var operand in Operands)
        {
            var subshapes = operand?.FindSubshape(reference, GetCoordinateSystem());
            if (subshapes == null)
                continue;

            EnsureHistory();
            if (!IsValid)
                return null;
                
            // Do we have modified this shape?
            List<TopoDS_Shape> mods = new();
            foreach (var subshape in subshapes)
            {
                var subMods = History.GetModifiedOfSameType(subshape);
                if (subMods.Count > 0)
                {
                    mods.AddRange(subMods);
                }
                else
                {
                    mods.Add(subshape);
                }
            }
            subshapes = mods;

            // Unmodified, find in current shape
            var currents = new List<TopoDS_Shape>();
            switch (reference.Type)
            {
                case SubshapeType.Vertex:
                    var vertices = BRep.Vertices();
                    foreach (var shape in subshapes)
                    {
                        int sameIndex = vertices.IndexOf(shape.ToVertex());
                        if(sameIndex >= 0)
                            currents.Add(vertices[sameIndex]);
                    }
                    break;

                case SubshapeType.Edge:
                    var edges = BRep.Edges();
                    foreach (var shape in subshapes)
                    {
                        int sameIndex = edges.IndexOf(shape.ToEdge());
                        if(sameIndex >= 0)
                            currents.Add(edges[sameIndex]);
                    }
                    break;

                case SubshapeType.Face:
                    var faces = BRep.Faces();
                    foreach (var shape in subshapes)
                    {
                        int sameIndex = faces.IndexOf(shape.ToFace());
                        if (sameIndex >= 0)
                            currents.Add(faces[sameIndex]);
                    }
                    break;
            }

            if (currents.Count > 0)
            {
                return currents;
            }

            // Not all algorithms report the modified vertices, but the edges connected to it may be known
            return IsVertexReferenceByEdges(reference) ? FindVertexByEdges(reference, targetFrame) : null;
        }
        return null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Finds the shape with the name and sources of the given reference. This can also be an intermediate shape, which
    /// has been modified again and is not part of the result.
    /// </summary>
    TopoDS_Shape _FindNamedShape(SubshapeReference reference, Ax3? targetFrame)
    {
        var sources = reference.Sources.Select(sourceRef => _FindSourceShapes(sourceRef, targetFrame) ?? []).ToList();
        var shapes = sources.SelectMany(list => list).ToList();
        if (shapes.Count == 0)
            return null;

        var namedSubshape = NamedSubshapes.FindByName(reference.Type, reference.Name, reference.Index, shapes);
        if (namedSubshape != null)
            return namedSubshape.Shape;

        // The operand shapes may have been replaced while preparing the operation, map them through the history
        shapes = shapes.SelectMany(shape =>
        {
            var mods = History.GetModifiedOfSameType(shape);
            return mods.Count > 0 ? mods : [shape];
        }).ToList();
        namedSubshape = NamedSubshapes.FindByName(reference.Type, reference.Name, reference.Index, shapes);
        if (namedSubshape != null)
            return namedSubshape.Shape;

        // The name may have been given to a state in between, before the source was modified again
        var states = sources.Select(list => list.SelectMany(History.GetAllStates).ToHashSet()).ToList();
        var candidates = NamedSubshapes.FindBySourceSets(reference.Type, reference.Name, reference.Index, states);
        return candidates.Count == 1 
                   ? candidates[0].Shape 
                   : candidates.Find(candidate => reference.Equals(GetSubshapeReference(candidate.Shape)))?.Shape;
    }

    //--------------------------------------------------------------------------------------------------

    List<TopoDS_Shape> _FindSourceShapes(SubshapeReference sourceRef, Ax3? targetFrame)
    {
        if (!Guid.Equals(sourceRef.ShapeId))
        {
            // One operand that has the source shape is enough, as the source shape is unique
            return Operands.Select(operand => operand?.FindSubshape(sourceRef, GetCoordinateSystem()))
                           .WhereNotNull()
                           .FirstOrDefault();
        }

        if (sourceRef.Name.IsNullOrEmpty() || IsVertexReferenceByEdges(sourceRef))
        {
            return FindSubshape(sourceRef, targetFrame);
        }

        var shape = sourceRef.Sources != null 
                        ? _FindNamedShape(sourceRef, targetFrame) 
                        : NamedSubshapes.FindByName(sourceRef.Type, sourceRef.Name, sourceRef.Index)?.Shape;
        return shape != null ? [shape] : null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Returns the subshapes of the result for a shape which has been named. If it was modified again after that, 
    /// these are its modifications, in the same way as for subshapes of the operands.
    /// </summary>
    List<TopoDS_Shape> _GetResultSubshapes(TopoDS_Shape shape)
    {
        if (shape == null)
            return null;

        var resultSubshape = GetResultSubshape(shape);
        if (resultSubshape != null)
            return [resultSubshape];

        var modified = History.GetModifiedOfSameType(shape).Select(GetResultSubshape).WhereNotNull().ToList();
        return modified.Count > 0 ? modified : null;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Forwardings

    public override bool BindToPlane(Ax3 targetFrame, Entity boundTo, Pln? plane)
    {
        if (Operands[0] == null)
            return false;

        return Operands[0].BindToPlane(targetFrame, boundTo, plane);
    }

    //--------------------------------------------------------------------------------------------------

    public override Ax3 GetCoordinateSystem()
    {
        var opShape = Operands.FirstOrDefault() as Shape;
        return opShape?.GetCoordinateSystem() ?? base.GetCoordinateSystem();
    }

    //--------------------------------------------------------------------------------------------------

    public override Trsf GetTransformation()
    {
        var opShape = Operands.FirstOrDefault() as Shape;
        return opShape?.GetTransformation() ?? base.GetTransformation();
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}