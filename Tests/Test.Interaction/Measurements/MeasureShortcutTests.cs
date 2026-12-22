using Macad.Core.Measurements;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction;
using Macad.Interaction.Editors.Measurements;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Measurements;

[TestFixture]
public class MeasureShortcutTests
{
    Body _BoxBody;
    Body _CylinderBody;
    MeasurementSet _Set;

    static WorkspaceController _WorkspaceController => Context.Current.WorkspaceController;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithView(500);
        var ctx = Context.Current;

        // Box 20 x 10 x 10 at the origin, cylinder with radius 5 and height 10 beside it
        _BoxBody = TestGeomGenerator.CreateBody(Box.Create(20, 10, 10), new Pnt(0, 0, 0));
        ctx.Document.Add(_BoxBody);
        _CylinderBody = TestGeomGenerator.CreateBody(Cylinder.Create(5, 10), new Pnt(35, 5, 0));
        ctx.Document.Add(_CylinderBody);

        _Set = MeasurementSet.Create();
        ctx.Document.Add(_Set);
        ctx.UndoHandler.Commit();

        ctx.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.XposYnegZpos);
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        ctx.ViewportController.ZoomFitAll();
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        Context.Current.Deinit();
    }

    //--------------------------------------------------------------------------------------------------

    #region Shortcuts

    [Test]
    public void ShortcutsWithNothingSelected()
    {
        _WorkspaceController.Selection.SelectEntity(null);
        Assert.That(MeasurementCommands.MeasureAuto.CanExecute(), Is.True, "Scratch is the Active set");

        MeasurementCommands.MeasureAuto.Execute();
        Assert.That(_WorkspaceController.CurrentTool, Is.InstanceOf<AutoMeasureTool>());
        Assert.That(((MeasureToolBase)_WorkspaceController.CurrentTool).TargetSet, Is.SameAs(_WorkspaceController.ScratchMeasurementSet));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShortcutsWithASetSelected()
    {
        _WorkspaceController.Selection.SelectEntity(_Set);
        Assert.That(MeasurementCommands.MeasureAuto.CanExecute(), Is.True);

        MeasurementCommands.MeasureAuto.Execute();
        Assert.That(((MeasureToolBase)_WorkspaceController.CurrentTool).TargetSet, Is.SameAs(_Set));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShortcutsWithTheScratchSetSelected()
    {
        _WorkspaceController.Selection.SelectEntity(_WorkspaceController.ScratchMeasurementSet);
        Assert.That(MeasurementCommands.MeasureAuto.CanExecute(), Is.True);
    }

    //--------------------------------------------------------------------------------------------------
    
    #endregion

}
