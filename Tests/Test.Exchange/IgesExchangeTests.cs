using System.IO;
using System.Linq;
using Macad.Test.Utils;
using Macad.Core;
using Macad.Exchange;
using NUnit.Framework;

namespace Macad.Test.Exchange;

[TestFixture]
public class IgesExchangeTests
{
    const string _BasePath = @"Exchange\Iges";

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WriteSolid()
    {
        var bodies = TestGeomGenerator.CreateBoxCylinderSphere();

        var exchanger = new IgesExchanger();

        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "WriteSolid_TestResult.igs"));
        Assert.That((exchanger as IBodyExporter).DoExport(path, bodies), Is.True);

        // When comparing, skip headerlines, they contain date and user
        AssertHelper.IsSameFile(Path.Combine(_BasePath, "WriteSolid.igs"), path, 5*81);
        File.Delete(path);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReadSolid()
    {
        var exchanger = new IgesExchanger();
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "ReadSolid_Source.igs"));
        Assert.That((exchanger as IBodyImporter).DoImport(path, out var bodies), Is.True);
        Assert.That(bodies, Is.Not.Null);
        Assert.That(bodies.Count(), Is.EqualTo(1));

        AssertHelper.IsSameModel(bodies.First().Shape, Path.Combine(_BasePath, "ReadSolid"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReadMultipleSolids()
    {
        var exchanger = new IgesExchanger();
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "ReadMultipleSolids_Source.igs"));
        Assert.That((exchanger as IBodyImporter).DoImport(path, out var bodies), Is.True);
        Assert.That(bodies, Is.Not.Null);
        Assert.That(bodies.Count(), Is.EqualTo(3));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReadMultipleSolidOneBody()
    {
        var exchanger = new IgesExchanger();
        exchanger.Settings.ImportSingleBody = true;
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "ReadMultipleSolids_Source.igs"));
        Assert.That((exchanger as IBodyImporter).DoImport(path, out var bodies), Is.True);
        Assert.That(bodies, Is.Not.Null);
        Assert.That(bodies.Count(), Is.EqualTo(1));
        Assert.That(bodies.First().Shape.GetBRep().Solids().Count, Is.EqualTo(3));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UnicodePath()
    {
        // Write
        var bodies = TestGeomGenerator.CreateBoxCylinderSphere();
        var exchanger = new IgesExchanger();
        var path = Path.Combine(TestData.TempDirectory, $"Iges_Unicode_{TestData.UnicodeTestString}.igs");
        File.Delete(path);

        Assert.That(exchanger.DoExport(path, bodies), Is.True);
        Assert.That(File.Exists(path));

        // Read
        exchanger.Settings.ImportSingleBody = true;
        Assert.That(exchanger.DoImport(path, out var readbodies), Is.True);
        Assert.That(readbodies, Is.Not.Null);
        Assert.That(readbodies.Count(), Is.EqualTo(1));
        File.Delete(path);
    }
}