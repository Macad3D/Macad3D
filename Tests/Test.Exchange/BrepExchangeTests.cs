using System.IO;
using System.Linq;
using Macad.Test.Utils;
using Macad.Core;
using Macad.Occt;
using Macad.Occt.Helper;
using NUnit.Framework;
using Macad.Exchange;

namespace Macad.Test.Exchange;

[TestFixture]
public class BrepExchangeTests
{
    [SetUp]
    public void Setup()
    {
        Context.InitWithDefault();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AsciiReadWrite()
    {
        var originalBytes = TestData.GetTestData(@"SourceData\Brep\ImprintRingFace.brep");
        Assert.That(originalBytes, Is.Not.Null);

        // Read in
        var originalShape = BRepExchange.ReadAscii(originalBytes);
        Assert.That(originalShape, Is.Not.Null);
        Assert.That(originalShape.ShapeType(), Is.EqualTo(TopAbs_ShapeEnum.COMPOUND));

        // Write out
        var writtenBytes = BRepExchange.WriteAscii(originalShape, false);
        Assert.That(writtenBytes, Is.Not.Null);
        Assert.That(writtenBytes.Length, Is.EqualTo(4900).Within(50)); // due to some slight differences (e.g. +/-0)

        // Re-read in
        var rereadShape = BRepExchange.ReadAscii(writtenBytes);
        Assert.That(rereadShape, Is.Not.Null);
        Assert.That(rereadShape.ShapeType(), Is.EqualTo(TopAbs_ShapeEnum.COMPOUND));
        Assert.That(_HasTriangulation(rereadShape), Is.False, "HasTriangulation");

        Assert.That(ModelCompare.CompareShape(rereadShape, @"SourceData\Brep\ImprintRingFace"), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BinaryReadWrite()
    {
        var originalBytes = TestData.GetTestData(@"SourceData\Brep\ImprintRingFace.brep");
        Assert.That(originalBytes, Is.Not.Null);

        // Read in as ASCII
        var originalShape = BRepExchange.ReadAscii(originalBytes);
        Assert.That(originalShape, Is.Not.Null);
        Assert.That(originalShape.ShapeType(), Is.EqualTo(TopAbs_ShapeEnum.COMPOUND));

        // Write out
        var writtenBytes = BRepExchange.WriteBinary(originalShape, false);
        Assert.That(writtenBytes, Is.Not.Null);
        Assert.That(writtenBytes.Length, Is.EqualTo(7222));

        // Re-read in
        var rereadShape = BRepExchange.ReadBinary(writtenBytes);
        Assert.That(rereadShape, Is.Not.Null);
        Assert.That(rereadShape.ShapeType(), Is.EqualTo(TopAbs_ShapeEnum.COMPOUND));
        Assert.That(_HasTriangulation(rereadShape), Is.False, "HasTriangulation");

        Assert.That(ModelCompare.CompareShape(rereadShape, @"SourceData\Brep\ImprintRingFace"), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AsciiTriangulation()
    {
        var originalBytes = TestData.GetTestData(@"SourceData\Brep\Motor-c.brep");
        Assert.That(originalBytes, Is.Not.Null);

        // Read in
        var originalShape = BRepExchange.ReadAscii(originalBytes);
        Assert.That(originalShape, Is.Not.Null);
        Assert.That(originalShape.ShapeType(), Is.EqualTo(TopAbs_ShapeEnum.COMPOUND));

        // Write out with triangulation
        var writtenBytes = BRepExchange.WriteAscii(originalShape, true);
        Assert.That(writtenBytes, Is.Not.Null);
        Assert.That(writtenBytes.Length, Is.EqualTo(2584000).Within(1000)); // due to some slight differences (e.g. +/-0)

        // Re-read in with triangulation
        var rereadShape = BRepExchange.ReadAscii(writtenBytes);
        Assert.That(rereadShape, Is.Not.Null);
        Assert.That(rereadShape.ShapeType(), Is.EqualTo(TopAbs_ShapeEnum.COMPOUND));
        Assert.That(_HasTriangulation(rereadShape), Is.True, "HasTriangulation");
        Assert.That(ModelCompare.CompareShape(rereadShape, @"SourceData\Brep\Motor-c"), Is.True);

        // Write out w/o triangulation
        writtenBytes = BRepExchange.WriteAscii(originalShape, false);
        Assert.That(writtenBytes, Is.Not.Null);
        Assert.That(writtenBytes.Length, Is.EqualTo(1118000).Within(1000)); // due to some slight differences (e.g. +/-0)

        // Re-read in w/o triangulation
        rereadShape = BRepExchange.ReadAscii(writtenBytes);
        Assert.That(rereadShape, Is.Not.Null);
        Assert.That(rereadShape.ShapeType(), Is.EqualTo(TopAbs_ShapeEnum.COMPOUND));
        Assert.That(_HasTriangulation(rereadShape), Is.False, "HasTriangulation");
        Assert.That(ModelCompare.CompareShape(rereadShape, @"SourceData\Brep\Motor-c"), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BinaryTriangulation()
    {
        var originalBytes = TestData.GetTestData(@"SourceData\Brep\Motor-c.brep");
        Assert.That(originalBytes, Is.Not.Null);

        // Read in
        var originalShape = BRepExchange.ReadAscii(originalBytes);
        Assert.That(originalShape, Is.Not.Null);
        Assert.That(originalShape.ShapeType(), Is.EqualTo(TopAbs_ShapeEnum.COMPOUND));

        // Write out with triangulation
        var writtenBytes = BRepExchange.WriteBinary(originalShape, true);
        Assert.That(writtenBytes, Is.Not.Null);
        Assert.That(writtenBytes.Length, Is.EqualTo(1624845));

        // Re-read in with triangulation
        var rereadShape = BRepExchange.ReadBinary(writtenBytes);
        Assert.That(rereadShape, Is.Not.Null);
        Assert.That(rereadShape.ShapeType(), Is.EqualTo(TopAbs_ShapeEnum.COMPOUND));
        Assert.That(_HasTriangulation(rereadShape), Is.True, "HasTriangulation");
        Assert.That(ModelCompare.CompareShape(rereadShape, @"SourceData\Brep\Motor-c"), Is.True);

        // Write out w/o triangulation
        writtenBytes = BRepExchange.WriteBinary(originalShape, false);
        Assert.That(writtenBytes, Is.Not.Null);
        Assert.That(writtenBytes.Length, Is.EqualTo(665759));

        // Re-read in w/o triangulation
        rereadShape = BRepExchange.ReadBinary(writtenBytes);
        Assert.That(rereadShape, Is.Not.Null);
        Assert.That(rereadShape.ShapeType(), Is.EqualTo(TopAbs_ShapeEnum.COMPOUND));
        Assert.That(_HasTriangulation(rereadShape), Is.False, "HasTriangulation");
        Assert.That(ModelCompare.CompareShape(rereadShape, @"SourceData\Brep\Motor-c"), Is.True);
    }

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void UnicodePath()
    {
        // Write
        var bodies = TestGeomGenerator.CreateBoxCylinderSphere();
        var exchanger = new OpenCascadeExchanger();
        var path = Path.Combine(TestData.TempDirectory, $"Brep_Unicode_{TestData.UnicodeTestString}.brp");
        File.Delete(path);

        Assert.That((exchanger as IBodyExporter).DoExport(path, bodies), Is.True);
        Assert.That(File.Exists(path));

        // Read
        Assert.That((exchanger as IBodyImporter).DoImport(path, out var readbodies), Is.True);
        Assert.That(readbodies, Is.Not.Null);
        Assert.That(readbodies.Count(), Is.EqualTo(1));
        File.Delete(path);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(true, TestName = "AsBinary")]
    [TestCase(false, TestName = "AsAscii")]
    public void ExportSettingBinary(bool isBinary)
    {
        // Write
        var bodies = TestGeomGenerator.CreateBoxCylinderSphere();
        var exchanger = new OpenCascadeExchanger();
        var path = Path.Combine(TestData.TempDirectory, $"Brep_ExportSettingBinary.brp");
        File.Delete(path);

        exchanger.Settings.ExportBinaryFormat = isBinary;
        Assert.That((exchanger as IBodyExporter).DoExport(path, bodies), Is.True);
        Assert.That(File.Exists(path));

        // Read
        var bytes = File.ReadAllBytes(path);
        var rereadShape = isBinary ? BRepExchange.ReadBinary(bytes) : BRepExchange.ReadAscii(bytes);
        Assert.That(rereadShape, Is.Not.Null);
        Assert.That(rereadShape.ShapeType(), Is.EqualTo(TopAbs_ShapeEnum.COMPOUND));
        Assert.That(rereadShape.Solids().Count, Is.EqualTo(3));
        File.Delete(path);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(true, TestName = "With")]
    [TestCase(false, TestName = "Without")]
    public void ExportSettingTriangulation(bool exportTriangulation)
    {
        // Write
        var bodies = TestGeomGenerator.CreateBoxCylinderSphere();
        var exchanger = new OpenCascadeExchanger();
        var path = Path.Combine(TestData.TempDirectory, $"Brep_ExportSettingTriangulation.brp");
        File.Delete(path);

        exchanger.Settings.ExportTriangulation = exportTriangulation;
        exchanger.Settings.ExportBinaryFormat = true;
        Assert.That((exchanger as IBodyExporter).DoExport(path, bodies), Is.True);
        Assert.That(File.Exists(path));

        // Read
        var bytes = File.ReadAllBytes(path);
        var rereadShape = BRepExchange.ReadBinary(bytes);
        Assert.That(rereadShape, Is.Not.Null);
        Assert.That(rereadShape.ShapeType(), Is.EqualTo(TopAbs_ShapeEnum.COMPOUND));
        Assert.That(rereadShape.Solids().Count, Is.EqualTo(3));
        Assert.That(_HasTriangulation(rereadShape), Is.EqualTo(exportTriangulation));
        File.Delete(path);
    }

    //--------------------------------------------------------------------------------------------------
    // Utility functions
    //--------------------------------------------------------------------------------------------------

    bool _HasTriangulation(TopoDS_Shape shape)
    {
        var faces = shape.Faces();
        return faces.Any(face => BRepTools.Triangulation(face, Precision.Infinite()));
    }

    //--------------------------------------------------------------------------------------------------

}