using System.Linq;
using System.Windows.Data;
using Macad.Core.Annotations;
using Macad.Interaction.Editors.Annotations;
using Macad.Presentation;

using static Macad.Interaction.CommandHelper;

namespace Macad.Interaction;

/// <summary>
/// Commands of the ANNOTATE tab.
/// </summary>
public static class AnnotationCommands
{
    #region Measure tools

    static bool _CanAnnotate()
    {
        return CanStartTool() && (InteractiveContext.Current.WorkspaceController?.HasActiveAnnotationSet ?? false);
    }

    //--------------------------------------------------------------------------------------------------

    /// <param name="toolId">The id of the tool.</param>
    /// <param name="mode">Two-way for a split button: a click sets its state, which would end a one-way binding.</param>
    static Binding _IsToolActiveBinding(string toolId, BindingMode mode = BindingMode.OneWay)
    {
        return BindingHelper.Create(InteractiveContext.Current, $"{nameof(EditorState)}.{nameof(EditorState.ActiveTool)}", mode,
                                    EqualityToBoolConverter.Instance, toolId);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Starts measuring edges with a single click each, in the way that fits them.
    /// </summary>
    public static ActionCommand MeasureAuto { get; } = new(
        () => StartTool(new AutoMeasureTool()),
        _CanAnnotate)
    {
        Header = () => "Auto",
        Title = () => "Measure Automatically",
        Description = () => "Measures an edge with a single click: a straight edge by its length, a full circle by its diameter, an arc by its radius.",
        Icon = () => "Measure-Auto",
        IsCheckedBinding = _IsToolActiveBinding(nameof(AutoMeasureTool))
    };

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Starts measuring the distance between two points.
    /// </summary>
    public static ActionCommand MeasureDistance { get; } = new(
        () => StartTool(new DistanceMeasureTool()),
        _CanAnnotate)
    {
        Header = () => "Distance",
        Title = () => "Measure Distance",
        Description = () => "Measures the distance between two points: vertices, points on edges or faces, or snap points.",
        Icon = () => "Measure-Distance",
        IsCheckedBinding = _IsToolActiveBinding(nameof(DistanceMeasureTool))
    };

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Starts measuring the length of edges.
    /// </summary>
    public static ActionCommand MeasureEdgeLength { get; } = new(
        () => StartTool(new EdgeLengthMeasureTool()),
        _CanAnnotate)
    {
        Header = () => "Edge Length",
        Title = () => "Measure Edge Length",
        Description = () => "Measures the length of an edge; for a full circle, its circumference.",
        Icon = () => "Measure-EdgeLength",
        IsCheckedBinding = _IsToolActiveBinding(nameof(EdgeLengthMeasureTool))
    };

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Starts measuring the radius or diameter of circles and arcs.
    /// </summary>
    public static ActionCommand MeasureRadius { get; } = new(
        () => StartTool(new RadiusMeasureTool()),
        _CanAnnotate)
    {
        Header = () => "Radius",
        Title = () => "Measure Radius",
        Description = () => "Measures the radius of a circle or an arc. Press Tab while placing to switch between radius and diameter.",
        Icon = () => "Measure-Radius",
        IsCheckedBinding = _IsToolActiveBinding(nameof(RadiusMeasureTool))
    };

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Starts measuring the angle at a vertex between two other points.
    /// </summary>
    public static ActionCommand MeasurePointAngle { get; } = new(
        () => StartTool(new PointAngleMeasureTool()),
        _CanAnnotate)
    {
        Header = () => "Angle",
        Title = () => "Measure Angle (3 Points)",
        Description = () => "Measures the angle at a vertex between the rays to a start and an end point. The side follows the sweep of the mouse; press Tab while placing to switch between the inner and the reflex angle.",
        Icon = () => "Measure-Angle",
        IsCheckedBinding = _IsToolActiveBinding(nameof(PointAngleMeasureTool))
    };

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Starts measuring the angle between two straight edges or two planar faces.
    /// </summary>
    public static ActionCommand MeasureEdgeAngle { get; } = new(
        () => StartTool(new EdgeAngleMeasureTool()),
        _CanAnnotate)
    {
        Header = () => "Edge Angle",
        Title = () => "Measure Edge Angle",
        Description = () => "Measures the angle between two straight edges or two planar faces. Place the arc in another sector to measure that one.",
        Icon = () => "Measure-EdgeAngle",
        IsCheckedBinding = _IsToolActiveBinding(nameof(EdgeAngleMeasureTool))
    };

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Annotate tools

    /// <summary>
    /// Starts placing Symbols: the one given as parameter, or without a parameter the one placed last.
    /// </summary>
    public static ActionCommand<AnnotationSymbol> AnnotateSymbol { get; } = new(
        symbol =>
        {
            var editorState = InteractiveContext.Current.EditorState;
            editorState.LastSymbol = symbol ?? editorState.LastSymbol;
            StartTool(new SymbolTool(editorState.LastSymbol));
        },
        _CanAnnotate)
    {
        Header = _ => "Symbol",
        Title = _ => "Add Symbol",
        Description = _ => "Adds symbols for work steps and properties, such as cut or glue. Pick a point, then click where the symbol is shown. Open the menu to choose the symbol, the button uses the last one.",
        Icon = _ => "Annotate-Symbol",
        IsCheckedBinding = _ => _IsToolActiveBinding(nameof(SymbolTool), BindingMode.TwoWay)
    };

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Starts placing Numbers.
    /// </summary>
    public static ActionCommand AnnotateNumber { get; } = new(
        () => StartTool(new NumberTool()),
        _CanAnnotate)
    {
        Header = () => "Number",
        Title = () => "Add Number",
        Description = () => "Adds numbers in a border to identify parts or steps. Pick a point, then click where the number is shown. Each number counts on from the highest one in the set.",
        Icon = () => "Annotate-Number",
        IsCheckedBinding = _IsToolActiveBinding(nameof(NumberTool))
    };

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Starts placing a Note.
    /// </summary>
    public static ActionCommand AnnotateNote { get; } = new(
        () => StartTool(new NoteTool()),
        _CanAnnotate)
    {
        Header = () => "Note",
        Title = () => "Add Note",
        Description = () => "Adds a note with your own text. Pick a point, then click where the note is shown. Its text is typed into the property panel.",
        Icon = () => "Annotate-Note",
        IsCheckedBinding = _IsToolActiveBinding(nameof(NoteTool))
    };

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Starts placing Point references.
    /// </summary>
    public static ActionCommand AnnotatePointReference { get; } = new(
        () => StartTool(new PointReferenceTool()),
        _CanAnnotate)
    {
        Header = () => "Point Reference",
        Title = () => "Add Point Reference",
        Description = () => "Marks points with a small cross. Each click on a point adds one. On a face, the cross lies in the face.",
        Icon = () => "Annotate-PointReference",
        IsCheckedBinding = _IsToolActiveBinding(nameof(PointReferenceTool))
    };

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Scratch set

    static AnnotationSet _ScratchSet => InteractiveContext.Current?.WorkspaceController?.ScratchAnnotationSet;

    //--------------------------------------------------------------------------------------------------

    static bool _ScratchSetHasAnnotations() => _ScratchSet?.Annotations.Count > 0;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Shows or hides the Scratch set.
    /// </summary>
    public static ActionCommand ToggleScratchSetVisibility { get; } = new(
        () =>
        {
            var editorState = InteractiveContext.Current.EditorState;
            editorState.IsScratchAnnotationSetVisible = !editorState.IsScratchAnnotationSetVisible;
            Invalidate();
        },
        CanStartTool)
    {
        Header = () => "Show Scratch",
        Description = () => "Shows or hides the annotations of the Scratch set. The Scratch set collects the annotations made while no annotation set is selected. It is not saved with the model.",
        Icon = () => "Measure-ScratchVisible",
        IsCheckedBinding = BindingHelper.Create(InteractiveContext.Current, $"{nameof(EditorState)}.{nameof(EditorState.IsScratchAnnotationSetVisible)}", BindingMode.OneWay)
    };

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Removes all annotations of the Scratch set.
    /// </summary>
    public static ActionCommand ClearScratchAnnotationSet { get; } = new(
        () =>
        {
            _ScratchSet.Clear();
            Invalidate();
        },
        _ScratchSetHasAnnotations)
    {
        Header = () => "Clear Scratch",
        Description = () => "Removes all annotations of the Scratch set.",
        Icon = () => "Measure-ScratchDelete"
    };

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Moves the annotations of the Scratch set into a new annotation set of the model, named
    /// "Annotations_N" on the active layer, and selects it. One undo step; the Scratch set stays empty.
    /// </summary>
    public static ActionCommand CreateSetFromScratchSet { get; } = new(
        () =>
        {
            var scratch = _ScratchSet;
            var annotations = scratch.Annotations.ToArray();
            scratch.Clear();

            // Added first, so undo restores the empty list before it removes the set
            var annotationSet = AnnotationSet.Create();
            InteractiveContext.Current.Document.Add(annotationSet);
            foreach (var annotation in annotations)
            {
                annotationSet.Add(annotation);
            }
            Commit();

            Selection.SelectEntity(annotationSet);
            Invalidate();
        },
        _ScratchSetHasAnnotations)
    {
        Header = () => "Create Set",
        Title = () => "Create Set from Scratch Set",
        Description = () => "Moves the annotations of the Scratch set into a new annotation set on the active layer. The new set is saved with the model.",
        Icon = () => "Measure-ScratchToSet"
    };

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Editing

    /// <summary>
    /// Picks one reference of an annotation again; the other references and the placement stay.
    /// </summary>
    public static ActionCommand<MeasureReferenceSlot> RepickReference { get; } = new(
        slot => StartTool(new RepickMeasureTool(slot)),
        slot => slot?.Annotation?.Set != null && CanStartTool())
    {
        Header = slot => slot?.Name ?? "Reselect",
        Title = slot => "Reselect " + (slot?.Name ?? "Reference"),
        Description = slot => "Picks this reference of the annotation again. The other references and the placement stay."
    };

    //--------------------------------------------------------------------------------------------------

    #endregion
}
