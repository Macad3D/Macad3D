using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using Macad.Common;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Primitives;

[TestFixture]
public class SketchUITests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateSketch()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateSketch"), Is.True);
        MainWindow.Viewport.ClickRelative(0.5, 0.55);

        // Button not lit
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateSketch"), Is.False);

        // Sketch editor already started, All panels shown?
        var sketchPanel = MainWindow.PropertyView.FindPanelByClass("SketchPointsPropertyPanel");
        Assert.That(sketchPanel, Is.Not.Null);
        sketchPanel = MainWindow.PropertyView.FindPanelByClass("SketchSegmentsPropertyPanel");
        Assert.That(sketchPanel, Is.Not.Null);
        sketchPanel = MainWindow.PropertyView.FindPanelByClass("SketchConstraintsPropertyPanel");
        Assert.That(sketchPanel, Is.Not.Null);

        // SketchEditTool running
        Assert.That(Pipe.GetValue<string>("$Context.EditorState.ActiveTool"), Is.EqualTo("SketchEditorTool"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShowRibbonTab()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        Assert.That(Pipe.GetValue<string>("$Context.EditorState.ActiveTool"), Is.EqualTo("SketchEditorTool"));

        Assert.That(MainWindow.Ribbon.IsSelected(RibbonTabs.Sketch), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateSketchOnFace()
    {
        TestDataGenerator.GenerateBox(MainWindow);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.OpenSplitButtonMenu("CreateSketch");
        var contextMenu = new ContextMenuAdaptor(MainWindow);
        contextMenu.ClickMenuItem("CreateSketchInteractive");

        // Button lit
        Assert.That(MainWindow.Ribbon.IsChecked("CreateSketch"), Is.True);

        // CreateSketchTool running
        Assert.That(Pipe.GetValue<string>("$Context.EditorState.ActiveTool"), Is.EqualTo("CreateSketchTool"));

        // Select
        MainWindow.Viewport.ClickRelative(0.5, 0.3);

        // Button unlit
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateSketch"), Is.False);

        // Sketch editor already started, All panels shown?
        var sketchPanel = MainWindow.PropertyView.FindPanelByClass("SketchPointsPropertyPanel");
        Assert.That(sketchPanel, Is.Not.Null);
        sketchPanel = MainWindow.PropertyView.FindPanelByClass("SketchSegmentsPropertyPanel");
        Assert.That(sketchPanel, Is.Not.Null);
        sketchPanel = MainWindow.PropertyView.FindPanelByClass("SketchConstraintsPropertyPanel");
        Assert.That(sketchPanel, Is.Not.Null);

        // SketchEditTool running
        Assert.That(Pipe.GetValue<string>("$Context.EditorState.ActiveTool"), Is.EqualTo("SketchEditorTool"));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateLineSegment()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("CreateLineSegment");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateLineSegment"), Is.True);

        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.ClickRelative(0.6, 0.5);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateLineSegment"), Is.False);
    }
            
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void StopSegmentCreation()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("CreateLineSegment");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateLineSegment"), Is.True);

        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Ribbon.ClickButton("CreateLineSegment");
        Assert.That(MainWindow.Ribbon.IsChecked("CreateLineSegment"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateHorizontalVerticalDistanceConstraints()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("CreateLineSegment");
        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.ClickRelative(0.6, 0.5);
        MainWindow.Viewport.ClickRelative(0.1, 0.1); // Deselect

        // Constraints unavailable
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateHorizontalDistanceConstraint"), Is.False);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateVerticalDistanceConstraint"), Is.False);

        // Select point, constraints available
        MainWindow.Viewport.ClickRelative(0.6, 0.5);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateHorizontalDistanceConstraint"), Is.True);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateVerticalDistanceConstraint"), Is.True);

        // Create one constraint, it is disabled now
        MainWindow.Ribbon.ClickButton("CreateVerticalDistanceConstraint");
        MainWindow.Viewport.ClickRelative(0.6, 0.5); // Reselect segment
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateHorizontalDistanceConstraint"), Is.True);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateVerticalDistanceConstraint"), Is.False);

        // Turn, button enable should swap
        MainWindow.Ribbon.ClickButton("TurnSketchViewCW");
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateHorizontalDistanceConstraint"), Is.False);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateVerticalDistanceConstraint"), Is.True);

        // Turn, button enable should swap
        MainWindow.Ribbon.ClickButton("TurnSketchViewCW");
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateHorizontalDistanceConstraint"), Is.True);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateVerticalDistanceConstraint"), Is.False);

        // Turn, button enable should swap
        MainWindow.Ribbon.ClickButton("TurnSketchViewCW");
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateHorizontalDistanceConstraint"), Is.False);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateVerticalDistanceConstraint"), Is.True);

        // Turn, button enable should swap
        MainWindow.Ribbon.ClickButton("TurnSketchViewCW");
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateHorizontalDistanceConstraint"), Is.True);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateVerticalDistanceConstraint"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateHorizontalVerticalConstraints()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("CreateLineSegment");
        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.ClickRelative(0.6, 0.5);
        MainWindow.Viewport.ClickRelative(0.1, 0.1); // Deselect

        // Constraints navailable
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateHorizontalConstraint"), Is.False);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateVerticalConstraint"), Is.False);

        // Select segment, constraints available
        MainWindow.Viewport.ClickRelative(0.5, 0.5);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateHorizontalConstraint"), Is.True);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateVerticalConstraint"), Is.False);

        // Create one constraint, it is disabled now
        MainWindow.Ribbon.ClickButton("CreateHorizontalConstraint");
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateHorizontalConstraint"), Is.False);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateVerticalConstraint"), Is.False);

        // Create the other constraint, it is disabled now
        Pipe.TypeKey(VirtualKeyShort.CONTROL, VirtualKeyShort.KEY_Z);
        MainWindow.Ribbon.ClickButton("CreateVerticalConstraint");
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateHorizontalConstraint"), Is.False);
        Assert.That(MainWindow.Ribbon.IsEnabled("CreateVerticalConstraint"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RecenterGrid()
    {
        // Create Sketch
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("CreateLineSegment");
        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.ClickRelative(0.6, 0.5);

        // Check current grid center
        Assert.That(Pipe.GetValue<double>("$Context.WorkspaceController.Workspace.WorkingPlane.Location.X"), Is.EqualTo(0.0));

        // Push Recenter Btn, push again, click => no recenter
        Assert.That(MainWindow.Ribbon.IsEnabled("RecenterGrid"), Is.True);
        Assert.That(MainWindow.Ribbon.IsChecked("RecenterGrid"), Is.False);
        MainWindow.Ribbon.ClickButton("RecenterGrid");
        Assert.That(MainWindow.Ribbon.IsChecked("RecenterGrid"), Is.True);
        MainWindow.Ribbon.ClickButton("RecenterGrid");
        Assert.That(MainWindow.Ribbon.IsChecked("RecenterGrid"), Is.False);
        MainWindow.Viewport.ClickRelative(0.7, 0.7);
        Assert.That(Pipe.GetValue<double>("$Context.WorkspaceController.Workspace.WorkingPlane.Location.X"), Is.EqualTo(0.0));

        // Push Recenter Btn, press esc => no recenter, sketch editor still alive
        MainWindow.Ribbon.ClickButton("RecenterGrid");
        Assert.That(MainWindow.Ribbon.IsChecked("RecenterGrid"), Is.True);
        Pipe.TypeKey(VirtualKeyShort.ESC);
        Assert.That(MainWindow.Ribbon.IsChecked("RecenterGrid"), Is.False);
        MainWindow.Viewport.ClickRelative(0.7, 0.7);
        Assert.That(Pipe.GetValue<double>("$Context.WorkspaceController.Workspace.WorkingPlane.Location.X"), Is.EqualTo(0.0));

        // Push Recenter Btn, click => recenter, sketch editor still alive
        MainWindow.Ribbon.ClickButton("RecenterGrid");
        Assert.That(MainWindow.Ribbon.IsChecked("RecenterGrid"), Is.True);
        MainWindow.Viewport.ClickRelative(0.7, 0.7);
        Assert.That(MainWindow.Ribbon.IsChecked("RecenterGrid"), Is.False);
        Assert.That(Pipe.GetValue<double>("$Context.WorkspaceController.Workspace.WorkingPlane.Location.X"), Is.Not.EqualTo(0.0));
    }

    //--------------------------------------------------------------------------------------------------
         
    [Test]
    public void SplitSegment()
    {
        // Create Sketch
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("CreateLineSegment");
        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.ClickRelative(0.6, 0.5);
        Assert.That(MainWindow.Ribbon.IsEnabled("SplitElement"), Is.True);

        // Press button to start tool, press again to cancel
        MainWindow.Ribbon.ClickButton("SplitElement");
        Assert.That(MainWindow.Ribbon.IsChecked("SplitElement"), Is.True);
        MainWindow.Ribbon.ClickButton("SplitElement");
        Assert.That(MainWindow.Ribbon.IsChecked("SplitElement"), Is.False);

        // Split segment.
        MainWindow.Ribbon.ClickButton("SplitElement");
        Assert.That(MainWindow.Ribbon.IsChecked("SplitElement"), Is.True);
        MainWindow.Viewport.ClickRelative(0.5, 0.5);
        Assert.That(MainWindow.Ribbon.IsChecked("SplitElement"), Is.True);
        MainWindow.Viewport.ClickRelative(0.55, 0.5);
        Assert.That(MainWindow.Ribbon.IsChecked("SplitElement"), Is.True);
        MainWindow.Ribbon.ClickButton("SplitElement");
        Assert.That(MainWindow.Ribbon.IsChecked("SplitElement"), Is.False);

        Assert.That(Pipe.GetValue<int>("$Sketch.Segments.Count"), Is.EqualTo(3));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ConvertSegment()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);

        MainWindow.Ribbon.ClickButton("ConvertSegment");
        var menu = new ContextMenuAdaptor(MainWindow);
        Assert.That(menu.IsMenuItemEnabled("ConvertSegmentToBezier"), Is.False);

        MainWindow.Ribbon.ClickButton("CreateLineSegment");
        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.ClickRelative(0.6, 0.5);

        // Enabled? Then click!
        MainWindow.Ribbon.ClickButton("ConvertSegment");
        menu = new ContextMenuAdaptor(MainWindow);
        Assert.That(menu.IsMenuItemEnabled("ConvertSegmentToBezier"), Is.True);
        menu.ClickMenuItem("ConvertSegmentToBezier");

        Assert.That(Pipe.GetValue<int>("$Sketch.Points.Count"), Is.EqualTo(4));
        MainWindow.Ribbon.ClickButton("ConvertSegment");
        menu = new ContextMenuAdaptor(MainWindow);
        Assert.That(menu.IsMenuItemEnabled("ConvertSegmentToBezier"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateCircleWithValueHudElement()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);

        MainWindow.Ribbon.ClickButton("CreateCircleSegment");
        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.MoveRelative(0.6, 0.5);

        Pipe.TypeText("2");
        Pipe.TypeKey(VirtualKeyShort.ENTER);

        Assert.That(Pipe.GetValue<int>("$Sketch.Segments.Count"), Is.EqualTo(1));
        Assert.That(Pipe.GetValue<double>("$Sketch.Segments.[0].Radius($Sketch.Points)"), Is.EqualTo(2.0));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateLineWithValueHudElement()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);

        MainWindow.Ribbon.ClickButton("CreateLineSegment");
        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.MoveRelative(0.6, 0.5);

        Pipe.TypeText("2");
        Pipe.TypeKey(VirtualKeyShort.ENTER);

        Assert.That(Pipe.GetValue<int>("$Sketch.Segments.Count"), Is.EqualTo(1));
        Assert.That(Pipe.GetValue<double>("$Sketch.Segments.[0].Length($Sketch.Points)"), Is.EqualTo(2.0));
    }
                
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateArcCenterWithValueHudElement()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);

        MainWindow.Ribbon.ClickButton("CreateArcCenterSegment");
        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.MoveRelative(0.6, 0.5);

        Pipe.TypeText("2");
        Pipe.TypeKey(VirtualKeyShort.ENTER);
        Pipe.TypeText("90");
        Pipe.TypeKey(VirtualKeyShort.ENTER);

        Assert.That(Pipe.GetValue<int>("$Sketch.Segments.Count"), Is.EqualTo(1));
        Assert.That(Pipe.GetValue<double>("$Sketch.Segments.[0].Radius($Sketch.Points)"), Is.EqualTo(2.0).Within(1e-7));
        Assert.That(Pipe.GetValue<double>("$Sketch.Segments.[0].Angle($Sketch.Points)"), Is.EqualTo(90.0.ToRad()).Within(1e-7));
    }
                        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateArcRimWithValueHudElement()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);

        MainWindow.Ribbon.ClickButton("CreateArcRimSegment");
        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.ClickRelative(0.6, 0.5);
        MainWindow.Viewport.MoveRelative(0.5, 0.6);

        Pipe.TypeText("2");
        Pipe.TypeKey(VirtualKeyShort.ENTER);

        Assert.That(Pipe.GetValue<int>("$Sketch.Segments.Count"), Is.EqualTo(1));
        Assert.That(Pipe.GetValue<double>("$Sketch.Segments.[0].Radius($Sketch.Points)"), Is.EqualTo(2.0).Within(1e-7));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateEllipseWithValueHudElement()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);

        MainWindow.Ribbon.ClickButton("CreateEllipseCenterSegment");
        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.MoveRelative(0.6, 0.5);
        Pipe.TypeText("2");
        Pipe.TypeKey(VirtualKeyShort.ENTER);
        MainWindow.Viewport.MoveRelative(0.55, 0.4);
        Pipe.TypeText("3");
        Pipe.TypeKey(VirtualKeyShort.ENTER);

        Assert.That(Pipe.GetValue<int>("$Sketch.Segments.Count"), Is.EqualTo(1));
    }
                
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateBezier2WithValueHudElement()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);

        MainWindow.Ribbon.ClickButton("CreateBezier2Segment");
        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.MoveRelative(0.6, 0.5);

        Pipe.TypeText("2");
        Pipe.TypeKey(VirtualKeyShort.ENTER);

        MainWindow.Viewport.ClickRelative(0.5, 0.4);

        Assert.That(Pipe.GetValue<int>("$Sketch.Segments.Count"), Is.EqualTo(1));
    }
                        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateBezier3WithValueHudElement()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);

        MainWindow.Ribbon.ClickButton("CreateBezier3Segment");
        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.MoveRelative(0.6, 0.5);

        Pipe.TypeText("2");
        Pipe.TypeKey(VirtualKeyShort.ENTER);

        MainWindow.Viewport.ClickRelative(0.45, 0.4);
        MainWindow.Viewport.ClickRelative(0.55, 0.4);

        Assert.That(Pipe.GetValue<int>("$Sketch.Segments.Count"), Is.EqualTo(1));
    }
                                
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateRectangleWithValueHudElement()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);

        MainWindow.Ribbon.ClickButton("CreateRectangleSegment");
        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.MoveRelative(0.6, 0.5);

        Pipe.TypeText("2");
        Pipe.TypeKey(VirtualKeyShort.ENTER);
        Pipe.TypeText("4");
        Pipe.TypeKey(VirtualKeyShort.ENTER);

        Assert.That(Pipe.GetValue<int>("$Sketch.Segments.Count"), Is.EqualTo(4));
    }
                                        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WeldPoints()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);

        MainWindow.Ribbon.ClickButton("CreateRectangleSegment");
        MainWindow.Viewport.ClickRelative(0.3, 0.3);
        MainWindow.Viewport.ClickRelative(0.7, 0.7);
            
        MainWindow.Viewport.ClickRelative(0.3, 0.3);
        Assert.That(MainWindow.Ribbon.IsEnabled("WeldElements"), Is.False);

        Keyboard.Press(VirtualKeyShort.SHIFT);
        MainWindow.Viewport.ClickRelative(0.7, 0.3);
        Keyboard.Release(VirtualKeyShort.SHIFT);
        Assert.That(MainWindow.Ribbon.IsEnabled("WeldElements"), Is.True);

        MainWindow.Ribbon.ClickButton("WeldElements");

        Assert.That(Pipe.GetValue<int>("$Sketch.Segments.Count"), Is.EqualTo(3));
        Assert.That(Pipe.GetValue<int>("$Sketch.Points.Count"), Is.EqualTo(3));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UpdateOnManualPointEdit()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
            
        MainWindow.Ribbon.ClickButton("CreateRectangleSegment");
        MainWindow.Viewport.ClickRelative(0.3, 0.3);
        MainWindow.Viewport.ClickRelative(0.7, 0.7);
            
        // Select rectangle
        MainWindow.Viewport.ClickRelative(0.3, 0.3);
        var sketchPanel = MainWindow.PropertyView.FindPanelByClass("SketchPointsPropertyPanel");
        Assert.That(sketchPanel, Is.Not.Null);

        var oldX = Pipe.GetValue<double>("$Sketch.Points.[0].X");
        var oldY = Pipe.GetValue<double>("$Sketch.Points.[0].Y");

        sketchPanel.EnterValue("PointX", 0.0);
        sketchPanel.EnterValue("PointY", 0.0);

        Assert.That(Pipe.GetValue<double>("$Sketch.Points.[0].X"), Is.Not.EqualTo(oldX));
        Assert.That(Pipe.GetValue<double>("$Sketch.Points.[0].Y"), Is.Not.EqualTo(oldY));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UpdateOnManualPointEditWithConstraint()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
            
        MainWindow.Ribbon.ClickButton("CreateRectangleSegment");
        MainWindow.Viewport.ClickRelative(0.3, 0.3);
        MainWindow.Viewport.ClickRelative(0.7, 0.7);
        
        // Create constraint
        MainWindow.Viewport.ClickRelative(0.5, 0.3);
        MainWindow.Ribbon.ClickButton("CreateHorizontalConstraint");
        MainWindow.Viewport.ClickRelative(0.3, 0.5);
        MainWindow.Ribbon.ClickButton("CreateVerticalConstraint");

        // Select rectangle
        MainWindow.Viewport.ClickRelative(0.3, 0.3);
        var sketchPanel = MainWindow.PropertyView.FindPanelByClass("SketchPointsPropertyPanel");
        Assert.That(sketchPanel, Is.Not.Null);

        sketchPanel.EnterValue("PointX", -2.1);
        sketchPanel.EnterValue("PointY", 2.4);

        Assert.That(Pipe.GetValue<double>("$Sketch.Points.[0].X"), Is.EqualTo(-2.1));
        Assert.That(Pipe.GetValue<double>("$Sketch.Points.[0].Y"), Is.EqualTo(2.4));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UpdateOnInteractivePointEdit()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);

        MainWindow.Ribbon.ClickButton("CreateRectangleSegment");
        MainWindow.Viewport.ClickRelative(0.3, 0.3);
        MainWindow.Viewport.ClickRelative(0.7, 0.7);

        // Select rectangle
        MainWindow.Viewport.ClickRelative(0.3, 0.3);
        var sketchPanel = MainWindow.PropertyView.FindPanelByClass("SketchPointsPropertyPanel");
        Assert.That(sketchPanel, Is.Not.Null);

        var oldX = sketchPanel.GetValue<double>("PointX");
        var oldY = sketchPanel.GetValue<double>("PointY");

        MainWindow.Viewport.MoveRelative(0.34, 0.26);
        MainWindow.Viewport.DragRelative(0.4, 0.4);

        Assert.That(sketchPanel.GetValue<double>("PointX"), Is.Not.EqualTo(oldX));
        Assert.That(sketchPanel.GetValue<double>("PointY"), Is.Not.EqualTo(oldY));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UpdateOnPointSelection()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);

        MainWindow.Ribbon.ClickButton("CreateRectangleSegment");
        MainWindow.Viewport.ClickRelative(0.3, 0.3);
        MainWindow.Viewport.ClickRelative(0.7, 0.7);

        // Select rectangle
        MainWindow.Viewport.ClickRelative(0.3, 0.3);
        var sketchPanel = MainWindow.PropertyView.FindPanelByClass("SketchPointsPropertyPanel");
        Assert.That(sketchPanel, Is.Not.Null);

        var oldX = sketchPanel.GetValue<double>("PointX");
        var oldY = sketchPanel.GetValue<double>("PointY");

        MainWindow.Viewport.ClickRelative(0.7, 0.7);

        Assert.That(sketchPanel.GetValue<double>("PointX"), Is.Not.EqualTo(oldX));
        Assert.That(sketchPanel.GetValue<double>("PointY"), Is.Not.EqualTo(oldY));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UpdateOnManualConstraintParameterEdit()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);

        MainWindow.Ribbon.ClickButton("CreateCircleSegment");
        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.ClickRelative(0.6, 0.5);

        MainWindow.Ribbon.ClickButton("CreateCircleRadiusConstraint");
           
        var sketchPanel = MainWindow.PropertyView.FindPanelByClass("SketchConstraintsPropertyPanel");
        Assert.That(sketchPanel, Is.Not.Null);

        var oldX0 = Pipe.GetValue<double>("$Sketch.Points.[0].X");
        var oldX1 = Pipe.GetValue<double>("$Sketch.Points.[1].X");

        sketchPanel.EnterValue("ParamValue", 3.0);

        Assert.That(Pipe.GetValue<double>("$Sketch.Points.[0].X"), Is.Not.EqualTo(oldX0));
        Assert.That(Pipe.GetValue<double>("$Sketch.Points.[1].X"), Is.Not.EqualTo(oldX1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreatePolyLineSegment()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);

        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        MainWindow.Ribbon.ClickButton("CreatePolyLineSegment");
        Assert.That(MainWindow.Ribbon.IsChecked("CreatePolyLineSegment"), Is.True);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateLineSegment"), Is.True);

        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.ClickRelative(0.6, 0.5);
        Assert.That(MainWindow.Ribbon.IsChecked("CreatePolyLineSegment"), Is.True);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateLineSegment"), Is.True);

        MainWindow.Ribbon.ClickButton("CreateBezier2Segment");
        Assert.That(MainWindow.Ribbon.IsChecked("CreatePolyLineSegment"), Is.True);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateLineSegment"), Is.False);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBezier2Segment"), Is.True);

        MainWindow.Ribbon.ClickButton("CreatePolyLineSegment");
        Assert.That(MainWindow.Ribbon.IsChecked("CreatePolyLineSegment"), Is.False);
        Assert.That(MainWindow.Ribbon.IsChecked("CreateBezier2Segment"), Is.False);
    }
    
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ScaleElement()
    {
        // Create Sketch
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        Assert.That(MainWindow.Ribbon.IsEnabled("ScaleElement"), Is.False);

        MainWindow.Ribbon.ClickButton("CreateLineSegment");
        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.ClickRelative(0.6, 0.5);
        Assert.That(MainWindow.Ribbon.IsEnabled("ScaleElement"), Is.True);
        Assert.That(MainWindow.Ribbon.IsChecked("ScaleElement"), Is.False);

        MainWindow.Ribbon.ClickButton("ScaleElement");
        Assert.That(MainWindow.Ribbon.IsChecked("ScaleElement"), Is.True);
        MainWindow.Ribbon.ClickButton("ScaleElement");
        Assert.That(MainWindow.Ribbon.IsChecked("ScaleElement"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void MirrorElement()
    {
        // Create Sketch
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        Assert.That(MainWindow.Ribbon.IsEnabled("MirrorElement"), Is.False);

        MainWindow.Ribbon.ClickButton("CreateLineSegment");
        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.ClickRelative(0.6, 0.5);
        Assert.That(MainWindow.Ribbon.IsEnabled("MirrorElement"), Is.True);
        Assert.That(MainWindow.Ribbon.IsChecked("MirrorElement"), Is.False);

        MainWindow.Ribbon.ClickButton("MirrorElement");
        Assert.That(MainWindow.Ribbon.IsChecked("MirrorElement"), Is.True);
        MainWindow.Ribbon.ClickButton("MirrorElement");
        Assert.That(MainWindow.Ribbon.IsChecked("MirrorElement"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OffsetSegment()
    {
        // Create Sketch
        MainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        MainWindow.Ribbon.ClickButton("CreateSketch");
        MainWindow.Viewport.ClickRelative(0.5, 0.55);
        MainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        Assert.That(MainWindow.Ribbon.IsEnabled("OffsetSegment"), Is.False);

        MainWindow.Ribbon.ClickButton("CreateLineSegment");
        MainWindow.Viewport.ClickRelative(0.4, 0.5);
        MainWindow.Viewport.ClickRelative(0.6, 0.5);
        Assert.That(MainWindow.Ribbon.IsEnabled("OffsetSegment"), Is.True);
        Assert.That(MainWindow.Ribbon.IsChecked("OffsetSegment"), Is.False);

        MainWindow.Ribbon.ClickButton("OffsetSegment");
        Assert.That(MainWindow.Ribbon.IsChecked("OffsetSegment"), Is.True);
        MainWindow.Ribbon.ClickButton("OffsetSegment");
        Assert.That(MainWindow.Ribbon.IsChecked("OffsetSegment"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

}