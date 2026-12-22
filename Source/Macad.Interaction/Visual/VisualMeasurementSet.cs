using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Macad.Common;
using Macad.Core;
using Macad.Core.Measurements;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Occt.Extensions;

namespace Macad.Interaction.Visual;

/// <summary>
/// Draws the measurements of a <see cref="MeasurementSet"/> in the viewport, on top of the model.
/// </summary>
/// <remarks>
/// The set is drawn in its own colour, or in the default measurement colour. The Scratch set is drawn
/// in its fixed colour with italic labels, and isolation does not hide it. Broken measurements are drawn
/// in red and dashed. A ghost is drawn in the ghost colour, whether the set is visible or not, and
/// cannot be selected; editors use it to show a selected hidden set.
/// </remarks>
public sealed class VisualMeasurementSet : VisualObject
{
    /// <summary>
    /// The selection signature of measurement sets, for selection filters.
    /// </summary>
    public static SelectionSignature SelectionSignature => new(AIS_KindOfInteractive.Dimension, 1);

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override AIS_InteractiveObject AisObject
    {
        get
        {
            _EnsureAisObject();
            return _AisObject;
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override bool IsSelectable
    {
        get { return _IsSelectable(); }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether this visual is a ghost: drawn in the ghost colour regardless of the visibility of the set,
    /// and not selectable.
    /// </summary>
    public bool IsGhost { get; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether this visual is a preview, e.g. of a measurement being created: drawn in the colour of the
    /// set, whatever its visibility, layer or isolation, and not selectable.
    /// </summary>
    public bool IsPreview { get; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The measurement drawn selected while the set is selected, e.g. the one selected in the set's list;
    /// null draws all measurements selected.
    /// </summary>
    public Measurement FocusedMeasurement
    {
        get { return _FocusedMeasurement; }
        set
        {
            if (_FocusedMeasurement == value)
                return;

            _FocusedMeasurement = value;
            _ApplyFocus();
            WorkspaceController.Invalidate();
        }
    }

    //--------------------------------------------------------------------------------------------------

    AISX_MeasurementSet _AisObject;
    readonly MeasurementSet _Set;
    readonly List<Measurement> _DrawnMeasurements = new(); // By their index in the AIS object
    Measurement _FocusedMeasurement;
    bool _MeasurementsSelectable;
    bool _IsActivated;
    static readonly ConditionalWeakTable<V3d_Viewer, StrongBox<int>> _FadedPassLayers = new();

    //--------------------------------------------------------------------------------------------------

    #region c'tors

    static VisualMeasurementSet()
    {
        Layer.PresentationChanged += _Layer_PresentationChanged;
        Layer.InteractivityChanged += _Layer_InteractivityChanged;
        VisualObjectManager.IsolatedEntitiesChanged += _VisualObjectManager_IsolatedEntitiesChanged;
        UnitSettings.CurrentChanged += _UnitSettings_CurrentChanged;
        Core.Topology.Entity.EntityRemoved += _Entity_EntityRemoved;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the visual of a measurement set; used by the <see cref="VisualObjectManager"/>.
    /// </summary>
    /// <param name="workspaceController">The workspace the set is shown in.</param>
    /// <param name="entity">The entity to show.</param>
    /// <returns>The visual, or <c>null</c> if <paramref name="entity"/> is not a measurement set or is a preview.</returns>
    public static VisualMeasurementSet Create(WorkspaceController workspaceController, InteractiveEntity entity)
    {
        // A preview is drawn by the tool showing it
        return entity is MeasurementSet { IsPreview: false } measurementSet ? new VisualMeasurementSet(workspaceController, measurementSet) : null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates and shows the visual of a measurement set.
    /// </summary>
    /// <param name="workspaceController">The workspace the set is shown in.</param>
    /// <param name="set">The set to show.</param>
    /// <param name="isGhost">Whether to show the set as a ghost; see <see cref="IsGhost"/>.</param>
    /// <param name="isPreview">Whether to show the set as a preview; see <see cref="IsPreview"/>.</param>
    public VisualMeasurementSet(WorkspaceController workspaceController, MeasurementSet set, bool isGhost = false, bool isPreview = false)
        : base(workspaceController, set)
    {
        _Set = set ?? throw new ArgumentNullException(nameof(set));
        IsGhost = isGhost;
        IsPreview = isPreview;
        Update();
    }

    //--------------------------------------------------------------------------------------------------

    [AutoRegister]
    internal static void Register()
    {
        VisualObjectManager.Register<MeasurementSet>(Create);
    }

    #endregion

    #region Events

    static void _ForEach(Func<VisualMeasurementSet, bool> predicate, Action<VisualMeasurementSet> action)
    {
        var workspaceController = InteractiveContext.Current?.WorkspaceController;
        if (workspaceController == null)
            return;

        foreach (var visual in workspaceController.VisualObjects.GetAll().OfType<VisualMeasurementSet>().Where(predicate).ToArray())
        {
            action(visual);
        }
        workspaceController.Invalidate();
    }

    //--------------------------------------------------------------------------------------------------

    static void _Layer_PresentationChanged(Layer layer)
    {
        _ForEach(visual => visual.Entity.Layer == layer, visual => visual.Update());
    }

    //--------------------------------------------------------------------------------------------------

    static void _Layer_InteractivityChanged(Layer layer)
    {
        _ForEach(visual => visual.Entity.Layer == layer, visual => visual._UpdateInteractivityStatus());
    }

    //--------------------------------------------------------------------------------------------------

    static void _VisualObjectManager_IsolatedEntitiesChanged(VisualObjectManager visualObjectManager)
    {
        foreach (var visual in visualObjectManager.GetAll().OfType<VisualMeasurementSet>())
        {
            visual._UpdateInteractivityStatus();
        }
    }

    //--------------------------------------------------------------------------------------------------

    static void _UnitSettings_CurrentChanged(object sender, EventArgs e)
    {
        _ForEach(_ => true, visual => visual.Update());
    }

    //--------------------------------------------------------------------------------------------------

    static void _Entity_EntityRemoved(Core.Topology.Entity entity)
    {
        // Removing a body does not notify its dependents, but its measurements are Broken now
        if (entity is not Body body)
            return;

        _ForEach(visual => visual._Set.Measurements.Any(measurement => measurement.References.Any(reference => reference.Body == body)),
                 visual => visual.Update());
    }

    #endregion

    #region VisualObject

    /// <inheritdoc/>
    public override void Remove()
    {
        if (_AisObject != null)
        {
            AisContext.Remove(_AisObject, false);
            _AisObject = null;
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override void Update()
    {
        if (_AisObject == null)
        {
            _EnsureAisObject();
            return;
        }

        _UpdatePresentation();
        if (AisContext.IsDisplayed(_AisObject))
        {
            AisContext.Redisplay(_AisObject, false);
            _UpdateSelectionSubset();
        }
        else
        {
            _UpdateInteractivityStatus();
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The selector sorts an object into the BVH subset for screen-sized parts only when it is first
    /// activated, if it has labels then. Without, its box ignores the labels, and parts of a label
    /// beyond the lines cannot be picked. So the subset is checked again whenever the labels may change.
    /// </summary>
    void _UpdateSelectionSubset()
    {
        AisContext.SelectionManager().UpdateSelection(_AisObject);
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override void AddScreenSizedPartsToBox(Bnd_Box box, V3d_View view)
    {
        if (_AisObject == null || !AisContext.IsDisplayed(_AisObject))
            return;

        _AisObject.AddLabelsToBox(box, view);
    }

    #endregion

    #region Presentation

    void _EnsureAisObject()
    {
        if (_AisObject != null)
            return;

        _AisObject = new AISX_MeasurementSet();
        _AisObject.SetZLayer(_GetFadedPassLayer(WorkspaceController.V3dViewer));
        _AisObject.SetOwner(new AISX_Guid(_Set.Guid));
        _UpdatePresentation();
        _UpdateInteractivityStatus();
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdatePresentation()
    {
        Color color = IsGhost ? Colors.Ghost
                      : _Set.IsScratch ? Colors.MeasurementScratch
                      : _Set.Color ?? Colors.Measurement;
        _AisObject.SetColor(color.ToQuantityColor());
        _AisObject.SetItalic(_Set.IsScratch);
        _AisObject.SetDpiScale(WorkspaceController.ViewportLayoutManager?.DpiScale ?? 1.0);

        _AisObject.ClearMeasurements();
        _DrawnMeasurements.Clear();
        foreach (var measurement in _Set.Measurements)
        {
            var result = measurement.Evaluate();
            var geometry = result.Geometry;
            if (geometry == null)
                continue;

            int index = _AisObject.AddMeasurement();
            _DrawnMeasurements.Add(measurement);
            foreach (var segment in geometry.Segments)
            {
                _AisObject.AddSegment(index, segment.Start, segment.End, _ToLineKind(segment.Kind));
            }
            foreach (var polyline in geometry.Polylines)
            {
                _AisObject.AddPolyline(index, polyline.Points, _ToLineKind(polyline.Kind));
            }
            foreach (var dot in geometry.Dots)
            {
                _AisObject.AddDot(index, dot);
            }

            bool isBroken = result.State == MeasurementState.Broken;
            string text = measurement.FormatLabelText();
            bool isOriginalSize = measurement.ValueOverride == null
                                  && result.State != MeasurementState.Undefined
                                  && measurement.FormatValue().DisplayMode == DisplayMode.Original;
            _AisObject.SetLabel(index, geometry.LabelAnchor, text, isOriginalSize, measurement.ValueOverride != null);
            _AisObject.SetBroken(index, isBroken);
            _AisObject.SetWarning(index, result.State == MeasurementState.Undefined);
            _AisObject.SetLabelSymbol(index, measurement.ValueSymbol);
        }
        _ApplyFocus();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The Z layer of the faded pass: drawn after the model and before the Top layer of the solid pass,
    /// without depth test, so the solid pass is drawn over it.
    /// </summary>
    static int _GetFadedPassLayer(V3d_Viewer viewer)
    {
        const int topmostLayer = -3; // Graphic3d_ZLayerId_Topmost
        const int topLayer = -2; // Graphic3d_ZLayerId_Top
        if (viewer == null)
            return topmostLayer;

        var layer = _FadedPassLayers.GetValue(viewer, v =>
        {
            Graphic3d_ZLayerSettings settings = new();
            settings.SetName(new TCollection_AsciiString("Measurements"));
            settings.SetClearDepth(false);
            settings.SetEnableDepthTest(false);
            settings.SetEnableDepthWrite(false);
            int layerId = 0;
            return new StrongBox<int>(v.InsertLayerBefore(ref layerId, settings, topLayer) ? layerId : topmostLayer);
        });
        return layer.Value;
    }

    //--------------------------------------------------------------------------------------------------

    static AISX_MeasurementSet.LineKind _ToLineKind(DimensionLineKind kind)
    {
        return kind switch
        {
            DimensionLineKind.Extension => AISX_MeasurementSet.LineKind.Extension,
            DimensionLineKind.Leader => AISX_MeasurementSet.LineKind.Leader,
            DimensionLineKind.Construction => AISX_MeasurementSet.LineKind.Construction,
            _ => AISX_MeasurementSet.LineKind.Dimension
        };
    }

    #endregion

    #region Interactivity

    /// <summary>
    /// The measurement of a detected or selected owner.
    /// </summary>
    /// <param name="owner">An owner of this set's AIS object.</param>
    /// <returns>The measurement, or null if the owner is not the owner of a single measurement of this set.</returns>
    public Measurement GetMeasurement(SelectMgr_EntityOwner owner)
    {
        if (owner == null || _AisObject == null || !Equals(owner.Selectable(), _AisObject))
            return null;

        int index = AISX_MeasurementSet.GetMeasurementIndex(owner);
        return index >= 0 && index < _DrawnMeasurements.Count ? _DrawnMeasurements[index] : null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Activates the owner of the whole set, for selecting it. While <see cref="MeasurementsSelectable"/>,
    /// also one owner per measurement, which wins when both are detected, for selecting a measurement.
    /// </summary>
    /// <inheritdoc/>
    public override void SetSelectionModes(bool activate, SubshapeTypes subshapeTypes)
    {
        _IsActivated = activate && IsSelectable;
        if (_IsActivated)
        {
            // Activating another mode would deactivate the global one by default
            AisContext.SetSelectionModeActive(AisObject, 0, true, AIS_SelectionModesConcurrency.Multiple);
            AisContext.SetSelectionModeActive(AisObject, 1, _MeasurementsSelectable, AIS_SelectionModesConcurrency.Multiple);
        }
        else
        {
            AisContext.Deactivate(AisObject);
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether single measurements can be hovered and clicked, not only the whole set. The editor of the
    /// selected set switches this on, so the first click selects the set, the next one a measurement.
    /// </summary>
    public bool MeasurementsSelectable
    {
        get { return _MeasurementsSelectable; }
        set
        {
            if (_MeasurementsSelectable == value)
                return;

            _MeasurementsSelectable = value;
            if (_IsActivated && _AisObject != null)
            {
                AisContext.SetSelectionModeActive(_AisObject, 1, value, AIS_SelectionModesConcurrency.Multiple);
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _ApplyFocus()
    {
        _AisObject?.SetFocusedMeasurement(_FocusedMeasurement == null ? -1 : _DrawnMeasurements.IndexOf(_FocusedMeasurement));
    }

    //--------------------------------------------------------------------------------------------------


    bool _IsSelectable()
    {
        if (_AisObject == null || IsGhost || IsPreview)
            return false;

        var layer = Entity?.Layer;
        if (layer == null)
            return true;

        return layer.IsVisible
               && !layer.IsLocked
               && !(CoreContext.Current.Layers.IsolateActiveLayer && CoreContext.Current.Layers.ActiveLayer != layer);
    }

    //--------------------------------------------------------------------------------------------------

    bool _IsShown()
    {
        if (IsGhost || IsPreview)
            return true;

        if (Entity.Layer != null && !Entity.Layer.IsVisible)
            return false;

        // Isolation does not hide the Scratch set
        if (!_Set.IsScratch
            && WorkspaceController.VisualObjects.EntityIsolationEnabled
            && !WorkspaceController.VisualObjects.GetIsolatedEntities().Contains(Entity))
            return false;

        return true;
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateInteractivityStatus()
    {
        if (_AisObject == null)
            return;

        if (_IsShown())
        {
            if (AisContext.IsDisplayed(_AisObject))
            {
                AisContext.Update(_AisObject, false);
            }
            else
            {
                AisContext.Display(_AisObject, false);
            }
            _UpdateSelectionSubset();

            if (!IsGhost && !IsPreview)
            {
                if (WorkspaceController.Selection.SelectedEntities.Contains(Entity) && !AisContext.IsSelected(_AisObject))
                {
                    AisContext.AddOrRemoveSelected(_AisObject, false);
                }
            }
            else
            {
                AisContext.Deactivate(_AisObject);
            }
        }
        else if (AisContext.IsDisplayed(_AisObject))
        {
            AisContext.Erase(_AisObject, false);
        }

        RaiseAisObjectChanged();
    }

    #endregion
}
