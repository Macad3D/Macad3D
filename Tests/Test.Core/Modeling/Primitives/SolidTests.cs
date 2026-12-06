using System.IO;
using Macad.Common.Serialization;
using Macad.Core.Shapes;
using Macad.Core.Toolkits;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Modeling.Primitives;

[TestFixture]
public class SolidTests
{
    [Test]
    public void UnsavedFlagAfterLoad()
    {
        var fileName = Path.Combine(TestData.TempDirectory, "Solid.model");
        File.Delete(fileName);

        var ctx = Context.InitWithDefault();
        ctx.DocumentController.NewModel();
        Assert.That(ctx.Document.HasUnsavedChanges, Is.False);

        var body = TestData.GetBodyFromBRep("SourceData\\Brep\\ImprintRingFace.brep");
        Assert.That(ConvertToSolid.CollapseShapeStack(new []{body}), Is.True); // This creates a solid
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

    [Test]
    public void KeepLocation()
    {
        var body = TestData.GetBodyFromBRep("SourceData\\Brep\\ImprintRingFace.brep");
        body.Position = new Pnt(0, 10, 0);
        Assert.That(ConvertToSolid.CollapseShapeStack(new []{body}), Is.True); // This creates a solid
        Solid solid = body.Shape as Solid;
        Assert.That(solid, Is.Not.Null);

        TopLoc_Location location = new(new Trsf(Pnt.Origin, new Pnt(10, 0, 0)));
        var brep = solid.GetBRep().Located(location);
        solid.UpdateShape(brep);

        Assert.That(solid.GetBRep().Location(), Is.EqualTo(location));
        Assert.That(solid.GetTransformedBRep().Location().Transformation().TranslationPart(), Is.EqualTo(new XYZ(10, 10, 0)));

        // Don't overwrite if only transformation is updated
        solid.InvalidateTransformation();
        Assert.That(solid.GetTransformedBRep().Location().Transformation().TranslationPart(), Is.EqualTo(new XYZ(10, 10, 0)));
    }
}