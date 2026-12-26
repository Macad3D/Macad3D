using System.Linq;
using System.Windows;
using System.Windows.Media;
using Macad.Core.Annotations;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction;
using Macad.Interaction.Dialogs;
using Macad.Interaction.Editors.Annotations;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Annotations;

/// <summary>
/// Starting the tool for Symbols, what is remembered for the next one, the property panel, the list and the
/// clipboard. How annotations are placed and moved is tested with Numbers.
/// </summary>
[TestFixture]
public class SymbolToolTests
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
    /// Starts the tool like a tile does, or like the button without a symbol.
    /// </summary>
    static SymbolTool _Start(AnnotationSymbol symbol = null)
    {
        Assert.That(AnnotationCommands.AnnotateSymbol.CanExecute(symbol), Is.True);
        AnnotationCommands.AnnotateSymbol.Execute(symbol);
        Assert.That(_WorkspaceController.CurrentTool, Is.InstanceOf<SymbolTool>());
        return (SymbolTool)_WorkspaceController.CurrentTool;
    }

    //--------------------------------------------------------------------------------------------------

    static SymbolAnnotation _Place(Pnt point)
    {
        var tool = (SymbolTool)_WorkspaceController.CurrentTool;
        Assert.That(_Context.ViewportController.PointToScreen(point, out int x, out int y), Is.True);
        _Context.ClickAt(x, y);
        Assert.That(tool.IsPlacing, Is.True);
        _Context.ClickAt(x + 50, y - 40);
        Assert.That(tool.IsPlacing, Is.False);
        var symbol = (SymbolAnnotation)tool.TargetSet.Annotations[^1];
        Assert.That(_Editor?.SelectedItem?.Annotation, Is.SameAs(symbol));
        return symbol;
    }

    //--------------------------------------------------------------------------------------------------

    static SymbolAnnotation _AddSelected(AnnotationSymbol symbol)
    {
        var set = AnnotationSet.Create();
        var annotation = new SymbolAnnotation(MeasurePoint.CreateFree(_Corner), symbol);
        set.Add(annotation);
        _Context.Document.Add(set);
        _Context.UndoHandler.Commit();
        _WorkspaceController.Selection.SelectEntity(set);
        _Editor.SelectAnnotation(annotation);
        return annotation;
    }

    #endregion

    #region Starting and remembering

    [Test]
    public void TileStartsWithItsSymbolAndRepeats()
    {
        var tool = _Start(AnnotationSymbol.Drill);
        Assert.That(tool.Symbol, Is.SameAs(AnnotationSymbol.Drill));
        foreach (var point in new[] { _Corner, _OnFrontFace })
        {
            Assert.That(_Place(point).SymbolName, Is.EqualTo("Drill"));
            Assert.That(_WorkspaceController.CurrentTool, Is.SameAs(tool));
        }
        Assert.That(_Scratch.Annotations.Count, Is.EqualTo(2));

        WorkspaceCommands.Escape.Execute();
        Assert.That(_WorkspaceController.CurrentTool, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ButtonUsesTheLastSymbol()
    {
        Assert.That(_Start().Symbol, Is.SameAs(AnnotationSymbol.Glue), "Before any was chosen");

        // Another tile while the tool is running
        _Start(AnnotationSymbol.Sand);
        WorkspaceCommands.Escape.Execute();
        Assert.That(_Start().Symbol, Is.SameAs(AnnotationSymbol.Sand));
        Assert.That(_Context.EditorState.LastSymbol, Is.SameAs(AnnotationSymbol.Sand), "Shown on the button");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BorderShapeIsRememberedPerSymbol()
    {
        var panels = _Context.EnablePropertyPanels();
        _Start(AnnotationSymbol.Cut);
        Assert.That(_Place(_Corner).BorderShapeName, Is.EqualTo("Circle"));
        panels.FindFirst<SymbolPropertyPanel>().BorderShapeName = "Hexagon";
        Assert.That(_Place(_OnFrontFace).BorderShapeName, Is.EqualTo("Hexagon"), "Without leaving the tool");

        _Start(AnnotationSymbol.Attention);
        Assert.That(_Place(_Corner).BorderShapeName, Is.EqualTo("Triangle"));
        panels.FindFirst<SymbolPropertyPanel>().BorderShapeName = "";
        Assert.That(_Place(_OnFrontFace).BorderShapeName, Is.EqualTo(""), "None is remembered too");

        _Start(AnnotationSymbol.Glue);
        Assert.That(_Place(_Corner).BorderShapeName, Is.EqualTo("Circle"), "Not touched by the others");
        _Start(AnnotationSymbol.Cut);
        Assert.That(_Place(_Corner).BorderShapeName, Is.EqualTo("Hexagon"));
        Assert.That(_Context.EditorState.LastNumberBorderShape, Is.EqualTo("Circle"), "Numbers have their own");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DisabledWithoutActiveSet()
    {
        var set1 = AnnotationSet.Create();
        var set2 = AnnotationSet.Create();
        _Context.Document.Add(set1);
        _Context.Document.Add(set2);
        _WorkspaceController.Selection.SelectEntities([set1, set2]);
        Assert.That(AnnotationCommands.AnnotateSymbol.CanExecute(null), Is.False);
        Assert.That(AnnotationCommands.AnnotateSymbol.CanExecute(AnnotationSymbol.Cut), Is.False);
    }

    #endregion

    #region Property panel, list and clipboard

    [Test]
    public void PanelEditsSymbolAndBorder()
    {
        var panels = _Context.EnablePropertyPanels();
        var annotation = _AddSelected(AnnotationSymbol.NoGlue);
        var panel = panels.FindFirst<SymbolPropertyPanel>();
        Assert.That(panel, Is.Not.Null);
        Assert.That(panel.SymbolTitle, Is.EqualTo("Do not glue"));
        Assert.That(panel.DrawnSymbol, Is.SameAs(AnnotationSymbol.NoGlue));
        Assert.That(panel.IsUnknownSymbol, Is.False);
        Assert.That(panel.References.Single().Name, Is.EqualTo("Point"));
        var undoSteps = _Context.UndoHandler.UndoStack.Count;

        panel.BorderShapeName = "Square";
        panel.SelectSymbolCommand.Execute(AnnotationSymbol.Attention);
        Assert.That(annotation.SymbolName, Is.EqualTo("Attention"));
        Assert.That(annotation.BorderShapeName, Is.EqualTo("Square"), "The border stays");
        Assert.That(panel.SymbolTitle, Is.EqualTo("Attention"));
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 2));

        // No change, no undo step
        panel.SelectSymbolCommand.Execute(AnnotationSymbol.Attention);
        panel.BorderShapeName = "Square";
        panel.BorderShapeName = null;
        Assert.That(_Context.UndoHandler.UndoStack.Count, Is.EqualTo(undoSteps + 2));
        Assert.That(_Context.EditorState.LastSymbol, Is.SameAs(AnnotationSymbol.Glue), "Only the menu of the tool changes the one of the button");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PanelShowsAnUnknownSymbolByItsName()
    {
        var panels = _Context.EnablePropertyPanels();
        var annotation = _AddSelected(AnnotationSymbol.Cut);
        annotation.SymbolName = "Weld";
        var panel = panels.FindFirst<SymbolPropertyPanel>();
        Assert.That(panel.SymbolTitle, Is.EqualTo("Weld"));
        Assert.That(panel.IsUnknownSymbol, Is.True);
        Assert.That(panel.DrawnSymbol, Is.SameAs(AnnotationSymbol.Unknown));
        Assert.That(_Editor.SelectedItem.HasWarning, Is.False, "Not Broken");

        panel.BorderShapeName = "Diamond";
        Assert.That(annotation.BorderShapeName, Is.EqualTo("Diamond"));
        Assert.That(annotation.SymbolName, Is.EqualTo("Weld"));

        panel.SelectSymbolCommand.Execute(AnnotationSymbol.Paint);
        Assert.That(annotation.SymbolName, Is.EqualTo("Paint"));
        Assert.That(panel.IsUnknownSymbol, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ListAndClipboardHaveTheName()
    {
        _Context.Dialogs.Answer(nameof(IDialogs.AskBodyCloneBehaviour), ReferencedBodiesAnswer.UseExisting);
        var annotation = _AddSelected(AnnotationSymbol.MountainFold);
        annotation.BorderShapeName = "";
        Assert.That(_Editor.SelectedItem.TypeName, Is.EqualTo("Symbol"));
        Assert.That(_Editor.SelectedItem.ValueText, Is.EqualTo("Mountain fold"));

        WorkspaceCommands.CopyToClipboard.Execute();
        Assert.That(_Context.Clipboard.GetText(), Is.EqualTo("Mountain fold"));
        WorkspaceCommands.PasteFromClipboard.Execute();
        Assert.That(annotation.Set.Annotations.Count, Is.EqualTo(2));
        var pasted = (SymbolAnnotation)annotation.Set.Annotations[1];
        Assert.That(pasted.SymbolName, Is.EqualTo("MountainFold"));
        Assert.That(pasted.BorderShapeName, Is.EqualTo(""));

        annotation.SymbolName = "Weld";
        Assert.That(new AnnotationItem(annotation).ValueText, Is.EqualTo("Weld"));
    }

    #endregion

    #region Icons

    [Test]
    public void EverySymbolHasAnIcon()
    {
        foreach (var symbol in AnnotationSymbol.All.Append(AnnotationSymbol.Unknown))
        {
            var geometry = (Geometry)SymbolToGeometryConverter.Instance.Convert(symbol, typeof(Geometry), null, null);
            Assert.That(geometry.Bounds.IsEmpty, Is.False);
            Assert.That(new Rect(0, 0, 24, 24).Contains(geometry.Bounds), Is.True, symbol.Name);

            var image = (DrawingImage)SymbolToImageConverter.Instance.Convert(symbol, typeof(ImageSource), null, null);
            Assert.That(image.Width, Is.EqualTo(24).Within(1e-6), "All in the same scale");
            Assert.That(image.Height, Is.EqualTo(24).Within(1e-6));
        }

        // The exclamation mark points up
        var bounds = ((Geometry)SymbolToGeometryConverter.Instance.Convert(AnnotationSymbol.Attention, typeof(Geometry), null, null)).Bounds;
        Assert.That(bounds.Top, Is.EqualTo(3).Within(1e-6));
        Assert.That(bounds.Bottom, Is.EqualTo(21.5).Within(0.01));
    }

    #endregion
}
