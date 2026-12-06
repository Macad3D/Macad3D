using Macad.Common.Serialization;
using Macad.Interaction;
using NUnit.Framework;

namespace Macad.Test.Interaction.Project;

[TestFixture]
public class DocumentControllerTests
{
    const string FileName1 = @"c:\TestData\Data1.model";
    const string FileName2 = @"c:\TestData\Data2.model";
    const string FileName3 = @"c:\TestData\Data3.model";
    const string FileNameCaseInsensitiv = @"c:\TestData\data1.model";

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MruListAdd()
    {
        var documentController = InteractiveContext.Current.DocumentController;
        documentController.MruList.Clear();

        documentController.AddToMruList(FileName1);
        documentController.AddToMruList(FileName2);
        documentController.AddToMruList(FileName3);
        Assert.That(documentController.MruList.IndexOf(FileName1), Is.EqualTo(2));
        Assert.That(documentController.MruList.IndexOf(FileName2), Is.EqualTo(1));
        Assert.That(documentController.MruList.IndexOf(FileName3), Is.EqualTo(0));

        documentController.AddToMruList(FileName1);
        Assert.That(documentController.MruList.IndexOf(FileName1), Is.EqualTo(0));
        Assert.That(documentController.MruList.IndexOf(FileName2), Is.EqualTo(2));
        Assert.That(documentController.MruList.IndexOf(FileName3), Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MruListAddCaseInsensitive()
    {
        var documentController = InteractiveContext.Current.DocumentController;
        documentController.MruList.Clear();

        documentController.AddToMruList(FileName1);
        documentController.AddToMruList(FileName2);
        documentController.AddToMruList(FileNameCaseInsensitiv);
        Assert.That(documentController.MruList.IndexOf(FileName1), Is.EqualTo(-1));
        Assert.That(documentController.MruList.IndexOf(FileName2), Is.EqualTo(1));
        Assert.That(documentController.MruList.IndexOf(FileNameCaseInsensitiv), Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MruListRemove()
    {
        var documentController = InteractiveContext.Current.DocumentController;
        documentController.MruList.Clear();

        documentController.AddToMruList(FileName1);
        documentController.AddToMruList(FileName2);
        documentController.AddToMruList(FileName3);

        documentController.RemoveFromMruList(FileName1);
        Assert.That(documentController.MruList.IndexOf(FileName1), Is.EqualTo(-1));
        Assert.That(documentController.MruList.IndexOf(FileName2), Is.EqualTo(1));
        Assert.That(documentController.MruList.IndexOf(FileName3), Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MruSerialization()
    {
        var documentController = InteractiveContext.Current.DocumentController;
        documentController.MruList.Clear();

        documentController.AddToMruList(FileName1);
        documentController.AddToMruList(FileName2);

        var data = Serializer.Serialize(documentController.MruList, new SerializationContext());
        Assert.That(data, Is.EqualTo($"[\"{FileName2.Replace(@"\", @"\\")}\",\"{FileName1.Replace(@"\", @"\\")}\"]"));
    }

    //--------------------------------------------------------------------------------------------------

}