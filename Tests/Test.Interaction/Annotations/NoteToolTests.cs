using System.Linq;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using Macad.Core.Annotations;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction;
using Macad.Interaction.Dialogs;
using Macad.Interaction.Editors.Annotations;
using Macad.Occt;
using Macad.Presentation;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Annotations;

/// <summary>
/// The tool for Notes, which ends after one, the property panel, the list and the clipboard. How annotations are
/// placed and moved is tested with Numbers.
/// </summary>
[TestFixture]
public class NoteToolTests
{
    static Context _Context => Context.Current;
    static WorkspaceController _WorkspaceController => Context.Current.WorkspaceController;
    static AnnotationSet _Scratch => _WorkspaceController.ScratchAnnotationSet;
    static AnnotationSetEditor _Editor => _WorkspaceController.CurrentEditor as AnnotationSetEditor;

    static readonly Pnt _Corner = new(0, 0, 10);
    static readonly Pnt _OnFrontFace = new(8, 0, 5);

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithView(500);
        _Context.Document.Add(TestGeomGenerator.CreateBody(Box.Create(20, 10, 10), new Pnt(0, 0, 0)));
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

    /// <summary>
    /// Starts the tool and places a Note beside a point.
    /// </summary>
    static NoteAnnotation _Place(Pnt point)
    {
        Assert.That(AnnotationCommands.AnnotateNote.CanExecute(), Is.True);
        AnnotationCommands.AnnotateNote.Execute();
        var tool = _WorkspaceController.CurrentTool as NoteTool;
        Assert.That(tool, Is.Not.Null);

        Assert.That(_Context.ViewportController.PointToScreen(point, out int x, out int y), Is.True);
        _Context.ClickAt(x, y);
        Assert.That(tool.IsPlacing, Is.True);
        _Context.ClickAt(x + 50, y - 40);
        Assert.That(_WorkspaceController.CurrentTool, Is.Null, "Ends after one");
        return (NoteAnnotation)tool.TargetSet.Annotations[^1];
    }

    //--------------------------------------------------------------------------------------------------

    static NoteAnnotation _AddSelected(string text)
    {
        var set = AnnotationSet.Create();
        var annotation = new NoteAnnotation(MeasurePoint.CreateFree(_Corner), text);
        set.Add(annotation);
        _Context.Document.Add(set);
        _Context.UndoHandler.Commit();
        _WorkspaceController.Selection.SelectEntity(set);
        _Editor.SelectAnnotation(annotation);
        return annotation;
    }

    #endregion

    #region Tool

    [Test]
    public void EndsAfterOneAndAsksForItsText()
    {
        var panels = _Context.EnablePropertyPanels();
        var note = _Place(_Corner);
        Assert.That(_Scratch.Annotations, Is.EqualTo(new[] { note }));
        Assert.That(note.Text, Is.EqualTo("Note"));
        Assert.That(note.HasBox, Is.True);
        Assert.That(note.Offset.Magnitude(), Is.GreaterThan(1));
        Assert.That(_Editor?.SelectedItem?.Annotation, Is.SameAs(note));
        Assert.That(panels.FindFirst<NotePropertyPanel>().IsTextRequested, Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SelectingDoesNotAskForTheText()
    {
        var panels = _Context.EnablePropertyPanels();
        _AddSelected("Glue");
        Assert.That(panels.FindFirst<NotePropertyPanel>().IsTextRequested, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PlacingAndTypingAreOneUndoStepEach()
    {
        var set = AnnotationSet.Create();
        _Context.Document.Add(set);
        _Context.UndoHandler.Commit();
        _WorkspaceController.Selection.SelectEntity(set);
        var panels = _Context.EnablePropertyPanels();
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        _Place(_Corner);
        panels.FindFirst<NotePropertyPanel>().Text = "Glue here";
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 2));
        _Context.UndoHandler.DoUndo(1);
        Assert.That(((NoteAnnotation)set.Annotations.Single()).Text, Is.EqualTo("Note"));
        _Context.UndoHandler.DoUndo(1);
        Assert.That(set.Annotations, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EscWhilePlacingAddsNothing()
    {
        AnnotationCommands.AnnotateNote.Execute();
        Assert.That(_Context.ViewportController.PointToScreen(_Corner, out int x, out int y), Is.True);
        _Context.ClickAt(x, y);
        WorkspaceCommands.Escape.Execute();
        Assert.That(_WorkspaceController.CurrentTool, Is.Null);
        Assert.That(_Scratch.Annotations, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BoxIsRemembered()
    {
        var panels = _Context.EnablePropertyPanels();
        Assert.That(_Place(_Corner).HasBox, Is.True, "Before any choice");
        panels.FindFirst<NotePropertyPanel>().HasBox = false;
        Assert.That(_Place(_OnFrontFace).HasBox, Is.False);
        Assert.That(_Place(_Corner).HasBox, Is.False);
        panels.FindFirst<NotePropertyPanel>().HasBox = true;
        Assert.That(_Place(_OnFrontFace).HasBox, Is.True);
        Assert.That(_Context.EditorState.LastNumberBorderShape, Is.EqualTo("Circle"), "Numbers have their own");
    }

    #endregion

    #region Text box

    /// <summary>
    /// The text box of the panel gets the focus with this. The panel itself needs the resources of the
    /// application, so it is shown in the UI tests only.
    /// </summary>
    [Test]
    public void TextBoxGetsTheFocusWithEverythingSelected([Values] bool isShownBefore)
    {
        var other = new TextBox();
        var textBox = new TextBox { AcceptsReturn = true, Text = "One\nTwo" };
        var root = new StackPanel { Children = { other } };
        using var source = new HwndSource(new HwndSourceParameters("NoteText", 200, 100) { WindowStyle = 0 });
        source.RootVisual = root;
        DispatcherHelper.DoEventsSync();
        FocusManager.SetIsFocusScope(root, true);
        other.Focus();
        Assert.That(FocusManager.GetFocusedElement(root), Is.SameAs(other));

        if (isShownBefore)
        {
            root.Children.Add(textBox);
            DispatcherHelper.DoEventsSync();
            Assert.That(textBox.IsLoaded, Is.True);
        }
        PresentationHelper.FocusAndSelectAll(textBox);
        if (!isShownBefore)
        {
            root.Children.Add(textBox);
        }
        DispatcherHelper.DoEventsSync();

        Assert.That(FocusManager.GetFocusedElement(root), Is.SameAs(textBox));
        Assert.That(textBox.SelectedText, Is.EqualTo(textBox.Text));

        // Only once, not when the text box is shown again
        other.Focus();
        root.Children.Remove(textBox);
        root.Children.Add(textBox);
        DispatcherHelper.DoEventsSync();
        Assert.That(FocusManager.GetFocusedElement(root), Is.SameAs(other));
    }

    #endregion

    #region Property panel, list and clipboard

    [Test]
    public void PanelEditsTextAndBox()
    {
        var panels = _Context.EnablePropertyPanels();
        var annotation = _AddSelected("Glue");
        var panel = panels.FindFirst<NotePropertyPanel>();
        Assert.That(panel, Is.Not.Null);
        Assert.That(panel.Text, Is.EqualTo("Glue"));
        Assert.That(panel.HasBox, Is.True);
        Assert.That(panel.References.Single().Name, Is.EqualTo("Point"));
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        panel.Text = "Größe\r\nprüfen\r\n";
        panel.HasBox = false;
        Assert.That(annotation.Text, Is.EqualTo("Größe\nprüfen"));
        Assert.That(panel.Text, Is.EqualTo("Größe\nprüfen"));
        Assert.That(annotation.HasBox, Is.False);
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 2));

        // No change, no undo step
        panel.Text = "Größe\r\nprüfen";
        panel.HasBox = false;
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 2));
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase("")]
    [TestCase(" \r\n ")]
    public void PanelRestoresTheTextInsteadOfAnEmptyOne(string empty)
    {
        var panels = _Context.EnablePropertyPanels();
        var annotation = _AddSelected("Glue");
        var panel = panels.FindFirst<NotePropertyPanel>();
        var undoSteps = _Context.UndoHandler.UndoStack.Count;
        bool isTextRaised = false;
        panel.PropertyChanged += (_, e) => isTextRaised |= e.PropertyName == nameof(NotePropertyPanel.Text);

        panel.Text = empty;
        Assert.That(annotation.Text, Is.EqualTo("Glue"));
        Assert.That(isTextRaised, Is.True, "The text box shows the previous text again");
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ListHasTheFirstLineClipboardTheWholeText()
    {
        _Context.Dialogs.Answer(nameof(IDialogs.AskBodyCloneBehaviour), ReferencedBodiesAnswer.UseExisting);
        var annotation = _AddSelected("Größe prüfen\n\nBoth sides");
        annotation.HasBox = false;
        Assert.That(_Editor.SelectedItem.TypeName, Is.EqualTo("Note"));
        Assert.That(_Editor.SelectedItem.ValueText, Is.EqualTo("Größe prüfen"));

        WorkspaceCommands.CopyToClipboard.Execute();
        Assert.That(_Context.Clipboard.GetText(), Is.EqualTo("Größe prüfen\r\n\r\nBoth sides"));
        WorkspaceCommands.PasteFromClipboard.Execute();
        Assert.That(annotation.Set.Annotations.Count, Is.EqualTo(2));
        var pasted = (NoteAnnotation)annotation.Set.Annotations[1];
        Assert.That(pasted.Text, Is.EqualTo(annotation.Text));
        Assert.That(pasted.HasBox, Is.False);
    }

    #endregion
}
