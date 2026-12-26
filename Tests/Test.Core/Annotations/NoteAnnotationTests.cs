using System;
using System.IO;
using System.Linq;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Annotations;

/// <summary>
/// What is special about Notes. The point and the offset are tested with Numbers.
/// </summary>
[TestFixture]
public class NoteAnnotationTests
{
    Model _Model;
    AnnotationSet _Set;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        _Model = Context.InitWithDefault().Document;
        _Set = AnnotationSet.Create();
        _Model.Add(_Set);
        _Model.UndoHandler.Commit();
    }

    //--------------------------------------------------------------------------------------------------

    NoteAnnotation _AddNote(string text = NoteAnnotation.DefaultText)
    {
        var annotation = new NoteAnnotation(MeasurePoint.CreateFree(new Pnt(1, 2, 3)), text);
        _Set.Add(annotation);
        _Model.UndoHandler.Commit();
        return annotation;
    }

    //--------------------------------------------------------------------------------------------------

    NoteAnnotation _Single => (NoteAnnotation)_Set.Annotations.Single();

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShowsTextAndBox()
    {
        var annotation = _AddNote();
        Assert.That(annotation.Evaluate().Geometry.Content, Is.EqualTo(new NoteContent("Note", true)));

        annotation.Text = "Sand the edges\nBoth sides";
        annotation.HasBox = false;
        Assert.That(annotation.Evaluate().Geometry.Content, Is.EqualTo(new NoteContent("Sand the edges\nBoth sides", false)));
        Assert.Throws<ArgumentNullException>(() => _ = new NoteAnnotation(null));
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase("One\r\nTwo\rThree\nFour", new[] { "One", "Two", "Three", "Four" })]
    [TestCase("One\r\n\r\nThree", new[] { "One", "", "Three" })]
    [TestCase("  \r\n One\n  indented \r\n \r\n", new[] { "One", "  indented" })]
    public void LineBreaksAreConvertedAndTheEndsTrimmed(string text, string[] lines)
    {
        var annotation = _AddNote(text);
        Assert.That(annotation.Text, Is.EqualTo(string.Join('\n', lines)));
        Assert.That(((NoteContent)annotation.Evaluate().Geometry.Content).Lines, Is.EqualTo(lines));
    }

    //--------------------------------------------------------------------------------------------------

    // No test cases: an attribute cannot hold half a character, and a test with control characters in its name is
    // left out of a filtered run without a notice.
    [Test]
    public void ControlCharactersAreRemoved()
    {
        Assert.That(__TextOf("One\vTwo\u0001\u001f three\tfour\u007f"), Is.EqualTo("One\nTwo three\tfour"));
        Assert.That(__TextOf("One\fTwo\u0085Three\u2028Four"), Is.EqualTo("One\nTwo\nThree\nFour"));
        Assert.That(__TextOf("Whole \ud83d\ude00 and none\ufffe"), Is.EqualTo("Whole \ud83d\ude00 and none"));

        // Half a character: the first or the second half alone, at the end, and in the wrong order
        Assert.That(__TextOf("Half \ud83d and half \ude00 character"), Is.EqualTo("Half  and half  character"));
        Assert.That(__TextOf("End\ud83d"), Is.EqualTo("End"));
        Assert.That(__TextOf("Swapped\ude00\ud83d."), Is.EqualTo("Swapped."));

        // Nothing is left
        Assert.That(__TextOf("\v\u0001"), Is.EqualTo(NoteAnnotation.DefaultText));

        //----

        static string __TextOf(string text)
        {
            return new NoteAnnotation(MeasurePoint.CreateFree(Pnt.Origin), text).Text;
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Files can contain control characters, from versions that kept them.
    /// </summary>
    [Test]
    public void ControlCharactersAreRemovedOnLoading()
    {
        _AddNote("GlueHERE");
        var fileName = TestData.GetTempFilePath("NoteAnnotation_ControlCharacters.model");
        Assert.That(_Model.SaveToFile(fileName), Is.True);
        TestData.ReplaceInModelFile(fileName, "GlueHERE", "Glue\vhe\u0001re");
        var model = Model.CreateFromFile(fileName, new SerializationContext());
        File.Delete(fileName);

        var loaded = (NoteAnnotation)model.OfType<AnnotationSet>().Single().Annotations.Single();
        Assert.That(loaded.Text, Is.EqualTo("Glue\nhere"));
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(null)]
    [TestCase("")]
    [TestCase("  \r\n\t\n ")]
    public void EmptyTextIsRefused(string empty)
    {
        var annotation = _AddNote("Glue here");
        var undoSteps = _Model.UndoHandler.UndoStack.Count;
        annotation.Text = empty;
        _Model.UndoHandler.Commit();
        Assert.That(annotation.Text, Is.EqualTo("Glue here"));
        Assert.That(_Model.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps));

        Assert.That(new NoteAnnotation(MeasurePoint.CreateFree(Pnt.Origin), empty).Text, Is.EqualTo("Note"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EveryChangeIsUndoable()
    {
        _AddNote("One");
        _Single.Text = "One\nTwo";
        _Model.UndoHandler.Commit();
        _Single.HasBox = false;
        _Model.UndoHandler.Commit();

        _Model.UndoHandler.DoUndo(1);
        Assert.That(_Single.HasBox, Is.True);
        _Model.UndoHandler.DoUndo(1);
        Assert.That(_Single.Text, Is.EqualTo("One"));
        _Model.UndoHandler.DoRedo(2);
        Assert.That(_Single.Text, Is.EqualTo("One\nTwo"));
        Assert.That(_Single.HasBox, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase("Größe prüfen,\n\nÄste & Öl: 5 ß\n  \"zwei\" \\ {drei}; \t[vier] 日本 😀", true)]
    [TestCase("Note", false)]
    public void SaveAndLoad(string text, bool hasBox)
    {
        var annotation = _AddNote(text);
        Assert.That(annotation.Text, Is.EqualTo(text));
        annotation.HasBox = hasBox;
        annotation.Offset = new Vec(3, -4, 12);

        var fileName = TestData.GetTempFilePath("NoteAnnotation_SaveAndLoad.model");
        Assert.That(_Model.SaveToFile(fileName), Is.True);
        var model = Model.CreateFromFile(fileName, new SerializationContext());
        File.Delete(fileName);

        var loaded = (NoteAnnotation)model.OfType<AnnotationSet>().Single().Annotations.Single();
        Assert.That(loaded.Text, Is.EqualTo(text));
        Assert.That(loaded.HasBox, Is.EqualTo(hasBox));
        Assert.That(loaded.Evaluate().State, Is.EqualTo(AnnotationState.Ok));
        Assert.That(loaded.Evaluate().Geometry.Anchor.Distance(new Pnt(4, -2, 15)), Is.LessThan(1e-6));
    }
}
