using System;
using System.Collections.Generic;
using System.Linq;
using Macad.Core.Geom;
using Macad.Occt;

namespace Macad.Core.Shapes;

/// <summary>
/// Follows the faces of tool shapes, which are cut from or fused to the source shape, through all operations. The faces
/// created in the result by these tools have no original in the source shape, so they are named by their role.
/// </summary>
sealed class ToolFaceTracker
{
    List<(TopoDS_Shape Face, string Name, int Index)> _Faces = new();

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adds the faces with the given role. Faces which are already known keep their role.
    /// </summary>
    public void Add(IEnumerable<TopoDS_Shape> faces, string name, int index)
    {
        foreach (var face in faces)
        {
            if (face.ShapeType() == TopAbs_ShapeEnum.FACE && !_Faces.Any(known => known.Face.IsSame(face)))
            {
                _Faces.Add((face, name, index));
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Replaces the faces with their modifications.
    /// </summary>
    public void Update(BRepBuilderAPI_MakeShape algo)
    {
        List<(TopoDS_Shape, string, int)> faces = new();
        foreach (var (face, name, index) in _Faces)
        {
            var modified = algo.Modified(face).ToList();
            if (modified.Count == 0)
            {
                faces.Add((face, name, index));
                continue;
            }

            faces.AddRange(modified.Select(modifiedFace => (modifiedFace, name, index)));
        }

        _Faces = faces;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Names the subshapes of the result. New edges are identified by their adjacent faces.
    /// </summary>
    /// <param name="name">Base name for the subshapes which are modifications of the source shape.</param>
    /// <param name="customStep">Additional naming step, executed after the tool faces have been named.</param>
    public void CreateSubshapeNames(string name, NamedSubshapes namedSubshapes, BRepHistory history, TopoDS_Shape sourceShape, TopoDS_Shape resultShape, 
                                    Action<SubshapeNamingStage> customStep = null)
    {
        history.RestrictOriginals(sourceShape);

        var naming = new SubshapeNaming(namedSubshapes);
        naming.Add(name, 1, history, resultShape)
              .Custom(_NameFaces)
              .Custom(customStep ?? (_ => { }))
              .IdentifyByAdjacentFaces([sourceShape])
              .RemoveBijective();
        naming.Apply();
    }

    //--------------------------------------------------------------------------------------------------

    void _NameFaces(SubshapeNamingStage stage)
    {
        var resultFaces = stage.ResultShape.Faces();
        foreach (var (face, name, index) in _Faces)
        {
            if (resultFaces.ContainsSame(face) && !stage.Names.ContainsKey(face))
            {
                stage.SetName(face, name, [], index);
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

}
