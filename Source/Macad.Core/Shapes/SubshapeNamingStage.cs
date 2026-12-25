using System;
using System.Collections.Generic;
using System.Linq;
using Macad.Common;
using Macad.Core.Geom;
using Macad.Occt;

namespace Macad.Core.Shapes;

/// <summary>
/// A single modification in <see cref="SubshapeNaming"/>. Provides the reusable steps to identify subshapes.
/// Steps which are only useful for a specific shape should be implemented there, using <see cref="Custom"/>.
/// </summary>
public sealed class SubshapeNamingStage
{
    #region Properties

    public string Name { get; }
    public int Index { get; }
    public BRepHistory History { get; }
    public TopoDS_Shape ResultShape { get; }

    /// <summary>
    /// The names collected so far, including those of prior modifications.
    /// </summary>
    public NamedSubshapeUtils.ShapeNameDictionary Names { get; }

    //--------------------------------------------------------------------------------------------------

    readonly List<TopoDS_Shape> _ResultSubshapes;
    readonly HashSet<TopoDS_Face> _CapFaces = new();

    //--------------------------------------------------------------------------------------------------

    internal SubshapeNamingStage(string name, int index, BRepHistory history, TopoDS_Shape resultShape, NamedSubshapeUtils.ShapeNameDictionary names)
    {
        Name = name;
        Index = index;
        History = history;
        ResultShape = resultShape;
        Names = names;
        _ResultSubshapes = resultShape == null ? null : [.. resultShape.Faces(), .. resultShape.Edges()];
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Naming

    /// <summary>
    /// Sets the name of a subshape, replacing an existing one.
    /// </summary>
    /// <param name="index">Index of the name, if it should differ from the index of the modification.</param>
    public void SetName(TopoDS_Shape shape, string name, IEnumerable<TopoDS_Shape> sources, int? index = null)
    {
        Names[shape] = new(name, index ?? Index, [.. sources]);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Executes a step which is specific to the calling shape.
    /// </summary>
    public SubshapeNamingStage Custom(Action<SubshapeNamingStage> step)
    {
        step(this);
        return this;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Names all faces and edges which have a face or edge as original in the history.
    /// </summary>
    internal void NameModifiedShapes()
    {
        foreach (var originalShape in History.GetOriginals().Where(s => s.ShapeType() is TopAbs_ShapeEnum.EDGE or TopAbs_ShapeEnum.FACE))
        {
            bool originalExistsInDict = Names.ContainsKey(originalShape);

            foreach (var modifiedShape in History.GetModified(originalShape))
            {
                // Otherwise we would end up with a shape referencing itself, which leads to infinite loops
                if (originalShape.IsSame(modifiedShape))
                    continue;

                // Skip if the shape is not in the result
                if(_ResultSubshapes?.ContainsSame(modifiedShape) == false)
                    continue;

                var modifiedShapeKey = Names.Keys.FirstSameOrDefault(modifiedShape);

                // Is the current shape already in the modifiedShapeMap?
                if (originalExistsInDict)
                {
                    // If the shape comes from the current algo, replace it.
                    var currentShapeValue = Names[originalShape];
                    if (currentShapeValue.Index == Index)
                    {
                        Names[modifiedShape] = currentShapeValue;
                        Names.Remove(originalShape);
                        originalExistsInDict = false;
                        continue;
                    }

                    // The current shape comes from a prior algo, so we reference it.
                    if (modifiedShapeKey != null)
                    {
                        // Already exists, so we merge the sources
                        var modifiedShapeValue = Names[modifiedShapeKey];
                        // Collect the indices of all sources, so that the name doesn't depend on their order
                        modifiedShapeValue.Index |= currentShapeValue.Index | Index;
                        if (!modifiedShapeValue.Sources.Contains(originalShape))
                        {
                            modifiedShapeValue.Sources.Add(originalShape);
                        }
                        Names[modifiedShapeKey] = modifiedShapeValue;
                    }
                    else
                    {
                        Names[modifiedShape] = new(Name, currentShapeValue.Index | Index, [originalShape]);
                    }
                    continue;
                }

                // Check if the shape already exists in the modifiedShapeMap
                if (modifiedShapeKey != null)
                {
                    // If the shape already exists in the modifiedShapeMap, we update its index and sources
                    var existingValue = Names[modifiedShapeKey];
                    existingValue.Index |= Index;
                    if (!existingValue.Sources.Contains(originalShape) && !originalShape.Equals(modifiedShapeKey))
                    {
                        existingValue.Sources.Add(originalShape);
                    }
                    Names[modifiedShapeKey] = existingValue;
                    continue;
                }

                Names[modifiedShape] = new(Name, Index, [originalShape]);
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Swept shapes

    /// <summary>
    /// Names the start and end faces of a swept shape and their edges.
    /// </summary>
    /// <param name="first">Shape containing the faces at the start.</param>
    /// <param name="last">Shape containing the faces at the end.</param>
    /// <param name="profileEdges">Edges of the profile which was swept.</param>
    /// <param name="matchBySweptFaces">Edges which do not share their geometry with a profile edge are identified by the face
    /// swept from the profile edge.</param>
    public SubshapeNamingStage NameCaps(TopoDS_Shape first, TopoDS_Shape last, IList<TopoDS_Edge> profileEdges, bool matchBySweptFaces = false)
    {
        return NameCaps(first?.Faces() ?? [], last?.Faces() ?? [], profileEdges, matchBySweptFaces);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Names the start and end faces of a swept shape and their edges.
    /// </summary>
    /// <param name="first">Faces at the start.</param>
    /// <param name="last">Faces at the end.</param>
    /// <param name="profileEdges">Edges of the profile which was swept.</param>
    /// <param name="matchBySweptFaces">Edges which do not share their geometry with a profile edge are identified by the face
    /// swept from the profile edge.</param>
    public SubshapeNamingStage NameCaps(IEnumerable<TopoDS_Shape> first, IEnumerable<TopoDS_Shape> last, IList<TopoDS_Edge> profileEdges, bool matchBySweptFaces = false)
    {
        _NameCapFaces("First", first, profileEdges, matchBySweptFaces);
        _NameCapFaces("Last", last, profileEdges, matchBySweptFaces);
        return this;
    }

    //--------------------------------------------------------------------------------------------------

    void _NameCapFaces(string name, IEnumerable<TopoDS_Shape> faces, IList<TopoDS_Edge> profileEdges, bool matchBySweptFaces)
    {
        foreach (var face in faces)
        {
            if (face.ShapeType() == TopAbs_ShapeEnum.FACE)
            {
                _CapFaces.Add(face.ToFace());
            }

            HashSet<TopoDS_Shape> sources = new();

            foreach (var edge in face.Edges())
            {
                var profileEdge = profileEdges.FirstPartnerOrDefault(edge);
                bool isPartner = profileEdge != null;
                if (profileEdge == null && matchBySweptFaces)
                {
                    profileEdge = profileEdges.FirstOrDefault(
                        candidate => History.GetModified(candidate)
                                            .Any(m => m.ShapeType() == TopAbs_ShapeEnum.FACE && m.Edges().ContainsSame(edge)));
                }

                // Only add if the edge is not the same
                if (profileEdge == null || profileEdge.IsSame(edge))
                    continue;

                if (_ResultSubshapes?.ContainsSame(edge) != false)
                {
                    SetName(edge, name, [profileEdge]);
                }
                if (isPartner)
                {
                    sources.Add(profileEdge);
                }
            }

            // Closed shapes don't have these faces in the result, but they may have their edges
            if (_ResultSubshapes?.ContainsSame(face) == false)
                continue;

            if (Names.TryGetValue(face, out var faceName))
            {
                faceName.Name = name;
                faceName.Sources.UnionWith(sources);
            }
            else
            {
                SetName(face, name, sources);
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Names the edges between the faces swept from the profile edges by referencing the two faces they are connecting.
    /// The swept faces are identified via the history, the edges are not. Faces named by <c>NameCaps</c> are left out.
    /// </summary>
    public SubshapeNamingStage NameSweptEdges(IList<TopoDS_Edge> profileEdges)
    {
        HashSet<TopoDS_Face> sweptFaces = profileEdges.SelectMany(edge => History.GetModified(edge))
                                                      .Where(shape => shape.ShapeType() == TopAbs_ShapeEnum.FACE)
                                                      .Select(shape => shape.ToFace())
                                                      .ToHashSet();
        _CapFaces.ForEach(face => sweptFaces.Remove(face));

        var edgeMap = new TopTools_IndexedDataMapOfShapeListOfShape(1);
        TopExp.MapShapesAndAncestors(ResultShape, TopAbs_ShapeEnum.EDGE, TopAbs_ShapeEnum.FACE, edgeMap);

        foreach (var edge in sweptFaces.SelectMany(face => face.Edges()).Distinct().ToList())
        {
            if (!edgeMap.Contains(edge))
                continue;

            var adjacentFaces = edgeMap.FindFromKey(edge).ToList().Select(face => face.ToFace()).Distinct().ToList();
            if (!adjacentFaces.All(sweptFaces.Contains))
                continue;

            if (Names.TryGetValue(edge, out var edgeName))
            {
                if (adjacentFaces.Count > 1)
                {
                    edgeName.Sources.UnionWith(adjacentFaces);
                }
                continue;
            }

            // A single face is connected to itself by a seam edge, or it has a degenerated edge, e.g. at the pole of a revolved shape
            SetName(edge, Name, adjacentFaces);
        }

        return this;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Identification by topology

    /// <summary>
    /// Maps edges between two modified faces to the source edge between the originals of these faces, as long as this
    /// relation is unambiguous. This is needed for algorithms which create new edges by intersecting the modified faces
    /// without reporting them.
    /// The relation is also added to the history, since references to the source edge are resolved with it.
    /// </summary>
    public SubshapeNamingStage MapIntersectionEdges(TopoDS_Shape sourceShape)
    {
        var sourcePairs = sourceShape.Solids().SelectMany(EdgeAlgo.GetEdgesByFacePair).ToList();

        // Translate the result faces to their originals, multiple results may lead to the same originals
        List<(TopoDS_Shape Face1, TopoDS_Shape Face2, List<TopoDS_Edge> Edges)> resultPairs = new();
        foreach (var (face1, face2, edges) in ResultShape.Solids().SelectMany(EdgeAlgo.GetEdgesByFacePair))
        {
            var original1 = __GetOriginalFace(face1);
            var original2 = __GetOriginalFace(face2);
            if (original1 == null || original2 == null)
                continue;

            var known = resultPairs.Find(pair => __IsSamePair(pair.Face1, pair.Face2, original1, original2));
            if (known.Edges != null)
            {
                known.Edges.AddRange(edges);
            }
            else
            {
                resultPairs.Add((original1, original2, [.. edges]));
            }
        }

        foreach (var (original1, original2, edges) in resultPairs)
        {
            if (edges.Count != 1 || _HasOriginal(edges[0], TopAbs_ShapeEnum.EDGE))
                continue;

            var sourcePair = sourcePairs.Find(pair => __IsSamePair(pair.Face1, pair.Face2, original1, original2));
            if (sourcePair.Edges?.Count == 1 && History.GetModified(sourcePair.Edges[0]).Count == 0)
            {
                History.AddOrUpdate(sourcePair.Edges[0], edges[0]);
                SetName(edges[0], Name, [sourcePair.Edges[0]]);
            }
        }

        return this;

        //--------------------------------------------------------------------------------------------------

        TopoDS_Shape __GetOriginalFace(TopoDS_Face face)
        {
            var originals = History.GetOriginals(face);
            return originals.Count == 1 && originals.First().ShapeType() == TopAbs_ShapeEnum.FACE ? originals.First() : null;
        }

        static bool __IsSamePair(TopoDS_Shape a1, TopoDS_Shape a2, TopoDS_Shape b1, TopoDS_Shape b2)
        {
            return a1.IsSame(b1) && a2.IsSame(b2) || a1.IsSame(b2) && a2.IsSame(b1);
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Names faces and edges which are not identified yet by referencing their adjacent faces.
    /// </summary>
    /// <param name="sourceShapes">Shapes used as input of the modification. Subshapes which are taken over from them are left out.</param>
    /// <param name="preferredEdges">If a face has some of these edges, only the adjacent faces at these edges are referenced.</param>
    public SubshapeNamingStage IdentifyByAdjacentFaces(IEnumerable<TopoDS_Shape> sourceShapes, IEnumerable<TopoDS_Shape> preferredEdges = null)
    {
        var sources = sourceShapes.ToList();
        HashSet<TopoDS_Shape> sourceSubshapes = [.. sources.SelectMany(s => s.Faces()), .. sources.SelectMany(s => s.Edges())];
        HashSet<TopoDS_Shape> preferred = [.. preferredEdges ?? []];

        foreach (var shape in _ResultSubshapes)
        {
            if (Names.ContainsKey(shape) || sourceSubshapes.Contains(shape))
                continue;

            // A face or edge may be generated from a vertex, which does not give it a name
            if (_HasOriginal(shape, TopAbs_ShapeEnum.FACE) || _HasOriginal(shape, TopAbs_ShapeEnum.EDGE))
                continue;

            if (shape.ShapeType() == TopAbs_ShapeEnum.FACE)
            {
                var face = shape.ToFace();
                var edges = face.Edges();
                if (edges.Any(preferred.Contains))
                {
                    edges = edges.Where(preferred.Contains).ToList();
                }

                HashSet<TopoDS_Shape> adjacentFaces = new();
                foreach (var adjacentFace in edges.Select(edge => FaceAlgo.FindConnectedFace(ResultShape, face, edge)).WhereNotNull())
                {
                    // Prevent circular references
                    if (Names.TryGetValue(adjacentFace, out var adjacentName) && adjacentName.Sources.Remove(shape))
                        continue;

                    adjacentFaces.Add(adjacentFace);
                }
                SetName(shape, Name, adjacentFaces);
            }
            else
            {
                var (face1, face2) = EdgeAlgo.FindAdjacentFaces(ResultShape, shape.ToEdge());
                if (face1 == null)
                    continue;

                SetName(shape, Name, face2 == null || face1.IsSame(face2) ? [face1] : [face1, face2]);
            }
        }

        return this;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Names edges of wires which are not identified yet, e.g. round joins at corners, by referencing
    /// the originals of their two adjacent edges.
    /// </summary>
    public SubshapeNamingStage IdentifyByAdjacentEdges()
    {
        foreach (var wire in ResultShape.Wires())
        {
            var edges = wire.Edges();
            foreach (var edge in edges)
            {
                // Corner edges may have the original vertex as original, but no original edge
                if (Names.ContainsKey(edge) || _HasOriginal(edge, TopAbs_ShapeEnum.EDGE))
                    continue;

                var adjacentOriginals = edges.Where(other => !other.IsSame(edge) && EdgeAlgo.FindSharedVertex(edge, other) != null)
                                             .SelectMany(other => History.GetOriginals(other))
                                             .Where(original => original.ShapeType() == TopAbs_ShapeEnum.EDGE)
                                             .Distinct()
                                             .ToList();
                if (adjacentOriginals.Count == 2)
                {
                    SetName(edge, Name, adjacentOriginals);
                }
            }
        }

        return this;
    }

    //--------------------------------------------------------------------------------------------------

    bool _HasOriginal(TopoDS_Shape shape, TopAbs_ShapeEnum type)
    {
        return History.GetOriginals(shape).Any(original => original.ShapeType() == type);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Cleanup

    /// <summary>
    /// Shapes which are a 1:1 replacement of a shape named by a prior modification take over its name.
    /// Shapes which are split or merged keep the name given by this modification.
    /// </summary>
    public SubshapeNamingStage KeepNamesOfReplaced()
    {
        var usedSources = Names.Values
                               .Where(shapeName => shapeName.Name == Name && (shapeName.Index & Index) != 0)
                               .SelectMany(shapeName => shapeName.Sources)
                               .GroupBy(source => source)
                               .ToDictionary(group => group.Key, group => group.Count());

        foreach (var (shape, shapeName) in Names.ToList())
        {
            if (shapeName.Name != Name || (shapeName.Index & Index) == 0 || shapeName.Sources.Count != 1)
                continue;

            var source = shapeName.Sources.First();
            if (source.ShapeType() != shape.ShapeType()
                || usedSources[source] != 1
                || !Names.TryGetValue(source, out var sourceName))
            {
                continue;
            }

            Names.Remove(source);
            Names[shape] = sourceName;
            foreach (var other in Names.Values)
            {
                if (other.Sources.Remove(source))
                {
                    other.Sources.Add(shape);
                }
            }
        }

        return this;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Removes the names of all shapes which have a 1:1 relationship to their source shape.
    /// A modified shape which has exactly one source, and that source is used exactly once across all modifications,
    /// is considered bijective. The name of the source can be used directly by forwarding to the predecessor.
    /// </summary>
    public SubshapeNamingStage RemoveBijective()
    {
        HashSet<TopoDS_Shape> uniqueInputs = Names.Where(kvp => kvp.Value.Index == Index)
                                                  .SelectMany(kvp => kvp.Value.Sources.Where(source => kvp.Key.ShapeType() == source.ShapeType()))
                                                  .GroupBy(source => source)
                                                  .Where(group => group.Count() == 1)
                                                  .Select(group => group.Key)
                                                  .ToHashSet();

        foreach (var (modifiedShape, shapeName) in Names.ToList())
        {
            if (shapeName.Name != Name
                || shapeName.Index != Index
                || shapeName.Sources.Count != 1)
            {
                continue;
            }

            var source = shapeName.Sources.First();
            if (modifiedShape.ShapeType() != source.ShapeType() || !uniqueInputs.Contains(source))
                continue;

            // Remove the name and replace all references to the modified shape with its source shape
            Names.Remove(modifiedShape);
            foreach (var other in Names.Values)
            {
                if (other.Sources.Remove(modifiedShape))
                {
                    other.Sources.Add(source);
                }
            }
        }

        return this;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}
