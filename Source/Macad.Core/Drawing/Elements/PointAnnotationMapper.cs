using Macad.Core.Annotations;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// Projects an annotation that is no measurement into the plane of a drawing (ADR 0007). Its point and its
/// position are projected; what is shown there has a fixed size on paper.
/// </summary>
internal static class PointAnnotationMapper
{
    /// <summary>
    /// Creates the drawing elements of an annotation.
    /// </summary>
    /// <param name="annotation">The annotation. A Broken one is drawn from its last position.</param>
    /// <param name="projection">The projection of the drawing; the elements' points are the local x and y of it.</param>
    /// <returns>What the annotation shows and its leader. The leader is null if the element covers the point in
    /// this view. Both are null for a kind that is not drawn.</returns>
    public static (AnnotationElement Element, AnnotationLeader Leader) Map(PointAnnotation annotation, Ax3 projection)
    {
        var content = annotation.Evaluate().Geometry.Content; // This also finds the point again
        var plane = new Pln(projection);
        var point = plane.Parameters(annotation.Point.LastKnownPosition);
        var position = plane.Parameters(annotation.Point.LastKnownPosition.Translated(annotation.Offset));

        AnnotationElement element = content switch
        {
            SymbolContent symbol => new SymbolElement(position, symbol.Symbol, symbol.Border),
            NumberContent number => new NumberElement(position, number.Label, number.Border),
            NoteContent note => new NoteElement(position, note.Lines, note.HasBox),
            PointReferenceContent => new PointReferenceElement(position),
            _ => null
        };
        return (element, element?.GetLeaderEnd(point) is { } end ? new AnnotationLeader(point, end) : null);
    }
}
