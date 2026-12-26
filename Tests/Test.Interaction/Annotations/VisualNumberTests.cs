using System.Collections.Generic;
using System.IO;
using System.Linq;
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
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Annotations;

/// <summary>
/// The look of Numbers in the viewport, and with them of every element in a border at the end of a leader.
/// </summary>
[TestFixture]
public class VisualNumberTests
{
    const string _BasePath = @"Interaction\Annotations\VisualNumber";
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

        // Box 20 x 10 x 10 at the origin
        _Box = Box.Create(20, 10, 10);
        _BoxBody = TestGeomGenerator.CreateBody(_Box, new Pnt(0, 0, 0));
        _Context.Document.Add(_BoxBody);
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.XposYnegZpos);
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        Context.Current.Deinit();
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    MeasurePoint _Vertex(double x, double y, double z)
    {
        var vertex = _Box.GetBRep().Vertices().Single(v => v.Pnt().IsEqual(new Pnt(x, y, z), _Precision));
        return MeasurePoint.CreateAtVertex(_BoxBody, _Box.GetSubshapeReference(vertex));
    }

    //--------------------------------------------------------------------------------------------------

    static NumberAnnotation _Number(MeasurePoint point, string label, BorderShape shape, Vec offset = default)
    {
        return new NumberAnnotation(point, label) { BorderShapeName = shape.Name, Offset = offset };
    }

    //--------------------------------------------------------------------------------------------------

    static AnnotationSet _AddSet(params NumberAnnotation[] numbers)
    {
        var set = AnnotationSet.Create();
        foreach (var number in numbers)
        {
            set.Add(number);
        }
        _Context.Document.Add(set);
        _Update();
        return set;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// One Number of every shape: with a leader in front of the box, above it and hidden behind it, and on
    /// its point without a leader, on a visible and on a hidden corner.
    /// </summary>
    AnnotationSet _AddSetOnBox()
    {
        return _AddSet(_Number(_Vertex(0, 0, 0), "1", BorderShape.Circle, new Vec(-4, -4, -4)),
                       _Number(_Vertex(0, 0, 10), "2", BorderShape.Square, new Vec(-3, 0, 6)),
                       _Number(_Vertex(20, 0, 10), "12a", BorderShape.Triangle),
                       _Number(_Vertex(0, 10, 0), "4", BorderShape.Diamond, new Vec(6, 0, 0)),
                       _Number(_Vertex(20, 10, 0), "5", BorderShape.Hexagon, new Vec(6, 6, 0)),
                       _Number(_Vertex(20, 10, 10), "10", BorderShape.Circle, new Vec(0, 0, 8)));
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

    static (int X, int Y) _Screen(Annotation annotation)
    {
        Assert.That(_Context.ViewportController.PointToScreen(annotation.Evaluate().Geometry.Anchor, out int x, out int y), Is.True);
        return (x, y);
    }

    #endregion

    #region Shapes

    [TestCase(1.0)]
    [TestCase(1.5)]
    public void BorderShapesFitTheLabel(double dpiScale)
    {
        _WorkspaceController.ViewportLayoutManager.DpiScale = dpiScale;
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.Yneg);

        // One column per shape, one row per length of the label
        var numbers = new List<NumberAnnotation>();
        string[] labels = ["1", "12", "12a", "12345"];
        for (int column = 0; column < BorderShape.All.Count; column++)
        {
            for (int row = 0; row < labels.Length; row++)
            {
                numbers.Add(_Number(MeasurePoint.CreateFree(new Pnt(column * 10 - 10, -5, 15 - row * 8)), labels[row], BorderShape.All[column]));
            }
        }
        _AddSet(numbers.ToArray());

        _Context.ViewportController.ZoomFitAll();
        _IsSame($"BorderShapes_{dpiScale * 100:F0}");
    }

    #endregion

    #region States

    [Test]
    public void Normal()
    {
        _AddSetOnBox();
        _Context.ViewportController.ZoomFitAll();
        _IsSame("Normal");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OwnColor()
    {
        _AddSetOnBox().Color = new Color(0.3f, 0.6f, 1.0f);
        _Update();
        _Context.ViewportController.ZoomFitAll();
        _IsSame("OwnColor");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ScratchSet()
    {
        _WorkspaceController.ScratchAnnotationSet.Add(_Number(_Vertex(0, 0, 10), "12a", BorderShape.Square, new Vec(-3, 0, 6)));
        _Update();
        _Context.ViewportController.ZoomFitAll();
        _IsSame("ScratchSet");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Selected()
    {
        var set = _AddSetOnBox();
        _Context.ViewportController.ZoomFitAll();
        _WorkspaceController.Selection.SelectEntity(set);
        _WorkspaceController.Invalidate();
        _IsSame("Selected");

        ((AnnotationSetEditor)_WorkspaceController.CurrentEditor).SelectAnnotation(set.Annotations[1]);
        _WorkspaceController.Invalidate();
        _IsSame("SelectedSingle");

        _WorkspaceController.Selection.SelectEntity(null);
        _WorkspaceController.Invalidate();
        _IsSame("Normal");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Broken()
    {
        var set = _AddSetOnBox();
        _Context.ViewportController.ZoomFitAll();

        _Context.Document.Remove(_BoxBody);
        _BoxBody.Remove();
        Assert.That(set.Annotations[0].Evaluate().State, Is.EqualTo(AnnotationState.Broken));
        _Update();
        _IsSame("Broken");
    }

    #endregion

    #region Order

    [Test]
    public void LeaderEndsAtTheOutlineFromEverySide()
    {
        // The points are nearer to the viewer than the elements, so the leaders run away from the viewer
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.Yneg);
        _AddSet(_Number(_Vertex(0, 0, 10), "1", BorderShape.Circle, new Vec(-6, 40, 6)),
                _Number(_Vertex(20, 0, 10), "12345", BorderShape.Square, new Vec(6, 40, 6)),
                _Number(_Vertex(20, 0, 0), "3", BorderShape.Hexagon, new Vec(0, -40, 5)));
        _Context.ViewportController.ZoomFitAll();
        _IsSame("LeadersInDepth");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SelectedIsOnTop()
    {
        var set = _AddSet(_Number(_Vertex(0, 0, 10), "1", BorderShape.Square),
                          _Number(_Vertex(0, 0, 10), "2", BorderShape.Square, new Vec(1, 0, 0)));
        var other = _AddSet(_Number(_Vertex(0, 0, 10), "3", BorderShape.Square, new Vec(2, 0, 0)));
        other.Color = new Color(0.3f, 0.6f, 1.0f);
        _Update();
        _Context.ViewportController.ZoomFitAll();
        _IsSame("Overlapping");

        _WorkspaceController.Selection.SelectEntity(set);
        ((AnnotationSetEditor)_WorkspaceController.CurrentEditor).SelectAnnotation(set.Annotations[0]);
        _WorkspaceController.Invalidate();
        _IsSame("OverlappingSelected");
    }

    #endregion

    #region Hover and picking

    [TestCase(VisualParameterSet.HighlightStyles.Modern)]
    [TestCase(VisualParameterSet.HighlightStyles.Classic)]
    public void SeeThroughWhileHoveredOnItsPoint(VisualParameterSet.HighlightStyles highlightStyle)
    {
        var paramSet = _Context.Parameters.Get<VisualParameterSet>();
        paramSet.HighlightStyle = highlightStyle;
        try
        {
            // One on its point, one with a leader
            var set = _AddSet(_Number(_Vertex(20, 0, 10), "1", BorderShape.Circle),
                              _Number(_Vertex(0, 0, 10), "2", BorderShape.Circle, new Vec(-3, 0, 6)));
            _Context.ViewportController.ZoomFitAll();
            _IsSame("HoverNone");

            _WorkspaceController.Selection.SelectEntity(set);
            ((AnnotationSetEditor)_WorkspaceController.CurrentEditor).SelectAnnotation(set.Annotations[1]);
            var (x, y) = _Screen(set.Annotations[0]);
            _Context.MoveTo(x, y);
            _IsSame($"HoverOnPoint{highlightStyle}");

            // The other one does not cover its point
            ((AnnotationSetEditor)_WorkspaceController.CurrentEditor).SelectAnnotation(set.Annotations[0]);
            (x, y) = _Screen(set.Annotations[1]);
            _Context.MoveTo(x, y);
            _IsSame($"HoverWithLeader{highlightStyle}");

            // Selected ones also turn see-through, in the selection colour
            (x, y) = _Screen(set.Annotations[0]);
            _Context.MoveTo(x, y);
            _IsSame($"HoverSelected{highlightStyle}");

            _Context.MoveTo(0, 0);
            _WorkspaceController.Selection.SelectEntity(null);
            _WorkspaceController.Invalidate();
            _IsSame("HoverNone");
        }
        finally
        {
            paramSet.HighlightStyle = VisualParameterSet.HighlightStyles.Modern;
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Three overlapping Numbers, and one of another set above them. The hovered one comes to the top, also above a
    /// selected one, and goes back to its place afterwards.
    /// </summary>
    [TestCase(VisualParameterSet.HighlightStyles.Modern)]
    [TestCase(VisualParameterSet.HighlightStyles.Classic)]
    public void HoveredOneIsOnTop(VisualParameterSet.HighlightStyles highlightStyle)
    {
        var paramSet = _Context.Parameters.Get<VisualParameterSet>();
        paramSet.HighlightStyle = highlightStyle;
        try
        {
            var set = _AddSet(_Number(_Vertex(0, 0, 10), "1111", BorderShape.Square, new Vec(0, 0, 6)),
                              _Number(_Vertex(0, 0, 10), "2222", BorderShape.Square, new Vec(2, 0, 6)),
                              _Number(_Vertex(0, 0, 10), "3333", BorderShape.Square, new Vec(4, 0, 6)));
            _AddSet(_Number(_Vertex(0, 0, 10), "4444", BorderShape.Square, new Vec(-2, 0, 6)));
            _Context.ViewportController.ZoomFitAll();
            _IsSame("OverlapNone");

            // The set is selected and shows the last one as selected; the first one is hovered
            _WorkspaceController.Selection.SelectEntity(set);
            var editor = (AnnotationSetEditor)_WorkspaceController.CurrentEditor;
            editor.SelectAnnotation(set.Annotations[2]);
            _WorkspaceController.Invalidate();
            _IsSame("OverlapSelected");
            var (x, y) = _Screen(set.Annotations[0]);
            _Context.MoveTo(x + 3, y);
            _IsSame($"OverlapHover{highlightStyle}");

            // The next one, without leaving the set
            (x, y) = _Screen(set.Annotations[1]);
            _Context.MoveTo(x + 3, y);
            _IsSame($"OverlapHoverNext{highlightStyle}");

            _Context.MoveTo(0, 0);
            _IsSame("OverlapSelected");
            _WorkspaceController.Selection.SelectEntity(null);
            _WorkspaceController.Invalidate();
            _IsSame("OverlapNone");
        }
        finally
        {
            paramSet.HighlightStyle = VisualParameterSet.HighlightStyles.Modern;
        }
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(1.0)]
    [TestCase(1.5)]
    public void PickedInsideOfItsBorder(double dpiScale)
    {
        _WorkspaceController.ViewportLayoutManager.DpiScale = dpiScale;
        var set = _AddSet(_Number(_Vertex(0, 0, 10), "12345", BorderShape.Square, new Vec(-3, 0, 6)));
        _Context.ViewportController.ZoomFitAll();
        var (x, y) = _Screen(set.Annotations[0]);

        // About 41 x 20 pixels
        _Context.ClickAt(x, y);
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { set }), "In the middle");
        _Context.ClickAt(5, 5);
        _Context.ClickAt(x + (int)(24 * dpiScale), y);
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.Empty, "Beside the border");
        _Context.ClickAt(x, y - (int)(14 * dpiScale));
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.Empty, "Above the border");
        _Context.ClickAt(x + (int)(17 * dpiScale), y - (int)(7 * dpiScale));
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { set }), "In the corner of the border");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ZoomFitIncludesTheBorder()
    {
        var set = _AddSet(_Number(_Vertex(0, 0, 10), "123456789", BorderShape.Triangle),
                          _Number(_Vertex(20, 0, 10), "123456789", BorderShape.Hexagon));
        DocumentExplorerPanelModel.ZoomFitCommand.Execute(set);
        _IsSame("ZoomFitSet");
    }

    #endregion
}
