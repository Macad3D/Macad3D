using System.Collections.Generic;
using System.IO;
using System.Linq;
using Macad.Common.Serialization;
using Macad.Test.Utils;
using Macad.Window;
using NUnit.Framework;

namespace Macad.Test.App.Deploy;

[TestFixture]
public class SampleCatalogTests
{
    string _TempDirectory;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        _TempDirectory = Path.Combine(TestData.TempDirectory, nameof(SampleCatalogTests));
        if (Directory.Exists(_TempDirectory))
        {
            Directory.Delete(_TempDirectory, true);
        }
        Directory.CreateDirectory(_TempDirectory);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ListsAllModelFilesWithFileNameAsTitle()
    {
        _CreateModelFile("Beta.model");
        _CreateModelFile("Alpha Sample.model");
        File.WriteAllText(Path.Combine(_TempDirectory, "Readme.txt"), "");

        var samples = SampleCatalog.Load(_TempDirectory, out var indexError);

        Assert.That(indexError, Is.Null);
        Assert.That(samples.Select(s => s.Title).ToArray(), Is.EqualTo(new[] { "Alpha Sample", "Beta" }));
        Assert.That(samples[0].FilePath, Is.EqualTo(Path.Combine(_TempDirectory, "Alpha Sample.model")));
        Assert.That(samples[0].Description, Is.EqualTo(""));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MissingDirectoryYieldsEmptyList()
    {
        var samples = SampleCatalog.Load(Path.Combine(_TempDirectory, "DoesNotExist"), out var indexError);

        Assert.That(indexError, Is.Null);
        Assert.That(samples, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    void _WriteIndex(params SampleInfo[] entries)
    {
        var data = Serializer.Serialize(new List<SampleInfo>(entries), new SerializationContext(SerializationScope.Storage));
        File.WriteAllText(Path.Combine(_TempDirectory, SampleCatalog.IndexFileName), data);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IndexDefinesOrderTitleAndDescription()
    {
        _CreateModelFile("Alpha.model");
        _CreateModelFile("Beta.model");
        _WriteIndex(new SampleInfo { FileName = "Beta.model", Title = "The Beta", Description = "Beta description." },
                    new SampleInfo { FileName = "Alpha.model", Title = "The Alpha", Description = "Alpha description." });

        var samples = SampleCatalog.Load(_TempDirectory, out var indexError);

        Assert.That(indexError, Is.Null);
        Assert.That(samples.Select(s => s.Title).ToArray(), Is.EqualTo(new[] { "The Beta", "The Alpha" }));
        Assert.That(samples[0].Description, Is.EqualTo("Beta description."));
        Assert.That(samples[0].FilePath, Is.EqualTo(Path.Combine(_TempDirectory, "Beta.model")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UnlistedFilesAreAppended()
    {
        _CreateModelFile("Alpha.model");
        _CreateModelFile("Gamma.model");
        _CreateModelFile("Zeta.model");
        _WriteIndex(new SampleInfo { FileName = "Zeta.model", Title = "The Zeta", Description = "Zeta description." });

        var samples = SampleCatalog.Load(_TempDirectory, out var indexError);

        Assert.That(samples.Select(s => s.Title).ToArray(), Is.EqualTo(new[] { "The Zeta", "Alpha", "Gamma" }));
        Assert.That(samples[1].Description, Is.EqualTo(""));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BlankTitleFallsBackToFileName()
    {
        _CreateModelFile("Alpha.model");
        _WriteIndex(new SampleInfo { FileName = "Alpha.model", Title = "  ", Description = "Alpha description." });

        var samples = SampleCatalog.Load(_TempDirectory, out var indexError);

        Assert.That(samples[0].Title, Is.EqualTo("Alpha"));
        Assert.That(samples[0].Description, Is.EqualTo("Alpha description."));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EntriesOfMissingFilesAreSkipped()
    {
        _CreateModelFile("Alpha.model");
        _WriteIndex(new SampleInfo { FileName = "Removed.model", Title = "Removed", Description = "Gone." },
                    new SampleInfo { FileName = "Alpha.model", Title = "The Alpha", Description = "Alpha description." });

        var samples = SampleCatalog.Load(_TempDirectory, out var indexError);

        Assert.That(samples.Select(s => s.Title).ToArray(), Is.EqualTo(new[] { "The Alpha" }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BrokenIndexFallsBackToFiles()
    {
        _CreateModelFile("Beta.model");
        _CreateModelFile("Alpha.model");
        File.WriteAllText(Path.Combine(_TempDirectory, SampleCatalog.IndexFileName), "[ !Macad.Interaction.SampleInfo { FileName: \"Alpha.model\", Ti");

        // The serializer is lenient and returns what it could read, so this is not reported as error
        var samples = SampleCatalog.Load(_TempDirectory, out _);

        Assert.That(samples.Select(s => s.Title).ToArray(), Is.EqualTo(new[] { "Alpha", "Beta" }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BrokenIndexIsNotWrittenToMessageLog()
    {
        // The catalog is loaded on the welcome dialog thread, but the message log belongs to the main thread
        Context.InitWithDefault();
        try
        {
            _CreateModelFile("Alpha.model");
            File.WriteAllText(Path.Combine(_TempDirectory, SampleCatalog.IndexFileName), "?null");

            SampleCatalog.Load(_TempDirectory, out var indexError);

            Assert.That(indexError, Does.Contain(SampleCatalog.IndexFileName));
            Assert.That(Context.Current.MessageHandler.MessageItems, Is.Empty);
        }
        finally
        {
            Context.Current.Deinit();
        }
    }

    //--------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------

    void _CreateModelFile(string fileName)
    {
        File.WriteAllText(Path.Combine(_TempDirectory, fileName), "");
    }

    //--------------------------------------------------------------------------------------------------

}
