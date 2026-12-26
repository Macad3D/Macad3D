using System;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction;
using Macad.Interaction.Dialogs;
using Macad.Interaction.Editors.Annotations;
using Macad.Interaction.Panels;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Annotations;

/// <summary>
/// Dragging, Reselect and clipboard of placed annotations with a point, tested with Numbers.
/// </summary>
[TestFixture]
public class PointAnnotationEditingTests
{
    const double _Precision = 1e-6;

    Body _BoxBody;
    Box _Box;
    AnnotationSet _Set;

    static Context _Context => Context.Current;
    static WorkspaceController _WorkspaceController => Context.Current.WorkspaceController;
    static Model _Model => Context.Current.Document;
    static AnnotationSetEditor _Editor => _WorkspaceController.CurrentEditor as AnnotationSetEditor;

    // On the box, visible from the front right
    static readonly Pnt _Corner = new(0, 0, 10);
    static readonly Pnt _OnEdge = new(8, 0, 10);
    static readonly Pnt _OnFrontFace = new(8, 0, 5);
    static readonly Pnt _OnTopFace = new(8, 5, 10);
    static readonly Pnt _Free = new(10, -8, 0);

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithView(500);

        // Box 20 x 10 x 10 at the origin
        _Box = Box.Create(20, 10, 10);
        _BoxBody = TestGeomGenerator.CreateBody(_Box, new Pnt(0, 0, 0));
        _Model.Add(_BoxBody);
        _Set = AnnotationSet.Create();
        _Model.Add(_Set);
        _SetView(V3d_TypeOfOrientation.XposYnegZpos);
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

    static void _SetView(V3d_TypeOfOrientation orientation)
    {
        _Context.ViewportController.SetPredefinedView(orientation);
        _Context.ViewportController.ZoomFitAll();
        _Context.ViewportController.Zoom(-3); // Room around the box
    }

    //--------------------------------------------------------------------------------------------------

    static (int X, int Y) _Screen(Pnt point)
    {
        Assert.That(_Context.ViewportController.PointToScreen(point, out int x, out int y), Is.True);
        return (x, y);
    }

    //--------------------------------------------------------------------------------------------------

    static (int X, int Y) _Screen(NumberAnnotation number)
    {
        return _Screen(number.Evaluate().Geometry.Anchor);
    }

    //--------------------------------------------------------------------------------------------------

    static double _PixelSize => _Context.ViewportController.PixelSize;

    //--------------------------------------------------------------------------------------------------

    static Vec _ViewDirection => _Context.ViewportController.V3dView.Camera().Direction().ToVec();

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// A point on the box, or a free one in front of it.
    /// </summary>
    MeasurePoint _PointAt(Pnt position)
    {
        var brep = _Box.GetBRep();
        if (position.IsEqual(_Corner, _Precision))
            return MeasurePoint.CreateAtVertex(_BoxBody, _Box.GetSubshapeReference(brep.Vertices().Single(v => v.Pnt().IsEqual(_Corner, _Precision))));
        if (position.IsEqual(_OnEdge, _Precision))
            return MeasurePoint.CreateOnEdge(_BoxBody, _Box.GetSubshapeReference(brep.Edges().Single(e => e.Vertices().All(__InFrontFace) && e.Vertices().All(__InTopFace))), position);
        if (position.IsEqual(_OnFrontFace, _Precision))
            return MeasurePoint.CreateOnFace(_BoxBody, _Box.GetSubshapeReference(brep.Faces().Single(f => f.Vertices().All(__InFrontFace))), position);
        if (position.IsEqual(_OnTopFace, _Precision))
            return MeasurePoint.CreateOnFace(_BoxBody, _Box.GetSubshapeReference(brep.Faces().Single(f => f.Vertices().All(__InTopFace))), position);
        return MeasurePoint.CreateFree(position);

        //--------------------------------------------------------------------------------------------------

        static bool __InFrontFace(TopoDS_Vertex vertex) => Math.Abs(vertex.Pnt().Y) < _Precision;
        static bool __InTopFace(TopoDS_Vertex vertex) => Math.Abs(vertex.Pnt().Z - 10) < _Precision;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adds a Number to a set and selects it.
    /// </summary>
    NumberAnnotation _AddSelected(Pnt point, Vec offset, AnnotationSet set = null)
    {
        set ??= _Set;
        var number = new NumberAnnotation(_PointAt(point), "12a") { Offset = offset };
        set.Add(number);
        _Context.UndoHandler.Commit();
        _WorkspaceController.Selection.SelectEntity(set);
        _Editor.SelectAnnotation(number);
        Assert.That(_Editor.SelectedItem?.Annotation, Is.SameAs(number));
        _WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        _Context.ViewportController.V3dView.Redraw(); // Fits the depth of the view, which limits what is picked
        return number;
    }

    //--------------------------------------------------------------------------------------------------

    static void _Press(NumberAnnotation number, int dx = 0, int dy = 0)
    {
        var (x, y) = _Screen(number);
        _Context.MoveTo(x + dx, y + dy);
        _Context.MouseDown(x + dx, y + dy, MouseButtons.Left);
    }

    //--------------------------------------------------------------------------------------------------

    static void _DragTo(int x, int y, ModifierKeys modifierKeys = ModifierKeys.None)
    {
        _Context.MoveTo(x, y, MouseButtons.Left, modifierKeys);
    }

    //--------------------------------------------------------------------------------------------------

    static void _Release(int x, int y)
    {
        _Context.MouseUp(x, y, MouseButtons.Left);
    }

    //--------------------------------------------------------------------------------------------------

    static void _AssertAt(NumberAnnotation number, int x, int y)
    {
        var (anchorX, anchorY) = _Screen(number);
        Assert.That(anchorX, Is.EqualTo(x).Within(1));
        Assert.That(anchorY, Is.EqualTo(y).Within(1));
    }

    #endregion

    #region Dragging

    [TestCase(V3d_TypeOfOrientation.XposYnegZpos)]
    [TestCase(V3d_TypeOfOrientation.Zpos)]
    [TestCase(V3d_TypeOfOrientation.Yneg)]
    public void StaysUnderTheMouse(V3d_TypeOfOrientation view)
    {
        _SetView(view);
        var number = _AddSelected(_Corner, new Vec(-4, -3, 5));
        double depth = number.Offset.Dot(_ViewDirection);
        var (x, y) = _Screen(number);

        _Press(number);
        foreach (var (dx, dy) in new[] { (15, -10), (-40, 35), (30, 60) })
        {
            _DragTo(x + dx, y + dy);
            _AssertAt(number, x + dx, y + dy);
            Assert.That(number.Offset.Dot(_ViewDirection), Is.EqualTo(depth).Within(1e-4), "Parallel to the screen");
        }
        _Release(x + 30, y + 60);
        _AssertAt(number, x + 30, y + 60);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DoesNotJumpWhenGrabbedBesideItsCenter()
    {
        var number = _AddSelected(_Corner, new Vec(-4, -3, 5));
        var (x, y) = _Screen(number);
        _Press(number, 7, 4);
        _DragTo(x + 7 + 5, y + 4);
        _AssertAt(number, x + 5, y);

        // The same with Shift
        var target = _Screen(_Corner.Translated(new Vec(0, 0, 8)));
        _DragTo(target.X + 7, target.Y + 4, ModifierKeys.Shift);
        _AssertAt(number, target.X, target.Y);
        _Release(target.X + 7, target.Y + 4);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OnlyTheSelectedOneIsDragged()
    {
        var other = _AddSelected(_OnFrontFace, new Vec(0, -6, 0));
        var number = _AddSelected(_Corner, new Vec(-4, -3, 5));
        var offset = other.Offset;
        var (x, y) = _Screen(other);

        _Press(other);
        _DragTo(x + 30, y);
        _Release(x + 30, y);
        Assert.That(other.Offset, Is.EqualTo(offset));
        Assert.That(number.Offset.IsEqual(new Vec(-4, -3, 5), _Precision, _Precision), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ClickingDoesNotMove()
    {
        var number = _AddSelected(_Corner, new Vec(-4, -3, 5));
        var offset = number.Offset;
        var undoSteps = _Context.UndoHandler.UndoStack.Count;
        var (x, y) = _Screen(number);

        _Press(number);
        _DragTo(x + 1, y + 1); // Not yet a drag
        _Release(x + 1, y + 1);
        Assert.That(number.Offset, Is.EqualTo(offset));
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps));
        Assert.That(_Editor.SelectedItem?.Annotation, Is.SameAs(number));
    }

    //--------------------------------------------------------------------------------------------------

    static object[] _ShiftCases =
    [
        // The face normal is taken, even if the mouse is on another axis
        new object[] { _OnFrontFace, new Vec(0, -9, 0), new Vec(0, -9, 0) },
        new object[] { _OnTopFace, new Vec(5, 0, 6), new Vec(0, 0, 1) },
        // The world axis nearest to the mouse
        new object[] { _OnEdge, new Vec(0, 0, 7), new Vec(0, 0, 7) },
        new object[] { _OnEdge, new Vec(0, -7, 0), new Vec(0, -7, 0) },
        new object[] { _Corner, new Vec(-7, 0, 0), new Vec(-7, 0, 0) },
        new object[] { _Corner, new Vec(0, 0, 7), new Vec(0, 0, 7) },
        new object[] { _Free, new Vec(0, 0, -6), new Vec(0, 0, -6) },
        new object[] { _Free, new Vec(8, 0, 0), new Vec(8, 0, 0) },
    ];

    [TestCaseSource(nameof(_ShiftCases))]
    public void ShiftMovesStraightOut(Pnt point, Vec mouse, Vec expected)
    {
        var number = _AddSelected(point, new Vec(-5, -2, 3));
        _Press(number);
        var (x, y) = _Screen(point.Translated(mouse));
        _DragTo(x, y, ModifierKeys.Shift);
        Assert.That(number.Offset.ToDir().IsEqual(expected.ToDir(), 1e-3), Is.True, $"{number.Offset.X}, {number.Offset.Y}, {number.Offset.Z}");
        if (mouse.IsEqual(expected, _Precision, _Precision))
        {
            Assert.That(number.Offset.Magnitude(), Is.EqualTo(expected.Magnitude()).Within(3 * _PixelSize));
        }
        _Release(x, y);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShiftStaysWhenTheNormalIsSeenEndOn()
    {
        _SetView(V3d_TypeOfOrientation.Zpos);
        var number = _AddSelected(_OnTopFace, new Vec(3, 2, 4));
        var offset = number.Offset;
        var (x, y) = _Screen(number);
        _Press(number);
        _DragTo(x + 40, y + 10, ModifierKeys.Shift);
        Assert.That(number.Offset, Is.EqualTo(offset));
        _Release(x + 40, y + 10);
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(1.0)]
    [TestCase(1.5)]
    public void SnapsBackOntoItsPoint(double dpiScale)
    {
        _WorkspaceController.ViewportLayoutManager.DpiScale = dpiScale;
        var number = _AddSelected(_Corner, new Vec(-6, 0, 6));
        var (x, y) = _Screen(_Corner);
        int inside = (int)(9 * dpiScale), outside = (int)(12 * dpiScale);

        _Press(number);
        _DragTo(x + outside, y);
        Assert.That(number.Offset.Magnitude(), Is.GreaterThan(_PixelSize));
        _DragTo(x + inside, y);
        Assert.That(number.Offset, Is.EqualTo(Vec.Zero));
        Assert.That(number.Evaluate().Geometry.Segments, Is.Empty, "No leader");
        _Release(x + inside, y);

        // And off its point again
        _WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        _Press(number);
        _DragTo(x + 50, y - 20);
        _Release(x + 50, y - 20);
        _AssertAt(number, x + 50, y - 20);
        Assert.That(number.Evaluate().Geometry.Segments.Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void KeepsItsDepthWhenPassingItsPoint()
    {
        // From above, the Number floats right over its point
        _SetView(V3d_TypeOfOrientation.Zpos);
        var number = _AddSelected(_OnTopFace, new Vec(0, 0, 6));
        var (x, y) = _Screen(number);
        _Press(number);
        _DragTo(x + 5, y);
        Assert.That(number.Offset, Is.EqualTo(Vec.Zero));
        _DragTo(x + 60, y);
        Assert.That(number.Offset.Z, Is.EqualTo(6).Within(1e-4));
        _Release(x + 60, y);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DragIsOneUndoStep()
    {
        var number = _AddSelected(_Corner, new Vec(-4, -3, 5));
        var undoSteps = _Context.UndoHandler.UndoStack.Count;
        Assert.That(_Editor.AnnotationEditor.PlacementAction, Is.InstanceOf<PointAnnotationPlacementLiveAction>());

        var (x, y) = _Screen(number);
        _Press(number);
        _DragTo(x, y - 20);
        Assert.That(_Editor.AnnotationEditor.PlacementAction.IsDragging, Is.True);
        _DragTo(x + 20, y - 40);
        _Release(x + 20, y - 40);
        Assert.That(_Editor.AnnotationEditor.PlacementAction.IsDragging, Is.False);

        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 1));
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { _Set }), "Dragging does not change the selection");
        Assert.That(_Editor.SelectedItem?.Annotation, Is.SameAs(number));

        _Context.UndoHandler.DoUndo(1);
        var restored = (NumberAnnotation)_Set.Annotations.Single();
        Assert.That(restored.Offset.IsEqual(new Vec(-4, -3, 5), _Precision, _Precision), Is.True);
        Assert.That(_Editor.SelectedItem?.Annotation, Is.SameAs(restored), "The restored Number stays selected");

        // It can be dragged again
        _WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        _Press(restored);
        _DragTo(x - 30, y);
        _Release(x - 30, y);
        _AssertAt(restored, x - 30, y);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DraggingInTheScratchSetIsNotUndoable()
    {
        var number = _AddSelected(_Corner, new Vec(-4, -3, 5), _WorkspaceController.ScratchAnnotationSet);
        var undoSteps = _Context.UndoHandler.UndoStack.Count;
        _Model.ResetUnsavedChanges();

        var (x, y) = _Screen(number);
        _Press(number);
        _DragTo(x + 30, y - 30);
        _Release(x + 30, y - 30);
        _AssertAt(number, x + 30, y - 30);
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps));
        Assert.That(_Model.HasUnsavedChanges, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ABrokenOneCanBeDragged()
    {
        var number = _AddSelected(_OnFrontFace, new Vec(0, -6, 0));
        _RemoveBox();
        _WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        Assert.That(number.Evaluate().State, Is.EqualTo(AnnotationState.Broken));

        var (x, y) = _Screen(number);
        _Press(number);
        _DragTo(x + 30, y - 30);
        _Release(x + 30, y - 30);
        _AssertAt(number, x + 30, y - 30);
        Assert.That(number.Evaluate().State, Is.EqualTo(AnnotationState.Broken));
    }

    #endregion

    #region Reselect

    void _RemoveBox()
    {
        _Model.Remove(_BoxBody);
        _BoxBody.Remove();
        _Context.UndoHandler.Commit();
    }

    //--------------------------------------------------------------------------------------------------

    static MenuItem[] _ReselectItems()
    {
        var menu = new ContextMenuItems();
        _Editor.EnrichContextMenu(menu);
        return __Flatten(menu).Where(item => item.Command == AnnotationCommands.RepickReference).ToArray();

        //--------------------------------------------------------------------------------------------------

        static System.Collections.Generic.IEnumerable<MenuItem> __Flatten(System.Collections.IEnumerable items)
        {
            return items.OfType<MenuItem>().SelectMany(item => __Flatten(item.Items).Prepend(item));
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReselectFromThePanelKeepsTheOffset()
    {
        var panels = _Context.EnablePropertyPanels();
        var number = _AddSelected(_Corner, new Vec(-4, -3, 5));
        Assert.That(_ReselectItems(), Is.Empty, "In the context menu only when Broken");

        var otherBody = TestGeomGenerator.CreateBody(Box.Create(5, 5, 5), new Pnt(30, 0, 0));
        _Model.Add(otherBody);
        _Context.UndoHandler.Commit();
        _WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        _Context.ViewportController.ZoomFitAll();
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        var slot = panels.FindFirst<NumberPropertyPanel>().References.Single().Slot;
        Assert.That(AnnotationCommands.RepickReference.CanExecute(slot), Is.True);
        AnnotationCommands.RepickReference.Execute(slot);
        Assert.That(_WorkspaceController.CurrentTool, Is.InstanceOf<RepickMeasureTool>());
        var (x, y) = _Screen(new Pnt(35, 0, 5));
        _Context.ClickAt(x, y);

        Assert.That(_WorkspaceController.CurrentTool, Is.Null, "The tool ends after the pick");
        Assert.That(number.Point.Body, Is.SameAs(otherBody));
        Assert.That(number.Offset.IsEqual(new Vec(-4, -3, 5), _Precision, _Precision), Is.True);
        Assert.That(number.Evaluate().Geometry.Anchor.Distance(new Pnt(31, -3, 10)), Is.LessThan(1e-4));
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 1));
        Assert.That(panels.FindFirst<NumberPropertyPanel>().References.Single().Description, Is.EqualTo(otherBody.Name));

        // It follows the new body, and can be dragged again
        otherBody.Position = otherBody.Position.Translated(new Vec(0, 0, 2));
        Assert.That(number.Evaluate().Geometry.Anchor.Distance(new Pnt(31, -3, 12)), Is.LessThan(1e-4));
        Assert.That(_Editor.AnnotationEditor.PlacementAction, Is.Not.Null);
        _Context.UndoHandler.Commit();

        _Context.UndoHandler.DoUndo(2);
        Assert.That(((NumberAnnotation)_Set.Annotations.Single()).Point.Body, Is.SameAs(_BoxBody));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReselectACornerOfACombinedBody()
    {
        var panels = _Context.EnablePropertyPanels();
        var number = _AddSelected(_Corner, new Vec(-4, -3, 5));

        // The corner at the notch only exists since the cut, so it is named by its edges
        var box = Box.Create(10, 10, 10);
        var otherBody = TestGeomGenerator.CreateBody(box, new Pnt(30, 0, 0));
        var toolBody = TestGeomGenerator.CreateBody(Box.Create(10, 20, 10), new Pnt(34, -5, 6));
        _Model.Add(otherBody);
        _Model.Add(toolBody);
        BooleanCut.Create(otherBody, new BodyShapeOperand(toolBody));
        toolBody.IsVisible = false;
        _WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        _Context.ViewportController.ZoomFitAll();

        AnnotationCommands.RepickReference.Execute(panels.FindFirst<NumberPropertyPanel>().References.Single().Slot);
        var (x, y) = _Screen(new Pnt(34, 0, 10));
        _Context.ClickAt(x, y);

        Assert.That(number.Point.Body, Is.SameAs(otherBody));
        Assert.That(number.Point.Kind, Is.EqualTo(MeasurePointKind.Vertex));
        Assert.That(number.Point.Subshape.Sources, Is.Not.Empty, "Named by its edges");
        Assert.That(number.Point.LastKnownPosition.Distance(new Pnt(34, 0, 10)), Is.LessThan(1e-4));

        box.DimensionZ = 14;
        Assert.That(number.Evaluate().State, Is.EqualTo(AnnotationState.Ok));
        Assert.That(number.Point.LastKnownPosition.Distance(new Pnt(34, 0, 14)), Is.LessThan(1e-4));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReselectFromTheContextMenuHealsABrokenOne()
    {
        var number = _AddSelected(_Corner, new Vec(-4, -3, 5));
        _RemoveBox();
        Assert.That(_Editor.SelectedItem.IsBroken, Is.True);

        var otherBody = TestGeomGenerator.CreateBody(Box.Create(5, 5, 5), new Pnt(10, 0, 0));
        _Model.Add(otherBody);
        _Context.UndoHandler.Commit();
        _WorkspaceController.VisualObjects.UpdateInvalidatedEntities();

        var item = _ReselectItems().Single();
        AnnotationCommands.RepickReference.Execute((MeasureReferenceSlot)item.CommandParameter);
        var (x, y) = _Screen(new Pnt(10, 0, 5));
        _Context.ClickAt(x, y);

        Assert.That(number.Evaluate().State, Is.EqualTo(AnnotationState.Ok));
        Assert.That(number.Point.Body, Is.SameAs(otherBody));
        Assert.That(number.Offset.IsEqual(new Vec(-4, -3, 5), _Precision, _Precision), Is.True);
        Assert.That(_Editor.SelectedItem.HasWarning, Is.False);
        Assert.That(_ReselectItems(), Is.Empty);
    }

    #endregion

    #region Clipboard

    static NumberAnnotation _PastedInto(AnnotationSet set)
    {
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { set }));
        var pasted = set.Annotations[^1];
        Assert.That(_Editor?.SelectedItem?.Annotation, Is.SameAs(pasted), "The pasted Number is selected");
        return (NumberAnnotation)pasted;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CopyAndPasteWithinADocument()
    {
        _Context.Dialogs.Answer(nameof(IDialogs.AskBodyCloneBehaviour), ReferencedBodiesAnswer.UseExisting);
        var number = _AddSelected(_Corner, new Vec(-4, -3, 5));
        number.BorderShapeName = BorderShape.Hexagon.Name;
        Assert.That(WorkspaceCommands.DuplicateEntity.CanExecute(), Is.False);
        WorkspaceCommands.CopyToClipboard.Execute();
        Assert.That(_Context.Clipboard.GetText(), Is.EqualTo("12a"));

        var other = AnnotationSet.Create();
        _Model.Add(other);
        _Context.UndoHandler.Commit();
        _WorkspaceController.Selection.SelectEntity(other);
        var undoSteps = _Context.UndoHandler.UndoStack.Count;
        WorkspaceCommands.PasteFromClipboard.Execute();

        var pasted = _PastedInto(other);
        Assert.That(pasted, Is.Not.SameAs(number));
        Assert.That(pasted.Label, Is.EqualTo("12a"), "The label does not count on");
        Assert.That(pasted.BorderShapeName, Is.EqualTo("Hexagon"));
        Assert.That(pasted.Offset.IsEqual(number.Offset, _Precision, _Precision), Is.True);
        Assert.That(pasted.Point.Body, Is.SameAs(_BoxBody));
        Assert.That(pasted.Evaluate().State, Is.EqualTo(AnnotationState.Ok));
        Assert.That(_Set.Annotations, Is.EqualTo(new[] { number }));
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PasteWithoutAnActiveSetGoesToScratch()
    {
        _Context.Dialogs.Answer(nameof(IDialogs.AskBodyCloneBehaviour), ReferencedBodiesAnswer.UseExisting);
        _AddSelected(_Corner, new Vec(-4, -3, 5));
        WorkspaceCommands.CopyToClipboard.Execute();
        _WorkspaceController.Selection.SelectEntity(null);
        var undoSteps = _Context.UndoHandler.UndoStack.Count;
        WorkspaceCommands.PasteFromClipboard.Execute();

        Assert.That(_PastedInto(_WorkspaceController.ScratchAnnotationSet).Label, Is.EqualTo("12a"));
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PasteIntoAnotherDocumentBringsTheBody()
    {
        _AddSelected(_Corner, new Vec(-4, -3, 5));
        WorkspaceCommands.CopyToClipboard.Execute();
        var clipboardContent = _Context.Clipboard.GetDataAsString(AnnotationClipboard.ClipboardContentFormat);

        // Fresh context with a new document, like another application instance
        Context.Current.Deinit();
        Context.InitWithView(500);
        _Context.Clipboard.SetData(AnnotationClipboard.ClipboardContentFormat, clipboardContent);
        var set = AnnotationSet.Create();
        _Model.Add(set);
        _WorkspaceController.Selection.SelectEntity(set);
        WorkspaceCommands.PasteFromClipboard.Execute();

        var pasted = _PastedInto(set);
        Assert.That(pasted.Label, Is.EqualTo("12a"));
        Assert.That(pasted.Offset.IsEqual(new Vec(-4, -3, 5), _Precision, _Precision), Is.True);
        Assert.That(_Model.OfType<Body>().Single(), Is.SameAs(pasted.Point.Body));
        Assert.That(pasted.Evaluate().State, Is.EqualTo(AnnotationState.Ok));
    }

    #endregion
}
