using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Macad.Core.Measurements;
using Macad.Core.Topology;
using Macad.Interaction.Visual;
using Macad.Occt;

namespace Macad.Interaction.Editors.Measurements;

/// <summary>
/// The common workflow of the measure tools: the inputs are picked one by one, while the last one is
/// hovered the whole measurement is previewed, then the mouse places the dimension line and a click adds
/// the measurement to the Active set and selects it. The tool then ends, or starts over for the next
/// measurement, see <see cref="RepeatsAfterCreation"/>.
/// </summary>
/// <remarks>
/// <c>Esc</c> ends the tool, like every tool. <c>Tab</c> while placing toggles the option of the
/// measurement type, e.g. radius or diameter. <c>Ctrl+C</c> copies the shown value as text. There is no
/// HUD: the preview shows the value, the hint bar names the step.
/// </remarks>
public abstract class MeasureToolBase : Tool
{
    #region Properties

    /// <summary>
    /// The name of the tool, shown in the hints, like "Distance".
    /// </summary>
    protected abstract string ToolName { get; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The inputs of a measurement in the order they are picked, each with the name used in the hints,
    /// like "second point".
    /// </summary>
    protected abstract IReadOnlyList<(MeasureInput Input, string Name)> Steps { get; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether the tool stays active after a measurement was added, for the next one. Without, the tool
    /// ends. Either way, the added measurement is selected.
    /// </summary>
    protected virtual bool RepeatsAfterCreation
    {
        get { return false; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// What <c>Tab</c> toggles while placing, for the hint, like "R/Ø"; null if there is no option.
    /// </summary>
    protected virtual string OptionName
    {
        get { return null; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The set the measurements go into: the Active set when the tool was started.
    /// </summary>
    public MeasurementSet TargetSet { get; private set; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The inputs picked so far for the current measurement.
    /// </summary>
    public IReadOnlyList<MeasurePick> Picks
    {
        get { return _Picks; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The measurement shown: previewed while its last input is hovered, or being placed. Null otherwise.
    /// </summary>
    public Measurement CurrentMeasurement { get; private set; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether all inputs are picked and the mouse places the dimension line.
    /// </summary>
    public bool IsPlacing { get; private set; }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    readonly List<MeasurePick> _Picks = new();
    MeasurePick _FirstPick;
    bool _IsSelectingCreated;
    Dir _FirstPickTowardsViewer = Dir.DZ;
    MeasurementSet _PreviewSet;
    VisualMeasurementSet _PreviewVisual;

    #endregion

    #region To override

    /// <summary>
    /// Creates the measurement of the picked inputs, without placing it.
    /// </summary>
    /// <param name="picks">One pick per step.</param>
    /// <returns>The measurement, or null if the picks make none.</returns>
    protected abstract Measurement CreateMeasurement(IReadOnlyList<MeasurePick> picks);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Toggles the option of the measurement type, see <see cref="OptionName"/>.
    /// </summary>
    /// <returns>True if there is an option and it was toggled.</returns>
    protected virtual bool ToggleOption(Measurement measurement)
    {
        return false;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Decides whether a candidate can be picked as the next input, after <see cref="Picks"/>. A refused
    /// candidate is neither previewed nor picked, e.g. a point that would make the measurement undefined.
    /// </summary>
    protected virtual bool AcceptPick(MeasurePick pick)
    {
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Called when picking an input starts, the next one after <see cref="Picks"/>.
    /// </summary>
    protected virtual void OnPickingStarted()
    {
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Called when the hovered candidate for the current input changes.
    /// </summary>
    /// <param name="candidate">The candidate, or null if nothing can be picked under the mouse.</param>
    protected virtual void OnCandidateChanged(MeasurePick candidate)
    {
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Places the dimension where the mouse is while placing. By default a linear dimension takes the
    /// candidate direction that points nearest to the mouse on screen, at the distance of the mouse, and a
    /// leader points to where the mouse is in the plane of its circle.
    /// </summary>
    protected virtual void PlaceWithMouse(Measurement measurement, MouseEventData data)
    {
        _PlaceWithMouse(measurement, data);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Where the pick ray of the mouse meets a plane, or null if it runs along the plane.
    /// </summary>
    protected static Pnt? PickOnPlane(MouseEventData data, Pln plane)
    {
        var axis = data.PickAxis;
        var normal = plane.Axis.Direction.ToVec();
        double denominator = normal.Dot(axis.Direction.ToVec());
        if (Math.Abs(denominator) < 1e-6)
            return null;

        double rayParameter = normal.Dot(new Vec(axis.Location, plane.Location)) / denominator;
        return axis.Location.Translated(axis.Direction.ToVec().Multiplied(rayParameter));
    }

    #endregion

    #region Tool

    /// <summary>
    /// Starts the tool with its first input already picked, e.g. from "Measure from here". Call before
    /// the tool is started. The pick must fit the first input of the tool.
    /// </summary>
    /// <param name="pick">The first input.</param>
    /// <param name="towardsViewer">The direction from the model towards the viewer, for placing the
    /// measurement if the pick is its only input.</param>
    public void SetFirstPick(MeasurePick pick, Dir towardsViewer)
    {
        _FirstPick = pick;
        _FirstPickTowardsViewer = towardsViewer;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The first input the tool was started with, or null.
    /// </summary>
    public MeasurePick FirstPick
    {
        get { return _FirstPick; }
    }

    //--------------------------------------------------------------------------------------------------

    protected override bool OnStart()
    {
        TargetSet = WorkspaceController.GetActiveMeasurementSet();
        if (TargetSet == null)
            return false;

        InteractiveContext.Current.EditorState.LastMeasureTool = Id;

        _PreviewSet = MeasurementSet.CreatePreview(TargetSet);
        _PreviewVisual = new VisualMeasurementSet(WorkspaceController, _PreviewSet, isPreview: true);
        Add(_PreviewVisual);


        if (_FirstPick != null && AcceptPick(_FirstPick))
        {
            _AddPick(_FirstPick, _FirstPickTowardsViewer);
        }
        else
        {
            _StartPicking();
        }
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    protected override void Cleanup()
    {
        _PreviewSet?.Remove();
        _PreviewSet = null;
        _PreviewVisual = null;
        CurrentMeasurement = null;
        base.Cleanup();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Starts the current measurement over, with the first input.
    /// </summary>
    void _StartOver()
    {
        _Picks.Clear();
        _StartPicking();
    }

    //--------------------------------------------------------------------------------------------------

    void _StartPicking()
    {
        IsPlacing = false;
        _SetMeasurement(null);

        OnPickingStarted();
        var pickAction = new MeasurePickAction(Steps[_Picks.Count].Input)
        {
            Accept = AcceptPick
        };
        if (!StartAction(pickAction))
        {
            Stop();
            return;
        }
        pickAction.Preview += _PickAction_Preview;
        pickAction.Finished += _PickAction_Finished;

        SetHintMessage($"__{ToolName}:__ Pick the {Steps[_Picks.Count].Name}. `k:Esc` ends the tool.");
        SetCursor(Steps[_Picks.Count].Input == MeasureInput.Point ? Cursors.SetPoint : Cursors.SelectEdge);
    }

    //--------------------------------------------------------------------------------------------------

    void _PickAction_Preview(MeasurePickAction action, MeasurePick pick, MouseEventData data)
    {
        Measurement measurement = null;
        if (pick != null && _Picks.Count == Steps.Count - 1)
        {
            measurement = CreateMeasurement([.. _Picks, pick]);
            measurement?.PlaceAutomatically(_TowardsViewer(data));
        }
        _SetMeasurement(measurement);
        OnCandidateChanged(pick);
    }

    //--------------------------------------------------------------------------------------------------

    void _PickAction_Finished(MeasurePickAction action, MeasurePick pick, MouseEventData data)
    {
        StopAction(action);
        _AddPick(pick, _TowardsViewer(data));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adds a picked input: picks the next one, or creates the measurement after the last one.
    /// </summary>
    void _AddPick(MeasurePick pick, Dir towardsViewer)
    {
        _Picks.Add(pick);
        if (_Picks.Count < Steps.Count)
        {
            _StartPicking();
            return;
        }

        var measurement = CreateMeasurement(_Picks);
        if (measurement == null)
        {
            _StartOver();
            return;
        }
        measurement.PlaceAutomatically(towardsViewer);
        _SetMeasurement(measurement);

        IsPlacing = true;
        var optionHint = OptionName != null ? $" `k:Tab` toggles {OptionName}." : "";
        SetHintMessage($"__{ToolName}:__ Move the mouse to place the dimension line, click to confirm.{optionHint} `k:Esc` ends the tool.");
        SetCursor(Cursors.Move);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adds the shown measurement to the target set and selects it. Then the tool ends, or starts over
    /// for the next one, see <see cref="RepeatsAfterCreation"/>.
    /// </summary>
    void _Confirm()
    {
        var workspaceController = WorkspaceController;
        var targetSet = TargetSet;
        var measurement = CurrentMeasurement;
        _SetMeasurement(null);
        if (measurement != null)
        {
            targetSet.Add(measurement);
            if (!targetSet.IsScratch)
            {
                CommitChanges();
            }
        }

        if (RepeatsAfterCreation)
        {
            _StartOver();
        }
        else
        {
            Stop();
        }

        if (measurement != null)
        {
            // A running tool refuses selection changes, except this one
            _IsSelectingCreated = true;
            try
            {
                workspaceController.Selection.SelectEntity(targetSet);
                (workspaceController.CurrentEditor as MeasurementSetEditor)?.SelectMeasurement(measurement);
            }
            finally
            {
                _IsSelectingCreated = false;
            }
        }
        workspaceController.Invalidate();
    }

    //--------------------------------------------------------------------------------------------------

    public override bool OnEntitySelectionChanging(IEnumerable<InteractiveEntity> entitiesToSelect, IEnumerable<InteractiveEntity> entitiesToUnSelect)
    {
        return !_IsSelectingCreated && base.OnEntitySelectionChanging(entitiesToSelect, entitiesToUnSelect);
    }

    //--------------------------------------------------------------------------------------------------

    void _SetMeasurement(Measurement measurement)
    {
        if (CurrentMeasurement != null)
        {
            _PreviewSet?.Remove(CurrentMeasurement);
        }
        CurrentMeasurement = measurement;
        if (measurement != null)
        {
            _PreviewSet?.Add(measurement);
        }
        _UpdatePreview();
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdatePreview()
    {
        _PreviewVisual?.Update();
        WorkspaceController.Invalidate();
    }

    //--------------------------------------------------------------------------------------------------

    static Dir _TowardsViewer(MouseEventData data)
    {
        return data.PickAxis.Direction.Reversed();
    }

    #endregion

    #region Placing

    public override bool OnMouseMove(MouseEventData data)
    {
        if (IsPlacing && CurrentMeasurement != null)
        {
            // Nothing is picked while placing
            data.Return.RemoveHighlighting = true;
            PlaceWithMouse(CurrentMeasurement, data);
            _UpdatePreview();
                return true;
        }
        return base.OnMouseMove(data);
    }

    //--------------------------------------------------------------------------------------------------

    public override bool OnMouseDown(MouseEventData data)
    {
        return IsPlacing || base.OnMouseDown(data);
    }

    //--------------------------------------------------------------------------------------------------

    public override bool OnMouseUp(MouseEventData data)
    {
        if (IsPlacing)
        {
            _Confirm();
            return true;
        }
        return base.OnMouseUp(data);
    }

    //--------------------------------------------------------------------------------------------------

    void _PlaceWithMouse(Measurement measurement, MouseEventData data)
    {
        var viewportController = data.ViewportController;
        if (viewportController == null)
            return;

        if (measurement.GetSpan() is { } span)
        {
            var middle = span.Start.Translated(new Vec(span.Start, span.End).Multiplied(0.5));
            if (!viewportController.PointToScreen(middle, out int middleX, out int middleY))
                return;

            var mouse = new Vector(data.ScreenPoint.X - middleX, data.ScreenPoint.Y - middleY);
            if (mouse.Length < 1.0)
                return;

            // One screen vector per candidate, for this length along it in the model
            double unit = Math.Max(span.Start.Distance(span.End), 1.0);
            Dir? best = null;
            Vector bestScreen = default;
            double bestAngle = double.MaxValue;
            foreach (var candidate in measurement.GetOffsetCandidates())
            {
                if (!viewportController.PointToScreen(middle.Translated(candidate.ToVec().Multiplied(unit)), out int x, out int y))
                    continue;

                var screen = new Vector(x - middleX, y - middleY);
                if (screen.Length < 1.0)
                    continue; // Seen end-on

                double angle = Math.Abs(Vector.AngleBetween(screen, mouse));
                if (angle < bestAngle)
                {
                    bestAngle = angle;
                    best = candidate;
                    bestScreen = screen;
                }
            }

            if (best == null)
                return;

            double distance = Vector.Multiply(mouse, bestScreen) / bestScreen.LengthSquared * unit;
            measurement.OffsetDirection = best.Value;
            measurement.OffsetDistance = Math.Max(distance, unit * 0.02);
        }
        else if (measurement.GetLeaderCircle() is { } leader)
        {
            if (PickOnPlane(data, new Pln(leader.Circle.Location, leader.Circle.Direction)) is not { } onPlane)
                return;

            var fromCenter = new Vec(leader.Circle.Location, onPlane);
            if (fromCenter.Magnitude() < 1e-7)
                return;

            measurement.OffsetDirection = fromCenter.ToDir();
            measurement.OffsetDistance = Math.Max(fromCenter.Magnitude() - leader.Radius, Math.Max(leader.Radius, 1.0) * 0.2);
        }
    }

    #endregion

    #region Keys

    public override bool OnKeyPressed(Key key, ModifierKeys modifierKeys)
    {
        switch (key)
        {
            case Key.Tab when IsPlacing && CurrentMeasurement != null:
                if (ToggleOption(CurrentMeasurement))
                {
                    _UpdatePreview();
                }
                return true;
        }
        return base.OnKeyPressed(key, modifierKeys);
    }

    #endregion

    #region Clipboard

    public override bool CanCopyToClipboard()
    {
        return CurrentMeasurement != null;
    }

    //--------------------------------------------------------------------------------------------------

    public override void CopyToClipboard()
    {
        if (CurrentMeasurement == null)
            return;

        InteractiveContext.Current?.Clipboard.SetData(DataFormats.UnicodeText, CurrentMeasurement.FormatValueText());
    }

    #endregion

}
