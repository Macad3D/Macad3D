using Macad.Occt;
using System.Collections.Generic;
using System.Linq;

namespace Macad.Core.Shapes;

public abstract class BooleanBase : ModifierBase
{
    public override ShapeType ShapeType
    {
        get { return ShapeType.Solid; }
    }

    //--------------------------------------------------------------------------------------------------

    protected virtual bool SimplifyResult => false;

    //--------------------------------------------------------------------------------------------------

    #region Make

    protected override bool MakeInternal(MakeFlags flags)
    {
        BRep = null;
        ClearSubshapeLists();

        if (Operands.Count < 2)
        {
            Messages.Error("Boolean operations need at least two operand shapes.");
            return false;
        }

        var shapeA = GetOperandBRep(0);
        if (shapeA == null)
            return false;

        List<TopoDS_Shape> shapeList = [shapeA];
        for (int operandIndex = 1; operandIndex < Operands.Count; operandIndex++)
        {
            var shapeB = GetOperandBRep(operandIndex);
            if (shapeB == null)
                return false;

            shapeList.Add(shapeB);
        }

        var resultShape = MakeBoolean(shapeList, out var sectionEdges);
        if (resultShape == null)
        {
            return false;
        }

        var naming = new SubshapeNaming(NamedSubshapes);
        naming.Add("Boolean", 1, History, resultShape)
              .IdentifyByAdjacentFaces(shapeList, preferredEdges: sectionEdges)
              .RemoveBijective();
        naming.Apply();
        BRep = resultShape;

        return base.MakeInternal(flags);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Performs the boolean operation.
    /// The default implementation uses the algorithm created by <see cref="CreateAlgoApi"/>,
    /// which treats all tool shapes as one group.
    /// </summary>
    /// <param name="shapes">All input shapes, the arguments followed by the tools.</param>
    /// <param name="sectionEdges">Receives the edges created by intersecting the faces of the input shapes.</param>
    /// <returns>The result shape, or null if the operation failed.</returns>
    protected virtual TopoDS_Shape MakeBoolean(List<TopoDS_Shape> shapes, out List<TopoDS_Shape> sectionEdges)
    {
        sectionEdges = null;

        var shapeListArgs = new TopTools_ListOfShape();
        shapeListArgs.Append(shapes[0]);

        var shapeListTools = new TopTools_ListOfShape();
        for (int index = 1; index < shapes.Count; index++)
        {
            shapeListTools.Append(shapes[index]);
        }

        var algo = CreateAlgoApi();
        algo.SetArguments(shapeListArgs);
        algo.SetTools(shapeListTools);
        algo.Build();
        if (!algo.IsDone())
        {
            Messages.Error("Boolean operation failed.");
            return null;
        }

        if (SimplifyResult)
        {
            algo.SimplifyResult(true, true);
        }

        var resultShape = algo.Shape();
        if (resultShape == null)
        {
            return null;
        }

        History.Merge(shapes, algo.History());
        sectionEdges = algo.SectionEdges().ToList();
        return resultShape;
    }

    //--------------------------------------------------------------------------------------------------

    protected abstract BRepAlgoAPI_BooleanOperation CreateAlgoApi();

    //--------------------------------------------------------------------------------------------------

    #endregion

}