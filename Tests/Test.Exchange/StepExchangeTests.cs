using System.IO;
using System.Linq;
using Macad.Test.Utils;
using Macad.Core;
using Macad.Exchange;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Exchange;

[TestFixture]
public class StepExchangeTests
{
    const string _BasePath = @"Exchange\Step";

    //--------------------------------------------------------------------------------------------------

    [Test, Order(1)]
    public void WriteSolid()
    {
        var bodies = TestGeomGenerator.CreateBoxCylinderSphere();

        var exchanger = new StepExchanger();

        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "WriteSolid_TestResult.stp"));
        Assert.That((exchanger as IBodyExporter).DoExport(path, bodies), Is.True);

        // Skip header bytes, it contains the export date and time
        AssertHelper.IsSameFile(Path.Combine(_BasePath, "WriteSolid.stp"), path, 229);
        File.Delete(path);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void ReadMultipleSolids()
    {
        var exchanger = new StepExchanger();
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "ReadSolid_Source.stp"));
        Assert.That((exchanger as IBodyImporter).DoImport(path, out var bodies), Is.True);
        Assert.That(bodies, Is.Not.Null);
        Assert.That(bodies.Count(), Is.EqualTo(47));

        var compound = new TopoDS_Compound();
        var builder = new BRep_Builder();
        builder.MakeCompound(compound);
        foreach (var body in bodies)
        {
            builder.Add(compound, body.Shape.GetTransformedBRep());
        }
        AssertHelper.IsSameModel(compound, Path.Combine(_BasePath, "ReadMultipleSolids"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void ReadMultipleSolidOneBody()
    {
        var exchanger = new StepExchanger();
        exchanger.Settings.ImportSingleBody = true;
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "ReadSolid_Source.stp"));
        Assert.That((exchanger as IBodyImporter).DoImport(path, out var bodies), Is.True);
        Assert.That(bodies, Is.Not.Null);
        Assert.That(bodies.Count(), Is.EqualTo(1));
        Assert.That(bodies.First().Shape.GetBRep().Solids().Count, Is.EqualTo(47));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UnicodePath()
    {
        // Write
        var bodies = TestGeomGenerator.CreateBoxCylinderSphere();
        var exchanger = new StepExchanger();
        var path = Path.Combine(TestData.TempDirectory, $"Step_Unicode_{TestData.UnicodeTestString}.stp");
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