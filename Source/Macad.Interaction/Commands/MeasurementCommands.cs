using System.Linq;
using System.Windows.Data;
using Macad.Core.Measurements;
using Macad.Interaction.Editors.Measurements;
using Macad.Presentation;

using static Macad.Interaction.CommandHelper;

namespace Macad.Interaction;

/// <summary>
/// Commands of the MEASURE tab.
/// </summary>
public static class MeasurementCommands
{
    #region Measure tools

    static bool _CanMeasure()
    {
        return CanStartTool() && (InteractiveContext.Current.WorkspaceController?.HasActiveMeasurementSet ?? false);
    }

    //--------------------------------------------------------------------------------------------------

    static Binding _IsToolActiveBinding(string toolId)
    {
        return BindingHelper.Create(InteractiveContext.Current, $"{nameof(EditorState)}.{nameof(EditorState.ActiveTool)}", BindingMode.OneWay,
                                    EqualityToBoolConverter.Instance, toolId);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Starts measuring edges with a single click each, in the way that fits them.
    /// </summary>
    public static ActionCommand MeasureAuto { get; } = new(
        () => StartTool(new AutoMeasureTool()),
        _CanMeasure)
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
        _CanMeasure)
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
        _CanMeasure)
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
        _CanMeasure)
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
        _CanMeasure)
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
        _CanMeasure)
    {
        Header = () => "Edge Angle",
        Title = () => "Measure Edge Angle",
        Description = () => "Measures the angle between two straight edges or two planar faces. Place the arc in another sector to measure that one.",
        Icon = () => "Measure-EdgeAngle",
        IsCheckedBinding = _IsToolActiveBinding(nameof(EdgeAngleMeasureTool))
    };

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Scratch set

    static MeasurementSet _ScratchSet => InteractiveContext.Current?.WorkspaceController?.ScratchMeasurementSet;

    //--------------------------------------------------------------------------------------------------

    static bool _ScratchSetHasMeasurements() => _ScratchSet?.Measurements.Count > 0;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Shows or hides the Scratch set.
    /// </summary>
    public static ActionCommand ToggleScratchSetVisibility { get; } = new(
        () =>
        {
            var editorState = InteractiveContext.Current.EditorState;
            editorState.IsScratchMeasurementSetVisible = !editorState.IsScratchMeasurementSetVisible;
            Invalidate();
        },
        CanStartTool)
    {
        Header = () => "Show Scratch",
        Description = () => "Shows or hides the measurements of the Scratch set. The Scratch set collects the measurements made while no measurement set is selected. It is not saved with the model.",
        Icon = () => "Measure-ScratchVisible",
        IsCheckedBinding = BindingHelper.Create(InteractiveContext.Current, $"{nameof(EditorState)}.{nameof(EditorState.IsScratchMeasurementSetVisible)}", BindingMode.OneWay)
    };

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Removes all measurements of the Scratch set.
    /// </summary>
    public static ActionCommand ClearScratchMeasurementSet { get; } = new(
        () =>
        {
            _ScratchSet.Clear();
            Invalidate();
        },
        _ScratchSetHasMeasurements)
    {
        Header = () => "Clear Scratch",
        Description = () => "Removes all measurements of the Scratch set.",
        Icon = () => "Measure-ScratchDelete"
    };

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Moves the measurements of the Scratch set into a new measurement set of the model, named
    /// "Measurements_N" on the active layer, and selects it. One undo step; the Scratch set stays empty.
    /// </summary>
    public static ActionCommand CreateSetFromScratchSet { get; } = new(
        () =>
        {
            var scratch = _ScratchSet;
            var measurements = scratch.Measurements.ToArray();
            scratch.Clear();

            // Added first, so undo restores the empty list before it removes the set
            var measurementSet = MeasurementSet.Create();
            InteractiveContext.Current.Document.Add(measurementSet);
            foreach (var measurement in measurements)
            {
                measurementSet.Add(measurement);
            }
            Commit();

            Selection.SelectEntity(measurementSet);
            Invalidate();
        },
        _ScratchSetHasMeasurements)
    {
        Header = () => "Create Set",
        Title = () => "Create Set from Scratch Set",
        Description = () => "Moves the measurements of the Scratch set into a new measurement set on the active layer. The new set is saved with the model.",
        Icon = () => "Measure-ScratchToSet"
    };

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Editing

    /// <summary>
    /// Picks one reference of a measurement again; the other references and the placement stay.
    /// </summary>
    public static ActionCommand<MeasureReferenceSlot> RepickReference { get; } = new(
        slot => StartTool(new RepickMeasureTool(slot)),
        slot => slot?.Measurement?.Set != null && CanStartTool())
    {
        Header = slot => slot?.Name ?? "Reselect",
        Title = slot => "Reselect " + (slot?.Name ?? "Reference"),
        Description = slot => "Picks this reference of the measurement again. The other references and the placement stay."
    };

    //--------------------------------------------------------------------------------------------------

    #endregion
}
