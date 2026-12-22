using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using Macad.Interaction.Editors.Measurements;
using Macad.Interaction.Visual;
using Macad.Common;
using Macad.Core;
using Macad.Core.Measurements;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Occt.Extensions;
using Macad.Occt.Helper;

namespace Macad.Interaction;

public sealed class WorkspaceController : BaseObject, IContextMenuItemProvider, IDisposable
{
    #region Properties

    public Workspace Workspace { get; }

    public IList<ViewportController> ViewportControllers
    {
        get { return _ViewportControllers; }
    }

    public ViewportController ViewportController
    {
        get { return GetViewportController(Workspace.Viewport); }
        set 
        {
            if (value != null)
            {
                Workspace.Viewport = value.Viewport;
            }
        }
    }

    public ViewportLayoutManager ViewportLayoutManager { get; }

    public IHudManager HudManager { get; set; }

    public bool LockWorkingPlane { get; set; }

    public SelectionManager Selection { get; }
        
    public bool IsSelecting { get; private set; }

    public VisualObjectManager VisualObjects { get; init; }

    public Highlighter Highlighter { get; }

    //--------------------------------------------------------------------------------------------------

    public V3d_Viewer V3dViewer { get; private set; }
    public AIS_InteractiveContext AisContext { get; private set; }

    //--------------------------------------------------------------------------------------------------

    public Pnt? CursorPosition
    {
        get
        {
            return _CursorPosition;
        }
        set
        {
            if (_CursorPosition != value)
            {
                _CursorPosition = value;
                RaisePropertyChanged();
            }
        }
    }

    public Pnt2d? CursorPosition2d
    {
        get
        {
            return _CursorPosition2d;
        }
        set
        {
            if (_CursorPosition2d != value)
            {
                _CursorPosition2d = value;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    public double VisualGridMultiplier
    {
        get => _VisualGridMultiplier;
        set
        {
            if (_VisualGridMultiplier != value)
            {
                _VisualGridMultiplier = value;
                _GridNeedsUpdate = true;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Member variables

    readonly List<ViewportController> _ViewportControllers = [];
    readonly DispatcherTimer _RedrawTimer;
    AISX_Grid _Grid;
    XY _LastGridSize = new(200.0, 200.0);
    double _VisualGridMultiplier = 1.0;
    uint _VisualGridStepMinPixel = 10;
    uint _VisualGridMinStepsOnScreen = 10;
    bool _GridNeedsUpdate;
    readonly List<AIS_InteractiveObject> _CustomHighlights = [];
    internal bool NeedsRedraw;
    internal bool NeedsImmediateRedraw;

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Initialization

    internal WorkspaceController(Workspace workspace)
    {
        Debug.Assert(workspace != null);

        Workspace = workspace;
        workspace.GridChanged += _Workspace_GridChanged;
        workspace.PropertyChanged +=_Workspace_PropertyChanged;

        Viewport.ParameterChanged += _Viewport_ViewportChanged;
        
        ViewportLayoutManager = new(this);
        VisualObjects = new(this);
        Highlighter = new(this);

        Selection = new(this);
        Selection.SelectionChanging += _Selection_SelectionChanging;
        Selection.SelectionChanged += _Selection_SelectionChanged;

        InteractiveContext.Current.Parameters.Get<VisualParameterSet>().ParameterChanged += _ParameterSet_ParameterChanged;
        InteractiveContext.Current.Parameters.Get<ViewportParameterSet>().ParameterChanged += _ParameterSet_ParameterChanged;
        InteractiveContext.Current.EditorState.PropertyChanged += _EditorState_PropertyChanged;

        _RedrawTimer = new DispatcherTimer(DispatcherPriority.Render)
        {
            Interval = TimeSpan.FromSeconds(1.0/60.0)
        };
        _RedrawTimer.Tick += _RedrawTimer_Tick;
        _RedrawTimer.Start();

        _InitWorkspace();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Raised when the workspace controller is about to be disposed.
    /// Subscribers can use this to clean up references / stop using this controller.
    /// </summary>
    public event EventHandler Disposed;

    //--------------------------------------------------------------------------------------------------

    ~WorkspaceController()
    {
        Dispose(false);
    }

    //--------------------------------------------------------------------------------------------------

    public void Dispose()
    {
        Dispose(true);
    }

    //--------------------------------------------------------------------------------------------------

    void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_CurrentTool != null)
            {
                CancelTool(_CurrentTool, true);
            }
            StopEditor();

            Disposed?.Invoke(this, EventArgs.Empty);
        }

        _CurrentTool = null;
        _CurrentEditor = null;
        if (_Grid != null)
        {
            AisContext?.Remove(_Grid, false);
            _Grid.Dispose();
            _Grid = null;
        }

        _RedrawTimer.Stop();
        _RedrawTimer.Tick -= _RedrawTimer_Tick;

        InteractiveContext.Current.Parameters.Get<VisualParameterSet>().ParameterChanged -= _ParameterSet_ParameterChanged;
        InteractiveContext.Current.Parameters.Get<ViewportParameterSet>().ParameterChanged -= _ParameterSet_ParameterChanged;
        InteractiveContext.Current.EditorState.PropertyChanged -= _EditorState_PropertyChanged;

        Selection.SelectionChanged -= _Selection_SelectionChanged;
        Selection.SelectionChanging -= _Selection_SelectionChanging;
        Selection.Dispose();

        // The Scratch set goes away with the workspace; stop following the bodies. Only after the
        // selection is gone: removing a selected set would change the selection and start an editor.
        if (_ScratchMeasurementSet != null)
        {
            _ScratchMeasurementSet.PropertyChanged -= _ScratchMeasurementSet_PropertyChanged;
            _ScratchMeasurementSet.Remove();
            _ScratchMeasurementSet = null;
        }

        Highlighter.Dispose();
        VisualObjects.Dispose();

        Viewport.ParameterChanged -= _Viewport_ViewportChanged;

        foreach (var viewCtrl in _ViewportControllers)
        {
            viewCtrl.PropertyChanged -= _ViewController_PropertyChanged;
            viewCtrl.Dispose();
        }
        _ViewportControllers.Clear();
        _LastDetectedAisObject?.Dispose();

        ViewportLayoutManager.Dispose();

        Workspace.PropertyChanged -= _Workspace_PropertyChanged;
        Workspace.GridChanged -= _Workspace_GridChanged;
        Workspace.Dispose();

        AisContext?.Dispose();
        AisContext = null;
        if (V3dViewer != null && !V3dViewer.IsDisposed())
        {
            V3dViewer.SetViewOff();
            V3dViewer.Dispose();
            V3dViewer = null;
        }

        GC.SuppressFinalize(this);
    }

    //--------------------------------------------------------------------------------------------------
     
    void _InitWorkspace()
    {
        _InitV3dViewer();
        _InitAisContext();
        _InitViewportControllers();

        _UpdateParameter();
        Highlighter.Initialize();

        _Grid = new AISX_Grid();
        AisHelper.DisableGlobalClipPlanes(_Grid);
        AisContext?.Display(_Grid, 0, -1, false);
        _OnGridChanged();

        VisualObjects.InitEntities();
    }

    //--------------------------------------------------------------------------------------------------

    void _InitViewportControllers()
    {
        var oldList = _ViewportControllers.ToList();
        var oldActiveVc = ViewportController;
        _ViewportControllers.Clear();

        foreach (var view in Workspace.Viewports)
        {
            int idx = oldList.FindIndex(vc => vc.Viewport == view);
            if (idx > -1)
            {
                _ViewportControllers.Add(oldList[idx]);
                oldList.RemoveAt(idx);
            }
            else
            {
                ViewportController viewCtrl = new(view, this);
                viewCtrl.PropertyChanged += _ViewController_PropertyChanged;
                _ViewportControllers.Add(viewCtrl);
            }
        }

        // Change active viewport if it was removed
        if (oldActiveVc == null || oldList.Contains(oldActiveVc))
        {
            Workspace.Viewport = _ViewportControllers[0].Viewport;
        }

        // Remove obsolete
        foreach (var viewCtrl in oldList)
        {
            viewCtrl.PropertyChanged -= _ViewController_PropertyChanged;
            viewCtrl.Dispose();
        }
        oldList.Clear();
    }

    //--------------------------------------------------------------------------------------------------

    void _InitV3dViewer()
    {
        if (V3dViewer == null)
        {
            var ocGraphicDriver = Graphic3dHelper.CreateOpenGlDriver();
            V3dViewer = new V3d_Viewer(ocGraphicDriver);
        }

        V3dViewer.SetDefaultViewSize(1000.0);
        V3dViewer.SetDefaultViewProj(V3d_TypeOfOrientation.XposYposZpos);
        V3dViewer.SetDefaultBackgroundColor(new Color(0.3f, 0.3f, 0.3f).ToQuantityColor());
        V3dViewer.SetDefaultVisualization(V3d_TypeOfVisualization.ZBUFFER);
        V3dViewer.SetLightOn(new V3d_DirectionalLight(V3d_TypeOfOrientation.Zneg, Color.White.ToQuantityColor(), true));
        V3dViewer.SetLightOn(new V3d_AmbientLight(Color.White.ToQuantityColor()));
    }

    //--------------------------------------------------------------------------------------------------

    void _InitAisContext()
    {
        if (AisContext == null)
        {
            AisContext = new AIS_InteractiveContext(V3dViewer);
            AisContext.UpdateCurrentViewer();
        }

        AisContext.SetAutoActivateSelection(true);
        AisContext.SetToHilightSelected(false);
        AisContext.SetPickingStrategy(SelectMgr_PickingStrategy.OnlyTopmost);
        AisContext.SetDisplayMode((int)AIS_DisplayMode.Shaded, false);
        V3dViewer.DisplayPrivilegedPlane(false, 1.0);
        AisContext.EnableDrawHiddenLine();

        // Reinit ais parameters
        AisContext.SetPixelTolerance(2);

        var drawer = AisContext.DefaultDrawer();
        drawer.SetWireAspect(new Prs3d_LineAspect(Colors.Selection.ToQuantityColor(), Aspect_TypeOfLine.SOLID, 1.0));
        drawer.SetTypeOfHLR(Prs3d_TypeOfHLR.TOH_PolyAlgo);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Callbacks

    void _Workspace_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Workspace.Viewports))
        {
            _InitViewportControllers();
        }
        else if (e.PropertyName == nameof(Workspace.Viewport))
        {
            RaisePropertyChanged(nameof(ViewportController));
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _Workspace_GridChanged(Workspace sender)
    {
        if (Workspace == sender)
        {
            _OnGridChanged();
        }
    }

    //--------------------------------------------------------------------------------------------------
        
    void _Viewport_ViewportChanged(Viewport sender)
    {
        if (_ViewportControllers.Any(vc => vc.Viewport == sender))
        {
            _OnGridChanged();
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _ViewController_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Interaction.ViewportController.DpiScale))
        {
            _UpdateParameter();
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _ParameterSet_ParameterChanged(ParameterSet set, string key)
    {
        _UpdateParameter();
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateParameter()
    {
        if (AisContext == null)
            return;

        var aisContext = AisContext;
        var visualParameterSet = InteractiveContext.Current.Parameters.Get<VisualParameterSet>();
        aisContext.SetDeviationCoefficient(visualParameterSet.DeviationCoefficient);
        aisContext.SetDeviationAngle(visualParameterSet.DeviationAngle.ToRad());

        var viewportParameterSet = InteractiveContext.Current.Parameters.Get<ViewportParameterSet>();
        var viewportController = ViewportController ?? _ViewportControllers.First();
        aisContext.SetPixelTolerance((int)(viewportParameterSet.SelectionPixelTolerance * viewportController.DpiScale));
        _VisualGridStepMinPixel = viewportParameterSet.VisualGridStepMinPixel;
        _VisualGridMinStepsOnScreen = viewportParameterSet.VisualGridMinStepsOnScreen;
    }

    //--------------------------------------------------------------------------------------------------

    public ViewportController GetViewportController(int viewIndex)
    {
        Debug.Assert(viewIndex >= 0);
        Debug.Assert(viewIndex < _ViewportControllers.Count);

        return _ViewportControllers[viewIndex];
    }

    //--------------------------------------------------------------------------------------------------

    public ViewportController GetViewportController(Viewport viewport)
    {
        if(viewport == null)
        {
            return null;
        }
        return _ViewportControllers.Find(vc => vc.Viewport == viewport);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Workspace navigation

    readonly MouseEventData _MouseEventData = new();
    Point _LastMouseMovePosition;
    ViewportController _LastMouseMoveViewportController;
    ModifierKeys _LastModifierKeys;
    AIS_InteractiveObject _LastDetectedAisObject;
    SelectMgr_EntityOwner _LastDetectedOwner;
    Pnt? _CursorPosition;
    Pnt2d? _CursorPosition2d;
        
    //--------------------------------------------------------------------------------------------------

    SelectionManager.SelectionMode _GetSelectionModeFromKeys(ModifierKeys mode)
    {
        return mode switch
        {
            ModifierKeys.Control => SelectionManager.SelectionMode.Toggle,
            ModifierKeys.Shift => SelectionManager.SelectionMode.Add,
            _ => SelectionManager.SelectionMode.Exclusive
        };
    }

    //--------------------------------------------------------------------------------------------------

    public void MouseMove(ViewportController viewportController, Point pos, ModifierKeys modifierKeys)
    {
        _LastMouseMovePosition = pos;
        _LastMouseMoveViewportController = viewportController;
        _LastModifierKeys = modifierKeys;
        _MouseEventData.Clear();

        if (!viewportController.V3dView.IfWindow())
            return;

        _ClearCustomHighlights();

        Selection.Update();

        //if (pos.X < 0 || pos.Y < 0)
        //{
        //    // Position is out of bounds, reset highlighting
        //    AisContext.MoveTo(int.MinValue, int.MinValue, viewportController.V3dView, false); ;
        //    Invalidate(true);
        //    return;
        //}

        var status = AisContext.MoveTo(Convert.ToInt32(pos.X), Convert.ToInt32(pos.Y), viewportController.V3dView, false);
        Invalidate(true);

        if (status == AIS_StatusOfDetection.Error)
        {
            CursorPosition = null;
            CursorPosition2d = null;
            return;
        }

        Pnt planePoint;
        if (!viewportController.ScreenToPoint(Workspace.WorkingPlane, Convert.ToInt32(pos.X), Convert.ToInt32(pos.Y), out planePoint))
        {
            CursorPosition = null;
            CursorPosition2d = null;
        }

        _LastDetectedAisObject = null;
        _LastDetectedOwner = null;
        _MouseEventData.Set(viewportController, pos, planePoint, modifierKeys);

        if (AisContext.HasDetected())
        {
            _LastDetectedOwner = AisContext.DetectedOwner();
            _LastDetectedAisObject = AisContext.DetectedInteractive();
            TopoDS_Shape detectedShape = AisHelper.GetShapeFromEntityOwner(_LastDetectedOwner);
            InteractiveEntity detectedEntity = VisualObjects.GetEntity(_LastDetectedAisObject);
            _MouseEventData.SetDetectedElement(_LastDetectedAisObject, detectedEntity, detectedShape);
            _MouseEventData.DetectedOwner = _LastDetectedOwner;
        }

        CursorPosition = planePoint;
        CursorPosition2d = Workspace.WorkingPlane.Parameters(planePoint);

        foreach (var handler in EnumerateControls())
        {
            if (handler.OnMouseMove(_MouseEventData))
                break;
        }

        // Process return infos

        if (_MouseEventData.Return.ForceReDetection)
        {
            AisContext.MoveTo(Convert.ToInt32(pos.X), Convert.ToInt32(pos.Y), viewportController.V3dView, false);
        }

        if (_MouseEventData.Return.RemoveHighlighting)
        {
            AisContext.ClearDetected(false);
        }

        _DrawCustomHighlights();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Removes the highlighting and the cursor position when the mouse has left the viewports.
    /// The mouse handlers are not notified, and the last mouse position is kept for
    /// later updates, e.g. after a command has been executed from the context menu.
    /// </summary>
    public void MouseLeave()
    {
        _ClearCustomHighlights();
        AisContext.ClearDetected(false);
        _LastDetectedAisObject = null;
        _LastDetectedOwner = null;
        _MouseEventData.Clear();

        CursorPosition = null;
        CursorPosition2d = null;
        Invalidate(true);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Draws the additional highlights requested by the mouse handlers the same way AIS draws
    /// the dynamic highlighting: in immediate mode, on top of the persistent presentations.
    /// Unlike AisContext.Hilight, this does not interfere with selection highlighting and is
    /// visible even if other objects in the same z-layer are drawn on top of the object.
    /// </summary>
    void _DrawCustomHighlights()
    {
        List<AIS_InteractiveObject> aisObjects = [];
        foreach (var element in _MouseEventData.Return.AdditionalHighlights)
        {
            Debug.Assert(element.Entity == null, "Custom highlighting if entities not implemented yet.");
            Debug.Assert(element.BrepShape == null, "Custom highlighting subshapes not implemented yet.");
            var aisObject = element.AisObject;
            if (aisObject != null && AisContext.IsDisplayed(aisObject))
            {
                aisObjects.Add(aisObject);
            }
        }

        if (aisObjects.Count == 0)
            return;

        var prsMgr = AisContext.MainPrsMgr();
        prsMgr.BeginImmediateDraw(); // This removes the dynamic highlighting of AIS, re-add it if requested
        if (!_MouseEventData.Return.RemoveHighlighting && AisContext.AutomaticHilight() && AisContext.HasDetected())
        {
            // Query the owner again, it may have changed by a forced re-detection
            var detectedOwner = AisContext.DetectedOwner();
            if (!detectedOwner.IsSelected() || AisContext.ToHilightSelected())
            {
                PrsMgr_PresentableObject detectedObject = detectedOwner.Selectable();
                detectedOwner.HilightWithColor(prsMgr, __GetDynamicHighlightStyle(detectedObject, detectedOwner.ComesFromDecomposition()), __GetHighlightMode(detectedObject));
            }
        }
        foreach (var aisObject in aisObjects)
        {
            prsMgr.Color(aisObject, __GetDynamicHighlightStyle(aisObject, false), __GetHighlightMode(aisObject));
        }
        prsMgr.EndImmediateDraw(V3dViewer);

        _CustomHighlights.AddRange(aisObjects);

        //--------------------------------------------------------------------------------------------------

        Prs3d_Drawer __GetDynamicHighlightStyle(PrsMgr_PresentableObject obj, bool isSubshape)
        {
            return obj.DynamicHilightAttributes()
                   ?? AisContext.HighlightStyle(isSubshape ? Prs3d_TypeOfHighlight.LocalDynamic : Prs3d_TypeOfHighlight.Dynamic);
        }

        //--------------------------------------------------------------------------------------------------

        int __GetHighlightMode(PrsMgr_PresentableObject obj)
        {
            return obj.HasHilightMode() ? obj.HilightMode()
                : obj.HasDisplayMode() ? obj.DisplayMode()
                : AisContext.DefaultDrawer().DisplayMode();
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _ClearCustomHighlights()
    {
        if (_CustomHighlights.Count == 0)
            return;

        // Custom highlights share the immediate list with the dynamic highlighting of AIS.
        // Clear both and force AIS to re-detect, so it re-applies its own highlighting.
        AisContext.ClearDetected(false);
        AisContext.MainPrsMgr().ClearImmediateDraw();
        _CustomHighlights.Clear();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Highlights in the immediate list are not removed together with their object,
    /// so remove them if any of the highlighted objects is no longer displayed.
    /// </summary>
    void _RemoveStaleCustomHighlights()
    {
        if (_CustomHighlights.Any(aisObject => !AisContext.IsDisplayed(aisObject)))
        {
            _ClearCustomHighlights();
            NeedsImmediateRedraw = true;
        }
    }

    //--------------------------------------------------------------------------------------------------

    public void MouseDown(ViewportController viewportController, ModifierKeys modifierKeys)
    {
        _LastModifierKeys = modifierKeys;
        _MouseEventData.ModifierKeys = modifierKeys;

        if (_LastDetectedOwner is AIS_ViewCubeOwner viewCubeOwner)
        {
            viewportController.SetPredefinedView(viewCubeOwner.MainOrientation(), true);
            return;
        }

        bool handled = false;
        foreach (var handler in EnumerateControls())
        {
            handled = handler.OnMouseDown(_MouseEventData);
            if (handled)
                break;
        }
                        
        if (_MouseEventData.Return.ForceReDetection)
        {
            MouseMove(viewportController, _LastMouseMovePosition, modifierKeys);
        }
            
        if (handled)
            return;

        IsSelecting = true;
    }

    //--------------------------------------------------------------------------------------------------

    public void MouseUp(ViewportController viewportController, ModifierKeys modifierKeys)
    {
        _LastModifierKeys = modifierKeys;
        _MouseEventData.ModifierKeys = modifierKeys;
            
        if (_LastDetectedOwner is AIS_ViewCubeOwner)
        {
            return;
        }

        bool wasSelecting = IsSelecting;
        IsSelecting = false;

        bool handled = false;
        foreach (var handler in EnumerateControls())
        {
            handled = handler.OnMouseUp(_MouseEventData);
            if (handled)
                break;
        }
            
        if (_MouseEventData.Return.ForceReDetection)
        {
            MouseMove(viewportController, _LastMouseMovePosition, modifierKeys);
        }

        if (handled)
            return;

        if (wasSelecting)
        {
            InteractiveEntity[] detectedEntities = _MouseEventData.DetectedElements
                                                                  .Select(element => element.Entity)
                                                                  .WhereNotNull()
                                                                  .ToArray();

            if (detectedEntities is { Length: > 0 })
            {
                // Shape selected
                Selection.SelectEntities(detectedEntities, _GetSelectionModeFromKeys(modifierKeys));
                MouseMove(viewportController, _LastMouseMovePosition, modifierKeys);
            }
            else
            {
                // Empty click
                if (_GetSelectionModeFromKeys(modifierKeys) == SelectionManager.SelectionMode.Exclusive)
                {
                    Selection.SelectEntity(null);
                    Invalidate();
                }
            }
        }
    }       
        
    //--------------------------------------------------------------------------------------------------

    public void SelectByRectangle(int[] corners, bool includeTouched, ViewportController viewportController)
    {
        List<AIS_InteractiveObject> detectedAisObjects = [];
        List<TopoDS_Shape> detectedBrepShapes = [];
        if (AisHelper.PickFromContext(AisContext, corners[0], corners[1], corners[2], corners[3], includeTouched,
                                      viewportController.V3dView, 
                                      detectedAisObjects, detectedBrepShapes) > 0)
        {
            _MouseEventData.SetDetectedElements(detectedAisObjects, detectedAisObjects.Select(VisualObjects.GetEntity), detectedBrepShapes);
        }
    }

    //--------------------------------------------------------------------------------------------------

    public void SelectByPolyline(List<ValueTuple<int,int>> pointList, bool includeTouched, ViewportController viewportController)
    {
        List<AIS_InteractiveObject> detectedAisObjects = [];
        List<TopoDS_Shape> detectedBrepShapes = [];
        if (AisHelper.PickFromContext(AisContext, pointList, includeTouched,
                                      viewportController.V3dView, 
                                      detectedAisObjects, detectedBrepShapes) > 0)
        {
            _MouseEventData.SetDetectedElements(detectedAisObjects, detectedAisObjects.Select(VisualObjects.GetEntity), detectedBrepShapes);
        }
    }

    //--------------------------------------------------------------------------------------------------

    public void CancelSelection()
    {
        IsSelecting = false;
    }

    //--------------------------------------------------------------------------------------------------

    public bool KeyPressed(Key key, ModifierKeys modifierKeys)
    {
        if(EnumerateControls().Any(control => control.OnKeyPressed(key, modifierKeys)))
            return true;

        if (_CurrentTool != null)
        {
            if (InteractiveContext.Current.ShortcutHandler.KeyPressed(_CurrentTool.Id, key, modifierKeys))
                return true;
        }

        return InteractiveContext.Current.ShortcutHandler.KeyPressed("Workspace", key, modifierKeys);
    }

    //--------------------------------------------------------------------------------------------------

        
    public void UpdateSelection()
    {
        if (_LastMouseMoveViewportController == null)
            return;
        Selection.Update();
        MouseMove(_LastMouseMoveViewportController, _LastMouseMovePosition, _LastModifierKeys);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Editors

    public Editor CurrentEditor
    {
        get { return _CurrentEditor; }
        private set
        {
            _CurrentEditor = value;
            RaisePropertyChanged();
        }
    }
    Editor _CurrentEditor;

    //--------------------------------------------------------------------------------------------------

    public void StopEditor()
    {
        CurrentEditor?.Stop();
        CurrentEditor = null;
    }

    //--------------------------------------------------------------------------------------------------

    public void StartEditor(Entity entity)
    {
        StopEditor();
        CurrentEditor = Editor.CreateEditor(entity);
        CurrentEditor?.Start();
    }

    //--------------------------------------------------------------------------------------------------

    public void UpdateEditor()
    {
        if (Selection.SelectedEntities.Count > 1
            || Selection.SelectedEntities.Count == 0)
        {
            // Multiple Selection Editors not supported yet
            StopEditor();
            return;
        }

        var entity = Selection.SelectedEntities.First();
        if (entity != CurrentEditor?.GetEntity())
        {
            StartEditor(entity);
        }
    }

    //--------------------------------------------------------------------------------------------------

    internal IEnumerable<WorkspaceControl> EnumerateControls()
    {
        if (_CurrentTool != null)
            yield return _CurrentTool;

        if (_CurrentEditor != null)
            yield return _CurrentEditor;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Tools

    public Tool CurrentTool
    {
        get { return _CurrentTool; }
        set 
        {
            // Do nothing, this setter must be public to enable correct binding
        }
    }
    Tool _CurrentTool;

    //--------------------------------------------------------------------------------------------------

    public bool StartTool(Tool tool)
    {
        try
        {
            if (CurrentTool != null && !CancelTool(CurrentTool, true))
                return false;

            if (tool != null)
            {
                tool.WorkspaceController = this;
                _CurrentTool = tool;
                CurrentEditor?.StopTools();
                if (!tool.Start())
                {
                    return false;
                }
                RaisePropertyChanged(nameof(CurrentTool));
                Invalidate(true);
                return true;
            }
            return false;
        }
        catch (Exception e)
        {
            Debug.WriteLine(e);
            return false;
        }
    }

    //--------------------------------------------------------------------------------------------------

    public bool CancelTool(Tool tool, bool force)
    {
        var isCancelled = true;

        Debug.Assert(tool != null);
        if (CurrentTool != tool)
            return false;

        if (CurrentTool != null)
        {
            if (!CurrentTool.Cancel(force))
            {
                Debug.WriteLine("CancelTool -> CurrentTool.Cancel() denied.");
                isCancelled = false;
            }
        }

        if (isCancelled)
        {
            _CurrentTool = null;
            RaisePropertyChanged(nameof(CurrentTool));
        }

        Invalidate();
        UpdateSelection();
        return isCancelled;
    }

    //--------------------------------------------------------------------------------------------------

    public void RemoveTool(Tool tool)
    {
        Debug.Assert(tool != null);
        if (CurrentTool != tool)
            return;

        _CurrentTool = null;

        RaisePropertyChanged(nameof(CurrentTool));
        Invalidate();
        UpdateSelection();

        if (CurrentTool == null)
        {
            _CurrentEditor?.StartTools();
        }
    }

    //--------------------------------------------------------------------------------------------------

    public bool PrepareUndo()
    {
        if (CurrentTool != null)
        {
            return CurrentTool.PrepareUndo();
        }
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Selection Change
        
    void _Selection_SelectionChanging(SelectionManager selectionManager, SelectionManager.SelectionChangingCancelEventArgs eventArgs)
    {
        if (EnumerateControls().Any(child => child.OnEntitySelectionChanging(eventArgs.EntitiesToSelect, eventArgs.EntitiesToUnSelect)))
        {
            eventArgs.Cancel = true;
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _Selection_SelectionChanged(SelectionManager selectionManager)
    {
        if (VisualObjects.EntityIsolationEnabled)
        {
            if (VisualObjects.GetIsolatedEntities()
                             .SymmetricExcept(selectionManager.SelectedEntities)
                             .Any())
            {
                VisualObjects.SetIsolatedEntities(null);
            }
        }

        UpdateEditor();
        RaisePropertyChanged(nameof(HasActiveMeasurementSet));
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Measurement sets

    /// <summary>
    /// The Scratch set of this workspace: collects the measurements made while no measurement set is
    /// selected. Created on first use, it is never part of the model: not saved, not undoable, not in the
    /// Document Explorer. It goes away with the workspace.
    /// </summary>
    public MeasurementSet ScratchMeasurementSet
    {
        get
        {
            if (_ScratchMeasurementSet == null)
            {
                _ScratchMeasurementSet = MeasurementSet.CreateScratch(Workspace.Model);
                _ScratchMeasurementSet.IsVisible = InteractiveContext.Current.EditorState.IsScratchMeasurementSetVisible;
                _ScratchMeasurementCount = 0;
                _ScratchMeasurementSet.PropertyChanged += _ScratchMeasurementSet_PropertyChanged;
            }
            return _ScratchMeasurementSet;
        }
    }

    MeasurementSet _ScratchMeasurementSet;
    int _ScratchMeasurementCount;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Shows the Scratch set when a measurement was added to it, so the new measurement is not hidden.
    /// </summary>
    void _ScratchMeasurementSet_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(MeasurementSet.Measurements) || _ScratchMeasurementSet == null)
            return;

        int count = _ScratchMeasurementSet.Measurements.Count;
        if (count > _ScratchMeasurementCount)
        {
            InteractiveContext.Current.EditorState.IsScratchMeasurementSetVisible = true;
        }
        _ScratchMeasurementCount = count;
    }

    //--------------------------------------------------------------------------------------------------

    void _EditorState_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(EditorState.IsScratchMeasurementSetVisible) && _ScratchMeasurementSet != null)
        {
            _ScratchMeasurementSet.IsVisible = InteractiveContext.Current.EditorState.IsScratchMeasurementSetVisible;
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether there is an Active set new measurements can go into; see <see cref="GetActiveMeasurementSet"/>.
    /// </summary>
    public bool HasActiveMeasurementSet
    {
        get { return _TryGetSelectedMeasurementSet(out _); }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Returns the Active set, the set new measurements go into: the selected set if exactly one set
    /// is selected, the <see cref="ScratchMeasurementSet"/> if no set is selected. There is no Active set
    /// if two or more sets are selected, or if the layer of the selected set is locked.
    /// </summary>
    /// <returns>The Active set, or <c>null</c> if there is none.</returns>
    public MeasurementSet GetActiveMeasurementSet()
    {
        if (!_TryGetSelectedMeasurementSet(out var selectedSet))
            return null;

        return selectedSet ?? ScratchMeasurementSet;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Finds the selected set that is the Active set.
    /// </summary>
    /// <param name="selectedSet">The selected set, or <c>null</c> if no set is selected and the Scratch set is the Active set.</param>
    /// <returns>False if there is no Active set.</returns>
    bool _TryGetSelectedMeasurementSet(out MeasurementSet selectedSet)
    {
        selectedSet = null;
        foreach (var measurementSet in Selection.SelectedEntities.OfType<MeasurementSet>())
        {
            if (selectedSet != null)
                return false; // Two or more sets selected
            selectedSet = measurementSet;
        }

        return !(selectedSet?.Layer?.IsLocked ?? false);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Redraw and Invalidate

    //static int _InvalidateCount = 0;
    //static int _RedrawCount = 0;

    public void Invalidate(bool immediateOnly = false, bool forceRedraw = false)
    {
        //_InvalidateCount++;
        //Debug.WriteLine("Invalidated: {0}    Redrawn: {1}", _InvalidateCount, _RedrawCount);

        NeedsImmediateRedraw = true;
        if (!immediateOnly)
            NeedsRedraw = true;

        if(forceRedraw)
            _Redraw();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Performs the workspace redraw cycle.
    /// </summary>
    /// <remarks>
    /// This method drives the rendering update for the workspace. 
    /// This routine is typically invoked from the UI thread by the redraw dispatcher timer
    /// (<see cref="_RedrawTimer_Tick"/>).
    /// </remarks>
    void _Redraw()
    {
        _UpdateGrid();

        if (V3dViewer == null)
            return;

        _RemoveStaleCustomHighlights();

        if (_ViewportControllers.Select(vc => vc.NeedsRedraw())
                            .Aggregate((acc, x) => acc || x))
        {
            NeedsRedraw = true;
        }

        if (NeedsRedraw)
        {
            VisualObjects.UpdateInvalidatedEntities();
            _ViewportControllers.ForEach(vc =>vc.PrepareDraw());
            V3dViewer.Redraw();
            NeedsImmediateRedraw = true;
        }
        if (NeedsImmediateRedraw)
        {
            Highlighter.PrepareDraw();
            V3dViewer.RedrawImmediate();
        }
        NeedsRedraw = false;
        NeedsImmediateRedraw = false;
    }

    //--------------------------------------------------------------------------------------------------

    void _RedrawTimer_Tick(object sender, EventArgs e)
    {
        _Redraw();
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Grid

    void _OnGridChanged()
    {
        _RecalculateGridSize();
        _GridNeedsUpdate = true;
        _UpdateGrid();
        Invalidate();
    }

    //--------------------------------------------------------------------------------------------------

    void _RecalculateGridSize()
    {
        Pnt[] corners = new Pnt[4];
        double u = 0;
        double v = 0;

        double sizeX = 50.0 * Workspace.GridStep;
        double sizeY = 50.0 * Workspace.GridStep;

        double maxPixelSize = double.MinValue;
        double minScreenWidth = double.MaxValue;
        Pln plane = Workspace.WorkingContext.WorkingPlane;
        foreach (var viewportController in _ViewportControllers)
        {
            maxPixelSize = Math.Max(viewportController.PixelSize, maxPixelSize);
            var screenSize = viewportController.ScreenSize;
            minScreenWidth = Math.Min(screenSize.Width * viewportController.PixelSize, minScreenWidth);
            viewportController.ScreenToPoint(plane, 0,                0,                 out corners[0]);
            viewportController.ScreenToPoint(plane, 0,                screenSize.Height, out corners[1]);
            viewportController.ScreenToPoint(plane, screenSize.Width, screenSize.Height, out corners[2]);
            viewportController.ScreenToPoint(plane, screenSize.Width, 0,                 out corners[3]);

            foreach (var corner in corners)
            {
                ElSLib.Parameters(plane, corner, ref u, ref v);
                sizeX = Math.Max(sizeX, u.Abs());
                sizeY = Math.Max(sizeY, v.Abs());
            }
        }

        // Adjust the grid step to be drawn to fit on screen
        double newGridStepMultiplier = 1.0;
        if (_VisualGridStepMinPixel > 0)
        {
            if (maxPixelSize > double.MinValue)
            {
                double minGridStep = maxPixelSize * _VisualGridStepMinPixel;
                double ratio = Workspace.GridStep / minGridStep;
                if (ratio < 0.1)
                {
                    newGridStepMultiplier = 100;
                }
                else if (ratio < 1.0)
                {
                    newGridStepMultiplier = 10;
                }
            }
        }

        if (_VisualGridMinStepsOnScreen > 0)
        {
            if (minScreenWidth < double.MaxValue)
            {
                double maxGridStep = minScreenWidth / _VisualGridMinStepsOnScreen;
                if (Workspace.GridStep > maxGridStep)
                {
                    newGridStepMultiplier = 0.1;
                }
            }
        }

        if (!_VisualGridMultiplier.IsEqual(newGridStepMultiplier, 0.01))
        {
            VisualGridMultiplier = newGridStepMultiplier;
        }

        // Take the maximum, overprovision by 10, and clamp to a (unrealistic) maximum
        XY newGridSize = new XY(Math.Min(sizeX + 10.0, Workspace.GridStep * _VisualGridMultiplier * 1000.0),
                                Math.Min(sizeY + 10.0, Workspace.GridStep * _VisualGridMultiplier * 1000.0));
        XY diff = _LastGridSize - newGridSize;
        if (diff.X is < 0 or > 50.0 || diff.Y is < 0 or > 50.0)
        {
            _LastGridSize = newGridSize;
            _GridNeedsUpdate = true;
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateGrid()
    {
        if (!_GridNeedsUpdate) 
            return;

        V3dViewer.SetPrivilegedPlane(Workspace.WorkingPlane.Position);

        if (_Grid is null)
            return;

        WorkingContext wc = Workspace.WorkingContext;

        if (Workspace.GridEnabled)
        {
            Ax3 position = wc.WorkingPlane.Position;
            if (wc.GridRotation != 0)
            {
                position.Rotate(wc.WorkingPlane.Axis, wc.GridRotation.ToRad());
            }
            _Grid.SetPosition(position);
            _Grid.SetExtents(_LastGridSize.X, _LastGridSize.Y);
            _Grid.SetDivisions(Workspace.GridStep * _VisualGridMultiplier, wc.GridDivisions);

            if (wc.GridType == Workspace.GridTypes.Rectangular)
            {
                AisContext?.SetDisplayMode(_Grid, 1, false);
            }
            else
            {
                AisContext?.SetDisplayMode(_Grid, 2, false);
            }
        }
        else
        {
            AisContext?.SetDisplayMode(_Grid, 0, false);
        }

        _GridNeedsUpdate = false;
    }

    //--------------------------------------------------------------------------------------------------

    public Pnt2d ComputeGridPoint(Pnt2d coord, bool scaledGrid=true)
    {
        if (Workspace.GridRotation != 0)
        {
            coord.Rotate(Pnt2d.Origin, -Workspace.GridRotation.ToRad());
        }

        double gridStep = Workspace.GridStep;
        if (scaledGrid)
        {
            gridStep *= _VisualGridMultiplier;
        }

        Pnt2d gridPoint;
        if (Workspace.GridType == Workspace.GridTypes.Circular)
        {
            double angle = gp.DX2d.Angle(coord.ToDir());
            double circStep = Maths.PI / Workspace.GridDivisions;
            int iseg = (angle / circStep).ToRoundedInt();
            int icirc = (coord.Distance(Pnt2d.Origin) / gridStep).ToRoundedInt();
            gridPoint = new Pnt2d(gridStep * icirc, 0).Rotated(Pnt2d.Origin, circStep * iseg);
        }
        else // GridTypes.Rectangular
        {
            int ix = (coord.X / gridStep).ToRoundedInt();
            int iy = (coord.Y / gridStep).ToRoundedInt();
            gridPoint = new Pnt2d(gridStep * ix, gridStep * iy);
        }

        if (Workspace.GridRotation != 0)
        {
            gridPoint.Rotate(Pnt2d.Origin, Workspace.GridRotation.ToRad());
        }
        return gridPoint;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Delete, Duplicate, Clipboard

    // Delete, Duplicate and the clipboard are asked in this order: the current tool, the current editor if
    // something is selected inside its entity, then the selected entities of the document.
    // Measurements on the clipboard are pasted into the Active set.

    Editor _EditCommandEditor
    {
        get { return CurrentTool == null && (_CurrentEditor?.HandlesEditCommands ?? false) ? _CurrentEditor : null; }
    }

    //--------------------------------------------------------------------------------------------------

    public bool CanDelete()
    {
        if (CurrentTool != null)
            return CurrentTool.CanDelete();
        if (_EditCommandEditor != null)
            return _EditCommandEditor.CanDelete();
        return InteractiveContext.Current.DocumentController.CanDelete(Selection.SelectedEntities);
    }

    //--------------------------------------------------------------------------------------------------

    public void Delete()
    {
        if (CurrentTool != null)
            CurrentTool.Delete();
        else if (_EditCommandEditor != null)
            _EditCommandEditor.Delete();
        else
            InteractiveContext.Current.DocumentController.Delete(Selection.SelectedEntities);
    }

    //--------------------------------------------------------------------------------------------------

    public bool CanDuplicate()
    {
        if (CurrentTool != null)
            return CurrentTool.CanDuplicate();
        if (_EditCommandEditor != null)
            return _EditCommandEditor.CanDuplicate();
        return InteractiveContext.Current.DocumentController.CanDuplicate(Selection.SelectedEntities);
    }

    //--------------------------------------------------------------------------------------------------

    public void Duplicate()
    {
        if (CurrentTool != null)
            CurrentTool.Duplicate();
        else if (_EditCommandEditor != null)
            _EditCommandEditor.Duplicate();
        else
            InteractiveContext.Current.DocumentController.Duplicate(Selection.SelectedEntities);
    }

    //--------------------------------------------------------------------------------------------------

    public bool CanCopyToClipboard()
    {
        if (CurrentTool != null)
            return CurrentTool.CanCopyToClipboard();
        if (_EditCommandEditor != null)
            return _EditCommandEditor.CanCopyToClipboard();
        return InteractiveContext.Current.DocumentController.CanCopyToClipboard(Selection.SelectedEntities);
    }

    //--------------------------------------------------------------------------------------------------

    public void CopyToClipboard()
    {
        if (CurrentTool != null)
            CurrentTool.CopyToClipboard();
        else if (_EditCommandEditor != null)
            _EditCommandEditor.CopyToClipboard();
        else
            InteractiveContext.Current.DocumentController.CopyToClipboard(Selection.SelectedEntities);
    }

    //--------------------------------------------------------------------------------------------------

    public bool CanPasteFromClipboard()
    {
        if (CurrentTool != null)
            return CurrentTool.CanPasteFromClipboard();
        if (_CurrentEditor?.CanPasteFromClipboard() ?? false)
            return true;
        if (MeasurementClipboard.ContainsMeasurement())
            return HasActiveMeasurementSet;
        return InteractiveContext.Current.DocumentController.CanPasteFromClipboard();
    }

    //--------------------------------------------------------------------------------------------------

    public IEnumerable<InteractiveEntity> PasteFromClipboard()
    {
        if (CurrentTool != null)
            return CurrentTool.PasteFromClipboard();
        if (_CurrentEditor?.CanPasteFromClipboard() ?? false)
            return _CurrentEditor.PasteFromClipboard();
        if (MeasurementClipboard.ContainsMeasurement())
            return MeasurementClipboard.Paste(this);
        return InteractiveContext.Current.DocumentController.PasteFromClipboard();
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
        
    #region IContextMenuItemProvider

    void IContextMenuItemProvider.EnrichContextMenu(ContextMenuItems itemList)
    {
        if (CurrentTool != null) 
            return;

        itemList.AddCommandIfExecutable(WorkspaceCommands.StartEditing, null);

        if (Selection.SelectedEntities.Count > 0)
        {
            itemList.AddCommand(WorkspaceCommands.Transform);
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

}