using System;
using System.IO;
using System.Linq;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction;
using Macad.Interaction.Editors.Annotations;
using Macad.Interaction.Panels;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Annotations;

/// <summary>
/// The look of Notes in the viewport: blocks of text with and without a box, and their leader, which ends at the
/// middle of the nearer side.
/// </summary>
[TestFixture]
public class VisualNoteTests
{
    const string _BasePath = @"Interaction\Annotations\VisualNote";
    const string _Lines = "Sand the edges before\ngluing, 240 grit\n\nBeide Seiten prüfen";
    const double _Precision = 1e-6;

    Body _BoxBody;
    Box _Box;

    static Context _Context => Context.Current;
    static WorkspaceController _WorkspaceController => Context.Current.WorkspaceController;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithView(500);
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        Context.Current.Deinit();
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    void _AddBox(double x, double y, double z)
    {
        _Box = Box.Create(x, y, z);
        _BoxBody = TestGeomGenerator.CreateBody(_Box, new Pnt(0, 0, 0));
        _Context.Document.Add(_BoxBody);
    }

    //--------------------------------------------------------------------------------------------------

    MeasurePoint _Vertex(double x, double y, double z)
    {
        var vertex = _Box.GetBRep().Vertices().Single(v => v.Pnt().IsEqual(new Pnt(x, y, z), _Precision));
        return MeasurePoint.CreateAtVertex(_BoxBody, _Box.GetSubshapeReference(vertex));
    }

    //--------------------------------------------------------------------------------------------------

    static NoteAnnotation _Note(MeasurePoint point, string text, bool hasBox, Vec offset = default)
    {
        return new NoteAnnotation(point, text) { HasBox = hasBox, Offset = offset };
    }

    //--------------------------------------------------------------------------------------------------

    static AnnotationSet _AddSet(params Annotation[] annotations)
    {
        var set = AnnotationSet.Create();
        foreach (var annotation in annotations)
        {
            set.Add(annotation);
        }
        _Context.Document.Add(set);
        _Update();
        return set;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Notes with one and several lines, with and without a box: above the box, in front of it, hidden behind it and
    /// on a point.
    /// </summary>
    AnnotationSet _AddSetOnBox()
    {
        _AddBox(20, 10, 10);
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.XposYnegZpos);
        var set = _AddSet(_Note(_Vertex(0, 0, 10), _Lines, true, new Vec(-3, 0, 8)),
                          _Note(_Vertex(20, 10, 10), "Paint after\nassembly", false, new Vec(0, 0, 7)),
                          _Note(_Vertex(20, 0, 10), "Glue", true),
                          _Note(_Vertex(0, 10, 0), "Drill 3 mm", false, new Vec(12, 0, 0)),
                          _Note(_Vertex(20, 0, 0), "Note", true, new Vec(0, 0, -7)));
        _Context.ViewportController.ZoomFitAll();
        return set;
    }

    //--------------------------------------------------------------------------------------------------

    static void _Update()
    {
        _WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        _WorkspaceController.Invalidate();
    }

    //--------------------------------------------------------------------------------------------------

    static void _IsSame(string name)
    {
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, name));
    }

    //--------------------------------------------------------------------------------------------------

    static (int X, int Y) _Screen(Pnt point)
    {
        Assert.That(_Context.ViewportController.PointToScreen(point, out int x, out int y), Is.True);
        return (x, y);
    }

    #endregion

    #region Text and box

    [TestCase(true, 1.0)]
    [TestCase(false, 1.0)]
    [TestCase(true, 1.5)]
    [TestCase(false, 1.5)]
    public void Lines(bool hasBox, double dpiScale)
    {
        _WorkspaceController.ViewportLayoutManager.DpiScale = dpiScale;
        _AddBox(100, 10, 100);
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.Yneg);
        _AddSet(_Note(MeasurePoint.CreateFree(new Pnt(50, -5, 90)), "One line, ÄÖÜß", hasBox),
                _Note(MeasurePoint.CreateFree(new Pnt(50, -5, 72)), "Two lines, the\nsecond is shorter", hasBox),
                _Note(MeasurePoint.CreateFree(new Pnt(50, -5, 41)), _Lines, hasBox),
                _Note(MeasurePoint.CreateFree(new Pnt(50, -5, 12)), "i", hasBox));
        _Context.ViewportController.ZoomFitAll();
        _IsSame($"Lines_{(hasBox ? "Box" : "NoBox")}_{dpiScale * 100:F0}");
    }

    #endregion

    #region Leader

    /// <summary>
    /// The points around a Note, from its centre in pixels, and where its leader ends, as a part of half its size.
    /// </summary>
    static readonly object[] _Sides =
    [
        new object[] { "Left", -150, 0, -1, 0 },
        new object[] { "Right", 150, 20, 1, 0 },
        new object[] { "Above", 10, -100, 0, -1 },
        new object[] { "Below", -20, 100, 0, 1 },
        // Both sides face the point, the middle of the left one is nearer
        new object[] { "Corner", -120, 70, -1, 0 },
    ];

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// A Note in the middle of the view with its point beside it. The depth of the point must not matter.
    /// </summary>
    static NoteAnnotation _AddWithLeader(int x, int y, bool hasBox, double dpiScale)
    {
        _WorkspaceController.ViewportLayoutManager.DpiScale = dpiScale;
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.Yneg);
        double pixelSize = _Context.ViewportController.V3dView.Convert(1) * dpiScale;
        var offset = new Vec(-x * pixelSize, -20, y * pixelSize);
        var note = _Note(MeasurePoint.CreateFree(Pnt.Origin.Translated(offset.Reversed())), "Sand the edges\nBoth sides", hasBox, offset);
        _AddSet(note);
        _Context.ViewportController.V3dView.Redraw();
        return note;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LeaderEndsAtTheMiddleOfTheNearerSide([Values] bool hasBox, [Values("Left", "Right", "Above", "Below", "Corner")] string side)
    {
        var values = _Sides.Cast<object[]>().Single(values => (string)values[0] == side);
        _AddWithLeader((int)values[1], (int)values[2], hasBox, 1.0);
        _IsSame($"Leader_{(hasBox ? "Box" : "NoBox")}_{side}");
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The leader is picked where it is drawn, not towards the centre of the Note.
    /// </summary>
    [TestCaseSource(nameof(_Sides))]
    public void LeaderIsPickedWhereItIsDrawn(string side, int x, int y, int endX, int endY)
    {
        foreach (double dpiScale in new[] { 1.0, 1.5 })
        {
            var note = _AddWithLeader(x, y, true, dpiScale);
            var set = note.Set;
            var (centerX, centerY) = _Screen(note.Evaluate().Geometry.Anchor);

            // The box is about 100 x 40 pixels, so this end is on it or close to it
            __AssertPicked(0.1, set);
            __AssertPicked(0.5, set);
            __AssertPicked(0.8, set);

            // Half way on the straight line to the centre there is nothing, if it differs enough
            double toCenterX = x * 0.5, toCenterY = y * 0.5;
            double toEndX = (x + endX * 50) * 0.5, toEndY = (y + endY * 20) * 0.5;
            double length = Math.Sqrt((x - endX * 50) * (x - endX * 50) + (y - endY * 20) * (y - endY * 20));
            double distance = Math.Abs((toCenterX - toEndX) * (y - endY * 20) - (toCenterY - toEndY) * (x - endX * 50)) / length;
            if (distance > 10)
            {
                _Context.ClickAt(centerX + (int)(toCenterX * dpiScale), centerY + (int)(toCenterY * dpiScale));
                Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.Empty, $"{side}, towards the centre");
            }

            _WorkspaceController.Selection.SelectEntity(null);
            _Context.Document.Remove(set);
            set.Remove();
            _Update();

            //--------------------------------------------------------------------------------------------------

            void __AssertPicked(double t, AnnotationSet expected)
            {
                _WorkspaceController.Selection.SelectEntity(null);
                double pickX = x + (endX * 50 - x) * t, pickY = y + (endY * 20 - y) * t;
                _Context.ClickAt(centerX + (int)Math.Round(pickX * dpiScale), centerY + (int)Math.Round(pickY * dpiScale));
                Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { expected }), $"{side}, at {t}, {dpiScale}");
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The same Notes from two sides: the leader changes its end with the view, without a change of the set.
    /// </summary>
    [Test]
    public void LeaderFollowsTheView()
    {
        _AddBox(20, 10, 10);
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.Yneg);
        _AddSet(_Note(_Vertex(0, 0, 10), "Sand the edges", true, new Vec(-12, 0, 3)),
                _Note(_Vertex(20, 0, 10), "Both sides", false, new Vec(12, 0, 3)));
        _Context.ViewportController.ZoomFitAll();
        _IsSame("FromFront");

        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.Ypos);
        _Context.ViewportController.ZoomFitAll();
        _IsSame("FromBehind");
    }

    #endregion

    #region States

    [Test]
    public void NormalAndSelected()
    {
        var set = _AddSetOnBox();
        _IsSame("Normal");

        _WorkspaceController.Selection.SelectEntity(set);
        var editor = (AnnotationSetEditor)_WorkspaceController.CurrentEditor;
        editor.SelectAnnotation(set.Annotations[0]);
        _WorkspaceController.Invalidate();
        _IsSame("SelectedBox");

        editor.SelectAnnotation(set.Annotations[1]);
        _WorkspaceController.Invalidate();
        _IsSame("SelectedNoBox");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Broken()
    {
        var set = _AddSetOnBox();
        _Context.Document.Remove(_BoxBody);
        _BoxBody.Remove();
        Assert.That(set.Annotations[0].Evaluate().State, Is.EqualTo(AnnotationState.Broken));
        _Update();
        _IsSame("Broken");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Hovered([Values] bool hasBox)
    {
        _AddBox(20, 10, 10);
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.XposYnegZpos);
        var set = _AddSet(_Note(_Vertex(20, 0, 10), "On its point\nBoth sides", hasBox),
                          _Note(_Vertex(0, 0, 10), "Sand the edges", hasBox, new Vec(-3, 0, 6)));
        _Context.ViewportController.ZoomFitAll();
        var name = hasBox ? "Box" : "NoBox";

        // See-through on its point
        var (x, y) = _Screen(set.Annotations[0].Evaluate().Geometry.Anchor);
        _Context.MoveTo(x, y);
        _IsSame($"HoverOnPoint_{name}");

        (x, y) = _Screen(set.Annotations[1].Evaluate().Geometry.Anchor);
        _Context.MoveTo(x, y);
        _IsSame($"HoverWithLeader_{name}");
    }

    #endregion

    #region Picking and zoom

    [Test]
    public void PickedAnywhereInItsBlock([Values] bool hasBox, [Values(1.0, 1.5)] double dpiScale)
    {
        _WorkspaceController.ViewportLayoutManager.DpiScale = dpiScale;
        _AddBox(20, 10, 10);
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.XposYnegZpos);
        var set = _AddSet(_Note(_Vertex(0, 0, 10), "A long line of text\nx", hasBox, new Vec(-3, 0, 6)));
        _Context.ViewportController.ZoomFitAll();
        var (x, y) = _Screen(set.Annotations[0].Evaluate().Geometry.Anchor);

        // Right of the short second line
        _Context.ClickAt(x + (int)(45 * dpiScale), y + (int)(10 * dpiScale));
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { set }));
        _Context.ClickAt(x, y - (int)(28 * dpiScale));
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.Empty, "Above the block");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ZoomFitIncludesTheNote()
    {
        _AddBox(20, 10, 10);
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.Yneg);
        var set = _AddSet(_Note(_Vertex(0, 0, 10), _Lines, true),
                          _Note(_Vertex(20, 0, 0), "Both sides", false));
        DocumentExplorerPanelModel.ZoomFitCommand.Execute(set);
        _IsSame("ZoomFitSet");
    }

    #endregion
}
