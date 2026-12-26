using System.Linq;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction;
using Macad.Interaction.Dialogs;
using Macad.Interaction.Editors.Annotations;
using Macad.Interaction.Panels;
using Macad.Interaction.Visual;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Annotations;

/// <summary>
/// Viewport, editor, Reselect and clipboard with an annotation that is no measurement and has three points.
/// </summary>
[TestFixture]
public class AnnotationEditorTests
{
    const double _Precision = 1e-6;

    Body _BoxBody;
    Box _Box;
    AnnotationSet _Set;
    TestAnnotation _Annotation;

    static Context _Context => Context.Current;
    static WorkspaceController _WorkspaceController => Context.Current.WorkspaceController;
    static Model _Model => Context.Current.Document;
    static AnnotationSetEditor _Editor => _WorkspaceController.CurrentEditor as AnnotationSetEditor;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithView(500);

        // Box 20 x 10 x 10 at the origin
        _Box = Box.Create(20, 10, 10);
        _BoxBody = TestGeomGenerator.CreateBody(_Box, new Pnt(0, 0, 0));
        _Model.Add(_BoxBody);
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.XposYnegZpos);

        _Set = AnnotationSet.Create();
        _Annotation = new TestAnnotation(_BoxVertex(new Pnt(0, 0, 10)), _BoxVertex(new Pnt(20, 0, 10)), MeasurePoint.CreateFree(new Pnt(30, 0, 20))) { Height = 15 };
        _Set.Add(_Annotation);
        _Model.Add(_Set);
        _Context.UndoHandler.Commit();

        _WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        _Context.ViewportController.ZoomFitAll();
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

    void _SelectAnnotation()
    {
        _WorkspaceController.Selection.SelectEntity(_Set);
        _Editor.SelectAnnotation(_Annotation);
        Assert.That(_Editor.SelectedItem?.Annotation, Is.SameAs(_Annotation));
    }

    #endregion

    [Test]
    public void ClickSelectsTheSetThenTheAnnotation()
    {
        // The middle of the pole
        Assert.That(_Context.ViewportController.PointToScreen(new Pnt(0, 0, 17), out int x, out int y), Is.True);
        _Context.ClickAt(x, y);
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { _Set }));
        Assert.That(_Editor.SelectedItem, Is.Null);

        _Context.ClickAt(x, y);
        Assert.That(_Editor.SelectedItem?.Annotation, Is.SameAs(_Annotation));
        Assert.That((_WorkspaceController.VisualObjects.Get(_Set) as VisualAnnotationSet)?.FocusedAnnotation, Is.SameAs(_Annotation));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void HasNothingOfAMeasurement()
    {
        _SelectAnnotation();
        var item = _Editor.SelectedItem;
        Assert.That(item.TypeName, Is.EqualTo("Annotation"));
        Assert.That(item.ValueText, Is.Empty);
        Assert.That(item.MeasuredValueText, Is.Empty);
        Assert.That(item.HasWarning, Is.False);
        Assert.That(_Editor.AnnotationEditor, Is.Not.Null);
        Assert.That(_Editor.AnnotationEditor.PlacementAction, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReselectOffersEveryReference()
    {
        _SelectAnnotation();
        _Model.Remove(_BoxBody);
        _BoxBody.Remove();
        _Context.UndoHandler.Commit();
        Assert.That(_Editor.SelectedItem.IsBroken, Is.True);
        Assert.That(_Editor.SelectedItem.WarningText, Is.Not.Null);
        Assert.That(_Editor.SelectedItem.ReferenceSlots.Select(slot => slot.Input), Is.EqualTo(new[] { MeasureInput.Point, MeasureInput.Point, MeasureInput.Point }));

        var menu = new ContextMenuItems();
        _Editor.EnrichContextMenu(menu);
        Assert.That(menu.Count, Is.GreaterThan(0));

        // Pick the first two points again on a new box
        _Box = Box.Create(20, 10, 10);
        _BoxBody = TestGeomGenerator.CreateBody(_Box, new Pnt(0, 0, 0));
        _Model.Add(_BoxBody);
        _Context.UndoHandler.Commit();
        _WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        Pnt[] corners = [new(0, 0, 10), new(20, 0, 10)];
        for (int i = 0; i < corners.Length; i++)
        {
            AnnotationCommands.RepickReference.Execute(AnnotationItem.GetReferenceSlots(_Annotation)[i]);
            Assert.That(_WorkspaceController.CurrentTool, Is.InstanceOf<RepickMeasureTool>());
            Assert.That(_Context.ViewportController.PointToScreen(corners[i], out int x, out int y), Is.True);
            _Context.ClickAt(x, y);
            Assert.That(_WorkspaceController.CurrentTool, Is.Null, "The tool ends after the pick");
        }

        Assert.That(_Annotation.Evaluate().State, Is.EqualTo(AnnotationState.Ok));
        Assert.That(_Annotation.Points[0].Body, Is.SameAs(_BoxBody));
        Assert.That(_Annotation.Points[2].LastKnownPosition.Distance(new Pnt(30, 0, 20)), Is.LessThan(_Precision), "The others stay");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CopyPasteAndDelete()
    {
        _Context.Dialogs.Answer(nameof(IDialogs.AskBodyCloneBehaviour), ReferencedBodiesAnswer.UseExisting);
        _SelectAnnotation();
        WorkspaceCommands.CopyToClipboard.Execute();
        Assert.That(AnnotationClipboard.ContainsAnnotation(), Is.True);
        WorkspaceCommands.PasteFromClipboard.Execute();

        Assert.That(_Set.Annotations.Count, Is.EqualTo(2));
        var pasted = (TestAnnotation)_Set.Annotations[1];
        Assert.That(_Editor.SelectedItem?.Annotation, Is.SameAs(pasted));
        Assert.That(pasted.Points.Select(point => point.Body), Is.EqualTo(new[] { _BoxBody, _BoxBody, null }));
        Assert.That(pasted.Height, Is.EqualTo(15));

        WorkspaceCommands.DeleteEntity.Execute();
        Assert.That(_Set.Annotations, Is.EqualTo(new[] { _Annotation }));
    }
}
