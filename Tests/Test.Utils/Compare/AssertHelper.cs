using Macad.Common;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Shapes;
using Macad.Occt;
using Macad.Occt.Helper;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Macad.Core.Topology;

namespace Macad.Test.Utils;

//--------------------------------------------------------------------------------------------------

public static class AssertHelper
{
    public static void IsSameModel(Shape shape, string brepFile, ModelCompare.CompareFlags flags = ModelCompare.CompareFlags.CompareProperties)
    {
        Assert.That(ModelCompare.CompareShape(shape, brepFile, flags), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    public static void IsSameModel(TopoDS_Shape shape, string brepFile, ModelCompare.CompareFlags flags = ModelCompare.CompareFlags.CompareProperties)
    {
        Assert.That(ModelCompare.CompareShape(shape, brepFile, flags), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    public static void IsSameModel2D(Shape shape, string brepFile)
    {
        Assert.That(ModelCompare.CompareShape2D(shape, brepFile), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    public static void IsSameModel2D(TopoDS_Shape shape, string brepFile)
    {
        Assert.That(ModelCompare.CompareShape2D(shape, brepFile), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    public static void IsMade(Shape shape, Shape.MakeFlags flags = Shape.MakeFlags.None)
    {
        Assert.That(shape.Make(flags), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    public static void IsSameViewport(string referenceFilename, double tolerance = 0.05)
    {
        if (Context.Current.WorkspaceController.NeedsRedraw || Context.Current.WorkspaceController.NeedsImmediateRedraw)
            Context.Current.WorkspaceController.Invalidate(!Context.Current.WorkspaceController.NeedsRedraw, true);

        var fullPath = Path.Combine(TestData.TestDataDirectory, referenceFilename);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

        var (width, height) = Context.Current.WorkspaceController.ViewportLayoutManager.GetSize();

        // Get screenshot
        var screenshot = new Image_AlienPixMap();
        screenshot.InitZero(Image_Format.RGB, (ulong)width, (ulong)height);
        V3d_View view = Context.Current.WorkspaceController.ViewportLayoutManager.V3dComposerView ?? Context.Current.ViewportController.V3dView;
        view.ToPixMap(screenshot, (int)width, (int)height);

        // Load Reference
        var refshot = new Image_AlienPixMap();
        if (!refshot.Load(new TCollection_AsciiString(fullPath + ".png")))
        {
            // Save test result
            Assert.That(screenshot.Save(new TCollection_AsciiString(fullPath + "_TestResult.png")), Is.True, "Test result could not be saved.");
            Assert.Fail("Inconclusive: Reference image file could not be loaded: " + fullPath);
            return;
        }

        // Diff
        var differ = new Image_Diff();
        Assert.That(differ.Init(refshot, screenshot, false), Is.True, "Images comparison init failed");
        differ.SetColorTolerance(tolerance);
        differ.SetBorderFilterOn(false);
        var result = differ.Compare();
        if (result != 0)
        {
            // Save test result
            Assert.That(screenshot.Save(new TCollection_AsciiString(fullPath + "_TestResult.png")), Is.True, "Test result could not be saved.");
            Assert.That(differ.SaveDiffImage(new TCollection_AsciiString(fullPath + "_Difference.png")), Is.True, "Difference image could not be saved.");

            Assert.That(result, Is.EqualTo(0), "The resulted image differs: " + fullPath);
            return;
        }

        // Equality
        // Test was ok, delete result file if any left
        TestData.DeleteTestResult(fullPath + "_TestResult.png");
        TestData.DeleteTestResult(fullPath + "_Difference.png");
    }

    //--------------------------------------------------------------------------------------------------

    public static void IsSameFile(string originalPath, string testResultPath, int skipBytes = 0)
    {
        Debug.Assert(originalPath != testResultPath);

        // Read file to compare
        var testPathBytes = TestData.GetTestData(testResultPath);
        Assert.That(testPathBytes, Is.Not.Null, "Test file not found: " + testResultPath);
        var testPathSpan = testPathBytes.AsSpan(skipBytes);
        var referenceBytes = TestData.GetTestData(originalPath);
        Assert.That(referenceBytes, Is.Not.Null, "Reference file not found: " + originalPath);
        var referenceSpan = testPathBytes.AsSpan(skipBytes);

        // Compare
        Assert.That(referenceSpan.SequenceEqual(testPathSpan));

        TestData.DeleteTestResult(testResultPath);
    }

    //--------------------------------------------------------------------------------------------------

    public static void IsSameFile(string originalPath, MemoryStream testResultStream, int skipBytes = 0)
    {
        var resultFileName = Path.Combine(Path.GetDirectoryName(originalPath), Path.GetFileNameWithoutExtension(originalPath) + "_TestResult" + Path.GetExtension(originalPath));
        TestData.DeleteTestResult(resultFileName);

        var refFilePath = originalPath;
        int variation = 1;
        while (true)
        {
            string message = "";
            var referenceBytes = TestData.GetTestData(refFilePath);
            if (referenceBytes == null)
            {
                message = "Reference file not found: " + refFilePath;
            }
            else
            {
                if (referenceBytes.Skip(skipBytes).SequenceEqual(testResultStream.ToArray().Skip(skipBytes)))
                {
                    TestContext.Out.WriteLine($"File is same: {refFilePath}");
                    return;
                }

                TestContext.Out.WriteLine($"File not same: {refFilePath}");

                // Check for variants
                refFilePath = Path.Combine(Path.GetDirectoryName(originalPath), Path.GetFileNameWithoutExtension(originalPath) + $"_Var{variation++}" + Path.GetExtension(originalPath));
                if (TestData.TestDataExists(refFilePath))
                {
                    continue;
                }
            }

            TestData.WriteTestResult(testResultStream.ToArray(), resultFileName);
            Assert.Fail(message);
            break;
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Flags]
    public enum TextCompareFlags
    {
        None = 0,
        IgnoreFloatPrecision = 1 << 0
    }

    //--------------------------------------------------------------------------------------------------

    public static void IsSameTextFile(string originalPath, string testResultPath, TextCompareFlags flags = TextCompareFlags.None)
    {
        Debug.Assert(originalPath != testResultPath);

        // Read file to compare
        var testLines = TestData.GetTestDataLines(testResultPath);
        Assert.That(testLines, Is.Not.Null, "Test file not found: " + testResultPath);
        var refLines = TestData.GetTestDataLines(originalPath);
        Assert.That(refLines != null, "Reference file not found: " + originalPath);

        IsSameText(refLines, testLines, flags);

        TestData.DeleteTestResult(testResultPath);
    }

    //--------------------------------------------------------------------------------------------------

    public static void IsSameTextFile(string originalPath, MemoryStream testResultStream, TextCompareFlags flags = TextCompareFlags.None)
    {
        var resultFileName = Path.Combine(Path.GetDirectoryName(originalPath), Path.GetFileNameWithoutExtension(originalPath) + "_TestResult" + Path.GetExtension(originalPath));
        TestData.DeleteTestResult(resultFileName);

        var testLines = new List<string>();
        testResultStream.Position = 0;
        using (StreamReader sr = new StreamReader(testResultStream))
        {
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                testLines.Add(line);
            }
        }

        var refFilePath = originalPath;
        int variation = 1;
        while (true)
        {
            string message;
            var refLines = TestData.GetTestDataLines(refFilePath);
            if (refLines == null)
            {
                message = "Reference file not found: " + originalPath;
            }
            else
            {
                if (_IsSameText(refLines, testLines.ToArray(), flags, out message))
                {
                    TestContext.Out.WriteLine($"File is same: {refFilePath}");
                    return;
                }

                TestContext.Out.WriteLine($"File not same: {refFilePath} because {message}");

                // Check for variants
                refFilePath = Path.Combine(Path.GetDirectoryName(originalPath), Path.GetFileNameWithoutExtension(originalPath) + $"_Var{variation++}" + Path.GetExtension(originalPath));
                if (TestData.TestDataExists(refFilePath))
                {
                    continue;
                }
            }

            TestData.WriteTestResult(testResultStream.ToArray(), resultFileName);
            Assert.Fail(message);
            break;
        }
    }

    //--------------------------------------------------------------------------------------------------

    public static void IsSameText(byte[] referenceBytes, byte[] testBytes, TextCompareFlags flags = TextCompareFlags.None)
    {
        var refLines = Encoding.Default.GetString(referenceBytes).Split('\n');
        var testLines = Encoding.Default.GetString(testBytes).Split('\n');

        if (!_IsSameText(refLines, testLines, flags, out string message))
        {
            Assert.Fail(message);
        }
    }

    //--------------------------------------------------------------------------------------------------

    public static void IsSameText(string[] refLines, string[] testLines, TextCompareFlags flags = TextCompareFlags.None)
    {
        if (!_IsSameText(refLines, testLines, flags, out string message))
        {
            Assert.Fail(message);
        }
    }

    //--------------------------------------------------------------------------------------------------

    static readonly string _FloatChars = "0123456789.+-Ee";

    public static bool _IsSameText(string[] refLines, string[] testLines, TextCompareFlags flags, out string message)
    {
        int __FindFrontBorderOfFloat(string line, int startindex)
        {
            int index = startindex;
            while (index > 0)
            {
                if (!_FloatChars.Contains(line[index]))
                    break;
                index--;
            }

            return index + 1;
        }

        //--------------------------------------------------------------------------------------------------

        int __FindBackBorderOfFloat(string line, int startindex)
        {
            int length = line.Length;
            int index = startindex;
            while (index < length)
            {
                if (!_FloatChars.Contains(line[index]))
                    break;
                index++;
            }

            return index - 1;
        }

        //--------------------------------------------------------------------------------------------------

        bool __TryGetFloatValue(string line, int col, out double result, out int endPos)
        {
            if (!_FloatChars.Contains(line[col]) && col > 0)
            {
                // When we have a difference because of precision, it is at the end of the float string.
                // Check one character backwards if the number is one digit shorter than the reference.
                col--;
            }

            if (_FloatChars.Contains(line[col]))
            {
                int startPos = __FindFrontBorderOfFloat(line, col-1);
                endPos = __FindBackBorderOfFloat(line, col+1);
                if (startPos <= endPos)
                {
                    return double.TryParse(line.Substring(startPos, endPos - startPos + 1), NumberStyles.Any, CultureInfo.InvariantCulture, out result);
                }
            }
            result = 0;
            endPos = col;
            return false;
        }

        //--------------------------------------------------------------------------------------------------

        // Compare
        if (refLines.Length != testLines.Length)
        {
            message = $"Expected line count: {refLines.Length} but was: {testLines.Length}";
            return false;
        }

        for (int i = 0; i < testLines.Length; i++)
        {
            var testLine = testLines[i];
            var refLine = refLines[i];
            if (testLine == refLine)
                continue;

            for (int testCol = 0, refCol = 0; testCol < testLine.Length; testCol++, refCol++)
            {
                if (refCol < refLine.Length && testLine[testCol] == refLine[refCol])
                    continue;

                if (flags.HasFlag(TextCompareFlags.IgnoreFloatPrecision))
                {
                    double testValue, refValue;
                    int newTestEnd, newRefEnd;
                    if (__TryGetFloatValue(testLine, testCol, out testValue, out newTestEnd)
                        && __TryGetFloatValue(refLine, refCol, out refValue, out newRefEnd))
                    {
                        if (testValue.IsEqual(refValue, testValue.Abs() * 0.0001))
                        {
                            testCol = newTestEnd + 1;
                            refCol = newRefEnd + 1;
                            continue;
                        }
                    }
                }

                message = $"File differs at line {i + 1} at position {testCol}.";
                return false;
            }
        }

        message = "";
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    public static void IsSameImage(string refFilePath, string resultFilePath, double tolerance = 0.05)
    {
        // Load Result
        Assert.That(File.Exists(resultFilePath));

        var bytes = File.ReadAllBytes(resultFilePath);
        Assert.That(bytes.Length, Is.Not.Zero);

        var resultImage = new Image_AlienPixMap();
        Assert.That(PixMapHelper.LoadFromMemory(resultImage, bytes, resultFilePath));

        // Load Reference
        var refImage = new Image_AlienPixMap();
        if (!refImage.Load(new TCollection_AsciiString(refFilePath)))
        {
            // Save test result
            Assert.Fail("Inconclusive: Reference image file could not be loaded: " + refFilePath);
            return;
        }

        // Diff
        var diffFilePath = Path.Combine(Path.GetDirectoryName(refFilePath), Path.GetFileNameWithoutExtension(refFilePath) + "_Difference.png");
        var differ = new Image_Diff();
        Assert.That(differ.Init(refImage, resultImage, false), Is.True, "Images comparison init failed");
        differ.SetColorTolerance(tolerance);
        differ.SetBorderFilterOn(false);
        var result = differ.Compare();
        if (result != 0)
        {
            Assert.That(differ.SaveDiffImage(new TCollection_AsciiString(diffFilePath)), Is.True, "Difference image could not be saved.");
            Assert.That(result, Is.EqualTo(0), "The resulted image differs: " + resultFilePath);
            return;
        }

        differ.Dispose();
        resultImage.Clear();
        resultImage.Dispose();

        // Equality
        // Test was ok, delete result file if any left
        File.Delete(resultFilePath);
        File.Delete(diffFilePath);
    }

    //--------------------------------------------------------------------------------------------------

    public static void IsSameColor(Quantity_Color actual, Color expected)
    {
        var expectedQuantity = expected.ToQuantityColor();
        Assert.That(actual.Red(), Is.EqualTo(expectedQuantity.Red()).Within(1e-6), "Red");
        Assert.That(actual.Green(), Is.EqualTo(expectedQuantity.Green()).Within(1e-6), "Green");
        Assert.That(actual.Blue(), Is.EqualTo(expectedQuantity.Blue()).Within(1e-6), "Blue");
    }

    //--------------------------------------------------------------------------------------------------

    public static void IsWatertight(TopoDS_Shape shape)
    {
        if (shape.ShapeType() == TopAbs_ShapeEnum.COMPOUND)
        {
            foreach (var solid in shape.Solids())
            {
                IsWatertight(solid);
                return;
            }
        }

        Assert.That(shape.ShapeType() == TopAbs_ShapeEnum.SOLID, $"Shapetype is not solid, but {shape.ShapeType()}");

        BRepCheck_Analyzer analyzer = new(shape);
        Assert.That(analyzer.IsValid(), $"Shape is not valid");

        IsManifold(shape);
    }

    //--------------------------------------------------------------------------------------------------

    public static void IsWatertight(Shape shape)
    {
        IsWatertight(shape.GetBRep());
    }

    //--------------------------------------------------------------------------------------------------

    static void IsManifold(TopoDS_Shape shape)
    {
        TopTools_IndexedDataMapOfShapeListOfShape edgeFaceMap = new();
        TopExp.MapShapesAndAncestors(shape, TopAbs_ShapeEnum.EDGE, TopAbs_ShapeEnum.FACE, edgeFaceMap);

        var list = shape.Edges();
        for (var index = 0; index < list.Count; index++)
        {
            var edge = list[index];
            var faceList = edgeFaceMap.FindFromKey(edge);
            Assert.That(faceList.Extent(), Is.LessThanOrEqualTo(2), $"Non-manifold edge found: {index}");
        }
    }

    //--------------------------------------------------------------------------------------------------

    public static void IsManifold(Shape shape)
    {
        IsManifold(shape.GetBRep());
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Checks that there is a complete 1:1 relationship between the subshapes of the modifier and its predecessor:
    /// all references are taken over from the source, and each source reference leads to exactly one subshape.
    /// </summary>
    public static void HasSameSubshapeReferencesAsSource(ModifierBase shape)
    {
        var source = (Shape)shape.Predecessor;
        var sourceReferences = __GetReferences(source);
        Assert.That(sourceReferences, Is.Not.Empty);
        Assert.That(__GetReferences(shape), Is.EquivalentTo(sourceReferences));

        var found = new HashSet<TopoDS_Shape>();
        foreach (var reference in sourceReferences)
        {
            var subshapes = shape.FindSubshape(reference, null);
            Assert.That(subshapes, Is.Not.Null, reference.ToString());
            Assert.That(subshapes, Has.Count.EqualTo(1), reference.ToString());
            Assert.That(shape.GetSubshapeReference(subshapes[0]), Is.EqualTo(reference));
            Assert.That(found.Add(subshapes[0]), Is.True, $"Subshape found by more than one reference: {reference}");
        }

        //--------------------------------------------------------------------------------------------------

        static List<SubshapeReference> __GetReferences(Shape shape)
        {
            var brep = shape.GetBRep();
            return brep.Faces().Cast<TopoDS_Shape>()
                       .Concat(brep.Edges())
                       .Concat(brep.Vertices())
                       .Select(subshape => shape.GetSubshapeReference(brep, subshape))
                       .ToList();
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Checks that each vertex of the source sketch leads to the corresponding vertices of all copies. The expected vertices
    /// are the start and end vertices of the copied edges.
    /// </summary>
    /// <param name="expectedCounts">Expected count of copies for each vertex of the source, in ascending order.</param>
    public static void AreSourceVerticesFoundInCopies(ModifierBase shape, int[] expectedCounts)
    {
        var source = (Shape)shape.Predecessor;
        var sourceBRep = source.GetBRep();
        var resultVertices = shape.GetBRep().Vertices();

        // Collect the vertices of the copied edges
        var expected = sourceBRep.Vertices().ToDictionary(vertex => (TopoDS_Shape)vertex, _ => new HashSet<TopoDS_Shape>());
        foreach (var edge in sourceBRep.Edges())
        {
            var (first, last) = __GetVertices(edge);
            foreach (var copy in shape.FindSubshape(source.GetSubshapeReference(sourceBRep, edge), null) ?? [])
            {
                var (copyFirst, copyLast) = __GetVertices(copy.ToEdge());
                expected[first].Add(copyFirst);
                expected[last].Add(copyLast);
            }
        }

        Assert.Multiple(() =>
        {
            Assert.That(expected.Values.Select(vertices => vertices.Count).Order(), Is.EqualTo(expectedCounts), "Unexpected count of copies.");

            foreach (var (vertex, expectedVertices) in expected)
            {
                var reference = source.GetSubshapeReference(sourceBRep, vertex);
                var found = shape.FindSubshape(reference, null) ?? [];
                Assert.That(found, Is.EquivalentTo(expectedVertices), reference.ToString());
                Assert.That(found.All(resultVertices.ContainsSame), reference.ToString());
            }
        });

        //--------------------------------------------------------------------------------------------------

        static (TopoDS_Vertex, TopoDS_Vertex) __GetVertices(TopoDS_Edge edge)
        {
            TopoDS_Vertex first = new(), last = new();
            TopExp.Vertices(edge, first, last);
            return (first, last);
        }
    }

    //--------------------------------------------------------------------------------------------------

    public static void HasValidSubshapeReferences(Shape shape, bool allowSelfReferencing=false, bool allowNonInterned=false, int allowedIndexBased=0)
    {
        bool isValid = SubshapeReferenceCompare.CheckReferences(shape, allowSelfReferencing, allowNonInterned, out int indexBasedReferences);
        Assert.That(isValid, Is.True, "Subshape contains invalid references.");
        Assert.That(indexBasedReferences, Is.EqualTo(allowedIndexBased), "Subshape contains more or less index based references.");
    }

    //--------------------------------------------------------------------------------------------------

    public static void IsSameSubshapeReferences(Shape shape, string referenceFile)
    {
        Assert.That(SubshapeReferenceCompare.CompareReferences(shape, referenceFile), "Subshape references do not match.");
    }

    //--------------------------------------------------------------------------------------------------

    public static void AreSubshapeReferencesStableAfterChange(Shape shape, Action applyChange, bool checkVertices = true)
    {
        bool stable = SubshapeReferenceStabilityCheck.CheckReferencesAfterChange(shape, applyChange, out string summary, checkVertices);
        TestContext.Out.WriteLine(summary);
        Assert.That(stable, Is.True, "Subshape references did not survive the distance change.");
    }

    //--------------------------------------------------------------------------------------------------

    public static void CheckReferenceSurvivesReload(Body target, SubshapeReference[] refs)
    {
        Assert.That(SubshapeReferenceStabilityCheck.CheckReferenceSurvivesReload(target, refs));
    }

    //--------------------------------------------------------------------------------------------------

}