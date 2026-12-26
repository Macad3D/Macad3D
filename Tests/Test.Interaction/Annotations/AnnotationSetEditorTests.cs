using System;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using System.Windows.Media;
using Macad.Common;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction;
using Macad.Interaction.Editors.Annotations;
using Macad.Interaction.Panels;
using Macad.Interaction.Visual;
using Macad.Occt;
using Macad.Presentation;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Annotations;

[TestFixture]
public class AnnotationSetEditorTests
{
    const double _Precision = 1e-6;

    Body _BoxBody;
    Box _Box;
    Body _CylinderBody;
    Cylinder _Cylinder;
    AnnotationSet _Set;
    EdgeLengthMeasurement _EdgeLength;
    PointDistanceMeasurement _Distance;
    RadiusMeasurement _Radius;

    static Context _Context => Context.Current;
    static WorkspaceController _WorkspaceController => Context.Current.WorkspaceController;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithView(500);
        var ctx = Context.Current;

        // Box 20 x 10 x 10 at the origin, cylinder with radius 5 and height 10 beside it
        _Box = Box.Create(20, 10, 10);
        _BoxBody = TestGeomGenerator.CreateBody(_Box, new Pnt(0, 0, 0));
        ctx.Document.Add(_BoxBody);

        _Cylinder = Cylinder.Create(5, 10);
        _CylinderBody = TestGeomGenerator.CreateBody(_Cylinder, new Pnt(35, 5, 0));
        ctx.Document.Add(_CylinderBody);

        ctx.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.XposYnegZpos);

        _Set = AnnotationSet.Create();
        _EdgeLength = new EdgeLengthMeasurement(_BoxEdge(new Pnt(0, 0, 10), new Pnt(20, 0, 10)));
        _Distance = new PointDistanceMeasurement(_BoxVertex(new Pnt(0, 10, 0)), _BoxVertex(new Pnt(20, 10, 10)));
        _Radius = new RadiusMeasurement(_CylinderTopCircle());
        foreach (var measurement in new Measurement[] { _EdgeLength, _Distance, _Radius })
        {
            measurement.PlaceAutomatically(new Dir(1, -1, 1));
            _Set.Add(measurement);
        }
        ctx.Document.Add(_Set);
        ctx.UndoHandler.Commit();

        _WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        ctx.ViewportController.ZoomFitAll();
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        Context.Current.Deinit();
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    MeasurePoint _BoxVertex(Pnt local)
    {
        var vertex = _Box.GetBRep().Vertices().Single(v => v.Pnt().IsEqual(local, _Precision));
        return MeasurePoint.CreateAtVertex(_BoxBody, _Box.GetSubshapeReference(vertex));
    }

    //--------------------------------------------------------------------------------------------------

    MeasureReference _BoxEdge(Pnt local1, Pnt local2)
    {
        var edge = _Box.GetBRep().Edges().Single(e =>
        {
            var points = e.Vertices().Select(v => v.Pnt()).ToArray();
            return points.Any(p => p.IsEqual(local1, _Precision)) && points.Any(p => p.IsEqual(local2, _Precision));
        });
        return new MeasureReference(_BoxBody, _Box.GetSubshapeReference(edge));
    }

    //--------------------------------------------------------------------------------------------------

    MeasureReference _CylinderTopCircle()
    {
        var edge = _Cylinder.GetBRep().Edges().Single(e =>
        {
            var adaptor = new BRepAdaptor_Curve(e);
            return adaptor.GetCurveType() == GeomAbs_CurveType.Circle && adaptor.Circle().Location().Z > 5;
        });
        return new MeasureReference(_CylinderBody, _Cylinder.GetSubshapeReference(edge));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The screen position of the value label of a measurement.
    /// </summary>
    static (int X, int Y) _LabelOf(Measurement measurement)
    {
        var anchor = measurement.Evaluate().Geometry.Anchor;
        Assert.That(_Context.ViewportController.PointToScreen(anchor, out int x, out int y), Is.True);
        return (x, y);
    }

    //--------------------------------------------------------------------------------------------------

    static AnnotationSetEditor _Editor => _WorkspaceController.CurrentEditor as AnnotationSetEditor;

    //--------------------------------------------------------------------------------------------------

    static VisualAnnotationSet _VisualOf(AnnotationSet set) => (VisualAnnotationSet)_WorkspaceController.VisualObjects.Get(set);

    //--------------------------------------------------------------------------------------------------

    void _SelectItem(Measurement measurement)
    {
        _WorkspaceController.Selection.SelectEntity(_Set);
        Assert.That(_Editor, Is.Not.Null);
        _Editor.SelectAnnotation(measurement);
        Assert.That(_Editor.SelectedItem?.Annotation, Is.SameAs(measurement));
    }

    #endregion

    #region Selection

    /// <summary>
    /// The icons are found by a name made from the namespace and the type, which the compiler does not check.
    /// </summary>
    [Test]
    [TestCase(typeof(AnnotationSet))]
    [TestCase(typeof(AnnotationSetEditor))]
    [TestCase(typeof(AnnotationItem))]
    [TestCase(typeof(PointDistanceMeasurement))]
    [TestCase(typeof(EdgeLengthMeasurement))]
    [TestCase(typeof(RadiusMeasurement))]
    [TestCase(typeof(PointAngleMeasurement))]
    [TestCase(typeof(EdgeAngleMeasurement))]
    [TestCase(typeof(NumberAnnotation))]
    [TestCase(typeof(SymbolAnnotation))]
    [TestCase(typeof(NoteAnnotation))]
    [TestCase(typeof(PointReference))]
    public void TypeHasAnIcon(Type type)
    {
        Assert.That(TypeToImageSourceConverter.Instance.Convert(type, typeof(ImageSource), null, CultureInfo.InvariantCulture),
                    Is.InstanceOf<ImageSource>());
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FirstClickSelectsTheSetTheNextOneTheItem()
    {
        var (x, y) = _LabelOf(_Radius);
        Assert.That(_VisualOf(_Set).AnnotationsSelectable, Is.False);
        _Context.ClickAt(x, y);

        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { _Set }));
        Assert.That(_Editor.SelectedItem, Is.Null, "The whole set is selected");
        Assert.That(_VisualOf(_Set).FocusedAnnotation, Is.Null);
        Assert.That(_VisualOf(_Set).AnnotationsSelectable, Is.True, "Now single measurements can be clicked");

        _Context.ClickAt(x, y);
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { _Set }));
        Assert.That(_Editor.SelectedItem?.Annotation, Is.SameAs(_Radius));
        Assert.That(_VisualOf(_Set).FocusedAnnotation, Is.SameAs(_Radius), "Viewport highlight follows");

        // Another one of the selected set
        (x, y) = _LabelOf(_EdgeLength);
        _Context.ClickAt(x, y);
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { _Set }));
        Assert.That(_Editor.SelectedItem?.Annotation, Is.SameAs(_EdgeLength));
        Assert.That(_VisualOf(_Set).FocusedAnnotation, Is.SameAs(_EdgeLength));

        // Deselecting the set makes single measurements unclickable again
        _WorkspaceController.Selection.SelectEntity(null);
        Assert.That(_VisualOf(_Set).AnnotationsSelectable, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CtrlClickInsideTheSelectedSetActsLikeAClick()
    {
        _SelectItem(_Radius);

        var (x, y) = _LabelOf(_EdgeLength);
        _Context.ClickAt(x, y, ModifierKeys.Control);

        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { _Set }), "The set is not toggled off");
        Assert.That(_Editor.SelectedItem?.Annotation, Is.SameAs(_EdgeLength));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CtrlClickTogglesAnUnselectedSet()
    {
        _WorkspaceController.Selection.SelectEntity(_CylinderBody);

        var (x, y) = _LabelOf(_EdgeLength);
        _Context.ClickAt(x, y, ModifierKeys.Control);

        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EquivalentTo(new InteractiveEntity[] { _CylinderBody, _Set }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ListSelectionHighlightsInTheViewport()
    {
        _WorkspaceController.Selection.SelectEntity(_Set);
        var editor = _Editor;
        Assert.That(editor.Items.Select(item => item.Annotation), Is.EqualTo(new Measurement[] { _EdgeLength, _Distance, _Radius }));
        Assert.That(editor.Items.Select(item => item.TypeName), Is.EqualTo(new[] { "Edge Length", "Distance", "Radius" }));

        editor.SelectedItem = editor.Items[1];
        Assert.That(_VisualOf(_Set).FocusedAnnotation, Is.SameAs(_Distance));
        Assert.That(editor.AnnotationEditor?.Annotation, Is.SameAs(_Distance));

        editor.SelectedItem = null;
        Assert.That(_VisualOf(_Set).FocusedAnnotation, Is.Null);
        Assert.That(editor.AnnotationEditor, Is.Null);

        // Deselecting the set ends the focus
        editor.SelectedItem = editor.Items[2];
        _WorkspaceController.Selection.SelectEntity(null);
        Assert.That(_VisualOf(_Set).FocusedAnnotation, Is.Null);
    }

    #endregion

    #region Editing

    [Test]
    public void ScratchSetOffersCreateSetInTheContextMenu()
    {
        var scratch = _WorkspaceController.ScratchAnnotationSet;
        scratch.Add(new EdgeLengthMeasurement(_BoxEdge(new Pnt(0, 10, 10), new Pnt(20, 10, 10))));
        _WorkspaceController.Selection.SelectEntity(scratch);

        var menu = new ContextMenuItems();
        _Editor.EnrichContextMenu(menu);
        Assert.That(menu.OfType<System.Windows.Controls.MenuItem>().Any(item => item.Command == AnnotationCommands.CreateSetFromScratchSet), Is.True);

        // Not for a saved set
        _WorkspaceController.Selection.SelectEntity(_Set);
        menu = new ContextMenuItems();
        _Editor.EnrichContextMenu(menu);
        Assert.That(menu.OfType<System.Windows.Controls.MenuItem>().Any(item => item.Command == AnnotationCommands.CreateSetFromScratchSet), Is.False);
    }

    //--------------------------------------------------------------------------------------------------


    [Test]
    public void OverrideSetAndCleared()
    {
        _SelectItem(_EdgeLength);
        var item = _Editor.SelectedItem;
        string measured = item.ValueText;

        _EdgeLength.ValueOverride = 25.0;
        _Context.UndoHandler.Commit();
        Assert.That(item.ValueText, Is.Not.EqualTo(measured));
        Assert.That(item.MeasuredValueText, Is.EqualTo(measured), "The measured value is still shown in the panel");

        _EdgeLength.ValueOverride = null;
        _Context.UndoHandler.Commit();
        Assert.That(item.ValueText, Is.EqualTo(measured));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PinningAShapeReplacesTheReference()
    {
        var slot = AnnotationItem.GetReferenceSlots(_Radius)[0];
        var viewModel = new MeasureReferenceViewModel(slot);
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        viewModel.ShapeGuid = _Cylinder.Guid;
        Assert.That(_Radius.Edge.ShapeId, Is.EqualTo(_Cylinder.Guid));
        Assert.That(_Radius.Evaluate().State, Is.EqualTo(AnnotationState.Ok));
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 1));

        _Context.UndoHandler.DoUndo(1);
        var radius = (RadiusMeasurement)_Set.Measurements()[2];
        Assert.That(radius.Edge.IsShapePinned, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RepickHealsABrokenReference()
    {
        _SelectItem(_Radius);
        _Context.Document.Remove(_CylinderBody);
        _CylinderBody.Remove();
        _Context.UndoHandler.Commit();
        Assert.That(_Radius.Evaluate().State, Is.EqualTo(AnnotationState.Broken));
        Assert.That(_Editor.SelectedItem.IsBroken, Is.True);

        // Re-pick is offered in the context menu
        var menu = new ContextMenuItems();
        _Editor.EnrichContextMenu(menu);
        Assert.That(menu.Count, Is.GreaterThan(0));

        // A circle of a new cylinder
        var cylinder = Cylinder.Create(5, 10);
        var body = TestGeomGenerator.CreateBody(cylinder, new Pnt(35, 5, 0));
        _Context.Document.Add(body);
        _Context.UndoHandler.Commit();
        _WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        _WorkspaceController.Selection.SelectEntity(_Set);
        _Editor.SelectAnnotation(_Radius);

        var slot = AnnotationItem.GetReferenceSlots(_Radius)[0];
        Assert.That(AnnotationCommands.RepickReference.CanExecute(slot), Is.True);
        AnnotationCommands.RepickReference.Execute(slot);
        Assert.That(_WorkspaceController.CurrentTool, Is.InstanceOf<RepickMeasureTool>());

        var undoSteps = _Context.UndoHandler.UndoStack.Count;
        Assert.That(_Context.ViewportController.PointToScreen(new Pnt(40, 5, 10), out int x, out int y), Is.True);
        _Context.ClickAt(x, y);

        Assert.That(_WorkspaceController.CurrentTool, Is.Null, "The tool ends after the pick");
        Assert.That(_Radius.Edge.Body, Is.SameAs(body));
        Assert.That(_Radius.Evaluate().State, Is.EqualTo(AnnotationState.Ok));
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 1));
    }

    #endregion

    #region Placement handles

    [Test]
    public void DragIsOneUndoStep()
    {
        _SelectItem(_EdgeLength);
        Assert.That(_Editor.AnnotationEditor.PlacementAction, Is.Not.Null, "Handles are shown");
        double distance = _EdgeLength.OffsetDistance;
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        var (x, y) = _LabelOf(_EdgeLength);
        _Context.MoveTo(x, y);
        _Context.MouseDown(x, y, MouseButtons.Left);
        _Context.MoveTo(x, y - 20, MouseButtons.Left);
        _Context.MoveTo(x, y - 40, MouseButtons.Left);
        _Context.MouseUp(x, y - 40, MouseButtons.Left);

        Assert.That(_EdgeLength.OffsetDistance, Is.GreaterThan(distance + 1.0));
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 1));
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { _Set }), "Dragging does not change the selection");

        _Context.UndoHandler.DoUndo(1);
        Assert.That(_Set.Measurements()[0].OffsetDistance, Is.EqualTo(distance).Within(_Precision));
        Assert.That(_Editor.SelectedItem?.Annotation, Is.SameAs(_Set.Measurements()[0]), "The restored measurement stays selected");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DragSnapsTheValueToTheMiddle()
    {
        _SelectItem(_EdgeLength);
        var (x, y) = _LabelOf(_EdgeLength);
        _Context.MoveTo(x, y);
        _Context.MouseDown(x, y, MouseButtons.Left);
        _Context.MoveTo(x + 40, y, MouseButtons.Left);
        Assert.That(_EdgeLength.ValuePosition, Is.Not.EqualTo(0.5).Within(0.01));

        _Context.MoveTo(x + 3, y - 1, MouseButtons.Left);
        Assert.That(_EdgeLength.ValuePosition, Is.EqualTo(0.5));
        _Context.MouseUp(x + 3, y - 1, MouseButtons.Left);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TabStepsThroughTheSnapTargets()
    {
        _SelectItem(_EdgeLength);
        var targets = _EdgeLength.GetOffsetSnapTargets();
        Assert.That(targets.Count, Is.GreaterThan(2), "Face planes, face normals and axes");
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        var direction = _EdgeLength.OffsetDirection;
        Assert.That(_WorkspaceController.KeyPressed(Key.Tab, ModifierKeys.None), Is.True);
        Assert.That(_EdgeLength.OffsetDirection.IsEqual(direction, 1e-6), Is.False);
        Assert.That(targets.Any(target => target.IsEqual(_EdgeLength.OffsetDirection, 1e-6)), Is.True);
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TurningSnapsWithinTheSnapAngle()
    {
        Dir[] targets = [Dir.DZ, Dir.DY.Reversed()];
        var near = Dir.DZ.Rotated(Ax1.OX, 5.0.ToRad());
        var far = Dir.DZ.Rotated(Ax1.OX, 20.0.ToRad());

        Assert.That(MeasurementPlacementLiveAction.SnapDirection(near, targets)?.IsEqual(Dir.DZ, 1e-9), Is.True);
        Assert.That(MeasurementPlacementLiveAction.SnapDirection(far, targets), Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DraggingInTheScratchSetIsNotUndoable()
    {
        var scratch = _WorkspaceController.ScratchAnnotationSet;
        var measurement = new EdgeLengthMeasurement(_BoxEdge(new Pnt(0, 10, 10), new Pnt(20, 10, 10)));
        measurement.PlaceAutomatically(new Dir(1, -1, 1));
        scratch.Add(measurement);
        _WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        var (x, y) = _LabelOf(measurement);
        _Context.ClickAt(x, y);
        _Context.ClickAt(x, y);
        Assert.That(_Editor?.Entity, Is.SameAs(scratch));
        Assert.That(_Editor.SelectedItem?.Annotation, Is.SameAs(measurement));

        double distance = measurement.OffsetDistance;
        _Context.MoveTo(x, y);
        _Context.MouseDown(x, y, MouseButtons.Left);
        _Context.MoveTo(x, y - 30, MouseButtons.Left);
        _Context.MouseUp(x, y - 30, MouseButtons.Left);

        Assert.That(measurement.OffsetDistance, Is.Not.EqualTo(distance).Within(_Precision));
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps));
    }

    #endregion
}
