using System.Collections.Generic;
using System.Linq;
using Macad.Common.Serialization;
using Macad.Core.Annotations;
using Macad.Occt;

namespace Macad.Test.Utils;

/// <summary>
/// A minimal annotation that is no measurement, with any number of points, also none. It draws a pole of a
/// given height at its first point and lines from there to the other points.
/// </summary>
[SerializeType]
public sealed class TestAnnotation : Annotation
{
    [SerializeMember]
    public List<MeasurePoint> Points { get; private set; } = new();

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public double Height
    {
        get { return _Height; }
        set { ChangeProperty(() => _Height = value); }
    }

    double _Height = 5;

    //--------------------------------------------------------------------------------------------------

    public TestAnnotation(params MeasurePoint[] points)
    {
        Points.AddRange(points);
    }

    //--------------------------------------------------------------------------------------------------

    TestAnnotation()
    {
        // needed for serialization
    }

    //--------------------------------------------------------------------------------------------------

    public override IEnumerable<MeasureReference> References
    {
        get { return Points; }
    }

    //--------------------------------------------------------------------------------------------------

    protected override void SetReference(int index, MeasureReference reference)
    {
        // The list is shared with the copies for undo
        Points = new(Points) { [index] = (MeasurePoint)reference };
    }

    //--------------------------------------------------------------------------------------------------

    protected override (AnnotationState State, MeasureReferenceState Reason) ReadReferences()
    {
        return CombineStates(Points.Select(point => point.Resolve(out Pnt _)).ToArray());
    }

    //--------------------------------------------------------------------------------------------------

    protected override AnnotationResult CreateResult(AnnotationState state, MeasureReferenceState reason)
    {
        if (Points.Count == 0)
            return new AnnotationResult(state, reason, null);

        var first = Points[0].LastKnownPosition;
        var top = first.Translated(new Vec(0, 0, _Height));
        var segments = new List<AnnotationSegment> { new(first, top, AnnotationLineKind.Leader) };
        segments.AddRange(Points.Skip(1).Select(point => new AnnotationSegment(first, point.LastKnownPosition, AnnotationLineKind.Leader)));
        return new AnnotationResult(state, reason, new AnnotationGeometry(segments, [first], top));
    }
}
