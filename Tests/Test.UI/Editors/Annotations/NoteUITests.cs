using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Editors.Annotations;

[TestFixture]
public class NoteUITests : UITestBase
{
    const string _Note = "$Context.WorkspaceController.CurrentEditor.SelectedItem.Annotation";

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Places a Note beside a free point on the working plane. It goes into the Scratch set and is selected.
    /// </summary>
    void _PlaceNote()
    {
        MainWindow.Ribbon.SelectTab(RibbonTabs.Annotate);
        MainWindow.Ribbon.ClickButton("AnnotateNote");
        Assert.That(MainWindow.Ribbon.IsChecked("AnnotateNote"), Is.True);

        MainWindow.Viewport.ClickRelative(0.3, 0.6);
        MainWindow.Viewport.ClickRelative(0.35, 0.4);
        Assert.That(MainWindow.Ribbon.IsChecked("AnnotateNote"), Is.False, "The tool ends after one");
    }

    //--------------------------------------------------------------------------------------------------

    FormAdaptor _Panel()
    {
        var panel = MainWindow.PropertyView.FindPanelByClass("NotePropertyPanel");
        Assert.That(panel, Is.Not.Null, "Note panel");
        return panel;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TypingAfterPlacingReplacesTheText()
    {
        const string snapping = "$Context.EditorState.SnappingEnabled";
        const string grid = "$Context.WorkspaceController.Workspace.GridEnabled";
        var snappingBefore = Pipe.GetValue(snapping);
        var gridBefore = Pipe.GetValue(grid);

        _PlaceNote();
        Assert.That(_Panel().GetValue<string>("NoteText"), Is.EqualTo("Note"));

        // Without a click into the text box. These are shortcuts of the viewport: grid, snapping, transform
        Pipe.TypeText("gst");
        Assert.That(_Panel().GetValue<string>("NoteText"), Is.EqualTo("gst"));
        Assert.That(Pipe.GetValue(snapping), Is.EqualTo(snappingBefore));
        Assert.That(Pipe.GetValue(grid), Is.EqualTo(gridBefore));

        Keyboard.TypeSimultaneously(VirtualKeyShort.SHIFT, VirtualKeyShort.ENTER);
        Wait.UntilInputIsProcessed();
        Pipe.TypeText("w");

        // Clicking the empty viewport takes the text over and clears the selection
        MainWindow.Viewport.ClickRelative(0.9, 0.9);
        Assert.That(Pipe.GetValue<string>("$Context.WorkspaceController.ScratchAnnotationSet.Annotations.[0].Text"), Is.EqualTo("gst\nw"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EnterTakesTheText()
    {
        _PlaceNote();
        var hasBox = Pipe.GetValue<bool>(_Note + ".HasBox"); // Remembered from the last Note
        Pipe.TypeText("one");
        Keyboard.TypeSimultaneously(VirtualKeyShort.SHIFT, VirtualKeyShort.ENTER);
        Wait.UntilInputIsProcessed();
        Pipe.TypeText("two");
        Assert.That(Pipe.GetValue<string>(_Note + ".Text"), Is.EqualTo("Note"));

        Keyboard.Type(VirtualKeyShort.ENTER);
        Wait.UntilInputIsProcessed();
        Assert.That(Pipe.GetValue<string>(_Note + ".Text"), Is.EqualTo("one\ntwo"));
        Assert.That(MainWindow.Ribbon.IsChecked("AnnotateNote"), Is.False);
        Assert.That(Pipe.GetValue<bool>(_Note + ".HasBox"), Is.EqualTo(hasBox));

        // The next field has the focus
        Keyboard.Type(VirtualKeyShort.SPACE);
        Wait.UntilInputIsProcessed();
        Assert.That(Pipe.GetValue<bool>(_Note + ".HasBox"), Is.EqualTo(!hasBox));
        Assert.That(Pipe.GetValue<string>(_Note + ".Text"), Is.EqualTo("one\ntwo"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EditTextAndBox()
    {
        _PlaceNote();
        var panel = _Panel();
        panel.SetValue("NoteText", "One\r\nTwo");
        panel.Click("NoteHasBox"); // Takes the focus from the text box
        Assert.That(Pipe.GetValue<string>(_Note + ".Text"), Is.EqualTo("One\nTwo"));
        Assert.That(Pipe.GetValue<bool>(_Note + ".HasBox"), Is.False);
        Assert.That(panel.Exists("ReselectPoint"), Is.True);

        // Not accepted, the previous text comes back
        panel.Click("NoteText");
        panel.SetValue("NoteText", " ");
        panel.Click("NoteHasBox");
        Assert.That(Pipe.GetValue<string>(_Note + ".Text"), Is.EqualTo("One\nTwo"));
        Assert.That(panel.GetValue<string>("NoteText").ReplaceLineEndings("\n"), Is.EqualTo("One\nTwo"));

        // The next one takes over the choice of the box, which is on again now
        Assert.That(Pipe.GetValue<bool>(_Note + ".HasBox"), Is.True);
        panel.Click("NoteHasBox");
        _PlaceNote();
        Assert.That(Pipe.GetValue<bool>(_Note + ".HasBox"), Is.False);
    }
}
