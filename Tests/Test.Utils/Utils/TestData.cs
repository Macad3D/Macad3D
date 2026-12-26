using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using Macad.Core;
using Macad.Exchange;
using Macad.Core.Topology;
using Macad.Occt;
using NUnit.Framework;
using System.Text;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Core.Shapes;

namespace Macad.Test.Utils;

public static class TestData
{
    public static string TestDataDirectory { get; }
    public static string TempDirectory { get; }
    public static string UnicodeTestString { get; } = Encoding.Unicode.GetString("[&Z&]&^&\\&"u8);

    static TestData()
    {
        TestDataDirectory = Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UnitTests");
        TempDirectory = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\.intermediate\Data\UnitTests\Temp"));
        Directory.CreateDirectory(TempDirectory);
    }

    //--------------------------------------------------------------------------------------------------

    public static bool TestDataExists(string path)
    {
        return File.Exists(Path.Combine(TestDataDirectory, path));
    }

    //--------------------------------------------------------------------------------------------------

    public static byte[] GetTestData(string path)
    {
        try
        {
            return File.ReadAllBytes(Path.Combine(TestDataDirectory, path));
        }
        catch (IOException e)
        {
            TestContext.Out.WriteLine("Test data loading failed: " + path);
            Console.WriteLine(e);
            return null;
        }
    }
                
    //--------------------------------------------------------------------------------------------------

    public static string GetTestDataText(string path)
    {
        try
        {
            return File.ReadAllText(Path.Combine(TestDataDirectory, path));
        }
        catch (IOException e)
        {
            TestContext.Out.WriteLine("Test data loading failed: " + path);
            Console.WriteLine(e);
            return null;
        }
    }

    //--------------------------------------------------------------------------------------------------

    public static string[] GetTestDataLines(string path)
    {
        try
        {
            return File.ReadAllLines(Path.Combine(TestDataDirectory, path));
        }
        catch (IOException e)
        {
            TestContext.Out.WriteLine("Test data loading failed: " + path);
            Console.WriteLine(e);
            return null;
        }
    }

    //--------------------------------------------------------------------------------------------------

    public static TopoDS_Shape GetTestDataBRep(string path)
    {
        var referenceBytes = GetTestData(path);
        Assert.That(referenceBytes, Is.Not.Null, "Reference shape file not found.");

        var shape = 
            Occt.Helper.BRepExchange.ReadAscii(referenceBytes) 
            ?? Occt.Helper.BRepExchange.ReadBinary(referenceBytes);
        Assert.That(shape, Is.Not.Null);

        return shape;
    }
        
    //--------------------------------------------------------------------------------------------------

    public static T GetTestDataSerialized<T>(string path)
    {
        var dataText = GetTestDataText(path);
        if (dataText.IsNullOrEmpty())
            return default(T);

        return Serializer.Deserialize<T>(dataText, new SerializationContext());
    }
        
    //--------------------------------------------------------------------------------------------------

    public static void LoadTestDataModel(string path)
    {
        Assert.That(Context.Current.DocumentController.OpenModel(Path.Combine(TestDataDirectory, path)), $"Model {path} could not be loaded.");
    }

    //--------------------------------------------------------------------------------------------------

    public static Body GetBodyFromBRep(string path, ShapeType shapeType=ShapeType.Solid)
    {
        if (shapeType == ShapeType.Solid)
        {
            var importer = new OpenCascadeExchanger() as IBodyImporter;
            Assert.That(importer != null);
            Assert.That(importer.DoImport(Path.Combine(TestDataDirectory, path), out var newBodies));
            Assert.That(newBodies != null);
            var body = newBodies.FirstOrDefault();
            Assert.That(body != null);
            return body;
        }
        if (shapeType == ShapeType.Mesh)
        {
            var shape = GetTestDataBRep(path);
            var mesh = Mesh.Create(shape);
            Assert.That(mesh != null);
            var body = Body.Create(mesh);
            Assert.That(body != null);
            return body;
        }
        Assert.Fail("Shape type not implemented.");
        return null;
    }

    //--------------------------------------------------------------------------------------------------

    public static void WriteTestResult(byte[] bytes, string path)
    {
        var fullPath = Path.Combine(TestDataDirectory, path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
        File.WriteAllBytes(fullPath, bytes);
    }

    //--------------------------------------------------------------------------------------------------

    public static void WriteTestResult(string text, string path)
    {
        var fullPath = Path.Combine(TestDataDirectory, path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
        File.WriteAllText(fullPath, text);
    }

    //--------------------------------------------------------------------------------------------------

    public static void WriteTestResultSerialized(object result, string path)
    {
        string testResult = Serializer.Format(Serializer.Serialize(result));
        TestData.WriteTestResult(testResult, path);
    }

    //--------------------------------------------------------------------------------------------------

    public static void DeleteTestResult(string path)
    {
        var fullPath = Path.Combine(TestDataDirectory, path);
        File.Delete(fullPath);
    }

    //--------------------------------------------------------------------------------------------------

    public static void FileCompare(byte[] bytes, string path)
    {
        var pathTestResult = Path.Combine(Path.GetDirectoryName(path), Path.GetFileNameWithoutExtension(path) + "_TestResult" + Path.GetExtension(path));

        // Save to BREP ASCII
        Assert.That(bytes, Is.Not.Null);
        Assert.That(bytes, Is.Not.Empty);
        WriteTestResult(bytes, pathTestResult);

        // Read file to compare
        var referenceBytes = GetTestData(path);
        Assert.That(referenceBytes, Is.Not.Null, "Reference file not found: " + path);

        // Compare
        Assert.That(referenceBytes.SequenceEqual(bytes));

        // Test was ok, delete result file
        DeleteTestResult(pathTestResult);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Returns the full path of a file in the temp directory. An existing file of that name is deleted,
    /// so a test always starts without leftovers of a former run.
    /// </summary>
    public static string GetTempFilePath(string fileName)
    {
        var fullPath = Path.Combine(TempDirectory, fileName);
        File.Delete(fullPath);
        return fullPath;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Changes the text of a saved model, to test files this version would not write.
    /// </summary>
    public static void ReplaceInModelFile(string fileName, string text, string replacement)
    {
        using var archive = ZipFile.Open(fileName, ZipArchiveMode.Update);
        using var stream = archive.GetEntry("Model")!.Open();
        var content = new StreamReader(stream).ReadToEnd();
        Assert.That(content, Does.Contain(text));

        stream.SetLength(0);
        stream.Write(Encoding.UTF8.GetBytes(content.Replace(text, replacement)));
    }

    //--------------------------------------------------------------------------------------------------

    public static Guid CreateGuid(int no)
    {
        Span<byte> bytes = stackalloc byte[16];
        bytes[15] = (byte)no;
        return new Guid(bytes);
    }

    //--------------------------------------------------------------------------------------------------

}