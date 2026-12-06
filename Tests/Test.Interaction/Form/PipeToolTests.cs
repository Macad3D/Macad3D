using Macad.Core.Shapes;
using Macad.Interaction.Editors.Shapes;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Form;

[TestFixture]
public class PipeToolTests
{
    const string _BasePath = @"Interaction\Form\Pipe";

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithView(500);
    }

    [TearDown]
    public void TearDown()
    {
        Context.Current.Deinit();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Apartment(System.Threading.ApartmentState.STA)]
    public void CreateAndRemoveProfileSketch()
    {
        var ctx = Context.Current;
        var panelMgr = ctx.EnablePropertyPanels();

        var pipe = TestGeomGenerator.CreatePipe();
        Assert.That(pipe.Operands.Count, Is.EqualTo(1));
        ctx.WorkspaceController.Selection.SelectEntity(pipe.Body);
        var propPanel = panelMgr.FindFirst<PipePropertyPanel>();

        propPanel.SwitchProfileCommand.Execute(Pipe.ProfileType.Custom);
        Assert.That(pipe.Operands.Count, Is.EqualTo(2));
        Assert.That((pipe.Operands[1] as Core.Shapes.Sketch).Points.Count, Is.EqualTo(4));

        propPanel.SwitchProfileCommand.Execute(Pipe.ProfileType.Circle);
        Assert.That(pipe.Operands.Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

}