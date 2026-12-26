using System;
using System.Linq;
using System.Windows.Input;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction;
using Macad.Interaction.Editors.Annotations;
using Macad.Interaction.Visual;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Annotations;

/// <summary>
/// Placing Numbers, and with them the steps every tool for an annotation with a point and a position has;
/// the property panel of a Number and its line in the list of the set.
/// </summary>
[TestFixture]
public class NumberToolTests
{
    const double _Precision = 1e-6;

    Body _BoxBody;
    Box _Box;

    static Context _Context => Context.Current;
    static WorkspaceController _WorkspaceController => Context.Current.WorkspaceController;
    static AnnotationSet _Scratch => _WorkspaceController.ScratchAnnotationSet;
    static AnnotationSetEditor _Editor => _WorkspaceController.CurrentEditor as AnnotationSetEditor;

    // On the box, visible from the front right
    static readonly Pnt _Corner = new(0, 0, 10);
    static readonly Pnt _OnEdge = new(8, 0, 10);
    static readonly Pnt _OnFrontFace = new(8, 0, 5);
    static readonly Pnt _OnTopFace = new(8, 5, 10);
    // On the working plane in front of the box
    static readonly Pnt _Free = new(10, -8, 0);

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithView(500);

        // Box 20 x 10 x 10 at the origin
        _Box = Box.Create(20, 10, 10);
        _BoxBody = TestGeomGenerator.CreateBody(_Box, new Pnt(0, 0, 0));
        _Context.Document.Add(_BoxBody);

        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.XposYnegZpos);
        _Context.ViewportController.ZoomFitAll();
        _Context.ViewportController.Zoom(-3); // Room around the box
        _Context.UndoHandler.Commit();
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        Context.Current.Deinit();
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    static (int X, int Y) _Screen(Pnt point)
    {
        Assert.That(_Context.ViewportController.PointToScreen(point, out int x, out int y), Is.True);
        return (x, y);
    }

    //--------------------------------------------------------------------------------------------------

    static NumberTool _Start()
    {
        Assert.That(AnnotationCommands.AnnotateNumber.CanExecute(), Is.True);
        AnnotationCommands.AnnotateNumber.Execute();
        Assert.That(_WorkspaceController.CurrentTool, Is.InstanceOf<NumberTool>());
        return (NumberTool)_WorkspaceController.CurrentTool;
    }

    //--------------------------------------------------------------------------------------------------

    static void _ClickAt(Pnt point, int dx = 0, int dy = 0, ModifierKeys modifierKeys = ModifierKeys.None)
    {
        var (x, y) = _Screen(point);
        _Context.ClickAt(x + dx, y + dy, modifierKeys);
    }

    //--------------------------------------------------------------------------------------------------

    static void _MoveTo(Pnt point, int dx = 0, int dy = 0, ModifierKeys modifierKeys = ModifierKeys.None)
    {
        var (x, y) = _Screen(point);
        _Context.MoveTo(x + dx, y + dy, modifierKeys: modifierKeys);
    }

    //--------------------------------------------------------------------------------------------------

    static NumberAnnotation _Current(PointAnnotationTool tool)
    {
        return (NumberAnnotation)tool.CurrentAnnotation;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The size of a pixel in the model; the view has no perspective.
    /// </summary>
    static double _PixelSize => _Context.ViewportController.PixelSize;

    //--------------------------------------------------------------------------------------------------

    static Vec _ViewDirection => _Context.ViewportController.V3dView.Camera().Direction().ToVec();

    #endregion

    #region Placing

    [Test]
    public void PlacedBesideItsPoint()
    {
        var tool = _Start();
        _MoveTo(_Corner);
        Assert.That(tool.IsPlacing, Is.False);
        Assert.That(tool.CurrentAnnotation, Is.Null);

        _ClickAt(_Corner);
        Assert.That(tool.IsPlacing, Is.True);
        var number = _Current(tool);
        Assert.That(number.Point.Kind, Is.EqualTo(MeasurePointKind.Vertex));
        Assert.That(number.Label, Is.EqualTo("1"));
        Assert.That(_Scratch.Annotations, Is.Empty, "Only previewed");

        // Follows the mouse, parallel to the screen
        _MoveTo(_Corner, 60, -40);
        var (x, y) = _Screen(_Corner);
        var (anchorX, anchorY) = _Screen(number.Evaluate().Geometry.Anchor);
        Assert.That(anchorX, Is.EqualTo(x + 60).Within(1));
        Assert.That(anchorY, Is.EqualTo(y - 40).Within(1));
        Assert.That(number.Offset.Dot(_ViewDirection), Is.EqualTo(0).Within(1e-4));

        _ClickAt(_Corner, 60, -40);
        Assert.That(_Scratch.Annotations.Single(), Is.SameAs(number));
        Assert.That(number.Evaluate().Geometry.Segments.Count, Is.EqualTo(1), "Has a leader");
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { _Scratch }));
        Assert.That(_Editor?.SelectedItem?.Annotation, Is.SameAs(number));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ClickingThePointAgainLeavesItThere()
    {
        _Start();
        _ClickAt(_OnFrontFace);
        _ClickAt(_OnFrontFace, 3, 3);

        var number = (NumberAnnotation)_Scratch.Annotations.Single();
        Assert.That(number.Point.Kind, Is.EqualTo(MeasurePointKind.OnFace));
        Assert.That(number.Offset, Is.EqualTo(Vec.Zero));
        Assert.That(number.Evaluate().Geometry.Segments, Is.Empty, "No leader");
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(1.0)]
    [TestCase(1.5)]
    public void SnapsBackOntoItsPoint(double dpiScale)
    {
        _WorkspaceController.ViewportLayoutManager.DpiScale = dpiScale;
        var tool = _Start();
        _ClickAt(_Corner);
        var number = _Current(tool);

        int inside = (int)(9 * dpiScale), outside = (int)(12 * dpiScale);
        _MoveTo(_Corner, 80);
        Assert.That(number.Offset.Magnitude(), Is.GreaterThan(1));
        _MoveTo(_Corner, inside);
        Assert.That(number.Offset, Is.EqualTo(Vec.Zero));
        _MoveTo(_Corner, 0, outside);
        Assert.That(number.Offset.Magnitude(), Is.EqualTo(outside * _PixelSize).Within(_PixelSize));
        _MoveTo(_Corner, 0, inside);
        Assert.That(number.Offset, Is.EqualTo(Vec.Zero));
    }

    //--------------------------------------------------------------------------------------------------

    static object[] _ShiftCases =
    [
        new object[] { _OnFrontFace, MeasurePointKind.OnFace, new Vec(0, -6, 0), new Vec(0, -6, 0) },
        // The face normal is taken, even if the mouse is on another axis
        new object[] { _OnTopFace, MeasurePointKind.OnFace, new Vec(5, 0, 6), new Vec(0, 0, 1) },
        new object[] { _OnEdge, MeasurePointKind.OnEdge, new Vec(0, 0, 7), new Vec(0, 0, 7) },
        new object[] { _OnEdge, MeasurePointKind.OnEdge, new Vec(0, -7, 0), new Vec(0, -7, 0) },
        new object[] { _Corner, MeasurePointKind.Vertex, new Vec(-7, 0, 0), new Vec(-7, 0, 0) },
        new object[] { _Corner, MeasurePointKind.Vertex, new Vec(0, 0, 7), new Vec(0, 0, 7) },
        new object[] { _Free, MeasurePointKind.Free, new Vec(0, 0, -6), new Vec(0, 0, -6) },
        new object[] { _Free, MeasurePointKind.Free, new Vec(8, 0, 0), new Vec(8, 0, 0) },
    ];

    [TestCaseSource(nameof(_ShiftCases))]
    public void ShiftMovesStraightOut(Pnt point, MeasurePointKind kind, Vec mouse, Vec expected)
    {
        var tool = _Start();
        _ClickAt(point);
        var number = _Current(tool);
        Assert.That(number.Point.Kind, Is.EqualTo(kind));

        _MoveTo(point.Translated(mouse), modifierKeys: ModifierKeys.Shift);
        Assert.That(number.Offset.ToDir().IsEqual(expected.ToDir(), 1e-3), Is.True, $"{number.Offset.X}, {number.Offset.Y}, {number.Offset.Z}");
        if (mouse.IsEqual(expected, _Precision, _Precision))
        {
            Assert.That(number.Offset.Magnitude(), Is.EqualTo(expected.Magnitude()).Within(2 * _PixelSize));
        }

        _ClickAt(point.Translated(mouse), modifierKeys: ModifierKeys.Shift);
        Assert.That(_Scratch.Annotations.Single(), Is.SameAs(number));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WithoutShiftItGoesOnThroughItsPosition()
    {
        var tool = _Start();
        _ClickAt(_OnFrontFace);
        var number = _Current(tool);
        _MoveTo(_OnFrontFace.Translated(new Vec(0, -8, 0)), modifierKeys: ModifierKeys.Shift);
        double depth = number.Offset.Dot(_ViewDirection);
        Assert.That(Math.Abs(depth), Is.GreaterThan(1));

        _MoveTo(_OnFrontFace, 90, 60);
        Assert.That(number.Offset.Dot(_ViewDirection), Is.EqualTo(depth).Within(1e-4), "The depth stays");
    }

    #endregion

    #region Repeating and target set

    [Test]
    public void RepeatsAndCountsUntilEsc()
    {
        var tool = _Start();
        foreach (var point in new[] { _Corner, _OnEdge, _OnFrontFace })
        {
            _ClickAt(point);
            _ClickAt(point, 40, -40);
            Assert.That(_WorkspaceController.CurrentTool, Is.SameAs(tool));
            Assert.That(tool.IsPlacing, Is.False);
        }
        Assert.That(_Scratch.Annotations.Cast<NumberAnnotation>().Select(number => number.Label), Is.EqualTo(new[] { "1", "2", "3" }));

        // Esc while placing drops the current one
        _ClickAt(_Free);
        Assert.That(tool.IsPlacing, Is.True);
        WorkspaceCommands.Escape.Execute();
        Assert.That(_WorkspaceController.CurrentTool, Is.Null);
        Assert.That(_Scratch.Annotations.Count, Is.EqualTo(3));
        Assert.That(_Editor?.SelectedItem?.Annotation, Is.SameAs(_Scratch.Annotations[2]));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GoesIntoTheSelectedSet()
    {
        var set = AnnotationSet.Create();
        set.Add(new NumberAnnotation(MeasurePoint.CreateFree(Pnt.Origin), "12a"));
        _Context.Document.Add(set);
        _Context.UndoHandler.Commit();
        _WorkspaceController.Selection.SelectEntity(set);
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        var tool = _Start();
        Assert.That(tool.TargetSet, Is.SameAs(set));
        _ClickAt(_Corner);
        _ClickAt(_Corner, 40, -40);
        Assert.That(((NumberAnnotation)set.Annotations[1]).Label, Is.EqualTo("13"));
        Assert.That(_Scratch.Annotations, Is.Empty);
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 1), "One undo step");

        tool.Stop();
        _Context.UndoHandler.DoUndo(1);
        Assert.That(set.Annotations.Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ScratchNumbersAreNotUndoable()
    {
        var undoSteps = _Context.UndoHandler.UndoStack.Count;
        _Context.Document.ResetUnsavedChanges();
        _Start();
        _ClickAt(_Corner);
        _ClickAt(_Corner, 40, -40);
        Assert.That(_Scratch.Annotations.Count, Is.EqualTo(1));
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps));
        Assert.That(_Context.Document.HasUnsavedChanges, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DisabledWithoutActiveSet()
    {
        var set1 = AnnotationSet.Create();
        var set2 = AnnotationSet.Create();
        _Context.Document.Add(set1);
        _Context.Document.Add(set2);
        _WorkspaceController.Selection.SelectEntities([set1, set2]);
        Assert.That(AnnotationCommands.AnnotateNumber.CanExecute(), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DoesNotChangeTheLastMeasureTool()
    {
        _Context.EditorState.LastMeasureTool = nameof(DistanceMeasureTool);
        _Start();
        Assert.That(_Context.EditorState.LastMeasureTool, Is.EqualTo(nameof(DistanceMeasureTool)));
    }

    #endregion

    #region Property panel and list

    NumberAnnotation _AddSelectedNumber(string label = "12a")
    {
        var set = AnnotationSet.Create();
        var vertex = _Box.GetBRep().Vertices().Single(v => v.Pnt().IsEqual(_Corner, _Precision));
        var number = new NumberAnnotation(MeasurePoint.CreateAtVertex(_BoxBody, _Box.GetSubshapeReference(vertex)), label);
        set.Add(number);
        _Context.Document.Add(set);
        _Context.UndoHandler.Commit();
        _WorkspaceController.Selection.SelectEntity(set);
        _Editor.SelectAnnotation(number);
        return number;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PanelEditsLabelAndBorder()
    {
        var panels = _Context.EnablePropertyPanels();
        var number = _AddSelectedNumber();
        var panel = panels.FindFirst<NumberPropertyPanel>();
        Assert.That(panel, Is.Not.Null);
        Assert.That(panel.Label, Is.EqualTo("12a"));
        Assert.That(panel.BorderShapeName, Is.EqualTo("Circle"));
        Assert.That(panel.References.Single().Name, Is.EqualTo("Point"));
        Assert.That(panel.References.Single().Description, Is.EqualTo(_BoxBody.Name));
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        // Not accepted, the previous one comes back
        bool raised = false;
        panel.PropertyChanged += (_, e) => raised |= e.PropertyName == nameof(panel.Label);
        panel.Label = " ";
        Assert.That(panel.Label, Is.EqualTo("12a"));
        Assert.That(raised, Is.True, "The text box shows the label again");
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps));

        panel.Label = "7";
        Assert.That(number.Label, Is.EqualTo("7"));
        Assert.That(_Editor.SelectedItem.ValueText, Is.EqualTo("7"));
        panel.BorderShapeName = "Hexagon";
        Assert.That(number.BorderShapeName, Is.EqualTo("Hexagon"));
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 2));

        // The next Number takes over the border shape
        var tool = _Start();
        _ClickAt(_OnFrontFace);
        Assert.That(_Current(tool).BorderShapeName, Is.EqualTo("Hexagon"));
        Assert.That(_Current(tool).Label, Is.EqualTo("8"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PanelKeepsAnUnknownBorderShape()
    {
        var panels = _Context.EnablePropertyPanels();
        var number = _AddSelectedNumber();
        number.BorderShapeName = "Star";
        var panel = panels.FindFirst<NumberPropertyPanel>();
        Assert.That(panel.BorderShapeName, Is.EqualTo("Star"));
        panel.BorderShapeName = null;
        Assert.That(number.BorderShapeName, Is.EqualTo("Star"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ItemShowsAWarningWhileBroken()
    {
        _AddSelectedNumber();
        Assert.That(_Editor.SelectedItem.HasWarning, Is.False);
        _Context.Document.Remove(_BoxBody);
        Assert.That(_Editor.SelectedItem.HasWarning, Is.True);
        Assert.That(_Editor.SelectedItem.WarningText, Is.Not.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ListShowsAllKindsInTheOrderOfCreation()
    {
        var set = AnnotationSet.Create();
        set.Add(new NumberAnnotation(MeasurePoint.CreateFree(Pnt.Origin), "2"));
        set.Add(new PointDistanceMeasurement(MeasurePoint.CreateFree(Pnt.Origin), MeasurePoint.CreateFree(new Pnt(25, 0, 0))));
        set.Add(new NumberAnnotation(MeasurePoint.CreateFree(Pnt.Origin), "1"));
        _Context.Document.Add(set);
        _WorkspaceController.Selection.SelectEntity(set);

        Assert.That(_Editor.Items.Select(item => item.TypeName), Is.EqualTo(new[] { "Number", "Distance", "Number" }));
        Assert.That(_Editor.Items.Select(item => item.ValueText), Is.EqualTo(new[] { "2", "25.00 mm", "1" }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EveryBorderShapeHasAnIcon()
    {
        foreach (var shape in BorderShape.All)
        {
            var geometry = (System.Windows.Media.Geometry)BorderShapeToGeometryConverter.Instance.Convert(shape, typeof(System.Windows.Media.Geometry), null, null);
            Assert.That(Math.Max(geometry.Bounds.Width, geometry.Bounds.Height), Is.EqualTo(16).Within(0.1));
        }
    }

    #endregion
}
