using Macad.Common;
using Macad.Occt;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace Macad.Core.Shapes;

/// <summary>
/// Manages named subshapes for a shape, providing storage and querying capabilities.
/// A named subshape can represent a face, edge, or vertex with an associated name and optional source information.
/// </summary>
public class NamedSubshapes : IEnumerable<NamedSubshapes.NamedSubshape>
{
    #region NamedSubshape Class

    /// <summary>
    /// Represents a single named subshape with type, name, index, shape geometry, and optional sources.
    /// </summary>
    [DebuggerDisplay($"{{Type,nq}}-{{Name,nq}}-{{Index,nq}}-{{Sources?.Length}} [{{Shape,nq}}]")]
    public class NamedSubshape
    {
        public SubshapeType Type;
        public string Name;
        public int Index;
        public TopoDS_Shape Shape;
        public TopoDS_Shape[] Sources;

        /// <summary>
        /// Checks if this named subshape has the same name, type, index, and sources as another.
        /// Used for deduplication when adding new subshapes.
        /// </summary>
        public bool IsSameName(NamedSubshape other)
        {
            if (Type != other.Type || Name != other.Name || Index != other.Index)
                return false;

            if (Sources == null)
                return other.Sources == null;

            if (Sources.Length != other.Sources.Length)
                return false;

            return Sources.ContainsAll(other.Sources);
        }
    }

    #endregion

    #region Fields

    readonly List<NamedSubshape> _Items = new();

    #endregion

    #region Public Methods

    /// <summary>
    /// Adds a named subshape to the collection. If a subshape with the same name, type, and index already exists,
    /// it will be replaced. Uses IsSameName() for deduplication.
    /// </summary>
    public void Add(string name, TopoDS_Shape shape, int index, TopoDS_Shape[] sources = null)
    {
        if (shape == null)
            return;

        var newItem = new NamedSubshape()
        {
            Type = SubshapeTypeHelper.GetType(shape),
            Name = name,
            Index = index,
            Shape = shape,
            Sources = sources
        };

        // Update shape if type/name/index already exists
        var sameIndex = _Items.FindIndex(ns => ns.IsSameName(newItem));
        if (sameIndex >= 0)
        {
            _Items[sameIndex] = newItem;
        }
        else
        {
            _Items.Add(newItem);
        }
    }

    /// <summary>
    /// Adds named subshapes from a source shape by enumerating all faces, edges, and vertices.
    /// All subshapes are given the same base name with indices appended.
    /// </summary>
    public void AddFromShape(string name, TopoDS_Shape sourceShape)
    {
        if (sourceShape == null)
            return;

        __Add(sourceShape.Faces());
        __Add(sourceShape.Edges());
        __Add(sourceShape.Vertices());

        void __Add(IList shapes)
        {
            for (var index = 0; index < shapes.Count; index++)
            {
                Add(name, shapes[index] as TopoDS_Shape, index);
            }
        }
    }

    /// <summary>
    /// Adds named subshapes from multiple source shapes. Each source shape gets an index appended to the name,
    /// and all its subshapes are enumerated with their own indices.
    /// </summary>
    public void AddAll(string name, IEnumerable<TopoDS_Shape> sourceShapes)
    {
        var index = 0;
        foreach (var shape in sourceShapes)
        {
            AddFromShape($"{name}{index}.", shape);
            index++;
        }
    }

    /// <summary>
    /// Adds named subshapes from a source shape using a BRepBuilderAPI_MakeShape operation.
    /// Tracks which subshapes were modified or deleted by the operation.
    /// Modified subshapes are added under the same name with their index.
    /// Unmodified subshapes (not deleted) are added as-is.
    /// </summary>
    public void AddFromMakeShape(string name, TopoDS_Shape sourceShape, BRepBuilderAPI_MakeShape makeShape)
    {
        if (sourceShape == null || makeShape == null)
            return;

        __ProcessShapes(sourceShape.Faces());
        __ProcessShapes(sourceShape.Edges());
        __ProcessShapes(sourceShape.Vertices());

        void __ProcessShapes(IEnumerable<TopoDS_Shape> shapes)
        {
            var index = 0;
            foreach (var shape in shapes)
            {
                var modifiedShapes = makeShape.Modified(shape).ToList();
                if (modifiedShapes.Any())
                {
                    foreach (var modifiedShape in modifiedShapes)
                    {
                        Add(name, modifiedShape, index);
                    }
                }
                else if (!makeShape.IsDeleted(shape))
                {
                    Add(name, shape, index);
                }
                index++;
            }
        }
    }

    /// <summary>
    /// Clears all named subshapes from the collection.
    /// </summary>
    public void Clear()
    {
        _Items.Clear();
    }

    /// <summary>
    /// Finds the first named subshape that matches the given shape using IsSame() comparison.
    /// Returns null if no match is found.
    /// </summary>
    public NamedSubshape FindByShape(TopoDS_Shape shape)
    {
        if (shape == null)
            return null;

        var index = _Items.FindIndex(ns => ns.Shape.IsSame(shape));
        return index >= 0 ? _Items[index] : null;
    }

    /// <summary>
    /// Finds the first named subshape matching the given name and index.
    /// Returns null if no match is found.
    /// </summary>
    public NamedSubshape FindByName(SubshapeType type, string name, int index)
    {
        var foundIndex = FindIndexByName(type, name, index);
        return foundIndex >= 0 ? _Items[foundIndex] : null;
    }

    /// <summary>
    /// Returns a read-only list of all named subshapes.
    /// </summary>
    public IReadOnlyList<NamedSubshape> GetAll()
    {
        return _Items.AsReadOnly();
    }

    /// <summary>
    /// Finds the named subshape with the given type, name and index whose sources match the given shapes.
    /// </summary>
    public NamedSubshape FindByName(SubshapeType type, string name, int index, IReadOnlyCollection<TopoDS_Shape> sources)
    {
        return _Items.FirstOrDefault(ns => ns.Type == type
                                           && ns.Name == name
                                           && ns.Index == index
                                           && ns.Sources != null
                                           && ns.Sources.Length == sources.Count
                                           && ns.Sources.ContainsAll(sources)
                                           && sources.ContainsAll(ns.Sources));
    }

    /// <summary>
    /// Finds all named subshapes with the given type, name and index, which have exactly one source in each of the
    /// given sets.
    /// </summary>
    public List<NamedSubshape> FindBySourceSets(SubshapeType type, string name, int index, IReadOnlyCollection<IReadOnlySet<TopoDS_Shape>> sourceSets)
    {
        return _Items.Where(ns => ns.Type == type
                                  && ns.Name == name
                                  && ns.Index == index
                                  && ns.Sources != null
                                  && ns.Sources.Length == sourceSets.Count
                                  && ns.Sources.All(source => sourceSets.Any(set => set.Contains(source)))
                                  && sourceSets.All(set => ns.Sources.Count(set.Contains) == 1))
                     .ToList();
    }

    /// <summary>
    /// Finds the index of the first named subshape matching the given predicate.
    /// Returns -1 if no match is found.
    /// </summary>
    public int IndexOf(Predicate<NamedSubshape> predicate)
    {
        return _Items.FindIndex(predicate);
    }

    /// <summary>
    /// Finds the index of the first named subshape matching the given type, name, and index.
    /// Returns -1 if no match is found.
    /// </summary>
    public int FindIndexByName(SubshapeType type, string name, int index)
    {
        return _Items.FindIndex(ns => ns.Type == type && ns.Name == name && ns.Index == index && ns.Sources == null);
    }

    /// <summary>
    /// Gets the total number of named subshapes.
    /// </summary>
    public int Count => _Items.Count;

    /// <summary>
    /// Gets the named subshape at the specified index.
    /// </summary>
    public NamedSubshape this[int index] => _Items[index];

    #endregion

    #region IEnumerable Support

    public IEnumerator<NamedSubshape> GetEnumerator()
    {
        return _Items.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    #endregion
}
