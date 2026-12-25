using Macad.Common;
using Macad.Occt;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Macad.Core.Geom;

/// <summary>
/// Provides functionality to find and analyze bend sections within a given shape.
/// </summary>
/// <remarks>
/// This class is designed to identify and analyze bend sections in a solid shape.
/// Bend sections are identified using topological criteria. Together with the unbent sections,
/// the recognised bend sections form a hierarchical order in the sequence and dependency of their
/// bends, starting with the section to which the start face is assigned.
///
/// To recognise a bend section, it must have the following structure:
/// - Four faces, two of them cylinder (top/bottom, bend faces), two of them planar, bezier or bspline (side faces).
///   Bend faces can also be bspline or bezier surfaces, if they can be converted to a cylinder within tolerance.
/// - The outer wire of each bend face consists of straight edges along the cylinder axis, which connect
///   to the neighbouring sections, and of exactly two arcs. An arc is a chain of one or more edges of any
///   curve type, e.g. circle, ellipse or bspline, which are shared with a side face.
/// - The geometry of the arcs is taken from the cylinder of the bend face: The cylinders of both bend faces
///   must be coaxial and have different radii, all arcs must span the same angle around the axis.
/// - The arcs of a side face are taken from the bend faces it is connected to.
///
/// Limitation: The preparation step, which splits side faces unified with side faces of unbent sections,
/// only supports arcs consisting of a single circular or elliptical edge.
///
/// This class is particularly useful for applications involving sheet metal design or similar domains
/// where bend sections are a key feature.
/// </remarks>
public class BendAnalyzer
{
    #region API

    [Flags]
    public enum Flags
    {
        /// <summary>
        /// Indicates that debug output should be enabled.
        /// </summary>
        DebugOutput = 1 << 0,
        /// <summary>
        /// Prepare a shape before analysis, e.g. isolate faces of bend sections if they are unified together
        /// with side faces of unbent sections. This may be needed to correctly identify the bend sections.
        /// </summary>
        PrepareShape = 1 << 1,

        /// <summary>
        /// Recommended default set of flags.
        /// </summary>
        Default = PrepareShape
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Gets the history of operations performed on the BRep model. This currently is only valid when
    /// the source shape was modified in the preparation step.
    /// </summary>
    public BRepHistory History { get; private set; }

    /// <summary>
    /// Gets the root section of the identified bend hierarchy. Valid after successful analyse.
    /// </summary>
    public Section RootSection { get; private set; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Identifies and analyzes bend sections within the specified shape, starting from the given face.
    /// </summary>
    /// <remarks>This method performs a topology analysis on the provided shape to identify bend sections. If
    /// the parameter includes <see cref="Flags.PrepareShape"/>, the shape will be preprocessed
    /// to split side faces before analysis.</remarks>
    /// <param name="shape">The shape to analyze for bend sections. Cannot be <see langword="null"/>.</param>
    /// <param name="startFace">The face from which the analysis begins. Cannot be <see langword="null"/>.</param>
    /// <param name="flags">Flags that control the behavior of the analysis, such as whether to prepare the shape before processing.</param>
    /// <returns><see langword="true"/> if the bend sections were successfully identified and analyzed; otherwise, <see
    /// langword="false"/>.</returns>
    public bool FindBendSections(TopoDS_Shape shape, TopoDS_Face startFace, Flags flags = Flags.Default)
    {
        _SourceShape = shape;
        _StartFace = startFace;
        _Flags = flags;
        History = null;
        _FaceTypeCache.Clear();
        _FaceArcsCache.Clear();
        _EdgeFaceMap = null;

        RootSection = null;
        if (_SourceShape == null || _StartFace == null)
        {
            return false;
        }

        if (flags.HasFlag(Flags.PrepareShape))
        {
            _Prepare_SplitSideFaces();
        }

        if (!_AnalyzeTopology())
        {
            return false;
        }

        return true;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Member

    TopoDS_Shape _SourceShape;
    TopoDS_Face _StartFace;
    Flags _Flags;

    // Shapes are compared by IsSame, the default equality of the shapes also compares the orientation
    static readonly TopoDSShapeSameComparer _SameShapeComparer = new();

    // Caches, valid for one analysis run
    readonly Dictionary<TopoDS_Face, FaceClassification> _FaceTypeCache = new(_SameShapeComparer);
    readonly Dictionary<TopoDS_Face, List<BendArc>> _FaceArcsCache = new(_SameShapeComparer);
    TopTools_IndexedDataMapOfShapeListOfShape _EdgeFaceMap;

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Split Side Faces

    // ReSharper disable once TypeWithSuspiciousEqualityIsUsedInRecord.Local
    record SideEdgeDescription(List<TopoDS_Vertex> Vertices, ArcDescription Description);

    //--------------------------------------------------------------------------------------------------

    SideEdgeDescription _CreateSideEdgeDescription(TopoDS_Edge edge)
    {
        // Only analytic arcs (circle, ellipse) are supported here, since this step works on edge geometry only
        var description = ArcDescription.Create(edge);
        if (description == null)
        {
            return null;
        }
        return new(edge.Vertices(), description);
    }

    //--------------------------------------------------------------------------------------------------

    /*
     * Prepare the source shape by healing some problematic topology.
     * 1. Find unified side faces and cut out the parts which belong to bend faces
     * 2. more checks might follow later
     */
    void _Prepare_SplitSideFaces()
    {
        TopoDS_Shape shape = _SourceShape;
        BRepTools_ReShape reshaper = null;
        List<(TopoDS_Face Face, TopoDS_Shape Parts)> splitFaces = new();
        List<TopoDS_Face> faces = shape.Faces();

        for (var index = 0; index < faces.Count; index++)
        {
            var face = faces[index];

            // Start face is per definition not part of a bend section
            if (face.IsSame(_StartFace))
            {
                continue;
            }

            var edges = BRepTools.OuterWire(face).Edges();
            if (edges.Count <= 4)
            {
                // Faces with 4 edges is the minimum for a bend side face
                continue;
            }

            // Find pairs of circular edges with coaxial position and same angle
            List<SideEdgeDescription> bendEdges = new();
            foreach (var edge in edges)
            {
                var edgeDesc = _CreateSideEdgeDescription(edge);
                if(edgeDesc != null)
                {
                    bendEdges.Add(edgeDesc);
                }
            }

            List<TopoDS_Edge> splitEdges = new();
            while (bendEdges.Count > 1)
            {
                var curEdge = bendEdges[0];
                bendEdges.RemoveAt(0);

                Pnt p11 = curEdge.Vertices[0].Pnt();
                Pnt p12 = curEdge.Vertices[1].Pnt();
                Double maxDistance = double.MaxValue;
                SideEdgeDescription partner = null;

                // Find pair
                foreach (var candidate in bendEdges)
                {
                    if (candidate.Description.CanShareBend(curEdge.Description) != SurfaceType.Side)
                        continue;

                    Pnt pCand1 = candidate.Vertices[0].Pnt();
                    Pnt pCand2 = candidate.Vertices[1].Pnt();
                    double distance = Math.Max(Math.Min(p11.SquareDistance(pCand1), p12.SquareDistance(pCand1)),
                        Math.Min(p11.SquareDistance(pCand2), p12.SquareDistance(pCand2)));
                    if (!distance.IsEqual(0.0, 0.001) && distance < maxDistance)
                    {
                        partner = candidate;
                        maxDistance = distance;
                    }
                }

                if (partner == null)
                {
                    // No partner found
                    continue;
                }
                bendEdges.Remove(partner);

                // Find out which vertices to connect and create edges
                // Since they are lying on concentric circles or ellipses, we can just decide by distance
                TopoDS_Edge cutEdge1;
                TopoDS_Edge cutEdge2;
                var p21 = partner.Vertices[0].Pnt();
                if (p11.IsEqual(p21, Precision.Confusion()) || p12.IsEqual(p21, Precision.Confusion()))
                {
                    // Coincident vertices, can not be a bend section
                    continue;
                }
                if (p11.SquareDistance(p21) < p12.SquareDistance(p21))
                {
                    cutEdge1 = new BRepBuilderAPI_MakeEdge(curEdge.Vertices[0], partner.Vertices[0]).Edge();
                    cutEdge2 = new BRepBuilderAPI_MakeEdge(curEdge.Vertices[1], partner.Vertices[1]).Edge();
                }
                else
                {
                    cutEdge1 = new BRepBuilderAPI_MakeEdge(curEdge.Vertices[0], partner.Vertices[1]).Edge();
                    cutEdge2 = new BRepBuilderAPI_MakeEdge(curEdge.Vertices[1], partner.Vertices[0]).Edge();
                }

                // Split face by new edges
                splitEdges.Add(cutEdge1);
                splitEdges.Add(cutEdge2);
            }

            if (splitEdges.Count == 0)
            {
                continue;
            }

            if (_Flags.HasFlag(Flags.DebugOutput))
            {
                Messages.Trace($"Unified side face {index} detected, splitting with {splitEdges.Count} edges.");
            }

            BOPAlgo_Splitter splitter = new();
            splitter.AddArgument(face);
            splitEdges.ForEach(splitter.AddTool);
            splitter.Perform();
            if (splitter.HasErrors())
            {
                // Dump errors into a string
                var errorDump = new StringWriter();
                splitter.DumpErrors(errorDump);
                Messages.Warning($"Splitting unified side face failed with error: {errorDump}");
                continue;
            }

            // Request replacement of face with newly created faces
            var splittedShape = splitter.Shape();
            splitFaces.Add((face, splittedShape));
            reshaper ??= new BRepTools_ReShape();
            reshaper.Replace(face, splittedShape);
        }

        // If faces are requested to replace, do it now
        if (reshaper != null)
        {
            shape = reshaper.Apply(shape);
            History = new BRepHistory(_SourceShape, reshaper.History());
            // The replacement of a face with multiple faces is not reported by the reshaper
            foreach (var (face, parts) in splitFaces)
            {
                History.AddOrUpdate(face, parts.Faces().Select(part => reshaper.Apply(part)));
            }
            _SourceShape = shape;
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Section Data Model

    /// <summary>
    /// The section class represents parts of the shape which can be connected.
    /// Each section with normal geometry is connected to a number of bend sections,
    /// bend sections can have only one further connection(the parent section does not count
    /// here), this can be a bend section or normal geometry section.
    /// </summary>
    public class Section
    {
        public readonly List<TopoDS_Face> Faces = new();
        public readonly List<Section> Children = new();

        public bool IsBendSection
        {
            get { return BendParameter != null; }
        }

        public BendParameter BendParameter;
    }

    //--------------------------------------------------------------------------------------------------

    public class BendParameter
    {
        /// <summary>
        /// Each bend section has exactly four faces. The numbering is:
        /// 0 - top/bottom face
        /// 1/2 - side faces
        /// 3 - opposite top/bottom face
        /// </summary>
        public readonly TopoDS_Face[] Faces = new TopoDS_Face[4];

        /// <summary>
        /// These arcs connect the bend section faces, each is shared by a bend face and a side face.
        /// </summary>
        public readonly BendArc[] Arcs = new BendArc[4];

        /// <summary>
        /// In[0] is the face which has encountered the bend section as a
        /// connected face.In[1] is the opposite face belonging to the same
        /// section. This is the parent section.
        /// </summary>
        public readonly TopoDS_Face[] ConnectedInFaces = new TopoDS_Face[2];

        /// <summary>
        /// Edges the bend faces share with <see cref="ConnectedInFaces"/>,
        /// </summary>
        public readonly TopoDS_Edge[] ConnectedInEdges = new TopoDS_Edge[2];

        /// <summary>
        /// Out[0] and Out[1] are the faces connected to the top/bottom face
        /// of the section on the other side, they are part of the connected section.
        /// </summary>
        public readonly TopoDS_Face[] ConnectedOutFaces = new TopoDS_Face[2];

        /// <summary>
        /// Edges the bend faces share with <see cref="ConnectedOutEdges"/>,
        /// </summary>
        public readonly TopoDS_Edge[] ConnectedOutEdges = new TopoDS_Edge[2];

        /// <summary>
        /// The axis of the bend.
        /// </summary>
        public Ax2 Axis;

        /// <summary>
        /// The inner (smaller) radius of the bend.
        /// </summary>
        public double InnerRadius;

        /// <summary>
        /// The outer (greater) radius of the bend.
        /// </summary>
        public double OuterRadius;

        /// <summary>
        /// The angle of the bend section in radians.
        /// </summary>
        public double AngleRad;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// An arc is the boundary between a bend face and a side face of a bend section. It runs around
    /// the bend axis and can consist of one or more connected edges.
    /// </summary>
    public sealed class BendArc
    {
        /// <summary>
        /// The edges forming this arc.
        /// </summary>
        public IReadOnlyList<TopoDS_Edge> Edges { get; }

        /// <summary>
        /// The two vertices at the ends of the arc. The first one is the start vertex of the arc,
        /// running in positive direction around its axis.
        /// </summary>
        public IReadOnlyList<TopoDS_Vertex> EndVertices { get; }

        internal TopoDS_Vertex StartVertex => EndVertices[0];

        internal ArcDescription Description { get; }

        readonly HashSet<TopoDS_Edge> _EdgeSet;

        internal BendArc(IReadOnlyList<TopoDS_Edge> edges, IReadOnlyList<TopoDS_Vertex> endVertices, ArcDescription description)
        {
            Edges = edges;
            EndVertices = endVertices;
            Description = description;
            _EdgeSet = new HashSet<TopoDS_Edge>(edges, _SameShapeComparer);
        }

        /// <summary>
        /// Returns true if the edge is part of this arc.
        /// </summary>
        public bool Contains(TopoDS_Edge edge)
        {
            return _EdgeSet.Contains(edge);
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Analyze

    /*
     * Division of the shape in different sections. Sections contain all faces of a flange, and
     * are connected with bend sections.
     * Start with the start face and examine all connected faces. If an face is part of a bend section,
     * stop here. If not, add it to the current section and add it to the queue of faces whose connected
     * faces are to examined.
     * Don't process any face twice.
     * If a bend section is determined, add it to the list of connected sections and to the queue of
     * sections to process.
     * If a bend section is processed, all connected faces, which are part of the bend section or
     * the parent section, are sorted out by the processedFaces list, so they must be part of the then
     * current section.
     */
    bool _AnalyzeTopology()
    {
        var queuedSections = new Queue<Section>();
        var queuedFaces = new Queue<TopoDS_Face>();
        var processedFaces = new List<TopoDS_Face>();
        var abandonedFaces = new List<TopoDS_Face>(); // Faces that are falsely detected as side faces of a bend section

        // Init algorithm with root section and reference face
        RootSection = new Section();
        RootSection.Faces.Add(_StartFace);
        processedFaces.Add(_StartFace);
        queuedSections.Enqueue(RootSection);

        // Iterate
        while (queuedSections.Any())
        {
            var currentSection = queuedSections.Dequeue();
            queuedFaces.Clear();
            queuedFaces.EnqueueMany(currentSection.Faces);

            while (queuedFaces.Any())
            {
                var currentFace = queuedFaces.Dequeue();

                // Enumerate connected faces
                var connectedFaces = FaceAlgo.FindConnectedFaces(_SourceShape, currentFace);
                foreach (var connectedFace in connectedFaces.Keys)
                {
                    if (processedFaces.ContainsSame(connectedFace))
                        continue;
                    processedFaces.Add(connectedFace);

                    if (currentSection.IsBendSection)
                    {
                        if (currentSection.Faces.ContainsSame(connectedFace))
                            continue;
                        if (_IsFaceOfBendSection(connectedFace, null))
                            continue;

                        // Add to following section
                        currentSection.Children.First().Faces.Add(connectedFace);
                    }
                    else
                    {
                        // Bend section detection
                        if (_AnalyzeBendSection(connectedFace, connectedFaces[connectedFace], out var bendSection))
                        {
                            if (bendSection == null)
                            {
                                // No section was created, face is suspect, but not convicted
                                // Keep it as abandoned until it is clearly part of a bend section
                                abandonedFaces.Add(connectedFace);
                            }
                            else
                            {
                                currentSection.Children.Add(bendSection);
                                processedFaces.AddRange(bendSection.Faces);

                                // Add the opposite face to the processing list,for the case that it is connected only to bend sections
                                var connectedOpFace = bendSection.BendParameter.ConnectedInFaces[1];
                                if (connectedOpFace != null && !currentSection.Faces.ContainsSame(connectedOpFace))
                                {
                                    currentSection.Faces.Add(connectedOpFace);
                                    processedFaces.Add(connectedOpFace);
                                    queuedFaces.Enqueue(connectedOpFace);
                                }

                                // Clear all detected faces out of the abandoned list
                                foreach (var sectionFace in bendSection.Faces)
                                {
                                    var sameFaceId = abandonedFaces.IndexOfSame(sectionFace);
                                    if (sameFaceId >= 0)
                                        abandonedFaces.RemoveAt(sameFaceId);
                                }
                            }
                            continue;
                        }

                        // No bend section detected, take it into this node
                        currentSection.Faces.Add(connectedFace);
                        queuedFaces.Enqueue(connectedFace);
                    }
                }
            }

            // Abandoned faces should now put to the current section
            foreach (var abandonedFace in abandonedFaces)
            {
                if (!currentSection.Faces.ContainsSame(abandonedFace))
                    currentSection.Faces.Add(abandonedFace);
            }
            abandonedFaces.Clear();

            // Add next sections
            queuedSections.EnqueueMany(currentSection.Children);
        }

        // Debug output
        void _PrintSectionInfo(Section section, string id)
        {
            if (section.IsBendSection)
            {
                Messages.Trace($"Analyze: {id} BendSection with {section.Faces.Count} faces, Radii {section.BendParameter.InnerRadius} and {section.BendParameter.OuterRadius}.");
            }
            else
            {
                Messages.Trace($"Analyze: {id} Section with {section.Faces.Count} faces and {section.Children.Count} children.");
            }

            for (var sectionIndex = 0; sectionIndex < section.Children.Count; sectionIndex++)
            {
                _PrintSectionInfo(section.Children[sectionIndex], id + ":" + sectionIndex);
            }
        }

        if (_Flags.HasFlag(Flags.DebugOutput))
        {
            _PrintSectionInfo(RootSection, "0");
        }

        return true;
    }

    //--------------------------------------------------------------------------------------------------

    /*
     * Determine if a face belongs to a bend section. 
     *
     * If a side face is detected, the iteration of faces should stop, but no section is built.
     * If a top/bottom face is detected, the whole section is recovered and all parameters are
     * determined. The faces are found by searching for faces which share the circular/elliptical edges.
     *
     * This function calls itself recursively if one of the out-faces is also recognized as part of
     * a connected bend section.
     */
    bool _AnalyzeBendSection(TopoDS_Face baseFace, TopoDS_Edge sharedEdge, out Section section)
    {
        section = null;

        // The shared edge must be straight to be a bend edge
        if (!_IsStraightEdge(sharedEdge))
        {
            return false;
        }

        var bendParams = new BendParameter();
        bendParams.Faces[0] = baseFace;

        if (!_IsFaceOfBendSection(baseFace, bendParams))
        {
            return false;
        }

        // Check surface type
        var faceType = _GetFaceType(baseFace);
        if (faceType == SurfaceType.Side)
        {
            // Ignore them for the moment, but sign them as bend section face
            return true;
        }
        if (faceType != SurfaceType.Bend)
        {
            return false;
        }

        // Find side faces
        bendParams.Faces[1] = _FindOtherFaceOfArc(bendParams.Arcs[0], baseFace);
        if (!_IsFaceOfBendSection(bendParams.Faces[1], bendParams))
        {
            return false;
        }

        bendParams.Faces[2] = _FindOtherFaceOfArc(bendParams.Arcs[1], baseFace);
        if (!_IsFaceOfBendSection(bendParams.Faces[2], bendParams))
        {
            return false;
        }

        // Find fourth face
        if (bendParams.Arcs[2] == null || bendParams.Arcs[3] == null)
        {
            return false;
        }
        // The fourth face shares the arcs found on the side faces, which do not belong to the base face
        var fourthFace2 = _FindFaceOfArcBesides(bendParams.Arcs[2], bendParams.Faces[1], bendParams.Faces[2]);
        var fourthFace3 = _FindFaceOfArcBesides(bendParams.Arcs[3], bendParams.Faces[1], bendParams.Faces[2]);
        if (fourthFace2 == null || !fourthFace2.IsSame(fourthFace3))
        {
            _Trace(() => $"Bend section at face {_FaceIndex(baseFace)} rejected, fourth face not found.");
            return false;
        }
        bendParams.Faces[3] = fourthFace2;

        if (!_IsFaceOfBendSection(bendParams.Faces[3], bendParams))
        {
            return false;
        }

        // Find connected faces
        if (!_FindFacesConnectedToBendSection(sharedEdge, bendParams))
        {
            return false;
        }

        // Which side of the bend section is our in-side?
        // The axis was taken from the first arc, its XDirection points to the start vertex of the arc,
        // which must be a vertex of the in-edge.
        if (!bendParams.ConnectedInEdges[0].Vertices().ContainsSame(bendParams.Arcs[0].StartVertex))
        {
            bendParams.Axis.Rotate(bendParams.Axis.Axis, bendParams.AngleRad + Maths.PI);
            bendParams.AngleRad *= -1;
        }

        // Create Section
        section = new Section();
        section.Faces.AddRange(bendParams.Faces.Where(face => face != null));
        section.BendParameter = bendParams;

        // Check if the connected section is also a bend section
        if (bendParams.ConnectedOutFaces[0] != null
            && _AnalyzeBendSection(bendParams.ConnectedOutFaces[0], bendParams.ConnectedOutEdges[0], out var connectedBendSection))
        {
            if (connectedBendSection == null)
            {
                Messages.Error("A bend section is connected to another bend section with a perpendicular direction.",
                    "To fix this, you need to add a small flange between these two bend sections.");
                return false;
            }
            section.Children.Add(connectedBendSection);
        }
        else
        {
            section.Children.Add(new Section()); // Bend sections have exactly one connected section
        }
        
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    /*
     * The four arcs of a bend section run around the same axis. Each bend face has two arcs
     * of the same radius, each side face has two arcs of different radii.
     */
    bool _IsFaceOfBendSection(TopoDS_Face face, BendParameter bendParams)
    {
        if (face == null)
        {
            return false;
        }

        bendParams ??= new BendParameter(); // If not give, create temporary

        // Each face of a bend section has two arcs
        var faceType = _GetFaceType(face);
        bool isSideFace = faceType == SurfaceType.Side;
        if (faceType == SurfaceType.None)
        {
            return false; // Not support yet
        }

        var foundArcs = 0;
        ArcDescription firstArcDesc = null;
        foreach (var arc in _GetArcsOfFace(face))
        {
            var arcDesc = arc.Description;
            foundArcs++;
            if (foundArcs == 1)
            {
                firstArcDesc = arcDesc;
            }

            if (bendParams.Arcs[0] == null)
            {
                bendParams.Arcs[0] = arc;
                bendParams.InnerRadius = arcDesc.Radius;
                bendParams.AngleRad = arcDesc.ArcAngleRad;
                firstArcDesc = arcDesc;
            }
            else
            {
                SurfaceType surfaceType = firstArcDesc.CanShareBend(arcDesc);
                if(surfaceType == SurfaceType.None)
                {
                    return false; // Arc with unproper parameters detected
                }

                if (foundArcs == 2)
                {
                    if (isSideFace != (surfaceType == SurfaceType.Side))
                        return false;
                }

                if (bendParams.Arcs[1] == null)
                {
                    // Second arc of bend surface
                    bendParams.Arcs[1] = arc;
                    if (!isSideFace)
                    {
                        Dir direction = new Vec(firstArcDesc.Location, arcDesc.Location).ToDir();
                        bendParams.Axis = firstArcDesc.GetAxisForDirection(direction);
                    }
                    break;
                }

                // Additional arcs, find free place
                for (int arcIndex = 0; arcIndex < bendParams.Arcs.Length; arcIndex++)
                {
                    if (bendParams.Arcs[arcIndex] == null)
                    {
                        bendParams.Arcs[arcIndex] = arc;
                        break;
                    }

                    if (bendParams.Arcs[arcIndex] == arc)
                    {
                        break;
                    }
                }

                // If radius is different, take it as the second radius
                if (!arcDesc.Radius.IsEqual(bendParams.InnerRadius, 0.000001))
                {
                    if (arcDesc.Radius < bendParams.InnerRadius)
                    {
                        bendParams.OuterRadius = arcDesc.Radius;
                        bendParams.InnerRadius = arcDesc.Radius;
                    }
                    else
                    {
                        bendParams.OuterRadius = arcDesc.Radius;
                    }
                }
            }
        }

        return foundArcs == 2;
    }

    //--------------------------------------------------------------------------------------------------

    /*
     * Returns the arcs of a face in the order of the outer wire.
     */
    List<BendArc> _GetArcsOfFace(TopoDS_Face face)
    {
        if (_FaceArcsCache.TryGetValue(face, out var arcs))
        {
            return arcs;
        }

        arcs = _GetFaceType(face) switch
        {
            SurfaceType.Bend => _FindArcsOfBendFace(face) ?? new List<BendArc>(),
            SurfaceType.Side => _FindArcsOfSideFace(face),
            _ => new List<BendArc>()
        };

        _FaceArcsCache[face] = arcs;
        return arcs;
    }

    //--------------------------------------------------------------------------------------------------

    /*
     * The outer wire of a bend face consists of straight edges along the cylinder axis, which
     * connect to the neighbouring sections, and of exactly two chains of curved edges, the arcs.
     * The curve type of the arc edges does not matter, since they all lie on the cylinder.
     */
    List<BendArc> _FindArcsOfBendFace(TopoDS_Face face)
    {
        var cylinder = _GetBendCylinder(face);
        var axisDir = cylinder.Axis().Direction;

        var arcEdges = new List<TopoDS_Edge>();
        var connectionEdgeCount = 0;
        foreach (var edge in BRepTools.OuterWire(face).Edges())
        {
            if (_IsAxialLine(edge, axisDir))
            {
                connectionEdgeCount++;
                continue;
            }

            if (_IsStraightEdge(edge))
            {
                // A straight edge which is not parallel to the axis cannot lie on the cylinder
                _Trace(() => $"Cylindrical face {_FaceIndex(face)} is no bend face, it has a straight edge not parallel to the axis.");
                return null;
            }

            arcEdges.Add(edge);
        }

        if (connectionEdgeCount != 2)
        {
            _Trace(() => $"Cylindrical face {_FaceIndex(face)} is no bend face, it has {connectionEdgeCount} straight edges along the axis instead of 2.");
            return null;
        }

        var chains = _BuildEdgeChains(arcEdges);
        if (chains == null || chains.Count != 2)
        {
            _Trace(() => $"Cylindrical face {_FaceIndex(face)} is no bend face, it has {chains?.Count ?? 0} arcs instead of 2.");
            return null;
        }

        var arcs = new List<BendArc>(2);
        foreach (var chain in chains)
        {
            var arc = _CreateArc(chain, cylinder);
            if (arc == null)
            {
                _Trace(() => $"Cylindrical face {_FaceIndex(face)} is no bend face, the angle of an arc cannot be determined.");
                return null;
            }
            arcs.Add(arc);
        }
        return arcs;
    }

    //--------------------------------------------------------------------------------------------------

    /*
     * The arcs of a side face are shared with the neighbouring bend faces, they are taken from there.
     */
    List<BendArc> _FindArcsOfSideFace(TopoDS_Face face)
    {
        var edges = BRepTools.OuterWire(face).Edges();
        var faceEdges = new HashSet<TopoDS_Edge>(edges, _SameShapeComparer);
        var arcs = new List<BendArc>();
        foreach (var edge in edges)
        {
            if (arcs.Any(arc => arc.Contains(edge)))
                continue;

            var neighbour = _FindOtherFace(edge, face);
            if (neighbour == null || _GetFaceType(neighbour) != SurfaceType.Bend)
                continue;

            var arc = _GetArcsOfFace(neighbour).FirstOrDefault(arc => arc.Contains(edge));
            if (arc == null || !arc.Edges.All(faceEdges.Contains))
                continue;

            arcs.Add(arc);
        }
        return arcs;
    }

    //--------------------------------------------------------------------------------------------------

    record EdgeChain(List<TopoDS_Edge> Edges, TopoDS_Vertex FirstVertex, TopoDS_Vertex LastVertex);

    /*
     * Builds open chains of connected edges, in the order of the first appearance of their edges.
     * Returns null if the edges form a closed loop or are branched.
     */
    static List<EdgeChain> _BuildEdgeChains(List<TopoDS_Edge> edges)
    {
        var edgesOfVertex = new Dictionary<TopoDS_Vertex, List<TopoDS_Edge>>(_SameShapeComparer);
        foreach (var edge in edges)
        {
            var vertices = edge.Vertices();
            if (vertices.Count != 2)
                return null;

            foreach (var vertex in vertices)
            {
                if (!edgesOfVertex.TryGetValue(vertex, out var list))
                {
                    list = new List<TopoDS_Edge>();
                    edgesOfVertex[vertex] = list;
                }
                list.Add(edge);
                if (list.Count > 2)
                    return null;
            }
        }

        TopoDS_Vertex _OtherVertex(TopoDS_Edge edge, TopoDS_Vertex vertex)
        {
            var vertices = edge.Vertices();
            return vertices[0].IsSame(vertex) ? vertices[1] : vertices[0];
        }

        TopoDS_Edge _NextEdge(TopoDS_Edge edge, TopoDS_Vertex vertex)
        {
            return edgesOfVertex[vertex].FirstOrDefault(other => !other.IsSame(edge));
        }

        var chains = new List<EdgeChain>();
        var usedEdges = new HashSet<TopoDS_Edge>(_SameShapeComparer);
        foreach (var startEdge in edges)
        {
            if (usedEdges.Contains(startEdge))
                continue;

            // Walk backwards to the start of the chain
            var edge = startEdge;
            var vertex = startEdge.Vertices()[0];
            while (_NextEdge(edge, vertex) is { } previousEdge)
            {
                if (previousEdge.IsSame(startEdge))
                    return null; // Closed loop
                edge = previousEdge;
                vertex = _OtherVertex(edge, vertex);
            }

            // Collect edges up to the end of the chain
            var firstVertex = vertex;
            var chainEdges = new List<TopoDS_Edge>();
            while (edge != null)
            {
                chainEdges.Add(edge);
                usedEdges.Add(edge);
                vertex = _OtherVertex(edge, vertex);
                edge = _NextEdge(edge, vertex);
            }
            chains.Add(new EdgeChain(chainEdges, firstVertex, vertex));
        }
        return chains;
    }

    //--------------------------------------------------------------------------------------------------

    /*
     * Describes a chain of edges lying on the cylinder as an arc around the cylinder axis. The arc
     * starts at the XDirection of its axis and runs in positive direction around it. The angle is
     * measured between the end vertices, a point in between decides which way the arc runs.
     */
    static BendArc _CreateArc(EdgeChain chain, gp_Cylinder cylinder)
    {
        var cylinderAxis = cylinder.Axis();
        var axisVec = cylinderAxis.Direction.ToVec();
        var axisLocation = cylinderAxis.Location;

        Vec _Radial(Pnt pnt)
        {
            var vec = new Vec(axisLocation, pnt);
            return vec - axisVec * vec.Dot(axisVec);
        }

        double _AngleAround(Vec from, Vec to, Vec reference)
        {
            var angle = from.AngleWithRef(to, reference);
            return angle < 0 ? angle + Maths.DoublePI : angle;
        }

        Pnt startPnt = chain.FirstVertex.Pnt();
        var startRadial = _Radial(startPnt);
        var endRadial = _Radial(chain.LastVertex.Pnt());
        var adaptor = chain.Edges[0].Adaptor();
        var midRadial = _Radial(adaptor.Value((adaptor.FirstParameter() + adaptor.LastParameter()) * 0.5));
        if (startRadial.Magnitude() < Precision.Confusion()
            || endRadial.Magnitude() < Precision.Confusion()
            || midRadial.Magnitude() < Precision.Confusion())
        {
            return null;
        }

        double angle = _AngleAround(startRadial, endRadial, axisVec);
        if (angle.IsEqual(0.0, Precision.Angular()))
        {
            return null;
        }
        if (_AngleAround(startRadial, midRadial, axisVec) > angle)
        {
            // The arc runs in negative direction around the cylinder axis
            axisVec.Reverse();
            angle = Maths.DoublePI - angle;
        }

        Pnt location = axisLocation.Translated(axisVec * new Vec(axisLocation, startPnt).Dot(axisVec));
        var axis = new Ax2(location, axisVec.ToDir(), startRadial.ToDir());
        var description = new ArcDescription(location, cylinder.Radius(), angle, [axis]);
        return new BendArc(chain.Edges, [chain.FirstVertex, chain.LastVertex], description);
    }

    //--------------------------------------------------------------------------------------------------

    TopoDS_Face _FindOtherFaceOfArc(BendArc arc, TopoDS_Face face)
    {
        return arc == null ? null : _FindOtherFace(arc.Edges[0], face);
    }

    //--------------------------------------------------------------------------------------------------

    /*
     * Returns the face sharing the arc, which is none of the given side faces.
     */
    TopoDS_Face _FindFaceOfArcBesides(BendArc arc, TopoDS_Face sideFace1, TopoDS_Face sideFace2)
    {
        return _GetFacesOfEdge(arc.Edges[0]).FirstOrDefault(face => !face.IsSame(sideFace1) && !face.IsSame(sideFace2));
    }

    //--------------------------------------------------------------------------------------------------

    TopoDS_Face _FindOtherFace(TopoDS_Edge edge, TopoDS_Face face)
    {
        return _GetFacesOfEdge(edge).FirstOrDefault(other => !other.IsSame(face));
    }

    //--------------------------------------------------------------------------------------------------

    List<TopoDS_Face> _GetFacesOfEdge(TopoDS_Edge edge)
    {
        if (_EdgeFaceMap == null)
        {
            _EdgeFaceMap = new TopTools_IndexedDataMapOfShapeListOfShape(1);
            TopExp.MapShapesAndAncestors(_SourceShape, TopAbs_ShapeEnum.EDGE, TopAbs_ShapeEnum.FACE, _EdgeFaceMap);
        }

        if (!_EdgeFaceMap.Contains(edge))
            return new List<TopoDS_Face>();

        return _EdgeFaceMap.FindFromKey(edge).ToList().Select(shape => shape.ToFace()).ToList();
    }

    //--------------------------------------------------------------------------------------------------

    int _FaceIndex(TopoDS_Face face)
    {
        return _SourceShape.Faces().FindIndex(f => f.IsSame(face));
    }

    //--------------------------------------------------------------------------------------------------

    void _Trace(Func<string> message)
    {
        if (_Flags.HasFlag(Flags.DebugOutput))
        {
            Messages.Trace(message());
        }
    }

    //--------------------------------------------------------------------------------------------------

    bool _FindFacesConnectedToBendSection(TopoDS_Edge sharedEdge, BendParameter bendParams)
    {
        // Find connected section faces
        bendParams.ConnectedInEdges[0] = sharedEdge;
        bendParams.ConnectedInFaces[0] = FaceAlgo.FindConnectedFace(_SourceShape, bendParams.Faces[0], sharedEdge);
        var opEdge = bendParams.Faces[0].Edges().Find(e => !e.IsSame(sharedEdge) && !bendParams.Arcs[0].Contains(e) && !bendParams.Arcs[1].Contains(e));
        if (opEdge != null)
        {
            bendParams.ConnectedOutEdges[0] = opEdge;
            bendParams.ConnectedOutFaces[0] = FaceAlgo.FindConnectedFace(_SourceShape, bendParams.Faces[0], opEdge);
        }

        // Find the other connection edge by using the edge which has a vertex closest to the in-edge vertex
        Pnt refPnt = sharedEdge.Vertices()[0].Pnt();
        double otherSharedEdgeDistance = double.MaxValue;
        TopoDS_Edge otherSharedEdge = null;
        foreach (var edge in bendParams.Faces[3].Edges().Where(edge => !bendParams.Arcs.Any(arc => arc.Contains(edge))))
        {
            foreach (var vertex in edge.Vertices())
            {
                var distance = vertex.Pnt().Distance(refPnt);
                if (distance < otherSharedEdgeDistance)
                {
                    otherSharedEdge = edge;
                    otherSharedEdgeDistance = distance;
                }
            }
        }
        if (otherSharedEdge == null)
            return false;
        
        // Find connected section faces for the other edge
        bendParams.ConnectedInEdges[1] = otherSharedEdge;
        bendParams.ConnectedInFaces[1] = FaceAlgo.FindConnectedFace(_SourceShape, bendParams.Faces[3], otherSharedEdge);
        var otherOpEdge = bendParams.Faces[3].Edges().Find(e => !e.IsSame(otherSharedEdge) && !bendParams.Arcs[2].Contains(e) && !bendParams.Arcs[3].Contains(e));
        if (otherOpEdge != null)
        {
            bendParams.ConnectedOutEdges[1] = otherOpEdge;
            bendParams.ConnectedOutFaces[1] = FaceAlgo.FindConnectedFace(_SourceShape, bendParams.Faces[3], otherOpEdge);
        }

        return true;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Classification functions

    internal enum SurfaceType
    {
        Bend,
        Side,
        None
    }

    //--------------------------------------------------------------------------------------------------

    record FaceClassification(SurfaceType Type, gp_Cylinder Cylinder);

    /*
     * Classifies a face as possible bend face, side face or neither. Faces which are cylindrical,
     * even if they are not stored as cylinder, are bend face candidates.
     */
    FaceClassification _ClassifyFace(TopoDS_Face face)
    {
        if (_FaceTypeCache.TryGetValue(face, out var classification))
        {
            return classification;
        }

        var surfaceType = face.Adaptor().GetSurfaceType();
        var cylinder = _FindCylinder(face, surfaceType);
        if (cylinder != null)
        {
            classification = new(SurfaceType.Bend, cylinder);
        }
        else if (surfaceType is GeomAbs_SurfaceType.Plane
                                or GeomAbs_SurfaceType.BSplineSurface
                                or GeomAbs_SurfaceType.BezierSurface)
        {
            classification = new(SurfaceType.Side, null);
        }
        else
        {
            classification = new(SurfaceType.None, null);
        }

        _FaceTypeCache[face] = classification;
        return classification;
    }

    //--------------------------------------------------------------------------------------------------

    SurfaceType _GetFaceType(TopoDS_Face face)
    {
        return _ClassifyFace(face).Type;
    }

    //--------------------------------------------------------------------------------------------------

    /*
     * Returns the cylinder of a face, if the face is cylindrical, otherwise null.
     */
    gp_Cylinder _GetBendCylinder(TopoDS_Face face)
    {
        return _ClassifyFace(face).Cylinder;
    }

    //--------------------------------------------------------------------------------------------------

    /*
     * Analytic cylinders are taken directly, BSpline and Bezier surfaces are converted if they
     * are a cylinder within tolerance.
     */
    gp_Cylinder _FindCylinder(TopoDS_Face face, GeomAbs_SurfaceType surfaceType)
    {
        switch (surfaceType)
        {
            case GeomAbs_SurfaceType.Cylinder:
                return face.Adaptor().Cylinder();

            case GeomAbs_SurfaceType.BSplineSurface:
            case GeomAbs_SurfaceType.BezierSurface:
                // The conversion restricted to the face parameter bounds fails for cylinders, so
                // the whole surface is converted.
                double tolerance = Math.Max(BRep_Tool.Tolerance(face), _CylinderConversionTolerance);
                var converter = new GeomConvert_SurfToAnaSurf(BRep_Tool.Surface(face));
                var converted = converter.ConvertToAnalytical(tolerance);
                if (converted is not Geom_CylindricalSurface cylindricalSurface)
                {
                    _Trace(() => $"Face {_FaceIndex(face)} is no cylinder within tolerance {tolerance}, converted to {converted?.GetType().Name ?? "nothing"}.");
                    return null;
                }

                _Trace(() => $"Face {_FaceIndex(face)} is a cylinder with radius {cylindricalSurface.Radius()}, conversion deviation is {converter.Gap()}.");
                return cylindricalSurface.Cylinder();

            default:
                return null;
        }
    }

    const double _CylinderConversionTolerance = 1e-4;

    //--------------------------------------------------------------------------------------------------

    /*
     * Checks if an edge is straight, independent of its curve type.
     */
    bool _IsStraightEdge(TopoDS_Edge edge)
    {
        var adaptor = edge.Adaptor();
        var curveType = adaptor.GetCurveType();
        if (curveType == GeomAbs_CurveType.Line)
        {
            return true;
        }
        if (curveType is not (GeomAbs_CurveType.BSplineCurve or GeomAbs_CurveType.BezierCurve))
        {
            return false;
        }

        var vertices = edge.Vertices();
        if (vertices.Count != 2)
        {
            return false;
        }
        Pnt p1 = vertices[0].Pnt();
        Pnt p2 = vertices[1].Pnt();
        double tolerance = Math.Max(BRep_Tool.Tolerance(edge), Precision.Confusion());
        if (p1.Distance(p2) <= tolerance)
        {
            return false;
        }

        var chord = new gp_Lin(p1, new Vec(p1, p2).ToDir());
        const int sampleCount = 8;
        double first = adaptor.FirstParameter();
        double last = adaptor.LastParameter();
        for (int i = 1; i < sampleCount; i++)
        {
            var pnt = adaptor.Value(first + (last - first) * i / sampleCount);
            if (chord.Distance(pnt) > tolerance)
            {
                return false;
            }
        }
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    /*
     * Checks if an edge is a straight line parallel to the given axis direction.
     */
    bool _IsAxialLine(TopoDS_Edge edge, Dir axisDirection)
    {
        if (!_IsStraightEdge(edge))
            return false;

        var vertices = edge.Vertices();
        var chordDirection = new Vec(vertices[0].Pnt(), vertices[1].Pnt()).ToDir();
        return chordDirection.IsParallel(axisDirection, 0.001);
    }

    //--------------------------------------------------------------------------------------------------

    internal record ArcDescription(Pnt Location, double Radius, double ArcAngleRad, Ax2[] Axes)
    {
        internal static ArcDescription Create(TopoDS_Edge edge)
        {
            return Create(new BRepAdaptor_Curve(edge));
        }

        //--------------------------------------------------------------------------------------------------

        internal static ArcDescription Create(BRepAdaptor_Curve edgeAdaptor)
        {
            switch (edgeAdaptor.GetCurveType())
            {
                case GeomAbs_CurveType.Circle:
                    gp_Circ circle = edgeAdaptor.Circle();
                    var axis = circle.Position();
                    axis.Rotate(axis.Axis, edgeAdaptor.FirstParameter());
                    return new(axis.Location, circle.Radius(), edgeAdaptor.LastParameter() - edgeAdaptor.FirstParameter(), [axis]);

                case GeomAbs_CurveType.Ellipse:
                    gp_Elips ellipse = edgeAdaptor.Ellipse();
                    var ellipseAxis = ellipse.Position();

                    // Get normal of a plane on which the ellipse get a circle, this is our bend axis
                    // There are two valid solutions. As we cannot decide which is the right one,
                    // take both and compare to the bend axis calculated by the locations later.
                    double theta = Math.Acos(ellipse.MinorRadius() / ellipse.MajorRadius());
                    Ax2 axis1 = ellipseAxis.Rotated(new(ellipseAxis.Location, ellipseAxis.YDirection), theta);
                    axis1.Rotate(axis1.Axis, edgeAdaptor.FirstParameter());
                    Ax2 axis2 = ellipseAxis.Rotated(new(ellipseAxis.Location, ellipseAxis.YDirection), -theta);
                    axis2.Rotate(axis2.Axis, edgeAdaptor.FirstParameter());
                    return new(ellipseAxis.Location, ellipse.MinorRadius(), edgeAdaptor.LastParameter() - edgeAdaptor.FirstParameter(), [axis1, axis2]);

                default:
                    return null;
            }
        }

        //--------------------------------------------------------------------------------------------------

        internal Ax2 GetAxisForDirection(Dir direction)
        {
            for (int i = 1; i < Axes.Length; i++)
            {
                if (direction.IsParallel(Axes[i].Direction, 0.01))
                    return Axes[i];
            }
            return Axes[0];
        }

        //--------------------------------------------------------------------------------------------------
        
        internal SurfaceType CanShareBend(ArcDescription other)
        {
            if (!ArcAngleRad.IsEqual(other.ArcAngleRad, 0.01))
            {
                return SurfaceType.None;
            }
            if (!Axes.Any(axis1 => other.Axes.Any(axis2 => axis1.Axis.IsCoaxial(axis2.Axis, 0.01, 0.001)
                                                                 || axis1.Axis.IsCoaxial(axis2.Axis.Reversed(), 0.01, 0.001))))
            {
                return SurfaceType.None;
            }
            return Radius.IsEqual(other.Radius, 0.0001) ? SurfaceType.Bend : SurfaceType.Side;
        }
    }

    //--------------------------------------------------------------------------------------------------


    #endregion
}
