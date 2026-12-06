using System.IO;
using Macad.Common.Serialization;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Modeling.Primitives;

[TestFixture]
public class MeshTests
{
    [Test]
    public void UnsavedFlagAfterLoad()
    {
        var fileName = Path.Combine(TestData.TempDirectory, "Mesh.model");
        File.Delete(fileName);

        var ctx = Context.InitWithDefault();
        ctx.DocumentController.NewModel();
        Assert.That(ctx.Document.HasUnsavedChanges, Is.False);

        var body = TestData.GetBodyFromBRep("SourceData\\Mesh\\CompoundMesh.brep", ShapeType.Mesh);
        ctx.Document.Add(body);
        Assert.That(ctx.Document.HasUnsavedChanges, Is.True);
        ctx.Document.SaveToFile(fileName);

        ctx.DocumentController.NewModel();
        Assert.That(ctx.Document.HasUnsavedChanges, Is.False);
        ctx.Document = Model.CreateFromFile(fileName, new SerializationContext());
        var newBody = ctx.Document.FindInstance(body.Guid) as Body;
        Assert.That(newBody?.Shape.GetBRep(), Is.Not.Null);
        Assert.That(ctx.Document.HasUnsavedChanges, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

}