using System.IO;
using Macad.Common;
using Macad.Test.Utils;
using Macad.Core.Shapes;
using Macad.Interaction.Editors.Shapes;
using Macad.Occt;
using NUnit.Framework;
using System.Windows.Input;
using Macad.Core;

namespace Macad.Test.Interaction.Form;

[TestFixture]
public class ExtrudeToolTests
{
    const string _BasePath = @"Interaction\Form\Extrude";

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
    public void CreateExtrude()
    {
        var ctx = Context.Current;

        var sketch = TestSketchGenerator.CreateSketch();
        var body = TestGeomGenerator.CreateBody(sketch, new Pnt(10, 10, 0));
        ctx.WorkspaceController.Selection.SelectEntity(body);
        ctx.ViewportController.ZoomFitAll();
        ctx.MoveTo(90, 250);

        var tool = new CreateExtrudeTool(body);
        Assert.That(ctx.WorkspaceController.StartTool(tool), Is.False);
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "CreateExtrude01"));
        Assert.That(ctx.WorkspaceController.CurrentTool, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void CreateExtrudeSolid()
    {
        var ctx = Context.Current;

        var shape = TestGeomGenerator.CreateImprint();
        ctx.WorkspaceController.Selection.SelectEntity(shape.Body);
        ctx.ViewportController.ZoomFitAll();
        ctx.MoveTo(90, 250);

        var tool = new CreateExtrudeTool(shape.Body);
        Assert.That(ctx.WorkspaceController.StartTool(tool));
        ctx.MoveTo(90, 250);
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "CreateExtrudeSolid01"));

        ctx.SelectAt(90, 260);
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "CreateExtrudeSolid02"));
        var extrude = shape.Body.Shape as Extrude;
        Assert.That( extrude, Is.Not.Null);
        Assert.That(ctx.WorkspaceController.CurrentTool, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReselectExtrudeSolid()
    {
        var ctx = Context.Current;

        var shape = TestGeomGenerator.CreateImprint();
        ctx.WorkspaceController.Selection.SelectEntity(shape.Body);
        ctx.ViewportController.ZoomFitAll();
        ctx.MoveTo(90, 250);

        var tool = new CreateExtrudeTool(shape.Body);
        Assert.That(ctx.WorkspaceController.StartTool(tool));
        ctx.SelectAt(90, 260);
        var extrude = shape.Body.Shape as Extrude;
        Assert.That( extrude, Is.Not.Null);
        Assert.That(ctx.WorkspaceController.CurrentTool, Is.Null);

        tool = new CreateExtrudeTool(extrude);
        Assert.That(ctx.WorkspaceController.StartTool(tool));
        ctx.SelectAt(250, 250);
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "CreateExtrudeSolid10"));
        Assert.That(ctx.WorkspaceController.CurrentTool, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExtrudeFromNotSelectable()
    {
        var ctx = Context.Current;

        var sketch = TestSketchGenerator.CreateSketch();
        var body = TestGeomGenerator.CreateBody(sketch, new Pnt(10, 10, 0));
        ctx.WorkspaceController.Selection.SelectEntity(body);
        ctx.ViewportController.ZoomFitAll();
        ctx.WorkspaceController.Invalidate(false, true);

        // Create Extrude from sketch
        var tool = new CreateExtrudeTool(body);
        Assert.That(ctx.WorkspaceController.StartTool(tool), Is.False);
        Assert.That(ctx.WorkspaceController.CurrentTool, Is.Null);
        ctx.WorkspaceController.Invalidate(false, true);

        // Make sure that the whole shape is selectable
        ctx.WorkspaceController.Selection.SelectEntity(null);
        ctx.WorkspaceController.Invalidate(false, true);
        ctx.SelectAt(250, 250);
        Assert.That(ctx.WorkspaceController.Selection.SelectedEntities.Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EditorIdle()
    {
        var ctx = Context.Current;
        var extrude = TestGeomGenerator.CreateExtrude();
        ctx.WorkspaceController.StartEditor(extrude);
        ctx.ViewportController.ZoomFitAll();

        Assert.Multiple(() =>
        {
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "EditorIdle01"));
            
            // Cleanup
            ctx.WorkspaceController.StopEditor();
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "EditorIdle99"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EditorStartStopTools()
    {
        var ctx = Context.Current;
        var extrude = TestGeomGenerator.CreateExtrude();
        ctx.WorkspaceController.StartEditor(extrude);
        ctx.ViewportController.ZoomFitAll();

        Assert.Multiple(() =>
        {
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "EditorIdle01"));
            ctx.WorkspaceController.CurrentEditor.StopTools();
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "EditorIdle02"));
            extrude.RaiseShapeChanged();
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "EditorIdle02"));
            ctx.WorkspaceController.CurrentEditor.StartTools();
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "EditorIdle01"));
                        
            // Cleanup
            ctx.WorkspaceController.StopEditor();
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "EditorIdle99"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LiveDepth()
    {
        var ctx = Context.Current;

        var extrude = TestGeomGenerator.CreateExtrude();
        ctx.WorkspaceController.StartEditor(extrude);

        var oldDepth = extrude.Depth;
        ctx.ViewportController.ZoomFitAll();

        Assert.Multiple(() =>
        {
            ctx.MoveTo(250, 216);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepth01"));

            ctx.ViewportController.MouseDown();
            ctx.MoveTo(250, 189);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepth02"));
            
            ctx.ViewportController.MouseUp();
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepth03"));
            Assert.That(extrude.Depth, Is.GreaterThan(oldDepth));

            Assert.That(ctx.TestHudManager.HintMessageOwner, Is.Null);
            Assert.That(ctx.TestHudManager.HudElements, Is.Empty);

            // Cleanup
            ctx.WorkspaceController.StopEditor();
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepth99"));
        });
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void LiveDepthChangeSign()
    {
        var ctx = Context.Current;

        var extrude = TestGeomGenerator.CreateExtrude();
        extrude.Body.Rotation = new Quaternion(0, -45.0.ToRad(), 0);
        ctx.WorkspaceController.StartEditor(extrude);

        var oldDepth = extrude.Depth;
        ctx.ViewportController.ZoomFitAll();

        Assert.Multiple(() =>
        {
            // Pos to Neg
            ctx.MoveTo(270, 217);
            ctx.ViewportController.MouseDown();
            ctx.MoveTo(222, 289);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthChangeSign01"));
            
            ctx.ViewportController.MouseUp();
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthChangeSign02"));
            Assert.That(extrude.Depth, Is.LessThan(oldDepth));
                
            // Neg to Pos
            ctx.MoveTo(197, 336);
            ctx.ViewportController.MouseDown();
            ctx.MoveTo(261, 229);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthChangeSign03"));
            
            ctx.ViewportController.MouseUp();
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthChangeSign04"));
            Assert.That(extrude.Depth, Is.GreaterThan(oldDepth));

            // Cleanup
            ctx.WorkspaceController.StopEditor();
        });
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void LiveDepthClamp()
    {
        var ctx = Context.Current;

        var extrude = TestGeomGenerator.CreateExtrude();
        extrude.Body.Rotation = new Quaternion(0, -45.0.ToRad(), 0);
        ctx.WorkspaceController.StartEditor(extrude);

        ctx.ViewportController.ZoomFitAll();
        ctx.WorkspaceController.Workspace.GridStep = 1.0;

        Assert.Multiple(() =>
        {
            ctx.MoveTo(270, 217);
            ctx.ViewportController.MouseDown();
            ctx.MoveTo(280, 180);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthClamp01"));
            ctx.MoveTo(280, 180, modifierKeys: ModifierKeys.Control);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthClamp02"));
            ctx.ViewportController.MouseUp();
            Assert.That(extrude.Depth, Is.EqualTo(3.0));

            // Cleanup
            ctx.WorkspaceController.StopEditor();
        });
    }
        
    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void LiveDepthSymmetric()
    {
        var ctx = Context.Current;

        var extrude = TestGeomGenerator.CreateExtrude();
        extrude.Body.Rotation = new Quaternion(0, -45.0.ToRad(), 0);
        extrude.Symmetric = true;
        ctx.WorkspaceController.StartEditor(extrude);

        ctx.ViewportController.ZoomFitAll();
        ctx.WorkspaceController.Workspace.GridStep = 1.0;

        Assert.Multiple(() =>
        {
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthSymmetric01"));
            ctx.MoveTo(271, 213);
            ctx.ViewportController.MouseDown();
            ctx.MoveTo(300, 126);
            ctx.ViewportController.MouseUp();
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthSymmetric02"));
            ctx.MoveTo(184, 362);
            ctx.ViewportController.MouseDown();
            ctx.MoveTo(204, 324);
            ctx.ViewportController.MouseUp();
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthSymmetric03"));
            extrude.Symmetric = false;
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthSymmetric04"));

            // Cleanup
            ctx.WorkspaceController.StopEditor();
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LiveDepthSolid()
    {
        var shape = TestGeomGenerator.CreateImprint();
        var subshapeRef = shape.GetSubshapeReference(SubshapeType.Face, 7);
        var extrude = Extrude.Create(shape.Body, subshapeRef);

        var ctx = Context.Current;
        ctx.WorkspaceController.StartEditor(extrude);

        var oldDepth = extrude.Depth;
        ctx.ViewportController.ZoomFitAll();

        Assert.Multiple(() =>
        {
            ctx.MoveTo(250, 180);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthSolid01"));

            ctx.ViewportController.MouseDown();
            ctx.MoveTo(250, 170);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthSolid02"));
            
            ctx.ViewportController.MouseUp();
            Assert.That(extrude.Depth, Is.GreaterThan(oldDepth));

            // Cleanup
            ctx.WorkspaceController.StopEditor();
        });
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LiveDepthSolidChangeSign()
    {
        var shape = TestGeomGenerator.CreateImprint();
        var subshapeRef = shape.GetSubshapeReference(SubshapeType.Face, 7);
        var extrude = Extrude.Create(shape.Body, subshapeRef);

        var ctx = Context.Current;
        ctx.WorkspaceController.StartEditor(extrude);

        var oldDepth = extrude.Depth;
        ctx.ViewportController.ZoomFitAll();

        Assert.Multiple(() =>
        {
            // Pos to Neg
            ctx.MoveTo(250, 180);
            ctx.ViewportController.MouseDown();
            ctx.MoveTo(250, 250);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthSolidChangeSign01"));

            ctx.ViewportController.MouseUp();
            ctx.MoveTo(250, 250);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthSolidChangeSign02"));
            Assert.That(extrude.Depth, Is.LessThan(oldDepth));

            // Neg to Pos
            ctx.MoveTo(250, 230);
            ctx.ViewportController.MouseDown();
            ctx.MoveTo(250, 160);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthSolidChangeSign03"));

            ctx.ViewportController.MouseUp();
            Assert.That(extrude.Depth, Is.EqualTo(oldDepth).Within(0.0001));

            // Cleanup
            ctx.WorkspaceController.StopEditor();
        });
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void LiveDepthUndo()
    {
        var ctx = Context.Current;

        var extrude = TestGeomGenerator.CreateExtrude();
        ctx.WorkspaceController.StartEditor(extrude);
        ctx.UndoHandler.Commit();
        Assert.That(ctx.UndoHandler.UndoStack.Count, Is.EqualTo(1));

        var oldDepth = extrude.Depth;
        ctx.ViewportController.ZoomFitAll();
        ctx.MoveTo(250, 216);
        ctx.ViewportController.MouseDown();
        ctx.MoveTo(250, 189);
        ctx.ViewportController.MouseUp();
        ctx.WorkspaceController.StopEditor();

        Assert.That(extrude.Depth, Is.GreaterThan(oldDepth));
        Assert.That(ctx.UndoHandler.UndoStack.Count, Is.EqualTo(2));

        ctx.UndoHandler.DoUndo(1);

        Assert.That(oldDepth, Is.EqualTo(extrude.Depth));
        Assert.That(ctx.UndoHandler.UndoStack.Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LiveDepthZero()
    {
        var ctx = Context.Current;

        var extrude = TestGeomGenerator.CreateExtrude();
        extrude.Depth = 0;
        ctx.WorkspaceController.StartEditor(extrude);
        ctx.ViewportController.ZoomFitAll();

        Assert.Multiple(() =>
        {
            ctx.MoveTo(250, 216);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthZero01"));

            // Cleanup
            ctx.WorkspaceController.StopEditor();
        });
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LiveDepthSolidZero()
    {
        var ctx = Context.Current;

        var shape = TestGeomGenerator.CreateImprint();
        var subshapeRef = shape.GetSubshapeReference(SubshapeType.Face, 7);
        var extrude = Extrude.Create(shape.Body, subshapeRef);
        extrude.Depth = 0;
        ctx.WorkspaceController.StartEditor(extrude);
        ctx.ViewportController.ZoomFitAll();

        Assert.Multiple(() =>
        {
            ctx.MoveTo(250, 216);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthSolidZero01"));

            // Cleanup
            ctx.WorkspaceController.StopEditor();
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LiveDepthTransformedPlane()
    {
        var ctx = Context.Current;

        var section = TestGeomGenerator.CreateCrossSection();
        var extrude = Extrude.Create(section.Body);
        ctx.WorkspaceController.StartEditor(extrude);

        var oldDepth = extrude.Depth;
        ctx.ViewportController.ZoomFitAll();

        Assert.Multiple(() =>
        {
            ctx.MoveTo(283, 228);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthTransformedPlane01"));
            ctx.ViewportController.MouseDown();
            ctx.MoveTo(322, 194);
            ctx.ViewportController.MouseUp();
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthTransformedPlane02"));
            Assert.That(extrude.Depth, Is.GreaterThan(oldDepth));

            // Cleanup
            ctx.WorkspaceController.StopEditor();
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LiveDepthSolidSnap()
    {
        var ctx = Context.Current;
        ctx.EditorState.SnappingEnabled = true;
        ctx.EditorState.SnapToEdgeSelected = true;

        var box = TestGeomGenerator.CreateBox();
        box.Body.Position = new Pnt(10.0, -10.0, 0);

        var shape = TestGeomGenerator.CreateImprint();
        var subshapeRef = shape.GetSubshapeReference(SubshapeType.Face, 7);
        var extrude = Extrude.Create(shape.Body, subshapeRef);
        ctx.WorkspaceController.StartEditor(extrude);
        ctx.ViewportController.ZoomFitAll();

        Assert.Multiple(() =>
        {
            ctx.MoveTo(295, 180);
            ctx.ViewportController.MouseDown();
            ctx.MoveTo(171, 243);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "LiveDepthSolidSnap01"));

            ctx.ViewportController.MouseUp();
            Assert.That(extrude.Depth, Is.EqualTo(4.0).Within(1e-6));

            // Cleanup
            ctx.WorkspaceController.StopEditor();
        });
    }
        
    //--------------------------------------------------------------------------------------------------
                
    [Test]
    [Apartment(System.Threading.ApartmentState.STA)]
    public void PropPanelCleanup()
    {
        var ctx = Context.Current;
        var panelMgr = ctx.EnablePropertyPanels();

        var shape = TestGeomGenerator.CreateImprint();
        var subshapeRef = shape.GetSubshapeReference(SubshapeType.Face, 7);
        var extrude = Extrude.Create(shape.Body, subshapeRef);
        ctx.WorkspaceController.StartEditor(extrude);

        var propPanel = panelMgr.FindFirst<ExtrudePropertyPanel>();
        propPanel.ReselectFaceCommand.Execute(null);
        Assert.That(ctx.WorkspaceController.CurrentTool, Is.AssignableFrom<CreateExtrudeTool>());

        ctx.WorkspaceController.StopEditor();
        Assert.That(ctx.WorkspaceController.CurrentTool, Is.Null);
    }
}