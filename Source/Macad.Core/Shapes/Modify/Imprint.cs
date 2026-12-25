using Macad.Common;
using Macad.Common.Serialization;
using Macad.Core.Geom;
using Macad.Core.Topology;
using Macad.Occt;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Macad.Core.Shapes;

[SerializeType]
public sealed class Imprint : ModifierBase
{
    #region Enums

    public enum ImprintMode
    {
        Default,
        Raise,
        Lower,
        Cutout
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Properties

    [SerializeMember]
    public ImprintMode Mode
    {
        get { return _Mode; }
        set
        {
            if (_Mode != value)
            {
                SaveUndo();
                _Mode = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public double Depth
    {
        get { return _Depth; }
        set
        {
            if ((value >= 0) && (_Depth != value))
            {
                SaveUndo();
                _Depth = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public double DraftAngle
    {
        get { return _DraftAngle; }
        set
        {
            if ((value > -90) && (value < 90) && (_DraftAngle != value))
            {
                SaveUndo();
                _DraftAngle = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public SubshapeReference Face
    {
        get { return _Face; }
        set
        {
            if (!Equals(_Face, value))
            {
                SaveUndo();
                _Face = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------
        
    [SerializeMember]
    public Ax1? ExtrusionAxis { get; private set; }

    //--------------------------------------------------------------------------------------------------

    public Sketch Sketch
    {
        get { return GetOperand(1) as Sketch; }
    }

    //--------------------------------------------------------------------------------------------------

    public override ShapeType ShapeType
    {
        get { return ShapeType.Solid; }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
        
    #region Members

    ImprintMode _Mode;
    double _Depth;
    double _DraftAngle;
    SubshapeReference _Face;

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Create

    public Imprint()
    {
        _Mode = ImprintMode.Raise;
        _Depth = 1.0;
        _DraftAngle = 0.0;
    }

    //--------------------------------------------------------------------------------------------------

    public static Imprint Create(Body body, SubshapeReference faceRef, Shape sketch)
    {
        Debug.Assert(body != null);
        var modifierShape = new Imprint(){
            _Face = faceRef
        };
        body.AddShape(modifierShape);
        modifierShape.AddOperand(sketch);

        return modifierShape;
    }

    //--------------------------------------------------------------------------------------------------

    public static Imprint Create(Body body, SubshapeReference faceRef)
    {
        var face = body?.Shape.FindSubshape(faceRef, null)?.FirstOrDefault()?.ToFace();
        if (face == null)
            return null;

        if (!FaceAlgo.GetCenteredPlaneFromFace(face, out var plane))
        {
            return null;
        }
        return Create(body, faceRef, new Sketch() {Body = body});
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Make

    protected override bool MakeInternal(MakeFlags flags)
    {
        ClearSubshapeLists();
        ExtrusionAxis = null;

        // Currently we work with 2 source shape only
        if (Operands.Count != 2 || _Face == null)
            return false;

        // Get Target
        var targetShape = GetOperandBRep(0);
        if (targetShape == null)
            return false;

        var faceShape = GetOperandFace(0, _Face);
        if (faceShape == null)
            return false;

        if (!FaceAlgo.GetCenteredPlaneFromFace(faceShape, out var facePlane))
        {
            Messages.Error("Target face is not planar.");
            return false;
        }

        var baseFacesShape = GetOperand2DFaces(1, facePlane, ForeignOperand2DPlacement.ProjectOntoPlane);
        if (baseFacesShape == null)
        {
            Messages.Error("Cannot create faces from 2D operand.");
            return false;
        }

        var baseFaces = baseFacesShape.Faces();

        // Check if we have inner wires (holes), the algo will not work with them when using BRepFeat_MakeDPrism
        bool useDraft = DraftAngle != 0;
        if (useDraft)
        {
            foreach (var face in baseFaces)
            {
                if (face.Wires().Count > 1)
                {
                    Messages.Warning("Imprinting a face with holes and draft angle isn't supported. Remove holes and imprint them in a second imprint.");
                    useDraft = false;
                    break;
                }
            }
        }

        ExtrusionAxis = facePlane.Axis;

        // If extrusion vector has zero length, or the shape is empty, just copy the source shape
        if (Depth == 0 || !baseFaces.Any())
        {
            return Skip();
        }

        // Do it!
        if (useDraft)
        {
            // DraftPrism needs to change the sign of depth and draft angle
            var sign = _Mode == ImprintMode.Raise ? 1 : -1;

            // Make with draft 
            var sourceShape = targetShape;
            HashSet<TopoDS_Shape> originals = [.. History.GetOriginals(), 
                                               .. sourceShape.Faces(), .. sourceShape.Edges(), .. sourceShape.Vertices(),
                                               .. baseFacesShape.Faces(), .. baseFacesShape.Edges(), .. baseFacesShape.Vertices()];
            List<TopoDS_Shape> firstFaces = new();
            List<TopoDS_Shape> lastFaces = new();
            foreach (var singleBaseFace in baseFaces)
            {
                BRepFeat_MakeDPrism makePrism = new();
                makePrism.Init(targetShape, singleBaseFace, faceShape, _DraftAngle.ToRad()*sign, _Mode == ImprintMode.Raise ? 1 : 0, false);
                if (_Mode == ImprintMode.Cutout)
                {
                    makePrism.PerformThruAll();
                }
                else
                {
                    makePrism.Perform(Depth * sign);
                }

                if (!makePrism.IsDone())
                {
                    Messages.Warning($"Operation failed with status {ConstructionMessages.Explain(makePrism.CurrentStatusError())}");
                }

                History.Merge(singleBaseFace, makePrism);
                History.Merge(targetShape, makePrism);
                firstFaces.AddRange(makePrism.FirstShape().ToList().Where(shape => shape.ShapeType() == TopAbs_ShapeEnum.FACE));
                lastFaces.AddRange(makePrism.LastShape().ToList().Where(shape => shape.ShapeType() == TopAbs_ShapeEnum.FACE));

                targetShape = makePrism.Shape();
            }

            // The faces may have been modified by the prisms made after them
            firstFaces = firstFaces.SelectMany(__GetFinalFaces).Distinct().ToList();
            lastFaces = lastFaces.SelectMany(__GetFinalFaces).Distinct().ToList();
            // Subshapes created by one prism are not the origin of those created by the next one
            History.RestrictOriginals(originals);

            var profileEdges = baseFacesShape.Edges();
            var naming = new SubshapeNaming(NamedSubshapes);
            naming.Add("Form", 1, History, targetShape)
                  .NameCaps(firstFaces, lastFaces, profileEdges)
                  .Custom(stage => _AddSourcesToDraftedCaps(stage, firstFaces.Concat(lastFaces), profileEdges))
                  .IdentifyByAdjacentFaces([sourceShape], preferredEdges: profileEdges)
                  .RemoveBijective();
            naming.Apply();

            BRep = targetShape;
        }
        else
        {
            // Generate direction
            var direction = _Mode == ImprintMode.Raise ? facePlane.Axis.Direction : facePlane.Axis.Direction.Reversed();

            // Make w/o draft
            BRepFeat_MakePrism makePrism = new();
            makePrism.Init(targetShape, baseFacesShape, faceShape, direction, _Mode == ImprintMode.Raise ? 1 : 0, false);
            if (_Mode == ImprintMode.Cutout)
            {
                makePrism.PerformThruAll();
            }
            else
            {
                makePrism.Perform(Depth);
            }

            if (!makePrism.IsDone())
            {
                Messages.Warning($"Operation failed with status {ConstructionMessages.Explain(makePrism.CurrentStatusError())}");
            }

            History.Merge(baseFacesShape, makePrism);
            History.Merge(faceShape, makePrism);
            History.Merge(targetShape, makePrism);
            var profileEdges = baseFacesShape.Edges();
            var naming = new SubshapeNaming(NamedSubshapes);
            naming.Add("Form", 1, History, makePrism.Shape())
                  .NameCaps(makePrism.FirstShape(), makePrism.LastShape(), profileEdges)
                  .IdentifyByAdjacentFaces([targetShape], preferredEdges: profileEdges)
                  .RemoveBijective();
            naming.Apply();

            BRep = makePrism.Shape();
        }

        return base.MakeInternal(flags);

        //--------------------------------------------------------------------------------------------------

        IEnumerable<TopoDS_Shape> __GetFinalFaces(TopoDS_Shape face)
        {
            var modified = History.GetModifiedOfSameType(face);
            return modified.Count > 0 ? modified : [face];
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// With a draft angle, the edges of the start and end faces do not share their geometry with the profile edges. The faces
    /// are identified by the profile edges whose swept faces are connected to them.
    /// </summary>
    static void _AddSourcesToDraftedCaps(SubshapeNamingStage stage, IEnumerable<TopoDS_Shape> capFaces, List<TopoDS_Edge> profileEdges)
    {
        var sweptEdges = profileEdges.Select(profileEdge => (ProfileEdge: profileEdge,
                                                             Edges: stage.History.GetModified(profileEdge)
                                                                         .Where(shape => shape.ShapeType() == TopAbs_ShapeEnum.FACE)
                                                                         .SelectMany(face => face.Edges())
                                                                         .ToHashSet()))
                                     .ToList();

        foreach (var face in capFaces)
        {
            if (!stage.Names.TryGetValue(face, out var faceName) || faceName.Sources.Count > 0)
                continue;

            var edges = face.Edges();
            faceName.Sources.UnionWith(sweptEdges.Where(swept => edges.Any(swept.Edges.Contains))
                                                 .Select(swept => swept.ProfileEdge));
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Helper
        
    public bool GetFinalExtrusionAxis(out Ax1 axis)
    {
        if (ExtrusionAxis == null)
        {
            EnsureHistory();
            if (ExtrusionAxis == null)
            {
                axis = Ax1.OZ;
                return false;
            }
        }

        axis = ExtrusionAxis.Value;
        axis.Translate(axis.Direction.ToVec(Mode != ImprintMode.Raise ? -Depth : Depth));
        return true;
    }

    //--------------------------------------------------------------------------------------------------


    #endregion
}