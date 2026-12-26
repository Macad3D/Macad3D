using Macad.Core.Annotations;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// Places Point references, each with a single click, since they are always on their point.
/// </summary>
public sealed class PointReferenceTool : PointAnnotationTool
{
    protected override string ToolName => "Point Reference";

    //--------------------------------------------------------------------------------------------------

    protected override PointAnnotation CreateAnnotation(MeasurePoint point)
    {
        return new PointReference(point);
    }
}
