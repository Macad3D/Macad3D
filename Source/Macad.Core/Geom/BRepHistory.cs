using System;
using Macad.Occt;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using Macad.Common;

namespace Macad.Core.Geom;

/// <summary>
/// Keeps track of the modified subshapes of a shape. It allows to query the modified subshapes for a given original shape and vice versa.
/// The history stores the direct relations only. Chains of modifications are resolved when queried.
/// </summary>
public class BRepHistory
{
    readonly Dictionary<TopoDS_Shape, List<TopoDS_Shape>> _ModifiedShapes = new();
    public static readonly List<TopoDS_Shape> EmptyList = new();

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Initializes an empty instance of the BRepHistory class.
    /// </summary>
    public BRepHistory()
    {
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Initializes a new instance with the specified original shape and BRepTools history.
    /// </summary>
    public BRepHistory(TopoDS_Shape original, BRepTools_History history)
    {
        Merge(original, history);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Initializes a new instance with the specified original shapes and BRepTools history.
    /// </summary>
    public BRepHistory(IEnumerable<TopoDS_Shape> originals, BRepTools_History history)
    {
        originals.ForEach(original => Merge(original, history));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Initializes a new instance with the specified original shape and history from BRepBuilderAPI_MakeShape.
    /// </summary>
    public BRepHistory(TopoDS_Shape original, BRepBuilderAPI_MakeShape makeShape)
    {
        Merge(original, makeShape);
    }

    //--------------------------------------------------------------------------------------------------

    static bool _IsSubshapeType(TopoDS_Shape shape)
    {
        return shape.ShapeType() is TopAbs_ShapeEnum.FACE or TopAbs_ShapeEnum.EDGE or TopAbs_ShapeEnum.VERTEX;
    }

    //--------------------------------------------------------------------------------------------------

    void _Add(TopoDS_Shape original, TopoDS_Shape modified)
    {
        if (original.Equals(modified))
        {
            return;
        }

        if (!_ModifiedShapes.TryGetValue(original, out var mods))
        {
            _ModifiedShapes.Add(original, [modified]);
        }
        else if (!mods.Contains(modified))
        {
            mods.Add(modified);
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adds a modified subshape to the history. Chains of modifications are resolved when querying.
    /// </summary>
    public void AddOrUpdate(TopoDS_Shape original, TopoDS_Shape modified)
    {
        if (modified == null)
            return;

        if (!_IsSubshapeType(original))
        {
            AddOrUpdate(original.Faces(), modified);
            AddOrUpdate(original.Edges(), modified);
            AddOrUpdate(original.Vertices(), modified);
            return;
        }

        _Add(original, modified);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adds a modified subshape to the history. Chains of modifications are resolved when querying.
    /// </summary>
    public void AddOrUpdate(IEnumerable<TopoDS_Shape> original, TopoDS_Shape modified)
    {
        foreach (var shape in original)
        {
            AddOrUpdate(shape, modified);
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adds modified subshapes to the history. Chains of modifications are resolved when querying.
    /// </summary>
    public void AddOrUpdate(TopoDS_Shape original, IEnumerable<TopoDS_Shape> modified)
    {
        if (modified == null)
            return;

        var modList = modified.Where(s => s != null && _IsSubshapeType(s)).ToList();

        if (!_IsSubshapeType(original))
        {
            AddOrUpdate(original.Faces(), modList);
            AddOrUpdate(original.Edges(), modList);
            AddOrUpdate(original.Vertices(), modList);
            return;
        }

        foreach (var shape in modList)
        {
            _Add(original, shape);
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adds modified subshapes to the history. Chains of modifications are resolved when querying.
    /// </summary>
    public void AddOrUpdate(IEnumerable<TopoDS_Shape> original, IEnumerable<TopoDS_Shape> modified)
    {
        var modList = modified?.ToList();
        foreach (var shape in original)
        {
            AddOrUpdate(shape, modList);
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Removes a shape from the history. It will be removed from the list of modified shapes of all originals.
    /// </summary>
    public void Remove(TopoDS_Shape original)
    {
        if (original == null)
            return;

        foreach (var key in _ModifiedShapes.Where(kvp => kvp.Value.Contains(original)).Select(kvp => kvp.Key).ToList())
        {
            var shapes = _ModifiedShapes[key];
            shapes.Remove(original);
            if (shapes.Count == 0)
            {
                _ModifiedShapes.Remove(key);
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Updates the modified subshapes.
    /// It processes the faces, edges, and vertices of the original shapes and updates the modified
    /// subshapes accordingly.
    /// </summary>
    public void Merge(IEnumerable<TopoDS_Shape> originals, BRepBuilderAPI_MakeShape makeShape)
    {
        foreach (var original in originals)
        {
            Merge(original, makeShape);
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Updates the modified subshapes.
    /// It processes the faces, edges, and vertices of the original shape and updates the modified
    /// subshapes accordingly.
    /// </summary>
    public void Merge(TopoDS_Shape original, BRepBuilderAPI_MakeShape makeShape)
    {
        _Merge(original, makeShape.Modified, makeShape.Generated, makeShape.IsDeleted);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Updates the modified subshapes.
    /// It processes the faces, edges, and vertices of the original shape and updates the modified
    /// subshapes accordingly.
    /// </summary>
    public void Merge(TopoDS_Shape original, BRepOffset_MakeOffset makeOffset)
    {
        _Merge(original, makeOffset.Modified, makeOffset.Generated, makeOffset.IsDeleted);
    }

    //--------------------------------------------------------------------------------------------------

    void _Merge(TopoDS_Shape original, Func<TopoDS_Shape, TopTools_ListOfShape> getModified, Func<TopoDS_Shape, TopTools_ListOfShape> getGenerated, Func<TopoDS_Shape, bool> isDeleted)
    {
        __Process(original.Faces());
        __Process(original.Edges());
        __Process(original.Vertices());

        //-----

        void __Process(IEnumerable<TopoDS_Shape> shapes)
        {
            foreach (var shape in shapes)
            {
                var modList = getModified(shape);
                var genList = getGenerated(shape);
                if (modList.Size() == 0 && genList.Size() == 0)
                {
                    // Delete check can result in exception
                    try
                    {
                        if (isDeleted(shape))
                        {
                            Remove(shape);
                        }
                    }
                    catch (SEHException)
                    {
                        // That means that the algorithm has this shape not in list,
                        // so it is NOT deleted and NOT modified
                    }
                    continue;
                }
                if (modList.Size() > 0)
                {
                    AddOrUpdate(shape, modList);
                }
                if (genList.Size() > 0)
                {
                    AddOrUpdate(shape, genList);
                }
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Updates the modified subshapes.
    /// It processes the faces, edges, and vertices of the original shape and updates the modified
    /// subshapes accordingly.
    /// </summary>
    public void Merge(TopoDS_Shape original, BRepTools_History history)
    {
        bool hasModified = history.HasModified();
        bool hasGenerated = history.HasGenerated();
        bool hasRemoved = history.HasRemoved();

        __Process(original.Faces());
        __Process(original.Edges());
        __Process(original.Vertices());

        //-----

        void __Process(IEnumerable<TopoDS_Shape> shapes)
        {
            foreach (var shape in shapes)
            {
                if (hasModified)
                {
                    var modList = history.Modified(shape);
                    if (modList.Size() != 0)
                    {
                        AddOrUpdate(shape, modList);
                    }
                }

                if (hasGenerated)
                {
                    var genList = history.Generated(shape);
                    if (genList.Size() != 0)
                    {
                        AddOrUpdate(shape, genList);
                    }
                }

                if (hasRemoved)
                {
                    if (history.IsRemoved(shape))
                    {
                        Remove(shape);
                    }
                }
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    public void Merge(IEnumerable<TopoDS_Shape> originals, BRepTools_History history)
    {
        originals.ForEach(original => Merge(original, history));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Merges the modified subshapes from another BRepHistory instance into this instance.
    /// </summary>
    public void Merge(BRepHistory other)
    {
        foreach (var (original, mods) in other._ModifiedShapes)
        {
            foreach (var modified in mods)
            {
                _Add(original, modified);
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Removes all modifications which do not start at a subshape of the given shape. If operations are chained, the
    /// subshapes created by one operation are otherwise treated as originals of the next one.
    /// </summary>
    public void RestrictOriginals(TopoDS_Shape shape)
    {
        RestrictOriginals(new HashSet<TopoDS_Shape>([.. shape.Faces(), .. shape.Edges(), .. shape.Vertices()]));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Removes all modifications which do not start at one of the given subshapes.
    /// </summary>
    public void RestrictOriginals(IReadOnlySet<TopoDS_Shape> subshapes)
    {
        while (true)
        {
            // Removing an original can turn its modifications into originals
            var unrelated = GetOriginals().Where(original => !subshapes.Contains(original)).ToList();
            if (unrelated.Count == 0)
                return;

            unrelated.ForEach(original => _ModifiedShapes.Remove(original));
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Clears the modified subshapes history.
    /// </summary>
    public void Clear()
    {
        _ModifiedShapes.Clear();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Gets all original shapes, which are the shapes that are not a modification of another shape.
    /// </summary>
    /// <returns>The original shapes.</returns>
    public IEnumerable<TopoDS_Shape> GetOriginals()
    {
        var listed = new HashSet<TopoDS_Shape>();
        foreach (var (original, mods) in _ModifiedShapes)
        {
            foreach (var mod in mods)
            {
                if (!mod.Equals(original))
                {
                    listed.Add(mod);
                }
            }
        }

        return _ModifiedShapes.Keys.Where(key => !listed.Contains(key)).ToList();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Gets the original shapes for a given modified subshape.
    /// </summary>
    /// <param name="modified">The modified subshape.</param>
    /// <returns>The original shapes.</returns>
    public ISet<TopoDS_Shape> GetOriginals(TopoDS_Shape modified)
    {
        ISet<TopoDS_Shape> originals = new HashSet<TopoDS_Shape>();
        _GetOriginals(modified, originals, new HashSet<TopoDS_Shape> { modified });
        return originals;
    }

    void _GetOriginals(TopoDS_Shape modified, ISet<TopoDS_Shape> originals, ISet<TopoDS_Shape> visited)
    {
        foreach (var (original, mods) in _ModifiedShapes)
        {
            if (original.Equals(modified) || !mods.Contains(modified))
                continue;

            if (!visited.Add(original))
                continue;

            var before = originals.Count;
            _GetOriginals(original, originals, visited);
            if (originals.Count == before && !_HasPredecessor(original))
            {
                originals.Add(original);
            }
            visited.Remove(original);
        }
    }

    bool _HasPredecessor(TopoDS_Shape shape)
    {
        return _ModifiedShapes.Any(kvp => !kvp.Key.Equals(shape) && kvp.Value.Contains(shape));
    }

    //--------------------------------------------------------------------------------------------------

    List<TopoDS_Shape> _Resolve(TopoDS_Shape original, HashSet<TopoDS_Shape> visiting)
    {
        var result = new List<TopoDS_Shape>();
        if (!_ModifiedShapes.TryGetValue(original, out var mods))
            return result;



        foreach (var mod in mods)
        {
            if (mod.Equals(original) || !_ModifiedShapes.ContainsKey(mod) || !visiting.Add(mod))
            {
                __Add(mod);
                continue;
            }

            var sub = _Resolve(mod, visiting);
            visiting.Remove(mod);

            // Same type shapes are replaced by their modifications
            var type = mod.ShapeType();
            if (sub.Count == 0 || sub.All(s => s.ShapeType() != type))
            {
                __Add(mod);
            }
            sub.ForEach(__Add);
        }
        return result;

        //--------------------------------------------------------------------------------------------------

        void __Add(TopoDS_Shape shape)
        {
            if (!result.Contains(shape))
                result.Add(shape);
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Gets the modified subshapes for a given original shape.
    /// </summary>
    public IList<TopoDS_Shape> GetModified(TopoDS_Shape original)
    {
        var mods = _Resolve(original, [original]);
        return mods.Count > 0 ? mods : EmptyList;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Gets the modified subshapes for a given original shape which are of the same type.
    /// </summary>
    public IList<TopoDS_Shape> GetModifiedOfSameType(TopoDS_Shape original)
    {
        var type = original.ShapeType();
        var modsOfSameType = _Resolve(original, [original]).Where(s => s.ShapeType() == type).ToList();
        return modsOfSameType.Count > 0 ? modsOfSameType : EmptyList;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Gets the given shape together with all its modifications of the same type, including the intermediate ones
    /// which have been modified again.
    /// </summary>
    public HashSet<TopoDS_Shape> GetAllStates(TopoDS_Shape original)
    {
        var type = original.ShapeType();
        HashSet<TopoDS_Shape> states = [original];
        Queue<TopoDS_Shape> pending = new([original]);
        while (pending.TryDequeue(out var shape))
        {
            if (!_ModifiedShapes.TryGetValue(shape, out var mods))
                continue;

            foreach (var mod in mods.Where(mod => mod.ShapeType() == type && states.Add(mod)))
            {
                pending.Enqueue(mod);
            }
        }
        return states;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Gets the modified subshapes for a given list of original subshapes.
    /// </summary>
    public IList<TopoDS_Shape> GetModified(IEnumerable<TopoDS_Shape> originals)
    {
        var mods = new List<TopoDS_Shape>();
        foreach (var original in originals)
        {
            mods.AddRange(GetModified(original).Where(s => !mods.Contains(s)));
        }

        return mods.Count > 0 ? mods : EmptyList;
    }
}
