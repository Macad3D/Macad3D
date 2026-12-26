using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Macad.Common;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Occt.Extensions;

namespace Macad.Interaction.Visual;

/// <summary>
/// Draws the annotations of an <see cref="AnnotationSet"/> in the viewport, on top of the model.
/// </summary>
/// <remarks>
/// The set is drawn in its own colour, or in the default annotation colour. The Scratch set is drawn
/// in its fixed colour with italic labels, and isolation does not hide it. Broken annotations are drawn
/// in red and dashed. A ghost is drawn in the ghost colour, whether the set is visible or not, and
/// cannot be selected; editors use it to show a selected hidden set.
/// </remarks>
public sealed class VisualAnnotationSet : VisualObject
{
    /// <summary>
    /// The selection signature of annotation sets, for selection filters.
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
    /// Whether this visual is a preview, e.g. of an annotation being created: drawn in the colour of the
    /// set, whatever its visibility, layer or isolation, and not selectable.
    /// </summary>
    public bool IsPreview { get; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The annotation drawn selected while the set is selected, e.g. the one selected in the set's list;
    /// null draws all annotations selected.
    /// </summary>
    public Annotation FocusedAnnotation
    {
        get { return _FocusedAnnotation; }
        set
        {
            if (_FocusedAnnotation == value)
                return;

            _FocusedAnnotation = value;
            _ApplyFocus();
            WorkspaceController.Invalidate();
        }
    }

    //--------------------------------------------------------------------------------------------------

    AISX_AnnotationSet _AisObject;
    readonly AnnotationSet _Set;
    readonly List<Annotation> _DrawnAnnotations = new(); // By their index in the AIS object
    Annotation _FocusedAnnotation;
    bool _AnnotationsSelectable;
    bool _IsActivated;
    static readonly ConditionalWeakTable<V3d_Viewer, ViewerLayers> _ViewerLayers = new();

    // Sizes of the elements, in pixels at a DPI scale of 1
    const double _NumberTextHeight = 10.0; // Of the digits, the font size is 12
    const double _NumberBorderSize = 22.0;
    const double _SymbolSize = 20.0;
    const double _SymbolMargin = 3.0; // Around a Symbol without a border
    const double _NoteLineHeight = 16.0;
    const double _NoteMargin = 3.0; // Around a Note without a box
    const double _NoteBoxMarginX = 7.0;
    const double _NoteBoxMarginY = 4.0;
    const double _PointReferenceSize = 14.0;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The Z layers a viewer has for annotations, by their ids.
    /// </summary>
    sealed record ViewerLayers(int HiddenPass, int Elements);

    //--------------------------------------------------------------------------------------------------

    #region c'tors

    static VisualAnnotationSet()
    {
        Layer.PresentationChanged += _Layer_PresentationChanged;
        Layer.InteractivityChanged += _Layer_InteractivityChanged;
        VisualObjectManager.IsolatedEntitiesChanged += _VisualObjectManager_IsolatedEntitiesChanged;
        UnitSettings.CurrentChanged += _UnitSettings_CurrentChanged;
        Core.Topology.Entity.EntityRemoved += _Entity_EntityRemoved;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the visual of an annotation set; used by the <see cref="VisualObjectManager"/>.
    /// </summary>
    /// <param name="workspaceController">The workspace the set is shown in.</param>
    /// <param name="entity">The entity to show.</param>
    /// <returns>The visual, or <c>null</c> if <paramref name="entity"/> is not an annotation set or is a preview.</returns>
    public static VisualAnnotationSet Create(WorkspaceController workspaceController, InteractiveEntity entity)
    {
        // A preview is drawn by the tool showing it
        return entity is AnnotationSet { IsPreview: false } annotationSet ? new VisualAnnotationSet(workspaceController, annotationSet) : null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates and shows the visual of an annotation set.
    /// </summary>
    /// <param name="workspaceController">The workspace the set is shown in.</param>
    /// <param name="set">The set to show.</param>
    /// <param name="isGhost">Whether to show the set as a ghost; see <see cref="IsGhost"/>.</param>
    /// <param name="isPreview">Whether to show the set as a preview; see <see cref="IsPreview"/>.</param>
    public VisualAnnotationSet(WorkspaceController workspaceController, AnnotationSet set, bool isGhost = false, bool isPreview = false)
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
        VisualObjectManager.Register<AnnotationSet>(Create);
    }

    #endregion

    #region Events

    static void _ForEach(Func<VisualAnnotationSet, bool> predicate, Action<VisualAnnotationSet> action)
    {
        var workspaceController = InteractiveContext.Current?.WorkspaceController;
        if (workspaceController == null)
            return;

        foreach (var visual in workspaceController.VisualObjects.GetAll().OfType<VisualAnnotationSet>().Where(predicate).ToArray())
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
        foreach (var visual in visualObjectManager.GetAll().OfType<VisualAnnotationSet>())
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
        // Removing a body does not notify its dependents, but its annotations are Broken now
        if (entity is not Body body)
            return;

        _ForEach(visual => visual._Set.GetAnnotationsReferringTo([body]).Count > 0,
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

        _AisObject = new AISX_AnnotationSet();
        var layers = _GetLayers(WorkspaceController.V3dViewer);
        _AisObject.SetZLayer(layers.HiddenPass);
        _AisObject.SetElementZLayer(layers.Elements);
        _AisObject.SetOwner(new AISX_Guid(_Set.Guid));
        _UpdatePresentation();
        _UpdateInteractivityStatus();
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdatePresentation()
    {
        Color color = IsGhost ? Colors.Ghost
                      : _Set.IsScratch ? Colors.AnnotationScratch
                      : _Set.Color ?? Colors.Annotation;
        _AisObject.SetColor(color.ToQuantityColor());
        _AisObject.SetItalic(_Set.IsScratch);
        _AisObject.SetDpiScale(WorkspaceController.ViewportLayoutManager?.DpiScale ?? 1.0);

        _AisObject.ClearAnnotations();
        _DrawnAnnotations.Clear();
        foreach (var annotation in _Set.Annotations)
        {
            var result = annotation.Evaluate();
            var geometry = result.Geometry;
            if (geometry == null)
                continue;

            int index = _AisObject.AddAnnotation();
            _DrawnAnnotations.Add(annotation);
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

            _AisObject.SetBroken(index, result.State == AnnotationState.Broken);
            if (annotation is Measurement measurement)
            {
                _SetValueLabel(index, measurement, geometry.Anchor);
            }
            else if (geometry.Content is NumberContent number)
            {
                _SetNumber(index, number, geometry.Anchor);
            }
            else if (geometry.Content is SymbolContent symbol)
            {
                _SetSymbol(index, symbol, geometry.Anchor);
            }
            else if (geometry.Content is NoteContent note)
            {
                _SetNote(index, note, geometry.Anchor);
            }
            else if (geometry.Content is PointReferenceContent pointReference)
            {
                _SetPointReference(index, pointReference, geometry.Anchor);
            }
        }
        _ApplyFocus();
    }

    //--------------------------------------------------------------------------------------------------

    void _SetValueLabel(int index, Measurement measurement, Pnt anchor)
    {
        bool isUndefined = measurement.Evaluate().State == AnnotationState.Undefined;
        bool isOverridden = measurement.ValueOverride != null;
        bool isOriginalSize = !isOverridden
                              && !isUndefined
                              && measurement.FormatValue().DisplayMode == DisplayMode.Original;
        _AisObject.SetLabel(index, anchor, measurement.FormatLabelText(), isOriginalSize, isOverridden);
        _AisObject.SetWarning(index, isUndefined);
        _AisObject.SetLabelSymbol(index, measurement.ValueSymbol);
    }

    //--------------------------------------------------------------------------------------------------

    void _SetNumber(int index, NumberContent number, Pnt anchor)
    {
        double width = _AisObject.GetElementTextWidth(number.Label);
        _AisObject.SetElement(index, anchor, number.Label, number.Border.GetOutline(width, _NumberTextHeight, _NumberBorderSize));
    }

    //--------------------------------------------------------------------------------------------------

    void _SetSymbol(int index, SymbolContent content, Pnt anchor)
    {
        IReadOnlyList<Pnt2d> outline;
        if (content.Border != null)
        {
            var (width, height, size) = content.Symbol.GetBorderSize(content.Border, _SymbolSize);
            outline = content.Border.GetOutline(width, height, size);
        }
        else
        {
            const double corner = _SymbolSize * 0.5 + _SymbolMargin;
            outline = [new(-corner, -corner), new(corner, -corner), new(corner, corner), new(-corner, corner)];
        }
        var strokes = content.Symbol.GetStrokes(_SymbolSize).Select(stroke => stroke.Flatten(24));
        _AisObject.SetElement(index, anchor, strokes, outline, content.Border != null);
    }

    //--------------------------------------------------------------------------------------------------

    void _SetNote(int index, NoteContent note, Pnt anchor)
    {
        var lines = note.Lines;
        double x = lines.Max(line => _AisObject.GetElementTextWidth(line)) * 0.5 + (note.HasBox ? _NoteBoxMarginX : _NoteMargin);
        double y = lines.Count * _NoteLineHeight * 0.5 + (note.HasBox ? _NoteBoxMarginY : _NoteMargin);
        _AisObject.SetTextElement(index, anchor, lines, _NoteLineHeight, [new(-x, -y), new(x, -y), new(x, y), new(-x, y)], note.HasBox);
    }

    //--------------------------------------------------------------------------------------------------

    void _SetPointReference(int index, PointReferenceContent content, Pnt anchor)
    {
        if (content.Directions is { } directions)
        {
            _AisObject.SetCross(index, anchor, directions.Horizontal, directions.Upward, _PointReferenceSize);
        }
        else
        {
            _AisObject.SetCross(index, anchor, _PointReferenceSize);
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The Z layers of the annotations. The hidden pass, with dashed lines, is drawn after the model and before
    /// the Top layer of the solid pass, without depth test, so the solid pass is drawn over it. The elements are
    /// drawn after the Top layer, on an immediate layer, so hovering can change them without drawing the model again.
    /// </summary>
    static ViewerLayers _GetLayers(V3d_Viewer viewer)
    {
        const int topmostLayer = -3; // Graphic3d_ZLayerId_Topmost
        const int topLayer = -2; // Graphic3d_ZLayerId_Top
        if (viewer == null)
            return new ViewerLayers(topmostLayer, topmostLayer);

        return _ViewerLayers.GetValue(viewer, v => new ViewerLayers(__Insert(v, "Annotations", topLayer, false),
                                                                    __Insert(v, "AnnotationElements", topmostLayer, true)));

        //--------------------------------------------------------------------------------------------------

        static int __Insert(V3d_Viewer viewer, string name, int layerAfter, bool isImmediate)
        {
            Graphic3d_ZLayerSettings settings = new();
            settings.SetName(new TCollection_AsciiString(name));
            settings.SetImmediate(isImmediate);
            settings.SetClearDepth(false);
            settings.SetEnableDepthTest(false);
            settings.SetEnableDepthWrite(false);
            int layerId = 0;
            return viewer.InsertLayerBefore(ref layerId, settings, layerAfter) ? layerId : topmostLayer;
        }
    }

    //--------------------------------------------------------------------------------------------------

    static AISX_AnnotationSet.LineKind _ToLineKind(AnnotationLineKind kind)
    {
        return kind switch
        {
            AnnotationLineKind.Extension => AISX_AnnotationSet.LineKind.Extension,
            AnnotationLineKind.Leader => AISX_AnnotationSet.LineKind.Leader,
            AnnotationLineKind.Construction => AISX_AnnotationSet.LineKind.Construction,
            _ => AISX_AnnotationSet.LineKind.Dimension
        };
    }

    #endregion

    #region Interactivity

    /// <summary>
    /// The annotation of a detected or selected owner.
    /// </summary>
    /// <param name="owner">An owner of this set's AIS object.</param>
    /// <returns>The annotation, or null if the owner is not the owner of a single annotation of this set.</returns>
    public Annotation GetAnnotation(SelectMgr_EntityOwner owner)
    {
        if (owner == null || _AisObject == null || !Equals(owner.Selectable(), _AisObject))
            return null;

        int index = AISX_AnnotationSet.GetAnnotationIndex(owner);
        return index >= 0 && index < _DrawnAnnotations.Count ? _DrawnAnnotations[index] : null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Activates the owner of the whole set, for selecting it. While <see cref="AnnotationsSelectable"/>,
    /// also one owner per annotation, which wins when both are detected, for selecting an annotation.
    /// </summary>
    /// <inheritdoc/>
    public override void SetSelectionModes(bool activate, SubshapeTypes subshapeTypes)
    {
        _IsActivated = activate && IsSelectable;
        if (_IsActivated)
        {
            // Activating another mode would deactivate the global one by default
            AisContext.SetSelectionModeActive(AisObject, 0, true, AIS_SelectionModesConcurrency.Multiple);
            AisContext.SetSelectionModeActive(AisObject, 1, _AnnotationsSelectable, AIS_SelectionModesConcurrency.Multiple);
        }
        else
        {
            AisContext.Deactivate(AisObject);
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether single annotations can be hovered and clicked, not only the whole set. The editor of the
    /// selected set switches this on, so the first click selects the set, the next one an annotation.
    /// </summary>
    public bool AnnotationsSelectable
    {
        get { return _AnnotationsSelectable; }
        set
        {
            if (_AnnotationsSelectable == value)
                return;

            _AnnotationsSelectable = value;
            if (_IsActivated && _AisObject != null)
            {
                AisContext.SetSelectionModeActive(_AisObject, 1, value, AIS_SelectionModesConcurrency.Multiple);
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _ApplyFocus()
    {
        _AisObject?.SetFocusedAnnotation(_FocusedAnnotation == null ? -1 : _DrawnAnnotations.IndexOf(_FocusedAnnotation));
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

        // The same rule picks the sets of a drawing
        return WorkspaceController.VisualObjects.AllowsAnnotationSet(_Set);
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
