using System.Linq;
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
/// Placing Point references with single clicks, their property panel, Reselect and the clipboard.
/// </summary>
[TestFixture]
public class PointReferenceToolTests
{
    Body _BoxBody;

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
        _BoxBody = TestGeomGenerator.CreateBody(Box.Create(20, 10, 10), new Pnt(0, 0, 0));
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

    static PointReferenceTool _Start()
    {
        Assert.That(AnnotationCommands.AnnotatePointReference.CanExecute(), Is.True);
        AnnotationCommands.AnnotatePointReference.Execute();
        Assert.That(_WorkspaceController.CurrentTool, Is.InstanceOf<PointReferenceTool>());
        return (PointReferenceTool)_WorkspaceController.CurrentTool;
    }

    //--------------------------------------------------------------------------------------------------

    static void _ClickAt(Pnt point)
    {
        var (x, y) = _Screen(point);
        _Context.ClickAt(x, y);
    }

    //--------------------------------------------------------------------------------------------------

    static bool _LiesInAFace(Annotation annotation)
    {
        return ((PointReferenceContent)annotation.Evaluate().Geometry.Content).Directions != null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// A set with one selected Point reference, placed with the tool.
    /// </summary>
    static PointReference _AddSelected(Pnt point)
    {
        var set = AnnotationSet.Create();
        _Context.Document.Add(set);
        _Context.UndoHandler.Commit();
        _WorkspaceController.Selection.SelectEntity(set);
        var tool = _Start();
        _ClickAt(point);
        tool.Stop();

        var reference = (PointReference)set.Annotations.Single();
        Assert.That(_Editor.SelectedItem?.Annotation, Is.SameAs(reference));
        return reference;
    }

    #endregion

    #region Placing

    [Test]
    public void EachClickAddsOneUntilEsc()
    {
        var tool = _Start();
        var points = new[] { _OnFrontFace, _OnTopFace, _Corner, _OnEdge, _Free };
        for (int i = 0; i < points.Length; i++)
        {
            _ClickAt(points[i]);
            Assert.That(_Scratch.Annotations.Count, Is.EqualTo(i + 1));
            Assert.That(_WorkspaceController.CurrentTool, Is.SameAs(tool));
            Assert.That(tool.IsPlacing, Is.False);
            Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { _Scratch }));
            Assert.That(_Editor?.SelectedItem?.Annotation, Is.SameAs(_Scratch.Annotations[i]), "The new one is selected");
        }

        var references = _Scratch.Annotations.Cast<PointReference>().ToArray();
        Assert.That(references.Select(reference => reference.Point.Kind),
                    Is.EqualTo(new[] { MeasurePointKind.OnFace, MeasurePointKind.OnFace, MeasurePointKind.Vertex, MeasurePointKind.OnEdge, MeasurePointKind.Free }));
        Assert.That(references.Select(_LiesInAFace), Is.EqualTo(new[] { true, true, false, false, false }));

        WorkspaceCommands.Escape.Execute();
        Assert.That(_WorkspaceController.CurrentTool, Is.Null);
        Assert.That(_Scratch.Annotations.Count, Is.EqualTo(5));
        Assert.That(_Editor?.SelectedItem?.Annotation, Is.SameAs(references[4]));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EachOneIsOneUndoStep()
    {
        var set = AnnotationSet.Create();
        _Context.Document.Add(set);
        _Context.UndoHandler.Commit();
        _WorkspaceController.Selection.SelectEntity(set);
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        var tool = _Start();
        _ClickAt(_OnFrontFace);
        _ClickAt(_Corner);
        Assert.That(set.Annotations.Count, Is.EqualTo(2));
        Assert.That(_Scratch.Annotations, Is.Empty);
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 2));

        tool.Stop();
        _Context.UndoHandler.DoUndo(1);
        Assert.That(((PointReference)set.Annotations.Single()).Point.Kind, Is.EqualTo(MeasurePointKind.OnFace));
    }

    #endregion

    #region Editing

    [Test]
    public void CannotBeDragged()
    {
        var reference = _AddSelected(_OnFrontFace);
        Assert.That(_Editor.AnnotationEditor.PlacementAction, Is.Null);
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        var (x, y) = _Screen(_OnFrontFace);
        _Context.MoveTo(x, y);
        _Context.MouseDown(x, y, MouseButtons.Left);
        _Context.MoveTo(x + 40, y - 40, MouseButtons.Left);
        _Context.MouseUp(x + 40, y - 40, MouseButtons.Left);
        Assert.That(reference.Offset, Is.EqualTo(Vec.Zero));
        Assert.That(reference.Evaluate().Geometry.Anchor.Distance(_OnFrontFace), Is.LessThan(0.2));
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReselectFromAFaceToAVertex()
    {
        var panels = _Context.EnablePropertyPanels();
        var reference = _AddSelected(_OnFrontFace);
        Assert.That(_LiesInAFace(reference), Is.True);
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        var row = panels.FindFirst<PointReferencePropertyPanel>().References.Single();
        Assert.That(row.Name, Is.EqualTo("Point"));
        Assert.That(row.Description, Is.EqualTo(_BoxBody.Name));
        AnnotationCommands.RepickReference.Execute(row.Slot);
        Assert.That(_WorkspaceController.CurrentTool, Is.InstanceOf<RepickMeasureTool>());
        _ClickAt(_Corner);

        Assert.That(_WorkspaceController.CurrentTool, Is.Null);
        Assert.That(reference.Point.Kind, Is.EqualTo(MeasurePointKind.Vertex));
        Assert.That(reference.Evaluate().Geometry.Anchor.Distance(_Corner), Is.LessThan(1e-4));
        Assert.That(_LiesInAFace(reference), Is.False, "Faces the screen");
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 1));

        _Context.UndoHandler.DoUndo(1);
        Assert.That(_LiesInAFace(_Editor.Entity.Annotations.Single()), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShownInTheListWithoutAValue()
    {
        _AddSelected(_OnFrontFace);
        var item = _Editor.Items.Single();
        Assert.That(item.TypeName, Is.EqualTo("Point Reference"));
        Assert.That(item.ValueText, Is.Empty);
        Assert.That(item.HasWarning, Is.False);

        _Context.Document.Remove(_BoxBody);
        Assert.That(item.HasWarning, Is.True);
        Assert.That(item.WarningText, Is.Not.Empty);
        Assert.That(_LiesInAFace(item.Annotation), Is.True, "Broken, but it still lies in the face");
    }

    #endregion

    #region Clipboard

    [Test]
    public void CopyAndPasteWithoutPlainText()
    {
        _Context.Dialogs.Answer(nameof(IDialogs.AskBodyCloneBehaviour), ReferencedBodiesAnswer.UseExisting);
        var reference = _AddSelected(_OnFrontFace);
        WorkspaceCommands.CopyToClipboard.Execute();
        Assert.That(_Context.Clipboard.GetText(), Is.Null.Or.Empty, "It shows no text");

        _WorkspaceController.Selection.SelectEntity(null);
        WorkspaceCommands.PasteFromClipboard.Execute();
        var pasted = (PointReference)_Scratch.Annotations.Single();
        Assert.That(pasted, Is.Not.SameAs(reference));
        Assert.That(pasted.Point.Body, Is.SameAs(_BoxBody));
        Assert.That(pasted.Evaluate().State, Is.EqualTo(AnnotationState.Ok));
        Assert.That(_LiesInAFace(pasted), Is.True);
    }

    #endregion
}
