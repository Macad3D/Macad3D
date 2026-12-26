using Macad.Core.Annotations;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// Places Numbers. Each one counts on from the highest one in the set and takes over the last border shape.
/// </summary>
public sealed class NumberTool : PointAnnotationTool
{
    protected override string ToolName => "Number";

    //--------------------------------------------------------------------------------------------------

    protected override PointAnnotation CreateAnnotation(MeasurePoint point)
    {
        return new NumberAnnotation(point, NumberAnnotation.GetNextLabel(TargetSet.Annotations))
        {
            BorderShapeName = InteractiveContext.Current.EditorState.LastNumberBorderShape
        };
    }
}
