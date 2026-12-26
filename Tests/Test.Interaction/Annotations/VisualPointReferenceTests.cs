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
using Macad.Interaction.Visual;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Annotations;

/// <summary>
/// The look of Point references in the viewport, and picking their lines.
/// </summary>
[TestFixture]
public class VisualPointReferenceTests
{
    const string _BasePath = @"Interaction\Annotations\VisualPointReference";
    const double _Precision = 1e-6;

    static Context _Context => Context.Current;
    static WorkspaceController _WorkspaceController => Context.Current.WorkspaceController;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithView(500);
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

    static Body _AddBody(Shape shape, double x = 0)
    {
        var body = TestGeomGenerator.CreateBody(shape, new Pnt(x, 0, 0));
        _Context.Document.Add(body);
        return body;
    }

    //--------------------------------------------------------------------------------------------------

    static Body _AddBox()
    {
        return _AddBody(Box.Create(20, 10, 10));
    }

    //--------------------------------------------------------------------------------------------------

    static PointReference _OnFace(Body body, double x, double y, double z)
    {
        var point = new Pnt(x, y, z);
        var vertex = new BRepBuilderAPI_MakeVertex(point).Vertex();
        var face = body.Shape.GetBRep().Faces().Single(f => new BRepExtrema_DistShapeShape(vertex, f).Value() < 1e-4);
        return new PointReference(MeasurePoint.CreateOnFace(body, body.Shape.GetSubshapeReference(face), point.Transformed(body.GetTransformation())));
    }

    //--------------------------------------------------------------------------------------------------

    static PointReference _OnVertex(Body body, double x, double y, double z)
    {
        var vertex = body.Shape.GetBRep().Vertices().Single(v => v.Pnt().IsEqual(new Pnt(x, y, z), _Precision));
        return new PointReference(MeasurePoint.CreateAtVertex(body, body.Shape.GetSubshapeReference(vertex)));
    }

    //--------------------------------------------------------------------------------------------------

    static PointReference _Free(double x, double y, double z)
    {
        return new PointReference(MeasurePoint.CreateFree(new Pnt(x, y, z)));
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
    /// On the three visible faces of a box and on a vertex of it.
    /// </summary>
    static AnnotationSet _AddSetOnBox(Body box)
    {
        return _AddSet(_OnFace(box, 6, 0, 5), _OnFace(box, 20, 5, 5), _OnFace(box, 8, 5, 10), _OnVertex(box, 0, 0, 10));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// On the three faces of a box facing away from the viewer and on the vertex between them.
    /// </summary>
    static AnnotationSet _AddSetBehindBox(Body box)
    {
        return _AddSet(_OnFace(box, 12, 10, 4), _OnFace(box, 0, 5, 5), _OnFace(box, 12, 5, 0), _OnVertex(box, 0, 10, 0));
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

    #region Look

    [TestCase(1.0)]
    [TestCase(1.5)]
    public void OnTheFacesOfABox(double dpiScale)
    {
        _WorkspaceController.ViewportLayoutManager.DpiScale = dpiScale;
        _AddSetOnBox(_AddBox());
        _Context.ViewportController.ZoomFitAll();
        _IsSame($"Box_{dpiScale * 100:F0}");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OnATurnedBox()
    {
        // No face is horizontal or vertical; seen from another side, one lies at a flat angle
        var box = _AddBox();
        box.Rotation = new Quaternion(new Vec(1, 0.6, 0.4), 0.5);
        _AddSetOnBox(box);
        _Context.ViewportController.ZoomFitAll();
        _IsSame("TurnedBox");

        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.Yneg);
        _Context.ViewportController.ZoomFitAll();
        _IsSame("TurnedBox_Front");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OnACylinder()
    {
        var cylinder = _AddBody(Cylinder.Create(10, 20));
        var angles = new[] { -100, -70, -45, -20, 10 };
        _AddSet(angles.Select((degrees, index) => _OnFace(cylinder, 10 * Math.Cos(degrees * Math.PI / 180), 10 * Math.Sin(degrees * Math.PI / 180), 4 + index * 3))
                      .Append(_OnFace(cylinder, 2, 3, 20)).ToArray<Annotation>());
        _Context.ViewportController.ZoomFitAll();
        _IsSame("Cylinder");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void InsideOfAHole()
    {
        // The faces are drawn as facets, which are in front of the points of a hollow face
        var ring = _AddBody(Cylinder.Create(12, 6));
        var tool = _AddBody(Cylinder.Create(10, 6));
        BooleanCut.Create(ring, new BodyShapeOperand(tool));
        tool.IsVisible = false;
        var angles = new[] { 55, 95, 137, 172, 210 };
        _AddSet(angles.Select(degrees => _OnFace(ring, 10 * Math.Cos(degrees * Math.PI / 180), 10 * Math.Sin(degrees * Math.PI / 180), 4)).ToArray<Annotation>());
        _Context.ViewportController.ZoomFitAll();
        _IsSame("Hole");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WithoutAFaceItFacesTheScreen()
    {
        var box = _AddBox();
        var edge = box.Shape.GetBRep().Edges().Single(e => new BRepExtrema_DistShapeShape(new BRepBuilderAPI_MakeVertex(new Pnt(8, 0, 10)).Vertex(), e).Value() < _Precision);
        _AddSet(_OnVertex(box, 20, 0, 10),
                new PointReference(MeasurePoint.CreateOnEdge(box, box.Shape.GetSubshapeReference(edge), new Pnt(8, 0, 10))),
                _Free(-5, 0, 5));
        _Context.ViewportController.ZoomFitAll();
        _IsSame("NoFace");

        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.Yneg);
        _IsSame("NoFace_Front");
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(1.0, "Hidden")]
    [TestCase(1.5, "Hidden_150")]
    public void HiddenBehindTheModel(double dpiScale, string name)
    {
        _WorkspaceController.ViewportLayoutManager.DpiScale = dpiScale;
        _AddSetBehindBox(_AddBox());
        _Context.ViewportController.ZoomFitAll();
        _IsSame(name);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SameSizeAtEveryZoom()
    {
        _AddSetOnBox(_AddBox());
        _Context.ViewportController.ZoomFitAll();
        _IsSame("Box_100");
        _Context.ViewportController.Zoom(-8);
        _IsSame("Box_ZoomedOut");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Selected()
    {
        var set = _AddSetOnBox(_AddBox());
        _Context.ViewportController.ZoomFitAll();
        _WorkspaceController.Selection.SelectEntity(set);
        _WorkspaceController.Invalidate();
        _IsSame("Selected");

        ((AnnotationSetEditor)_WorkspaceController.CurrentEditor).SelectAnnotation(set.Annotations[1]);
        _WorkspaceController.Invalidate();
        _IsSame("SelectedSingle");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Broken()
    {
        var box = _AddBox();
        var set = _AddSetOnBox(box);
        _Context.ViewportController.ZoomFitAll();

        _Context.Document.Remove(box);
        box.Remove();
        Assert.That(set.Annotations[0].Evaluate().State, Is.EqualTo(AnnotationState.Broken));
        _Update();
        _IsSame("Broken");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Hovered()
    {
        var set = _AddSetOnBox(_AddBox());
        _Context.ViewportController.ZoomFitAll();
        _WorkspaceController.Selection.SelectEntity(set);
        ((AnnotationSetEditor)_WorkspaceController.CurrentEditor).SelectAnnotation(set.Annotations[0]);
        var (x, y) = _Screen(set.Annotations[2]);
        _Context.MoveTo(x, y);
        _IsSame("Hovered");
    }

    #endregion

    #region Picking and zoom

    [TestCase(1.0)]
    [TestCase(1.5)]
    public void PickedAtItsLines(double dpiScale)
    {
        _WorkspaceController.ViewportLayoutManager.DpiScale = dpiScale;
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.Yneg);
        var box = _AddBox();
        var set = _AddSet(_OnFace(box, 6, 0, 5), _OnVertex(box, 20, 0, 10));
        _Context.ViewportController.ZoomFitAll();
        _Context.ViewportController.V3dView.Redraw();

        int inside = (int)(6 * dpiScale), outside = (int)(16 * dpiScale);
        foreach (var annotation in set.Annotations)
        {
            var (x, y) = _Screen(annotation);
            foreach (var (dx, dy) in new[] { (0, 0), (inside, 0), (-inside, 0), (0, inside), (0, -inside) })
            {
                _Context.ClickAt(x + dx, y + dy);
                Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { set }), $"{dx}, {dy}");
                _Context.ClickAt(5, 5);
            }
            _Context.ClickAt(x - outside, y);
            Assert.That(_WorkspaceController.Selection.SelectedEntities, Does.Not.Contain(set), "Beside the line");
            _Context.ClickAt(5, 5);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(false)]
    [TestCase(true)]
    public void PickedInEveryDirectionOfTheView(bool isHidden)
    {
        var box = _AddBox();
        var set = isHidden ? _AddSetBehindBox(box) : _AddSetOnBox(box);
        _Context.ViewportController.ZoomFitAll();
        _WorkspaceController.Selection.SelectEntity(set);
        var editor = (AnnotationSetEditor)_WorkspaceController.CurrentEditor;
        foreach (var annotation in set.Annotations)
        {
            var (x, y) = _Screen(annotation);
            _Context.ClickAt(x, y);
            Assert.That(editor.SelectedItem?.Annotation, Is.SameAs(annotation));
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ZoomFitIncludesTheLines()
    {
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.Yneg);
        var box = _AddBox();
        var set = _AddSet(_OnVertex(box, 0, 0, 0), _OnVertex(box, 20, 0, 10));
        DocumentExplorerPanelModel.ZoomFitCommand.Execute(set);
        _IsSame("ZoomFitSet");
    }

    #endregion
}
