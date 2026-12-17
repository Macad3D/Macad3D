using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using Macad.Common;
using Macad.Core;
using Macad.Test.Utils;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction;
using Macad.Interaction.Editors.Shapes;
using Macad.Interaction.Panels;
using Macad.Interaction.Visual;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Interaction.Infrastructure;

[TestFixture]
public class ViewportTests
{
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

    const string _BasePath = @"Interaction\Infrastructure\Viewport";

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MouseLeaveClearsHighlightAndKeepsLastPosition()
    {
        var ctx = Context.Current;

        TestGeomGenerator.CreateBody(Box.Create(10, 10, 10));
        ctx.ViewportController.ZoomFitAll();

        // Hover body, without any mouse button pressed before
        ctx.MoveTo(250, 250);
        Assert.That(ctx.WorkspaceController.AisContext.HasDetected(), Is.True);
        var hoveredPosition = ctx.WorkspaceController.CursorPosition;
        Assert.That(hoveredPosition, Is.Not.Null);

        // Mouse leaves the viewport panel
        ctx.MouseControl.Cancel();
        Assert.Multiple(() =>
        {
            Assert.That(ctx.WorkspaceController.AisContext.HasDetected(), Is.False);
            Assert.That(ctx.WorkspaceController.CursorPosition, Is.Null);
        });

        // Updates triggered afterwards use the last real mouse position
        ctx.WorkspaceController.UpdateSelection();
        Assert.Multiple(() =>
        {
            Assert.That(ctx.WorkspaceController.CursorPosition, Is.Not.Null);
            Assert.That(ctx.WorkspaceController.CursorPosition.Value.Distance(hoveredPosition.Value), Is.LessThan(1e-6));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ViewCube()
    {
        var ctx = Context.Current;

        var viewportParameterSet = InteractiveContext.Current.Parameters.Get<ViewportParameterSet>();
        viewportParameterSet.ShowViewCube = true;

        TestData.GetBodyFromBRep(@"SourceData\BRep\ImprintRingFace.brep");
        ctx.ViewportController.ZoomFitAll();

        Assert.Multiple(() =>
        {
            // ViewCube is visible
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "ViewCubeVisible"));

            // Highlight
            ctx.MoveTo(360, 120);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "ViewCubeHighlight"));

            // Moved camera
            ctx.ClickAt(360, 120);
            Thread.Sleep(1000); // Wait for animation to finish
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "ViewCubeMoved"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(ViewUtils.ViewForwardDirection.XPos)]
    [TestCase(ViewUtils.ViewForwardDirection.XNeg)]
    [TestCase(ViewUtils.ViewForwardDirection.YPos)]
    [TestCase(ViewUtils.ViewForwardDirection.YNeg)]
    public void ViewCubeTextures(ViewUtils.ViewForwardDirection forwardDirection)
    {
        var ctx = Context.Current;
        var vc = ctx.ViewportController;

        var viewportParameterSet = InteractiveContext.Current.Parameters.Get<ViewportParameterSet>();
        viewportParameterSet.ForwardDirection = forwardDirection;
        viewportParameterSet.ShowTrihedron = true;
        viewportParameterSet.ShowViewCube = true;
        viewportParameterSet.ViewCubeSize = 300;

        Assert.Multiple(() =>
        {
            // Axo views
            vc.SetPredefinedView(V3d_TypeOfOrientation.XposYposZpos);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, $"ViewCubeTextures_{forwardDirection}01"));
            vc.SetPredefinedView(V3d_TypeOfOrientation.XnegYnegZneg);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, $"ViewCubeTextures_{forwardDirection}02"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ClipPlane()
    {
        var ctx = Context.Current;
            
        // The imprint we want to edit
        var imprint = TestGeomGenerator.CreateImprint();
        var sketch = imprint.Sketch;
        imprint.Make(Shape.MakeFlags.None);

        ctx.ViewportController.ZoomFitAll();

        var plane = sketch.Plane;
        plane.UReverse();
        var clipPlane = new ClipPlane(plane);
        clipPlane.AddViewport(ctx.ViewportController);
        ctx.WorkspaceController.Invalidate();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "ClipPlane01"));

        clipPlane.Remove();
        ctx.WorkspaceController.Invalidate();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "ClipPlane02"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("Bug - rotation locked in top view.")]
    public void ReleaseLockInTopview()
    {
        var ctx = Context.Current;
        var vc = ctx.ViewportController;

        var viewportParameterSet = InteractiveContext.Current.Parameters.Get<ViewportParameterSet>();
        viewportParameterSet.ShowViewCube = true;

        // Create sketch with segment
        ctx.WorkspaceController.StartTool(new CreateSketchTool(CreateSketchTool.CreateMode.WorkplaneXY));
        var sketchEditTool = ctx.WorkspaceController.CurrentTool as SketchEditorTool;
        Assert.That(sketchEditTool, Is.Not.Null);
        sketchEditTool.StartSegmentCreation<SketchSegmentLineCreator>();
        ctx.ClickAt(50, 50); // Left point
        ctx.ClickAt(450, 450); // Right point
        sketchEditTool.Stop();
        vc.WorkspaceController.Invalidate(forceRedraw: true);

        // Select topview
        ctx.ClickAt(400, 80);
        vc.WorkspaceController.Invalidate(forceRedraw: true);
        Thread.Sleep(1000); // Wait for animation to finish
        vc.WorkspaceController.Invalidate(forceRedraw: true);

        // Try to rotate
        vc.MouseMove(new Point(300, 300));
        vc.MouseMove(new Point(200, 200), ModifierKeys.None, ViewportController.MouseMoveMode.Rotating);
        vc.WorkspaceController.Invalidate(forceRedraw: true);

        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "ReleaseLockInTopview01"));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EnsureViewVector()
    {
        var ctx = Context.Current;
        var vc = ctx.ViewportController;

        var viewportParameterSet = InteractiveContext.Current.Parameters.Get<ViewportParameterSet>();
        viewportParameterSet.ShowViewCube = true;

        // Create sketch with segment
        ctx.WorkspaceController.StartTool(new CreateSketchTool(CreateSketchTool.CreateMode.WorkplaneXY));
        var sketchEditTool = ctx.WorkspaceController.CurrentTool as SketchEditorTool;
        Assert.That(sketchEditTool, Is.Not.Null);
        sketchEditTool.StartSegmentCreation<SketchSegmentLineCreator>();
        ctx.ClickAt(50, 50); // Left point
        ctx.ClickAt(450, 450); // Right point
        sketchEditTool.Stop();

        // Select topview
        ctx.ClickAt(400, 80);
        vc.WorkspaceController.Invalidate(forceRedraw: true);
        Thread.Sleep(1000); // Wait for animation to finish
        vc.WorkspaceController.Invalidate(forceRedraw: true);

        // Try to create e.g. box
        ctx.WorkspaceController.StartTool(new CreateBoxTool());
        ctx.ClickAt(150, 150); // Start point
        ctx.ClickAt(350, 350); // Rectangle
        Assert.DoesNotThrow(() => ctx.ClickAt(350, 200)); // Height
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Rotation()
    {
        var ctx = Context.Current;
        var vc = ctx.ViewportController;

        var body1 = TestData.GetBodyFromBRep(@"SourceData\BRep\ImprintRingFace.brep");
        body1.Position = new Pnt(-20, 20, 0);
        var body2 = TestData.GetBodyFromBRep(@"SourceData\BRep\ImprintRingFace.brep");
        body2.Position = new Pnt(20, 20, 0);
        vc.ZoomFitAll();
   
        Assert.Multiple(() =>
        {
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "Rotation01"));
            vc.Rotate(20, 0, 0);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "Rotation02"));
            vc.Rotate(-20, 0, 0);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "Rotation01"));
            vc.Rotate(0, 20, 0);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "Rotation03"));
            vc.Rotate(0, -20, 0);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "Rotation01"));
            vc.Rotate(0, 0, 20);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "Rotation04"));
            vc.Rotate(0, 0, -20);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "Rotation01"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RotationConstrainPoles()
    {
        var ctx = Context.Current;
        var vc = ctx.ViewportController;

        var body1 = TestData.GetBodyFromBRep(@"SourceData\BRep\ImprintRingFace.brep");
        body1.Position = new Pnt(-20, 20, 0);
        var body2 = TestData.GetBodyFromBRep(@"SourceData\BRep\ImprintRingFace.brep");
        body2.Position = new Pnt(20, 20, 0);
        vc.ZoomFitAll();
        var viewParams = vc.Viewport.GetViewParameters();

        Assert.Multiple(() =>
        {
            vc.Rotate(0, -40, 0);
            //AssertHelper.IsSameViewport(Path.Combine(_BasePath, "RotationConstrainPoles01"));
            vc.Rotate(0, -40, 0);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "RotationConstrainPoles02"));

            vc.Viewport.RestoreViewParameters(viewParams);
            vc.Rotate(0, 110, 0);
            //AssertHelper.IsSameViewport(Path.Combine(_BasePath, "RotationConstrainPoles03"));
            vc.Rotate(0, 40, 0);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "RotationConstrainPoles04"));
        });
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RotationTwistedConstrainPoles()
    {
        var ctx = Context.Current;
        var vc = ctx.ViewportController;

        var body1 = TestData.GetBodyFromBRep(@"SourceData\BRep\ImprintRingFace.brep");
        body1.Position = new Pnt(-20, 20, 0);
        var body2 = TestData.GetBodyFromBRep(@"SourceData\BRep\ImprintRingFace.brep");
        body2.Position = new Pnt(20, 20, 0);
        vc.ZoomFitAll();
        vc.Rotate(0, 0, 20);
        var viewParams = vc.Viewport.GetViewParameters();

        Assert.Multiple(() =>
        {
            vc.Rotate(0, -40, 0);
            //AssertHelper.IsSameViewport(Path.Combine(_BasePath, "RotationConstrainPoles11"));
            vc.Rotate(0, -40, 0);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "RotationConstrainPoles12"));

            vc.Viewport.RestoreViewParameters(viewParams);
            vc.Rotate(0, 110, 0);
            //AssertHelper.IsSameViewport(Path.Combine(_BasePath, "RotationConstrainPoles13"));
            vc.Rotate(0, 40, 0);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "RotationConstrainPoles14"));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SyncCamAnimationToViewport()
    {
        var ctx = Context.Current;
        var viewportParameterSet = InteractiveContext.Current.Parameters.Get<ViewportParameterSet>();
        viewportParameterSet.ShowViewCube = true;

        TestData.GetBodyFromBRep(@"SourceData\BRep\ImprintRingFace.brep");
        ctx.ViewportController.ZoomFitAll();

        Assert.Multiple(() =>
        {
            double[] paramsPre = ctx.Workspace.Viewport.GetViewParameters();

            // Select view cube
            ctx.ClickAt(401, 70);
            Thread.Sleep(500);
            ctx.WorkspaceController.Invalidate(forceRedraw: true);
            double[] paramsPost = ctx.Workspace.Viewport.GetViewParameters();
            Assert.That(paramsPost, Is.Not.EqualTo(paramsPre));

            // Select predefined view
            ctx.WorkspaceController.ViewportController.SetPredefinedView(ViewUtils.PredefinedView.Front, true);
            Thread.Sleep(500);
            ctx.WorkspaceController.Invalidate(forceRedraw: true);
            paramsPost = ctx.Workspace.Viewport.GetViewParameters();
            Assert.That(paramsPost, Is.Not.EqualTo(paramsPre));
        });
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ZoomFitAll()
    {
        var ctx = Context.Current;
        var bodies = TestGeomGenerator.CreateBoxCylinderSphere();
        ctx.ViewportController.ZoomFitAll();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "ZoomFitAll01"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ZoomFitBox()
    {
        var ctx = Context.Current;
        var bodies = TestGeomGenerator.CreateBoxCylinderSphere();
        ctx.ViewportController.ZoomFit(bodies[0].GetTransformedBRep().BoundingBox());
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "ZoomFitBox01"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ZoomFitSelected()
    {
        var ctx = Context.Current;
        var bodies = TestGeomGenerator.CreateBoxCylinderSphere();
        ctx.WorkspaceController.Selection.SelectEntity(bodies[0]);
        ctx.ViewportController.ZoomFitSelected();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "ZoomFitSelected01"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PanToCenter()
    {
        var ctx = Context.Current;
        var bodies = TestGeomGenerator.CreateBoxCylinderSphere();
        ctx.ViewportController.ZoomFitAll();
        ctx.ViewportController.PanToCenter(bodies[0].Position);
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "PanToCenter01"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(ViewUtils.ViewForwardDirection.XPos, 0.0)]
    [TestCase(ViewUtils.ViewForwardDirection.XNeg, 2)]
    [TestCase(ViewUtils.ViewForwardDirection.YPos, -1)]
    [TestCase(ViewUtils.ViewForwardDirection.YNeg, 1)]
    public void PredefinedViews(ViewUtils.ViewForwardDirection forwardDirection, double rotSteps)
    {
        double rotation = rotSteps * Maths.HalfPI;

        var ctx = Context.Current;
        var vc = ctx.ViewportController;

        var viewportParameterSet = InteractiveContext.Current.Parameters.Get<ViewportParameterSet>();
        viewportParameterSet.ForwardDirection = forwardDirection;
        viewportParameterSet.ShowTrihedron = true;
        viewportParameterSet.ShowViewCube = true;
        viewportParameterSet.ViewCubeSize = 300;

        void __Check(Dir viewDir, Dir rightDir, Dir upDir)
        {
            Assert.That(vc.Viewport.GetViewDirection().Rotated(Ax1.OZ, rotation).IsEqual(viewDir, 1e-10));
            Assert.That(vc.Viewport.GetRightDirection().Rotated(Ax1.OZ, rotation).IsEqual(rightDir, 1e-10));
            Assert.That(vc.Viewport.GetUpDirection().Rotated(Ax1.OZ, rotation).IsEqual(upDir, 1e-10));
        }

        Assert.Multiple(() =>
        {
            vc.SetPredefinedView(ViewUtils.PredefinedView.Front);
            __Check(Dir.DX.Reversed(), Dir.DY, Dir.DZ);
           
            vc.SetPredefinedView(ViewUtils.PredefinedView.Back);
            __Check(Dir.DX, Dir.DY.Reversed(), Dir.DZ);
            
            vc.SetPredefinedView(ViewUtils.PredefinedView.Right);
            __Check(Dir.DY, Dir.DX, Dir.DZ);
            
            vc.SetPredefinedView(ViewUtils.PredefinedView.Left);
            __Check(Dir.DY.Reversed(), Dir.DX.Reversed(), Dir.DZ);

            vc.SetPredefinedView(ViewUtils.PredefinedView.Top);
            __Check(Dir.DZ.Reversed(), Dir.DX.Reversed(), Dir.DY.Reversed());
            
            vc.SetPredefinedView(ViewUtils.PredefinedView.Bottom);
            __Check(Dir.DZ, Dir.DX.Reversed(), Dir.DY);
        });
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PredefinedViewsZoomFit()
    {
        var ctx = Context.Current;
        var vc = ctx.ViewportController;

        Assert.Multiple(() =>
        {
            var bodies = TestGeomGenerator.CreateBoxCylinderSphere();
            vc.SetPredefinedView(ViewUtils.PredefinedView.Right);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "PredefinedViewsZoomFit01"));

            ctx.WorkspaceController.Selection.SelectEntity(bodies[0]);
            vc.SetPredefinedView(ViewUtils.PredefinedView.Right);
            AssertHelper.IsSameViewport(Path.Combine(_BasePath, "PredefinedViewsZoomFit02"));
        });
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Rendermodes([Values] Viewport.RenderModes renderMode)
    {
        var ctx = Context.Current;

        TestGeomGenerator.CreateBoxCylinderSphere();
        ctx.ViewportController.ZoomFitAll();

        ctx.Workspace.Viewport.RenderMode = renderMode;
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, $"Rendermodes_{renderMode}"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LabelPredefinedViews([Values] ViewUtils.ViewForwardDirection forwardDirection)
    {
        var ctx = Context.Current;
        var viewportParameterSet = InteractiveContext.Current.Parameters.Get<ViewportParameterSet>();
        viewportParameterSet.ForwardDirection = forwardDirection;

        Assert.That(ctx.ViewportController.Label, Is.EqualTo(""));
        ctx.ViewportController.SetPredefinedView(ViewUtils.PredefinedView.Top);
        Assert.That(ctx.ViewportController.Label, Is.EqualTo("Top"));
        ctx.ViewportController.SetPredefinedView(ViewUtils.PredefinedView.Bottom);
        Assert.That(ctx.ViewportController.Label, Is.EqualTo("Bottom"));
        ctx.ViewportController.SetPredefinedView(ViewUtils.PredefinedView.Front);
        Assert.That(ctx.ViewportController.Label, Is.EqualTo("Front"));
        ctx.ViewportController.SetPredefinedView(ViewUtils.PredefinedView.Back);
        Assert.That(ctx.ViewportController.Label, Is.EqualTo("Back"));
        ctx.ViewportController.SetPredefinedView(ViewUtils.PredefinedView.Left);
        Assert.That(ctx.ViewportController.Label, Is.EqualTo("Left"));
        ctx.ViewportController.SetPredefinedView(ViewUtils.PredefinedView.Right);
        Assert.That(ctx.ViewportController.Label, Is.EqualTo("Right"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ClickAfterContextMenuUsesClickPosition()
    {
        var ctx = Context.Current;
        double expectedHeight = _CreateBoxWithHeightClick(ctx, false);

        // The context menu makes the mouse leave the viewport, and the click that
        // follows its closing arrives without any mouse move before.
        double height = 0;
        Assert.DoesNotThrow(() => height = _CreateBoxWithHeightClick(ctx, true));
        Assert.That(ctx.WorkspaceController.CurrentTool, Is.Null);
        Assert.That(height, Is.EqualTo(expectedHeight).Within(1e-6));
    }

    //--------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------

    #region Helper

    static double _CreateBoxWithHeightClick(Context ctx, bool openContextMenuBefore)
    {
        ctx.WorkspaceController.StartTool(new CreateBoxTool());
        ctx.ClickAt(150, 150); // Start point
        ctx.ClickAt(350, 350); // Rectangle
        ctx.MoveTo(350, 200);

        if (openContextMenuBefore)
        {
            // The right button up opens the context menu, and the mouse leaves the viewport panel
            ctx.MouseDown(350, 200, MouseButtons.Right);
            ctx.MouseUp(350, 200, MouseButtons.Right);
            ctx.MouseControl.Cancel();

            // Height, clicked without a mouse move to this position
            ctx.MouseDown(350, 250, MouseButtons.Left);
            ctx.MouseUp(350, 250, MouseButtons.Left);
        }
        else
        {
            ctx.ClickAt(350, 250); // Height
        }

        var body = ctx.WorkspaceController.Selection.SelectedEntities.OfType<Body>().Single();
        return ((Box)body.Shape).DimensionZ;
    }

    #endregion
}
