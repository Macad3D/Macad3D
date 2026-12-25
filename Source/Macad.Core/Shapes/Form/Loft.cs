using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Macad.Core.Geom;
using Macad.Core.Topology;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Occt;

namespace Macad.Core.Shapes;

[SerializeType]
public class Loft : ModifierBase
{
    #region Enums

    [SerializeType]
    public enum CappingMode
    {
        None,
        Flat
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeType]
    public enum Direction
    {
        Inwards,
        Outwards
    }

    //--------------------------------------------------------------------------------------------------
        
    [SerializeType]
    public enum CornerType
    {
        Round,
        Angular
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Properties

    public override ShapeType ShapeType
    {
        get { return IsSkipped ? GetOperand(0)?.GetShapeType() ?? ShapeType.Unknown : ShapeType.Solid; }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public CappingMode StartCapping
    {
        get { return _StartCapping; }
        set
        {
            if (_StartCapping != value)
            {
                SaveUndo();
                _StartCapping = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public CappingMode EndCapping
    {
        get { return _EndCapping; }
        set
        {
            if (_EndCapping != value)
            {
                SaveUndo();
                _EndCapping = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public double Thickness
    {
        get { return _Thickness; }
        set
        {
            if (_Thickness != value)
            {
                SaveUndo();
                _Thickness = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public Direction ThickenDirection
    {
        get { return _ThickenDirection; }
        set
        {
            if (_ThickenDirection != value)
            {
                SaveUndo();
                _ThickenDirection = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public CornerType ThickenCornerType
    {
        get { return _ThickenCornerType; }
        set
        {
            if (_ThickenCornerType != value)
            {
                SaveUndo();
                _ThickenCornerType = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    CappingMode _StartCapping;
    CappingMode _EndCapping;
    double _Thickness;
    Direction _ThickenDirection;
    CornerType _ThickenCornerType;

    #endregion

    #region Create

    public Loft()
    {
        _StartCapping = CappingMode.Flat;
        _EndCapping = CappingMode.Flat;
        _Thickness = 1;
        _ThickenDirection = Direction.Inwards;
        _ThickenCornerType = CornerType.Round;
    }

    //--------------------------------------------------------------------------------------------------

    public static Loft Create(Body targetBody, IEnumerable<IShapeOperand> sections)
    {
        Debug.Assert(targetBody != null);

        var loft = new Loft();
        targetBody.AddShape(loft);

        foreach (var operand in sections)
        {
            loft.AddOperand(operand);
        }

        return loft;
    }
        
    //--------------------------------------------------------------------------------------------------

    public static Loft Create(Body targetBody)
    {
        Debug.Assert(targetBody != null);

        var loft = new Loft();
        targetBody.AddShape(loft);

        return loft;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Make

    struct WireInfo
    {
        public TopoDS_Wire Wire;
        public Ax3 CoordinateSystem;
    }

    //--------------------------------------------------------------------------------------------------

    class MakeContext
    {
        public List<WireInfo> Wires;
        public bool AllWiresClosed;
        public TopoDS_Shape Result;

        public TopoDS_Face StartFace;
        public TopoDS_Face EndFace;

        public SubshapeNaming Naming;
    }

    //--------------------------------------------------------------------------------------------------

    protected override bool MakeInternal(MakeFlags flags)
    {
        ClearSubshapeLists();
        var context = new MakeContext
        {
            Naming = new SubshapeNaming(NamedSubshapes)
        };

        if (!_DoInitContext(context))
            return false;

        if (!_DoBuildWireList(context))
            return false;

        if (!_DoThruSections(context))
            return false;

        if (!_DoThicken(context))
            return false;

        BRep = context.Result;
        context.Naming.Apply();

        return base.MakeInternal(flags);
    }

    //--------------------------------------------------------------------------------------------------

    bool _DoInitContext(MakeContext context)
    {
        // We need a minimum of 2 source shapes
        if (Operands.Count < 2)
        {
            Messages.Error("This modifier needs at least two sketches defining the loft start and end sections.");
            return false;
        }

        if (Operands.Any(op => op.GetShapeType() != ShapeType.Sketch))
        {
            Messages.Error("This modifier does only take sketches defining the loft sections as operands.");
            return false;
        }

        return true;
    }

    //--------------------------------------------------------------------------------------------------
        
    bool _DoBuildWireList(MakeContext context)
    {
        context.Wires = new();
        context.AllWiresClosed = true;
        var edgeCount = 0;

        for (int opIndex = 0; opIndex < Operands.Count; opIndex++)
        {
            var sourceBrep = GetOperandBRep(opIndex);

            var wires = sourceBrep?.Wires();
            if (wires?.Count == 0)
                continue;

            if (wires.Count > 1)
            {
                Messages.Warning($"The loft can be build only through one wire per section, but the operand {opIndex} has more than one wire:");
            }

            var currentEdgeCount = wires[0].Edges().Count;
            if (edgeCount == 0)
            {
                edgeCount = currentEdgeCount;
            }

            // Reset location, burn it into geometry
            var shapeFix = new ShapeFix_Shape(wires[0]);
            shapeFix.Perform();
            shapeFix.FixWireTool().Perform();
            var wire = shapeFix.Shape().ToWire();
            History.Merge(wires[0], shapeFix.Context().History());

            if (!wire.Closed())
            {
                context.AllWiresClosed = false;
            }

            var wi = new WireInfo
            {
                Wire = wire,
                CoordinateSystem = wires[0].Location().ToAx3()
            };

            // Just append if we do not have at least 2 wires
            if (context.Wires.Count < 2)
            {
                context.Wires.Add(wi);
                continue;
            }

            // Insert at front, if the wire lies behind
            var ownLocation = wi.CoordinateSystem.Location;
            var refLocation = context.Wires[0].CoordinateSystem.Location;
            var dirRef = new Vec(refLocation, context.Wires[1].CoordinateSystem.Location);
            if (new Vec(refLocation, ownLocation).IsOpposite(dirRef, Maths.HalfPI))
            {
                // Is behind
                context.Wires.Insert(0, wi);
                continue;
            }

            // Sort in
            int insertAt = context.Wires.Count;
            for (int i = 0; i < context.Wires.Count-1; i++)
            {
                refLocation = context.Wires[i].CoordinateSystem.Location;
                var distToCur = new Vec(refLocation, ownLocation).SquareMagnitude();
                if (distToCur == 0)
                {
                    Messages.Warning("The sketches of two sections do have the same location. One of the section is skipped.");
                    continue;
                }

                // Sort by distance
                var nextDistance = new Vec(refLocation, context.Wires[i + 1].CoordinateSystem.Location).SquareMagnitude();
                if (distToCur < nextDistance)
                {
                    insertAt = i + 1;
                    break;
                }
            }
            context.Wires.Insert(insertAt, wi);
        }

        return true;
    }

    //--------------------------------------------------------------------------------------------------

    bool _DoThruSections(MakeContext context)
    {
        var maker = new BRepOffsetAPI_ThruSections(context.AllWiresClosed);
        maker.CheckCompatibility(true);
        foreach (var wireInfo in context.Wires)
        {
            maker.AddWire(wireInfo.Wire);
        }

        maker.Build();
        if (!maker.IsDone())
        {
            Messages.Error("Make thru sections failed.");
            return false;
        }

        context.Result = maker.Shape();
        context.StartFace = maker.FirstShape().ToFace();
        context.EndFace = maker.LastShape().ToFace();

        // Bookkeeping
        var sections = context.Wires.Select(wireInfo => wireInfo.Wire).ToList();
        History.Merge(sections, maker);
        _AddSectionEdgesToHistory(context.Result, sections[0]);
        _AddSectionEdgesToHistory(context.Result, sections[^1]);

        context.Naming.Add("Loft", 1, History, context.Result)
               .NameCaps(context.StartFace, context.EndFace, [.. sections[0].Edges(), .. sections[^1].Edges()])
               .IdentifyByAdjacentFaces(sections)
               .RemoveBijective();

        return true;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The edges of the first and last section can be replaced by new edges, which is not reported by the algorithm.
    /// Each face has one edge at each of these sections, which is the one lying on the source edge of the face.
    /// </summary>
    void _AddSectionEdgesToHistory(TopoDS_Shape result, TopoDS_Wire section)
    {
        var resultEdges = result.Edges();
        foreach (var sectionEdge in section.Edges())
        {
            if (resultEdges.ContainsSame(sectionEdge))
                continue;

            foreach (var face in History.GetModified(sectionEdge).Where(shape => shape.ShapeType() == TopAbs_ShapeEnum.FACE).ToList())
            {
                var edge = face.Edges()
                               .Where(candidate => !BRep_Tool.Degenerated(candidate))
                               .MinBy(candidate => __GetDistance(candidate, sectionEdge));
                History.AddOrUpdate(sectionEdge, edge);
            }
        }

        //--------------------------------------------------------------------------------------------------

        static double __GetDistance(TopoDS_Edge edge, TopoDS_Edge sectionEdge)
        {
            var center = new BRepBuilderAPI_MakeVertex(EdgeAlgo.GetCenter(edge)).Vertex();
            var extrema = new BRepExtrema_DistShapeShape(center, sectionEdge);
            return extrema.IsDone() ? extrema.Value() : double.MaxValue;
        }
    }

    //--------------------------------------------------------------------------------------------------

    bool _DoThicken(MakeContext context)
    {
        // Do we need to thicken?
        if (context.AllWiresClosed
            && _StartCapping != CappingMode.None
            && _EndCapping != CappingMode.None)
        {
            return true;
        }

        // Get tolerance
        var anaTolerance = new ShapeAnalysis_ShapeTolerance();
        var tolerance = 1.5 * anaTolerance.Tolerance(context.Result, 1, TopAbs_ShapeEnum.SHAPE); // Get max of all

        // The source faces and edges are still part of the result, so the thicken history is only used for naming.
        // Adding it to the shape history would redirect references from the source to the offset shapes.
        var source = context.Result;
        var thickenHistory = new BRepHistory();

        var joinType = _ThickenCornerType == CornerType.Round ? GeomAbs_JoinType.Arc : GeomAbs_JoinType.Intersection;

        if (context.AllWiresClosed)
        {
            // Thicken Solid and remove Caps
            var removeFaceList = new TopTools_ListOfShape();
            if (_StartCapping == CappingMode.None)
            {
                removeFaceList.Append(context.StartFace);
            }

            if (_EndCapping == CappingMode.None)
            {
                removeFaceList.Append(context.EndFace);
            }

            // Build thicken solid
            var makeThick = new BRepOffsetAPI_MakeThickSolid();
            var thicknessSign = ThickenDirection == Direction.Inwards ? -1 : 1;
            makeThick.MakeThickSolidByJoin(context.Result, removeFaceList, Thickness * thicknessSign, tolerance, 
                                           BRepOffset_Mode.Skin, true, false, joinType);

            if (!makeThick.IsDone())
            {
                Messages.Error($"Failed to thicken solid: {makeThick.MakeOffset().Error().ToString()}.", ConstructionMessages.Explain(makeThick.MakeOffset().Error()));
                return false;
            }

            context.Result = makeThick.Shape();
            thickenHistory.Merge(source, makeThick);
        }
        else
        {
            // Thicken shell
            var shell = context.Result.Shells()[0];
            if (shell == null)
            {
                Messages.Error("Generated shell is invalid.");
                return false;
            }

            var makeThick = new BRepOffset_MakeOffset();
            var thicknessSign = ThickenDirection == Direction.Inwards ? -1 : 1;
            makeThick.Initialize(shell, Thickness * thicknessSign, tolerance, 
                                 BRepOffset_Mode.Skin, true, false, joinType, true);
            makeThick.MakeOffsetShape();

            if (!makeThick.IsDone())
            {
                Messages.Error($"Failed converting shell to thick solid: {makeThick.Error().ToString()}.", ConstructionMessages.Explain(makeThick.Error()));
                return false;
            }

            context.Result = makeThick.Shape();
            thickenHistory.Merge(shell, makeThick);
            TopoUtils.UpdateSolidOrientation(context.Result);
        }

        context.Naming.Add("Thicken", 2, thickenHistory, context.Result)
               .MapIntersectionEdges(source)
               .Custom(stage => _NameWalls(stage, source))
               .IdentifyByAdjacentFaces([source]);

        return true;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Names the faces which connect the source shell with the offset shell by the boundary edge of the source shell.
    /// </summary>
    static void _NameWalls(SubshapeNamingStage stage, TopoDS_Shape source)
    {
        var sourceFaces = source.Faces();
        var boundaryEdges = source.Edges()
                                  .Where(edge => sourceFaces.Count(face => face.Edges().ContainsSame(edge)) == 1
                                                 && !sourceFaces.Any(face => BRep_Tool.IsClosed(edge, face)))
                                  .ToList();

        foreach (var face in stage.ResultShape.Faces())
        {
            if (stage.Names.ContainsKey(face) || sourceFaces.ContainsSame(face))
                continue;

            var edges = face.Edges();
            var sources = boundaryEdges.Where(edge => edges.ContainsSame(edge)).ToList();
            if (sources.Count > 0)
            {
                stage.SetName(face, "Wall", sources);
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}