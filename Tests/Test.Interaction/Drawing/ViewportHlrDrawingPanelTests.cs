using System.Linq;
using System.Threading;
using Macad.Core;
using Macad.Core.Drawing;
using Macad.Core.Annotations;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction.Dialogs;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Drawing;

[TestFixture, Apartment(ApartmentState.STA)]
public class ViewportHlrDrawingPanelTests
{
    const double _Precision = 1e-6;

    Box _Box;
    Body _BoxBody;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithView(500);
        var ctx = Context.Current;

        _Box = Box.Create(20, 10, 10);
        _BoxBody = TestGeomGenerator.CreateBody(_Box, Pnt.Origin);
        ctx.Document.Add(_BoxBody);
        ctx.ViewportController.SetPredefinedView(V3d_TypeOfOrientation.XposYnegZpos);
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        Context.Current.Deinit();
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    PointDistanceMeasurement _Distance(Pnt start, Pnt end)
    {
        MeasurePoint __Vertex(Pnt local)
        {
            var vertex = _Box.GetBRep().Vertices().Single(v => v.Pnt().IsEqual(local, _Precision));
            return MeasurePoint.CreateAtVertex(_BoxBody, _Box.GetSubshapeReference(vertex));
        }

        var distance = new PointDistanceMeasurement(__Vertex(start), __Vertex(end))
        {
            OffsetDirection = Dir.DY.Reversed(),
            OffsetDistance = 5
        };
        return distance;
    }

    //--------------------------------------------------------------------------------------------------

    AnnotationSet _CreateSet(string name)
    {
        var set = AnnotationSet.Create();
        set.Name = name;
        set.Add(_Distance(new Pnt(0, 0, 0), new Pnt(20, 0, 0)));
        Context.Current.Document.Add(set);
        Context.Current.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        return set;
    }

    //--------------------------------------------------------------------------------------------------

    AnnotationSet _CreateScratchSet()
    {
        var ctx = Context.Current;
        var scratch = ctx.WorkspaceController.ScratchAnnotationSet;
        scratch.Add(_Distance(new Pnt(0, 0, 10), new Pnt(20, 0, 10)));
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        return scratch;
    }

    //--------------------------------------------------------------------------------------------------

    static ViewportHlrDrawingPanel _CreatePanel()
    {
        return new ViewportHlrDrawingPanel(Context.Current.Workspace.Viewport);
    }

    //--------------------------------------------------------------------------------------------------

    static AnnotationSet[] _DrawnSets(ViewportHlrDrawingPanel panel)
    {
        return panel.Drawing.OfType<AnnotationSetDrawing>().Select(element => element.AnnotationSet).ToArray();
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Visible sets

    [Test]
    public void VisibleSetsFollowVisibilityAndLayers()
    {
        var ctx = Context.Current;
        var visibleSet = _CreateSet("Visible");
        var hiddenSet = _CreateSet("Hidden");
        var setOnHiddenLayer = _CreateSet("On hidden layer");
        var layer = new Layer() { Name = "Hidden layer" };
        ctx.Layers.Add(layer);
        setOnHiddenLayer.Layer = layer;
        hiddenSet.IsVisible = false;
        layer.IsVisible = false;
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();

        Assert.That(ctx.WorkspaceController.VisualObjects.GetVisibleAnnotationSets(), Is.EquivalentTo(new[] { visibleSet }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void VisibleSetsFollowIsolate()
    {
        var ctx = Context.Current;
        var set = _CreateSet("Set");
        var scratch = _CreateScratchSet();
        var visualObjects = ctx.WorkspaceController.VisualObjects;
        Assert.That(visualObjects.GetVisibleAnnotationSets(), Is.EquivalentTo(new[] { set, scratch }));

        // Isolation hides a set, but not the Scratch set
        visualObjects.SetIsolatedEntities(new InteractiveEntity[] { _BoxBody });
        Assert.That(visualObjects.GetVisibleAnnotationSets(), Is.EquivalentTo(new[] { scratch }));

        visualObjects.SetIsolatedEntities(new InteractiveEntity[] { _BoxBody, set });
        Assert.That(visualObjects.GetVisibleAnnotationSets(), Is.EquivalentTo(new[] { set, scratch }));
        visualObjects.SetIsolatedEntities(null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void VisibleSetsIncludeScratchSetOnlyWhenShown()
    {
        var ctx = Context.Current;
        var scratch = _CreateScratchSet();
        Assert.That(ctx.WorkspaceController.VisualObjects.GetVisibleAnnotationSets(), Is.EquivalentTo(new[] { scratch }));

        Macad.Interaction.AnnotationCommands.ToggleScratchSetVisibility.Execute();
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        Assert.That(ctx.WorkspaceController.VisualObjects.GetVisibleAnnotationSets(), Is.Empty);

        Macad.Interaction.AnnotationCommands.ToggleScratchSetVisibility.Execute();
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Panel

    [Test]
    public void VisibleModeTakesVisibleSets()
    {
        var ctx = Context.Current;
        var first = _CreateSet("First");
        var second = _CreateSet("Second");
        second.IsVisible = false;
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();

        var panel = _CreatePanel();
        Assert.That(panel.AnnotationsOptionAvailable, Is.True);
        Assert.That(_DrawnSets(panel), Is.EqualTo(new[] { first }));

        // In the projection of the HLR drawing
        var hlr = panel.Drawing.OfType<HlrDrawing>().Single();
        var element = panel.Drawing.OfType<AnnotationSetDrawing>().Single();
        Assert.That(element.Projection, Is.EqualTo(hlr.Projection));
        Assert.That(element.Elements.Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SelectedModeTakesSelectedSets()
    {
        var ctx = Context.Current;
        var first = _CreateSet("First");
        var second = _CreateSet("Second");
        ctx.WorkspaceController.Selection.SelectEntities(new InteractiveEntity[] { _BoxBody, second });

        var panel = _CreatePanel();
        Assert.That(panel.IncludeSelectedElementsOnly, Is.True);
        Assert.That(_DrawnSets(panel), Is.EqualTo(new[] { second }));

        panel.IncludeSelectedElementsOnly = false;
        Assert.That(_DrawnSets(panel), Is.EquivalentTo(new[] { first, second }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SettingTogglesMeasurementsAndIsSaved()
    {
        _CreateSet("Set");

        var panel = _CreatePanel();
        Assert.That(panel.Settings.IncludeAnnotations, Is.True, "On by default");
        Assert.That(_DrawnSets(panel).Length, Is.EqualTo(1));

        panel.Settings.IncludeAnnotations = false;
        Assert.That(_DrawnSets(panel), Is.Empty);
        Assert.That(panel.AnnotationsOptionAvailable, Is.True);
        panel.CommitSettings();

        var next = _CreatePanel();
        Assert.That(next.Settings.IncludeAnnotations, Is.False);
        Assert.That(_DrawnSets(next), Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SettingIsAvailableForAnyKindOfAnnotation()
    {
        var ctx = Context.Current;
        var set = AnnotationSet.Create();
        set.Add(new NumberAnnotation(MeasurePoint.CreateFree(new Pnt(5, 5, 20)), "1"));
        ctx.Document.Add(set);
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();

        var panel = _CreatePanel();
        Assert.That(panel.AnnotationsOptionAvailable, Is.True, "Also without measurements");
        Assert.That(panel.Drawing.OfType<AnnotationSetDrawing>().Single().Elements.Single(), Is.InstanceOf<NumberElement>());

        panel.Settings.IncludeAnnotations = false;
        Assert.That(_DrawnSets(panel), Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SettingIsDisabledWithNothingToInclude()
    {
        var ctx = Context.Current;
        var panel = _CreatePanel();
        Assert.That(panel.AnnotationsOptionAvailable, Is.False);
        Assert.That(_DrawnSets(panel), Is.Empty);

        // An empty set has nothing to include either
        var emptySet = AnnotationSet.Create();
        ctx.Document.Add(emptySet);
        ctx.WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        Assert.That(_CreatePanel().AnnotationsOptionAvailable, Is.False);

        // Only the selected body: no set to include
        _CreateSet("Set");
        ctx.WorkspaceController.Selection.SelectEntity(_BoxBody);
        panel = _CreatePanel();
        Assert.That(panel.AnnotationsOptionAvailable, Is.False);
        panel.IncludeSelectedElementsOnly = false;
        Assert.That(panel.AnnotationsOptionAvailable, Is.True);
    }

    #endregion
}
