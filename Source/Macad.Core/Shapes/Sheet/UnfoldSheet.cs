using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Macad.Core.Geom;
using Macad.Core.Topology;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Occt;

namespace Macad.Core.Shapes;

public sealed class UnfoldSheet : ModifierBase
{
    #region Properties

    [SerializeMember]
    public SubshapeReference StartFace
    {
        get { return _StartFace; }
        set
        {
            if (!Equals(_StartFace, value))
            {
                SaveUndo();
                _StartFace = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    public override ShapeType ShapeType
    {
        get { return ShapeType.Solid; }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    SubshapeReference _StartFace;

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Create

    public UnfoldSheet()
    {
        Name = "Unfold Sheet";
    }

    //--------------------------------------------------------------------------------------------------

    public static UnfoldSheet Create(Body targetBody, SubshapeReference startFace = null)
    {
        Debug.Assert(targetBody != null);

        var unfoldSheet = new UnfoldSheet()
        {
            _StartFace = startFace
        };
        targetBody.AddShape(unfoldSheet);

        return unfoldSheet;
    }

    //--------------------------------------------------------------------------------------------------

    public static bool CanFindStartFace(TopoDS_Shape shape)
    {
        try
        {
            return FaceAlgo.FindFaceNearestToPlane(shape, Pln.XOY) != null;

        }
        catch (Exception)
        {
            return false;
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Make

    class MakeContext
    {
        internal TopoDS_Shape SourceShape;
        internal TopoDS_Face StartFace;
        internal TopoDS_Shape ResultShape;
        internal BendAnalyzer Analyzer;
        internal BRepBuilderAPI_Sewing Sewer;

        /// <summary>
        /// Shapes of the bent sheet with their unbent counterparts, as they are passed to the sewer
        /// </summary>
        internal readonly List<(TopoDS_Shape Original, TopoDS_Shape Unbent)> UnbentShapes = new();

        internal bool DebugOutput;
    }

    //--------------------------------------------------------------------------------------------------

    protected override bool MakeInternal(MakeFlags flags)
    {
        ClearSubshapeLists();

        // Make it!
        var context = new MakeContext
        {
            DebugOutput = flags.HasFlag(MakeFlags.DebugOutput)
        };

        if (!(_InitContext(context)
              && _AnalyzeTopology(context)))
        {
            return false;
        }

        if (!context.Analyzer.RootSection.Children.Any())
        {
            Messages.Warning("No bend sections found.");
            return Skip();
        }
        
        if (!_BuildResultShape(context))
        {
            return false;
        }

        if (context.ResultShape == null)
            return Skip();

        BRep = context.ResultShape;
        if (context.Analyzer.History != null)
        {
            History.Merge(context.Analyzer.History);
        }
        _AddUnbentShapesToHistory(context);

        var naming = new SubshapeNaming(NamedSubshapes);
        naming.Add("Unfold", 1, History, context.ResultShape)
              .RemoveBijective() // Must be first, since the unsplit faces are used to identify the parts of the split ones
              .Custom(_NameSplitFaces)
              .IdentifyByAdjacentFaces([context.SourceShape]);
        naming.Apply();

        return base.MakeInternal(flags);
    }

    //--------------------------------------------------------------------------------------------------

    bool _InitContext(MakeContext context)
    {
        // Currently we work with 1 source shape only
        if (Operands.Count != 1)
            return false;

        // Get Targets
        context.SourceShape = GetOperandBRep(0);

        if (context.SourceShape == null)
            return false;

        if (_StartFace == null)
        {
            context.StartFace = FaceAlgo.FindFaceNearestToPlane(context.SourceShape, Pln.XOY);
            if (context.StartFace == null)
            {
                Messages.Error("Start face cannot be automatically detected needs to be manually selected.");
                return false;
            }

            if (context.DebugOutput)
            {
                Messages.Trace($"Automatically detected start face has index {context.SourceShape.Faces().IndexOf(context.StartFace)}");
            }
        }
        else
        {
            context.StartFace = GetOperandFace(0, _StartFace);
            if (context.StartFace == null)
            {
                Messages.Error("Manual start face cannot be found and needs to be reselected.");
                return false;
            }
        }

        return true;
    }

    //--------------------------------------------------------------------------------------------------

    bool _AnalyzeTopology(MakeContext context)
    {
        BendAnalyzer.Flags flags = BendAnalyzer.Flags.Default;
        if (context.DebugOutput)
        {
            flags = flags.Added(BendAnalyzer.Flags.DebugOutput);
        }
        context.Analyzer = new();
        return context.Analyzer.FindBendSections(context.SourceShape, context.StartFace, flags);
    }

    //--------------------------------------------------------------------------------------------------

    bool _BuildResultShape(MakeContext context)
    {
        context.Sewer = new BRepBuilderAPI_Sewing(1.0e-06);
        if (!_AddSectionToResult(context, context.Analyzer.RootSection, Trsf.Identity))
            return false;

        context.Sewer.Perform();
        var sewedShape = context.Sewer.SewedShape();
        if (sewedShape.ShapeType() != TopAbs_ShapeEnum.SHELL
            || context.Sewer.NbFreeEdges() != 0)
        {
            Messages.Error("Resulting faces could not be sewn.");
            return false;
        }

        var makeSolid = new BRepBuilderAPI_MakeSolid(sewedShape.ToShell());
        if (!makeSolid.IsDone())
        {
            Messages.Error("Resulting faces does not sew to a solid.");
            return false;
        }
        context.ResultShape = makeSolid.Solid();

        // If we have multiple solids, merge the others (not unbent)
        var sourceSolids = context.SourceShape.Solids();
        if (sourceSolids.Count > 1)
        {
            TopoDS_Compound compound = new();
            TopoDS_Builder builder = new();
            builder.MakeCompound(compound);

            foreach (var solid in sourceSolids)
            {
                if (solid.Faces().ContainsSame(context.StartFace))
                {
                    builder.Add(compound, context.ResultShape);
                }
                else
                {
                    builder.Add(compound, solid);
                }
            }
            context.ResultShape = compound;
        }

        return true;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Side faces which are shared between flat and bend sections are split. Name the parts by the split face together
    /// with the adjacent faces of their section.
    /// </summary>
    void _NameSplitFaces(SubshapeNamingStage stage)
    {
        var splitParts = stage.Names
                              .Where(kvp => kvp.Key.ShapeType() == TopAbs_ShapeEnum.FACE && kvp.Value.Sources.Count == 1)
                              .GroupBy(kvp => kvp.Value.Sources.First())
                              .Where(group => group.Count() > 1)
                              .SelectMany(group => group.Select(kvp => (Part: kvp.Key.ToFace(), Source: group.Key)))
                              .ToList();

        foreach (var (part, source) in splitParts)
        {
            var adjacentSources = part.Edges()
                                      .Select(edge => FaceAlgo.FindConnectedFace(stage.ResultShape, part, edge))
                                      .Where(face => face != null && !splitParts.Any(split => split.Part.IsSame(face)))
                                      .SelectMany(face => stage.History.GetOriginals(face))
                                      .Where(original => original.ShapeType() == TopAbs_ShapeEnum.FACE);
            stage.SetName(part, stage.Name, adjacentSources.Prepend(source));
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adds the relation between the subshapes of the bent and the unbent sheet, as they are contained in the result.
    /// </summary>
    void _AddUnbentShapesToHistory(MakeContext context)
    {
        foreach (var (original, unbent) in context.UnbentShapes)
        {
            if (original.ShapeType() == TopAbs_ShapeEnum.FACE)
            {
                History.AddOrUpdate(original, context.Sewer.Modified(unbent).Faces());
            }
            else
            {
                // Edges can be replaced by multiple ones, which are returned as wire or compound
                var sewed = context.Sewer.ModifiedSubShape(unbent);
                History.AddOrUpdate(original, original.ShapeType() == TopAbs_ShapeEnum.EDGE 
                                                  ? sewed.Edges().Cast<TopoDS_Shape>() 
                                                  : sewed.Vertices());
            }
        }

        // Edges created by splitting side faces have no original
        History.RestrictOriginals(context.SourceShape);
    }

    //--------------------------------------------------------------------------------------------------

    bool _AddSectionToResult(MakeContext context, BendAnalyzer.Section section, Trsf transform)
    {
        if (section.IsBendSection)
        {
            // Calculate k-factor and bend allowance
            // k = 0.65 + 0.5 * log(r/s)
            // This is DIN/ISO value range of 0..2
            var thickness = section.BendParameter.InnerRadius.Distance(section.BendParameter.OuterRadius).Abs();
            var radius = Math.Min(section.BendParameter.InnerRadius, section.BendParameter.OuterRadius);
            var kfac = (0.65 + 0.5 * Math.Log10(radius / thickness)).Clamp(0.0, 1.0);
            var bendAllowance = (radius + thickness * 0.5 * kfac) * section.BendParameter.AngleRad.Abs();
            if (context.DebugOutput)
            {
                Messages.Trace($"The bend section has following parameters:");
                Messages.Trace($"thickness {thickness} radius {radius} kfactor {kfac} angle {section.BendParameter.AngleRad} bend allowance {bendAllowance}.");
                Messages.Trace($"axis {section.BendParameter.Axis}.");
            }

            // Create transform for connected sections
            var axis = section.BendParameter.Axis.Transformed(transform);
            Trsf newTransform = transform;
            var rotTrsf = new Trsf(axis.Axis, -section.BendParameter.AngleRad);
            newTransform.PreMultiply(rotTrsf);
            var dispTrsf = new Trsf(axis.YDirection.ToVec() * bendAllowance);
            newTransform.PreMultiply(dispTrsf);

            // Create no bend section, if bendAllowance==0
            if (!bendAllowance.IsEqual(0.0, 1.0e-7))
            {
                // Reconstruct faces
                var inVtcs = section.BendParameter.ConnectedInEdges.SelectMany(edge => edge.Vertices()).Select(vtx => vtx.Pnt()).ToArray();

                Pnt[] faceVtcs = new Pnt[4];
                foreach (var bendFace in section.BendParameter.Faces)
                {
                    var bendArcs = bendFace.Edges()
                                           .Select(edge => section.BendParameter.Arcs.FirstOrDefault(arc => arc.Contains(edge)))
                                           .Where(arc => arc != null)
                                           .Distinct()
                                           .GetEnumerator();
                    if (!bendArcs.MoveNext())
                    {
                        return false;
                    }
                    var firstArc = bendArcs.Current;
                    var bendVtcs = firstArc.EndVertices.Select(vtx => vtx.Pnt()).ToArray();
                    if (inVtcs.Contains(bendVtcs[0]))
                    {
                        faceVtcs[0] = bendVtcs[0];
                        faceVtcs[1] = bendVtcs[1];
                    }
                    else
                    {
                        faceVtcs[0] = bendVtcs[1];
                        faceVtcs[1] = bendVtcs[0];
                    }

                    if (!bendArcs.MoveNext())
                    {
                        return false;
                    }
                    bendVtcs = bendArcs.Current.EndVertices.Select(vtx => vtx.Pnt()).ToArray();
                    if (inVtcs.Contains(bendVtcs[0]))
                    {
                        faceVtcs[2] = bendVtcs[1];
                        faceVtcs[3] = bendVtcs[0];
                    }
                    else
                    {
                        faceVtcs[2] = bendVtcs[0];
                        faceVtcs[3] = bendVtcs[1];
                    }

                    faceVtcs[0].Transform(transform);
                    faceVtcs[1].Transform(newTransform);
                    faceVtcs[2].Transform(newTransform);
                    faceVtcs[3].Transform(transform);
                    var face = TopoUtils.MakeFace(faceVtcs);
                    if (face != null)
                    {
                        context.Sewer.Add(face);
                        __TrackBendFace(bendFace, face, faceVtcs, firstArc, bendArcs.Current, inVtcs);
                    }
                }

                transform = newTransform;
            }
        }
        else
        {
            // Copy all faces to the result
            foreach (var face in section.Faces)
            {
                var location = new TopLoc_Location(transform);
                var transformedFace = face.Moved(location);
                context.Sewer.Add(transformedFace);

                context.UnbentShapes.Add((face, transformedFace));
                foreach (var subshape in face.Edges().Cast<TopoDS_Shape>().Concat(face.Vertices()))
                {
                    context.UnbentShapes.Add((subshape, subshape.Moved(location)));
                }
            }
        }

        // Process children
        foreach (var child in section.Children)
        {
            if (!_AddSectionToResult(context, child, transform))
            {
                return false;
            }
        }

        return true;

        //--------------------------------------------------------------------------------------------------

        void __TrackBendFace(TopoDS_Face bendFace, TopoDS_Face unbentFace, Pnt[] corners, BendAnalyzer.BendArc arc1, BendAnalyzer.BendArc arc2, Pnt[] inVtcs)
        {
            context.UnbentShapes.Add((bendFace, unbentFace));

            // The corners are in the order: start of arc 1, end of arc 1, end of arc 2, start of arc 2
            foreach (var edge in bendFace.Edges())
            {
                // An arc can consist of multiple edges, which are replaced by a single one
                if (arc1.Contains(edge))
                {
                    __TrackEdge(edge, corners[0], corners[1]);
                    continue;
                }
                if (arc2.Contains(edge))
                {
                    __TrackEdge(edge, corners[2], corners[3]);
                    continue;
                }

                bool isInEdge = edge.Vertices().All(vtx => inVtcs.Contains(vtx.Pnt()));
                __TrackEdge(edge, corners[isInEdge ? 3 : 1], corners[isInEdge ? 0 : 2]);
            }

            void __TrackEdge(TopoDS_Edge original, Pnt pnt1, Pnt pnt2)
            {
                var unbentEdge = unbentFace.Edges().Find(edge =>
                {
                    var vertices = edge.Vertices();
                    return vertices.Any(vtx => vtx.Pnt().IsEqual(pnt1, Precision.Confusion()))
                           && vertices.Any(vtx => vtx.Pnt().IsEqual(pnt2, Precision.Confusion()));
                });
                if (unbentEdge != null)
                {
                    context.UnbentShapes.Add((original, unbentEdge));
                }
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}