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
/// The look of Symbols in the viewport, and with them of every element without a border.
/// </summary>
[TestFixture]
public class VisualSymbolTests
{
    const string _BasePath = @"Interaction\Annotations\VisualSymbol";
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

    static SymbolAnnotation _Symbol(MeasurePoint point, AnnotationSymbol symbol, BorderShape border, Vec offset = default)
    {
        return new SymbolAnnotation(point, symbol) { BorderShapeName = border?.Name ?? "", Offset = offset };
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
    /// Symbols without a border: with a leader in front of the box, above it and hidden behind it, and on its
    /// point. One with a border beside them.
    /// </summary>
    AnnotationSet _AddSetOnBox()
    {
        _AddBox(20, 10, 10);
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.XposYnegZpos);
        var set = _AddSet(_Symbol(_Vertex(0, 0, 0), AnnotationSymbol.Glue, null, new Vec(-4, -4, -4)),
                          _Symbol(_Vertex(0, 0, 10), AnnotationSymbol.Cut, null, new Vec(-3, 0, 6)),
                          _Symbol(_Vertex(20, 0, 10), AnnotationSymbol.BothSides, null),
                          _Symbol(_Vertex(0, 10, 0), AnnotationSymbol.Sand, null, new Vec(6, 0, 0)),
                          _Symbol(_Vertex(20, 10, 10), AnnotationSymbol.Attention, BorderShape.Triangle, new Vec(0, 0, 8)));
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

    static (int X, int Y) _Screen(Annotation annotation)
    {
        Assert.That(_Context.ViewportController.PointToScreen(annotation.Evaluate().Geometry.Anchor, out int x, out int y), Is.True);
        return (x, y);
    }

    #endregion

    #region Symbols and borders

    /// <summary>
    /// All symbols on a grey body, in pairs without and with the border they start with. The last one is
    /// the unknown symbol.
    /// </summary>
    [TestCase(1.0)]
    [TestCase(1.5)]
    public void AllSymbols(double dpiScale)
    {
        _WorkspaceController.ViewportLayoutManager.DpiScale = dpiScale;
        _AddBox(100, 10, 100);
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.Yneg);

        const int columns = 5;
        var symbols = new List<SymbolAnnotation>();
        foreach (var (i, symbol) in AnnotationSymbol.All.Append(AnnotationSymbol.Unknown).Index())
        {
            for (int row = 0; row < 2; row++)
            {
                var point = MeasurePoint.CreateFree(new Pnt(12 + i % columns * 19, -5, 92 - i / columns * 34 - row * 15));
                var annotation = _Symbol(point, symbol, row == 0 ? null : symbol.DefaultBorder);
                if (symbol == AnnotationSymbol.Unknown)
                {
                    annotation.SymbolName = "Weld";
                }
                symbols.Add(annotation);
            }
        }
        _AddSet(symbols.ToArray());

        _Context.ViewportController.ZoomFitAll();
        _IsSame($"AllSymbols_{dpiScale * 100:F0}");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BorderShapesGoAroundTheSymbol()
    {
        _AddBox(100, 10, 100);
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.Yneg);

        // One column per shape, one row for each symbol that comes close to another part of the borders
        AnnotationSymbol[] rows = [AnnotationSymbol.NoGlue, AnnotationSymbol.Cut, AnnotationSymbol.ValleyFold, AnnotationSymbol.BothSides, AnnotationSymbol.Attention];
        _AddSet(rows.SelectMany((symbol, row) => BorderShape.All.Select(
                                    (shape, column) => _Symbol(MeasurePoint.CreateFree(new Pnt(12 + column * 19, -5, 88 - row * 19)), symbol, shape)))
                    .ToArray<Annotation>());
        _Context.ViewportController.ZoomFitAll();
        _IsSame("BorderShapes");
    }

    #endregion

    #region States

    [Test]
    public void NormalAndSelected()
    {
        var set = _AddSetOnBox();
        _IsSame("Normal");

        _WorkspaceController.Selection.SelectEntity(set);
        ((AnnotationSetEditor)_WorkspaceController.CurrentEditor).SelectAnnotation(set.Annotations[1]);
        _WorkspaceController.Invalidate();
        _IsSame("SelectedSingle");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OwnColor()
    {
        _AddSetOnBox().Color = new Color(0.3f, 0.6f, 1.0f);
        _Update();
        _IsSame("OwnColor");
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

    /// <summary>
    /// Without a background, the leader must end at the outline by itself, in every view.
    /// </summary>
    [TestCase(1.0)]
    [TestCase(1.5)]
    public void LeaderEndsAtTheOutline(double dpiScale)
    {
        _WorkspaceController.ViewportLayoutManager.DpiScale = dpiScale;
        _AddBox(20, 10, 10);
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.Yneg);
        _AddSet(_Symbol(_Vertex(0, 0, 10), AnnotationSymbol.Optional, null, new Vec(-6, 40, 6)),
                _Symbol(_Vertex(20, 0, 10), AnnotationSymbol.Attention, null, new Vec(6, 40, 0)),
                _Symbol(_Vertex(20, 0, 0), AnnotationSymbol.TurnOver, null, new Vec(0, -40, -8)),
                _Symbol(_Vertex(0, 0, 0), AnnotationSymbol.Drill, null, new Vec(8, -40, 5)));
        _Context.ViewportController.ZoomFitAll();
        _IsSame($"Leaders_{dpiScale * 100:F0}");
    }

    #endregion

    #region Hover and picking

    [TestCase(VisualParameterSet.HighlightStyles.Modern)]
    [TestCase(VisualParameterSet.HighlightStyles.Classic)]
    public void Hovered(VisualParameterSet.HighlightStyles highlightStyle)
    {
        var paramSet = _Context.Parameters.Get<VisualParameterSet>();
        paramSet.HighlightStyle = highlightStyle;
        try
        {
            var set = _AddSetOnBox();
            _WorkspaceController.Selection.SelectEntity(set);
            ((AnnotationSetEditor)_WorkspaceController.CurrentEditor).SelectAnnotation(set.Annotations[0]);

            // See-through on its point
            var (x, y) = _Screen(set.Annotations[2]);
            _Context.MoveTo(x, y);
            _IsSame($"HoverOnPoint{highlightStyle}");

            (x, y) = _Screen(set.Annotations[1]);
            _Context.MoveTo(x, y);
            _IsSame($"HoverWithLeader{highlightStyle}");
        }
        finally
        {
            paramSet.HighlightStyle = VisualParameterSet.HighlightStyles.Modern;
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The origin is out of view. An element without a text must not be culled then, neither on its own nor when it
    /// is hovered beside a Number, whose text it does not share the presentation with then.
    /// </summary>
    [TestCase(VisualParameterSet.HighlightStyles.Modern)]
    [TestCase(VisualParameterSet.HighlightStyles.Classic)]
    public void FarFromTheOrigin(VisualParameterSet.HighlightStyles highlightStyle)
    {
        var paramSet = _Context.Parameters.Get<VisualParameterSet>();
        paramSet.HighlightStyle = highlightStyle;
        try
        {
            _AddBox(20, 10, 10);
            _BoxBody.Position = new Pnt(300, 200, 100);
            _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.XposYnegZpos);
            _AddSet(_Symbol(_Vertex(20, 10, 10), AnnotationSymbol.Cut, null, new Vec(4, 4, 6)),
                    _Symbol(_Vertex(20, 0, 0), AnnotationSymbol.Sand, BorderShape.Square, new Vec(4, 0, -6)),
                    new PointReference(_Vertex(20, 0, 10)));
            var mixedSet = _AddSet(_Symbol(_Vertex(0, 0, 10), AnnotationSymbol.Glue, BorderShape.Circle, new Vec(-3, 0, 6)),
                                   new NumberAnnotation(_Vertex(0, 0, 0), "1") { Offset = new Vec(-3, 0, -6) });
            _Context.ViewportController.ZoomFitAll();
            _IsSame("Far");

            _WorkspaceController.Selection.SelectEntity(mixedSet);
            ((AnnotationSetEditor)_WorkspaceController.CurrentEditor).SelectAnnotation(mixedSet.Annotations[1]);
            var (x, y) = _Screen(mixedSet.Annotations[0]);
            _Context.MoveTo(x, y);
            _IsSame($"FarHover{highlightStyle}");

            _Context.MoveTo(0, 0);
            _WorkspaceController.Selection.SelectEntity(null);
            _WorkspaceController.Invalidate();
            _IsSame("Far");
        }
        finally
        {
            paramSet.HighlightStyle = VisualParameterSet.HighlightStyles.Modern;
        }
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(1.0)]
    [TestCase(1.5)]
    public void PickedAnywhereInItsSquare(double dpiScale)
    {
        _WorkspaceController.ViewportLayoutManager.DpiScale = dpiScale;
        _AddBox(20, 10, 10);
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.XposYnegZpos);
        var set = _AddSet(_Symbol(_Vertex(0, 0, 10), AnnotationSymbol.Attention, null, new Vec(-3, 0, 6)));
        _Context.ViewportController.ZoomFitAll();
        var (x, y) = _Screen(set.Annotations[0]);

        // 26 x 26 pixels
        _Context.ClickAt(x - (int)(10 * dpiScale), y - (int)(10 * dpiScale));
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.EqualTo(new[] { set }), "Beside the strokes");
        _Context.ClickAt(x, y - (int)(17 * dpiScale));
        Assert.That(_WorkspaceController.Selection.SelectedEntities, Is.Empty, "Above the symbol");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ZoomFitIncludesTheSymbol()
    {
        _AddBox(20, 10, 10);
        _Context.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.Yneg);
        var set = _AddSet(_Symbol(_Vertex(0, 0, 10), AnnotationSymbol.Glue, null),
                          _Symbol(_Vertex(20, 0, 0), AnnotationSymbol.Unknown, BorderShape.Diamond));
        DocumentExplorerPanelModel.ZoomFitCommand.Execute(set);
        _IsSame("ZoomFitSet");
    }

    #endregion
}
