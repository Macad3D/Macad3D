using Macad.Common;
using Macad.Core;
using Macad.Core.Shapes;
using Macad.Occt;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using static Macad.Interaction.ToggleSubshapesAction;

namespace Macad.Test.Utils;

public static class SubshapeReferenceCompare
{
    /// <summary>
    /// Checks that every face and edge of the shape yields a reference that is
    /// not a raw index into the shape's own subshape list, and that resolves
    /// back to a valid subshape.
    /// </summary>
    public static bool CheckReferences(Shape shape, bool allowSelfReferencing, bool allowNonInterned, out int indexBasedReferences)
    {
        var brep = shape.GetBRep();
        Assert.That(brep, Is.Not.Null, "Shape has no BRep");

        indexBasedReferences = 0;
        List<SubshapeReference> references = new();
        List<TopoDS_Shape> subshapes = [.. brep.Faces(), .. brep.Edges(), .. brep.Vertices()];
        bool result = _GetReferences(shape, brep.Faces(), references);
        result &= _GetReferences(shape, brep.Edges(), references);
        result &= _GetReferences(shape, brep.Vertices(), references);
        result &= _CheckReferences(shape, references, allowNonInterned, ref indexBasedReferences);
        result &= _CheckSelfResolving(shape, subshapes, references);

        return result;
    }

    //--------------------------------------------------------------------------------------------------

    static bool _GetReferences(Shape shape, IEnumerable<TopoDS_Shape> subshapes, List<SubshapeReference> references)
    {
        bool result = true;
        int msgCountBefore = Context.Current.MessageHandler.MessageItems.Count(mi => mi.Text.Contains("Circular reference"));
        foreach (var subshape in subshapes)
        {
            var reference = shape.GetSubshapeReference(subshape);
            references.Add(reference);
            int msgCountAfter = Context.Current.MessageHandler.MessageItems.Count(mi => mi.Text.Contains("Circular reference"));
            if (msgCountAfter > msgCountBefore)
            {
                TestContext.Out.WriteLine($"Circular reference found: {reference}.");
                msgCountBefore = msgCountAfter;
                result = false;
            }
        }

        return result;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Checks that each reference leads back to the subshape it was taken from, and not to another one.
    /// </summary>
    static bool _CheckSelfResolving(Shape shape, List<TopoDS_Shape> subshapes, List<SubshapeReference> references)
    {
        bool result = true;
        for (int i = 0; i < subshapes.Count; i++)
        {
            var found = shape.FindSubshape(references[i], null);
            if (found is { Count: 1 } && !found[0].IsSame(subshapes[i]))
            {
                TestContext.Out.WriteLine($"Reference resolved to a different subshape: {references[i]}");
                result = false;
            }
        }
        return result;
    }

    //--------------------------------------------------------------------------------------------------

    static bool _CheckReferenceSources(Shape shape, IEnumerable<SubshapeReference> references)
    {
        bool result = true;
        var referenceList = references.ToList();

        foreach (var reference in referenceList)
        {
            if (referenceList.Count(r => r.Equals(reference)) > 1)
            {
                TestContext.Out.WriteLine($"Duplicate reference found: {reference}");
                result = false;
            }

            if (shape != null)
            {
                // Check that all references can be resolved back to a valid subshape.
                var found = shape.FindSubshape(reference, null);
                if (found == null || found.Count == 0)
                {
                    TestContext.Out.WriteLine($"Reference could not be resolved: {reference}");
                    result = false;
                }
                else if (found.Count > 1)
                {
                    TestContext.Out.WriteLine($"Reference resolved to more than one subshape: {reference}");
                    result = false;
                }
            }
        }

        return result;
    }

    //--------------------------------------------------------------------------------------------------

    static bool _CheckReferences(Shape shape, IEnumerable<SubshapeReference> references, bool allowNonInterned, ref int indexBasedReferences)
    {
        bool result = true;
        var referenceList = references.ToList();

        foreach (var reference in referenceList)
        {
            if(referenceList.Count(r => r.Equals(reference)) > 1)
            {
                TestContext.Out.WriteLine($"Duplicate reference found: {reference}");
                result = false;
            }

            if (reference.Name.IsNullOrEmpty() && reference.Sources == null)
            {
                TestContext.Out.WriteLine($"Raw index reference found: {reference}");
                indexBasedReferences++;
            }
            else
            {
                if (!allowNonInterned && shape != null && shape.Guid.Equals(reference.ShapeId))
                {
                    if (!ReferenceEquals(reference.Name, string.IsInterned(reference.Name)))
                    {
                        TestContext.Out.WriteLine($"Name not interned: {reference}");
                        result = false;
                    }
                }
            }

            if (reference.Sources != null)
            {
                // Check for duplicates
                if (reference.Sources.Distinct().Count() != reference.Sources.Length)
                {
                    TestContext.Out.WriteLine($"Duplicate sources found: {reference})");
                    result = false;
                }

                // We do not check the sources themselves, we only check that they exist.
                result &= _CheckReferenceSources(null, reference.Sources);
            }

            if (shape != null)
            {
                // Check for circular references in the source chain
                if (reference.Sources is { Length: > 0 })
                {
                    if (CheckForCircularReferences(reference))
                    {
                        result = false;
                    }
                }

                // Check that all references can be resolved back to a valid subshape.
                var found = shape.FindSubshape(reference, null);
                if (found == null || found.Count == 0)
                {
                    TestContext.Out.WriteLine($"Reference could not be resolved: {reference}");
                    result = false;
                }
                else if (found.Count > 1)
                {
                    TestContext.Out.WriteLine($"Reference resolved to more than one subshape: {reference}");
                    result = false;
                }
                else
                {
                    // The subshape must be oriented as it is in the resulting shape
                    var brep = shape.GetBRep();
                    var expected = brep.Faces().Cast<TopoDS_Shape>().Concat(brep.Edges()).FirstSameOrDefault(found[0]);
                    if (expected != null && expected.Orientation() != found[0].Orientation())
                    {
                        TestContext.Out.WriteLine($"Reference resolved to a subshape with wrong orientation: {reference}");
                        result = false;
                    }
                }
            }
        }

        return result;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Checks if a reference has a circular dependency in its Sources chain.
    /// A circular reference exists when following the Sources leads back to a reference
    /// already encountered in the current chain, which would create an endless loop.
    /// </summary>
    public static bool CheckForCircularReferences(SubshapeReference reference)
    {
        if (reference?.Sources == null || reference.Sources.Length == 0)
        {
            return false;
        }

        HashSet<string> visitedInPath = new();
        string referenceIdentity = GetReferenceIdentity(reference);
        visitedInPath.Add(referenceIdentity);

        return _CheckForCircularReferences(reference, visitedInPath);
    }

    static bool _CheckForCircularReferences(SubshapeReference reference, HashSet<string> visitedInPath)
    {
        if (reference?.Sources == null || reference.Sources.Length == 0)
        {
            return false;
        }

        foreach (var source in reference.Sources)
        {
            string sourceIdentity = GetReferenceIdentity(source);

            // Check if this source was already visited in the current chain
            if (visitedInPath.Contains(sourceIdentity))
            {
                TestContext.Out.WriteLine($"Circular reference detected: {reference} references {source}, which was already encountered in the chain");
                return true;
            }

            // Add this source to the path and recurse
            visitedInPath.Add(sourceIdentity);
            bool hasCircular = _CheckForCircularReferences(source, visitedInPath);
            // Always remove after checking to allow the same reference in different branches
            visitedInPath.Remove(sourceIdentity);

            if (hasCircular)
            {
                return true;
            }
        }

        return false;
    }

    static string GetReferenceIdentity(SubshapeReference reference)
    {
        // Include Name in identity since references with same ShapeId:Type:Index but different Names
        // are different derivations (e.g., F-Form-1 vs F-Form-1(E-seg-0))
        // For sources, we use a simple hash of the reference string representation
        return reference.ToString();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Sorts all source lists in the reference string, including nested ones.
    /// </summary>
    static string _NormalizeSourceOrder(string reference)
    {
        int start = reference.IndexOf('(');
        if (start < 0)
            return reference;

        List<string> sources = [];
        int depth = 0;
        int sourceStart = start + 1;
        for (int i = sourceStart; i < reference.Length; i++)
        {
            if (depth == 0 && (reference[i] == '|' || reference[i] == ')'))
            {
                sources.Add(_NormalizeSourceOrder(reference[sourceStart..i]));
                sourceStart = i + 1;
            }
            else if (reference[i] == '(')
            {
                depth++;
            }
            else if (reference[i] == ')')
            {
                depth--;
            }
        }

        sources.Sort(string.CompareOrdinal);
        return $"{reference[..start]}({string.Join('|', sources)})";
    }

    //--------------------------------------------------------------------------------------------------

    public static bool CompareReferences(Shape shape, string referenceFile)
    {
        string resultFile = referenceFile + "_TestResult.txt";
        TestData.DeleteTestResult(resultFile);

        bool result = true;

        Dictionary<string, Bnd_Box> subshapes = [];
        foreach (var face in shape.GetBRep().Faces())
        {
            var currentSubshape = shape.GetSubshapeReference(face);
            var bb = face.BoundingBox();
            bb.SetGap(0);
            subshapes.Add(currentSubshape.ToString(), bb);
        }
        foreach (var edge in shape.GetBRep().Edges())
        {
            var currentSubshape = shape.GetSubshapeReference(edge);
            BRepLib.BuildCurve3d(edge);
            var bb = edge.BoundingBox();
            bb.SetGap(0);
            subshapes.Add(currentSubshape.ToString(), bb);
        }

        var expectedList = TestData.GetTestDataSerialized<Dictionary<string, Bnd_Box>>(referenceFile + ".txt");
        if (expectedList == null)
        {
            TestData.WriteTestResultSerialized(subshapes, referenceFile + "_TestResult.txt");
            TestContext.Out.WriteLine("Reference file not found: " + referenceFile);
            return false;
        }

        // The order of the sources is not stable between runs
        expectedList = expectedList.ToDictionary(kvp => _NormalizeSourceOrder(kvp.Key), kvp => kvp.Value);

        foreach (var (subshape, bndBox) in subshapes)
        {
            var reference = _NormalizeSourceOrder(subshape);
            if (!expectedList.TryGetValue(reference, out var expectedBox))
            {
                result = false;
                TestContext.Out.WriteLine($"Unexpected subshape reference found: {reference} / {bndBox.ToRoundedString()}");
                continue;
            }

            if (!expectedBox.IsSameBounds(bndBox))
            {
                result = false;
                TestContext.Out.WriteLine($"Bounds do not match for reference: {reference}. Bounds: {bndBox.ToRoundedString()}. Expected: {expectedBox?.ToRoundedString()}");
                continue;
            }

            expectedList.Remove(reference);
        }

        if (expectedList.Count > 0)
        {
            result = false;
            foreach (var (reference, bndBox) in expectedList)
            {
                TestContext.Out.WriteLine($"Missing subshape reference: {reference}. Bounds: {bndBox.ToRoundedString()}");
            }
        }

        if (!result)
        {
            TestData.WriteTestResultSerialized(subshapes, resultFile);
        }

        return result;
    }

    //--------------------------------------------------------------------------------------------------

}
