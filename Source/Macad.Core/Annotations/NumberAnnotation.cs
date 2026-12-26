using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text.RegularExpressions;
using Macad.Common.Serialization;

namespace Macad.Core.Annotations;

/// <summary>
/// What a Number shows: its label in a border.
/// </summary>
/// <param name="Label">The label.</param>
/// <param name="Border">The border shape around it.</param>
public sealed record NumberContent(string Label, BorderShape Border) : AnnotationContent;

//--------------------------------------------------------------------------------------------------

/// <summary>
/// A short label in a border shape, such as 1 or 12a, to identify a part or a step. The same label can
/// appear more than once.
/// </summary>
[SerializeType]
public sealed partial class NumberAnnotation : PointAnnotation
{
    #region Properties

    /// <summary>
    /// The label, such as 1 or 12a, without spaces around it or control characters. It is never empty: setting an empty label
    /// keeps the current one. Recorded for undo.
    /// </summary>
    [SerializeMember]
    public string Label
    {
        get { return _Label; }
        set
        {
            var label = AnnotationText.CleanLine(value)?.Trim();
            if (string.IsNullOrEmpty(label) || label == _Label)
                return;

            ChangeProperty(() => _Label = label);
        }
    }

    string _Label = "1";

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The stored name of the border shape, see <see cref="BorderShape.Name"/>. A name this version does not
    /// know is kept. Recorded for undo.
    /// </summary>
    [SerializeMember]
    public string BorderShapeName
    {
        get { return _BorderShapeName; }
        set
        {
            if (value == null || value == _BorderShapeName)
                return;

            ChangeProperty(() => _BorderShapeName = value);
        }
    }

    string _BorderShapeName = BorderShape.Circle.Name;

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Creation

    /// <summary>
    /// Creates a Number on a point, with a circle and without an offset.
    /// </summary>
    /// <param name="point">The point.</param>
    /// <param name="label">The label. An empty one becomes 1.</param>
    /// <exception cref="ArgumentNullException"><paramref name="point"/> is <c>null</c>.</exception>
    public NumberAnnotation(MeasurePoint point, string label)
        : base(point)
    {
        Label = label;
    }

    //--------------------------------------------------------------------------------------------------

    NumberAnnotation()
    {
        // needed for serialization
    }

    //--------------------------------------------------------------------------------------------------

    protected override AnnotationContent CreateContent()
    {
        return new NumberContent(_Label, BorderShape.Find(_BorderShapeName) ?? BorderShape.Circle);
    }

    #endregion

    #region Counting

    /// <summary>
    /// A plain number, or a number with one letter other than x: 2x means "twice", not part 2.
    /// </summary>
    [GeneratedRegex(@"^([0-9]+)(?:(?![xX])\p{L})?$", RegexOptions.CultureInvariant)]
    private static partial Regex _CountingLabel();

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The label of the next Number: the highest one plus 1, or 1 if there is none. Only plain numbers and
    /// numbers with one letter other than x count, anything else is ignored.
    /// </summary>
    /// <param name="annotations">The annotations of the set. Other kinds are ignored.</param>
    public static string GetNextLabel(IEnumerable<Annotation> annotations)
    {
        var highest = BigInteger.Zero;
        foreach (var annotation in annotations)
        {
            if (annotation is NumberAnnotation number && _CountingLabel().Match(number.Label) is { Success: true } match)
            {
                highest = BigInteger.Max(highest, BigInteger.Parse(match.Groups[1].Value));
            }
        }
        return (highest + 1).ToString();
    }

    #endregion
}
