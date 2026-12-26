using System.Collections.Generic;
using System.Linq;
using Macad.Core.Annotations;

namespace Macad.Test.Utils;

public static class AnnotationSetExtensions
{
    /// <summary>
    /// The annotations of a set that holds only measurements, for checking values and placements.
    /// </summary>
    public static IReadOnlyList<Measurement> Measurements(this AnnotationSet annotationSet)
    {
        return annotationSet.Annotations.Cast<Measurement>().ToList();
    }
}
