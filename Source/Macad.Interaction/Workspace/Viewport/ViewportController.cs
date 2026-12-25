using Macad.Common;
using Macad.Core;
using Macad.Interaction.Visual;
using Macad.Occt;
using Macad.Occt.Extensions;
using Macad.Occt.Helper;
using Macad.Resources;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Input;
using Color = Macad.Common.Color;
using Point = System.Windows.Point;

namespace Macad.Interaction;

/// <summary>
/// Control class for a viewport. It hosts the native rendering class and provides methods for viewport
/// navigation and usability tools like the view cube and trihedron.
/// </summary>
public sealed class ViewportController : BaseObject, IDisposable
{
    const int RubberbandFreehandSelectionThresholdSquared = 100;

    #region Enums

    public enum RubberbandSelectionMode
    {
        Rectangle,
        Freehand
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Properties

    public WorkspaceController WorkspaceController { get; }

    //--------------------------------------------------------------------------------------------------

    public Viewport Viewport { get; }
    
    //--------------------------------------------------------------------------------------------------

    public V3d_View V3dView { get; private set; }

    //--------------------------------------------------------------------------------------------------

    internal ViewportBackgroundRenderer BackgroundRenderer { get; } = new();

    //--------------------------------------------------------------------------------------------------

    public bool LockedToPlane
    {
        get { return _LockedToPlane; }
        set
        {
            if (_LockedToPlane != value)
            {
                if (value)
                {
                    SetPredefinedView(ViewUtils.PredefinedView.WorkingPlane, true);
                        
                }
                _LockedToPlane = value;
                _UpdateViewCube();
                _UpdateTrihedron();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    public bool IsInRubberbandSelection
    {
        get { return _AisRubberBand != null; }
    }

    //--------------------------------------------------------------------------------------------------

    public (int Width, int Height) ScreenSize
    {
        get
        {
            var frame = WorkspaceController.ViewportLayoutManager.GetContentFrame(this);
            if (frame != null)
            {
                return (frame.Location.Width, frame.Location.Height);
            }
            return WorkspaceController.ViewportLayoutManager.GetSize();
        }
    }

    //--------------------------------------------------------------------------------------------------

    public double DpiScale
    {
        get { return WorkspaceController.ViewportLayoutManager.DpiScale; }
    }

    //--------------------------------------------------------------------------------------------------

    public double GizmoScale
    {
        get
        {
            double width = 100, height = 100;
            V3dView?.Size(ref width, ref height);
            double scale = Math.Min(width, height) / 10.0f;
            //Debug.WriteLine("w/h/s {0} {1} {2}", width, height, scale);
            return scale;
        }
    }

    //--------------------------------------------------------------------------------------------------

    public double PixelSize
    {
        get
        {
            if (V3dView != null && V3dView.IfWindow())
            {
                return V3dView.Convert(1);
            }
            return 1.0;
        }
    }

    //--------------------------------------------------------------------------------------------------

    public bool IsVisible
    {
        get { return V3dView != null; }
    }

    //--------------------------------------------------------------------------------------------------

    public bool IsActive
    {
        get { return ReferenceEquals(WorkspaceController.ViewportController, this); }
    }

    //--------------------------------------------------------------------------------------------------

    public bool IsViewCubeVisible
    {
        get;
        private set
        {
            field = value;
            RaisePropertyChanged();
        }
    }

    //--------------------------------------------------------------------------------------------------

    public string Label
    {
        get
        {
            return field ?? _InternalLabel;
        }
        set
        {
            field = value.IsNullOrEmpty() ? null : value;
            RaisePropertyChanged();
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Member variables

    const double _OrbitProjectionConstraint = Maths.HalfPI - 0.000000000001;
    bool _ZoomFitAllOnInit;
        
    MouseMoveMode _CurrentMouseMoveMode;
    Point _StartedMousePosition;
    Point _LastMousePosition;
    Pnt? _GravityPoint;
    bool _LockedToPlane;
    bool _ShowTrihedron;
    bool _ShowViewCube;
    bool _IsSyncingViewport;
    string _InternalLabel;

    AIS_RubberBand _AisRubberBand;
    RubberbandSelectionMode _RubberbandMode;
    bool _RubberbandIncludeTouched;
    readonly List<ValueTuple<int, int>> _RubberbandPoints = new();

    AIS_AnimationCamera _AisAnimationCamera;
    AIS_ViewCubeEx _AisViewCube;
    AISX_OutlinePostProcess _AisxOutlinePP;

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Initialization

    internal ViewportController(Viewport viewport, WorkspaceController workspaceController)
    {
        Debug.Assert(viewport != null);

        Viewport = viewport;
        Viewport.PropertyChanged += _Viewport_PropertyChanged;
        WorkspaceController = workspaceController;
        ViewportBackgroundDefaults.Changed += _ViewportBackgroundDefaults_Changed;
    }

    //--------------------------------------------------------------------------------------------------

    ~ViewportController()
    {
        Dispose();
    }

    //--------------------------------------------------------------------------------------------------

    public void Dispose()
    {
        InteractiveContext.Current.Parameters.Get<ViewportParameterSet>().ParameterChanged -= _ParameterChanged;
        InteractiveContext.Current.ActiveViewportChanged -= _Context_ActiveViewportChanged;
        Viewport.PropertyChanged -= _Viewport_PropertyChanged;
        ViewportBackgroundDefaults.Changed -= _ViewportBackgroundDefaults_Changed;

        _DeInit();

        GC.SuppressFinalize(this);
    }

    //--------------------------------------------------------------------------------------------------

    void _Init()
    {
        if (IsVisible)
            return;

        V3dView = WorkspaceController.V3dViewer.CreateView();

        var parameterSet = InteractiveContext.Current.Parameters.Get<ViewportParameterSet>();
        InteractiveContext.Current.Parameters.Get<ViewportParameterSet>().ParameterChanged += _ParameterChanged;
        InteractiveContext.Current.ActiveViewportChanged += _Context_ActiveViewportChanged;

        var renderParams = V3dView.ChangeRenderingParams();
        renderParams.NbMsaaSamples = parameterSet.EnableAntialiasing ? 4 : 0;
        renderParams.IsAntialiasingEnabled = parameterSet.EnableAntialiasing;
        renderParams.TransparencyMethod = Graphic3d_RenderTransparentMethod.BLEND_OIT;
        renderParams.Method = Graphic3d_RenderingMode.RASTERIZATION;
        renderParams.RaytracingDepth = 3;
        renderParams.IsShadowEnabled = true;
        renderParams.IsReflectionEnabled = true;
        renderParams.IsTransparentShadowEnabled = true;

        _AisAnimationCamera = new(new("ViewCamera"), V3dView);

        _SyncV3dFromViewport();
        _UpdateRenderMode();
        UpdateBackground();
        RaisePropertyChanged(nameof(IsVisible));
    }

    //--------------------------------------------------------------------------------------------------

    void _Context_ActiveViewportChanged(InteractiveContext sender, InteractiveContext.ActiveViewportChangedEventArgs e)
    {
        _UpdateViewCube();
        RaisePropertyChanged(nameof(IsActive));
    }

    //--------------------------------------------------------------------------------------------------

    void _DeInit()
    {
        if (!IsVisible)
            return;

        _AisxOutlinePP?.Dispose();
        _AisxOutlinePP = null;

        _AisViewCube?.ResetViewAnimation();
        _AisViewCube?.Dispose();
        _AisViewCube = null;

        _AisRubberBand?.Dispose();
        _AisRubberBand = null;

        _AisAnimationCamera?.Dispose();
        _AisAnimationCamera = null;

        if (V3dView != null)
        {
            V3dView.Remove();
            V3dView.Dispose();
            V3dView = null;
        }
    }

    //--------------------------------------------------------------------------------------------------

    internal void SetWindow(WNT_Window window)
    {
        _Init();

        if (Equals(window, V3dView.Window()))
            return;

        V3dView.SetWindow(window);

        if (_ZoomFitAllOnInit)
        {
            _ZoomFitAllOnInit = false;
            ZoomFitAll();
        }

        V3dView.Update();
        _UpdateFromViewParameterSet();
        V3dView.SetImmediateUpdate(false);
        Resize();
    }

    //--------------------------------------------------------------------------------------------------

    internal void SetWindow(V3d_View parentView, ViewportRect rect)
    {
        _Init();

        if (V3dView.IfWindow())
        {
            if (!V3dView.IsParentView(parentView))
            {
                ReleaseWindow();
                _Init();
            }
        }

        if (!V3dView.IsParentView(parentView))
        {
            V3dView.SetWindow(parentView, new(rect.Width, rect.Height), Aspect_TypeOfTriedronPosition.LEFT_UPPER, new(rect.Left, rect.Top));

            if (_ZoomFitAllOnInit)
            {
                _ZoomFitAllOnInit = false;
                ZoomFitAll();
            }
        }
        else
        {
            V3dHelper.SetSubviewMetrics(V3dView, new(rect.Width, rect.Height), new(rect.Left, rect.Top));
        }

        _UpdateFromViewParameterSet();
        Resize();
    }

    //--------------------------------------------------------------------------------------------------

    internal void ReleaseWindow()
    {
        _DeInit();
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Viewport navigation
    
    /// <summary>
    /// Sets the viewport to a predefined view orientation.
    /// </summary>
    /// <remarks>If the <paramref name="predefinedView"/> is <see cref="ViewUtils.PredefinedView.WorkingPlane"/>, the
    /// viewport is aligned to the working plane of the workspace. For other predefined views, the orientation is
    /// determined based on the current forward direction specified in the viewport parameters. If there are
    /// selected entities in the workspace, the view will zoom to fit the selected entities; otherwise, it will zoom to
    /// fit all visible entities.</remarks>
    /// <param name="predefinedView">The predefined view to set. This can be one of the values from the <see cref="ViewUtils.PredefinedView"/> enumeration,
    /// such as <see cref="ViewUtils.PredefinedView.Top"/> or <see cref="ViewUtils.PredefinedView.Front"/>.</param>
    /// <param name="animate">A value indicating whether the transition to the new orientation should be animated. If <see langword="true"/>,
    /// the transition will be animated; otherwise, the view will change instantly.</param>
    public void SetPredefinedView(ViewUtils.PredefinedView predefinedView, bool animate=false)
    {
        if (!IsVisible)
            return;

        if (predefinedView == ViewUtils.PredefinedView.WorkingPlane)
        {
            var plane = WorkspaceController.Workspace.WorkingPlane;
            var dir = plane.Axis.Direction;
            V3dView.SetProj(dir.X, dir.Y, dir.Z);
            var up = plane.YAxis.Direction;
            V3dView.SetUp(up.X, up.Y, up.Z);
            _SyncViewportFromV3d();
            WorkspaceController.Invalidate();
            return;
        }

        if (_LockedToPlane)
            return;

        var parameterSet = InteractiveContext.Current.Parameters.Get<ViewportParameterSet>();
        V3d_TypeOfOrientation? orientation = ViewUtils.GetPredefinedViewOrientation(predefinedView, parameterSet.ForwardDirection);
        if (!orientation.HasValue)
            return;

        SetPredefinedView(orientation.Value, animate);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Sets the predefined view orientation for the 3D viewport.
    /// </summary>
    /// <remarks>This method adjusts the 3D viewport's projection and optionally its up direction based on the
    /// specified orientation. If the viewport is locked to a plane, the method will return without making any changes. 
    /// When animation is enabled, the method interpolates between the current and target camera states. If there are
    /// selected entities in the workspace, the view will zoom to fit the selected entities; otherwise, it will zoom to
    /// fit all visible entities.</remarks>
    /// <param name="orientation">The predefined orientation to apply. This determines the projection direction of the view.</param>
    /// <param name="animate">A value indicating whether the transition to the new orientation should be animated. If <see langword="true"/>,
    /// the transition will be animated; otherwise, the view will change instantly.</param>
    public void SetPredefinedView(V3d_TypeOfOrientation orientation, bool animate = false)
    {
        if (!IsVisible)
            return;

        if (_LockedToPlane)
            return;

        var parameterSet = InteractiveContext.Current.Parameters.Get<ViewportParameterSet>();
        V3d_TypeOfOrientation up = ViewUtils.GetUpOrientation(orientation, parameterSet.ForwardDirection);

        if (animate && _AisAnimationCamera.Duration() > 0.001)
        {
            Graphic3d_Camera camStart = new();
            Graphic3d_Camera camEnd = new();
            Graphic3d_Camera camBackup = V3dView.Camera();
            camStart.Copy(camBackup);
            camEnd.Copy(camBackup);

            bool wasImmediateUpdate = V3dView.SetImmediateUpdate(false);
            V3dView.SetCamera(camEnd);

            __ApplyPredefinedView();

            V3dView.SetCamera(camBackup);
            V3dView.SetImmediateUpdate(wasImmediateUpdate);
            _AisAnimationCamera.SetCameraStart(camStart);
            _AisAnimationCamera.SetCameraEnd(camEnd);
            _AisAnimationCamera.StartTimer(0.0, 1.0, true, false);

            camStart.Dispose();
            camEnd.Dispose();
            camBackup.Dispose();
        }
        else
        {
            __ApplyPredefinedView();
        }

        return;

        //--------------------------------------------------------------------------------------------------

        void __ApplyPredefinedView()
        {
            V3dView.SetProj(orientation);
            if (up != V3d_TypeOfOrientation.Zpos)
            {
                V3dView.SetUp(up);
            }

            if (WorkspaceController.Selection.SelectedEntities.Count > 0)
            {
                ZoomFitSelected(); // Will also sync from V3dView to Viewport and invalidate
            }
            else
            {
                ZoomFitAll(); // Will also sync from V3dView to Viewport and Invalidate
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    public enum MouseMoveMode
    {
        None,
        Panning,
        Rotating,
        Twisting,
        Zooming
    }

    //--------------------------------------------------------------------------------------------------

    public void MouseMove(Point pos, ModifierKeys modifierKeys = ModifierKeys.None, MouseMoveMode mode = MouseMoveMode.None)
    {
        if (!IsVisible)
            return;

        if (IsInRubberbandSelection)
        {
            _LastMousePosition = pos;
            _UpdateRubberbandSelection();
            WorkspaceController.Invalidate(true);
            return;
        }

        if (_CurrentMouseMoveMode != mode)
        {
            if (mode == MouseMoveMode.None)
            {
                _ResetMouseMoveMode();
            }
            else
            {
                _StartedMousePosition = pos;
                _SetMouseMoveMode(mode);
            }
        }

        switch (_CurrentMouseMoveMode)
        {
            case MouseMoveMode.Panning:
                V3dView.Pan((int) (pos.X - _LastMousePosition.X), -(int) (pos.Y - _LastMousePosition.Y), 1.0, true);
                _SyncViewportFromV3d();
                break;

            case MouseMoveMode.Twisting:
                Rotate(0, 0, (pos.Y - _LastMousePosition.Y) / 12.0);
                break;

            case MouseMoveMode.Rotating:
                // Turntable
                Rotate((_LastMousePosition.X - pos.X) / 6.0, (_LastMousePosition.Y - pos.Y) / 6.0, 0);
                break;

            case MouseMoveMode.Zooming:
                V3dView.ZoomAtPoint((int) _LastMousePosition.X, (int) pos.Y, (int) pos.X, (int) _LastMousePosition.Y);
                _SyncViewportFromV3d();
                break;
        }

        WorkspaceController.MouseMove(this, pos, modifierKeys);
        WorkspaceController.Invalidate();

        _LastMousePosition = pos;
    }
        
    //--------------------------------------------------------------------------------------------------

    public void MouseMove(ModifierKeys modifierKeys = ModifierKeys.None)
    {
        if (!IsVisible)
            return;

        if (_AisRubberBand != null)
            return;

        WorkspaceController.MouseMove(this, _LastMousePosition, modifierKeys);
    }

    //--------------------------------------------------------------------------------------------------

    public void MouseLeave()
    {
        if (!IsVisible)
            return;

        _ResetMouseMoveMode();
        WorkspaceController.MouseLeave();
    }

    //--------------------------------------------------------------------------------------------------

    public void MouseDown(ModifierKeys modifierKeys = ModifierKeys.None)
    {
        if (!IsVisible)
            return;

        WorkspaceController.MouseDown(this, modifierKeys);
    }

    //--------------------------------------------------------------------------------------------------

    public void MouseUp(ModifierKeys modifierKeys = ModifierKeys.None)
    {
        if (!IsVisible)
            return;

        if (IsInRubberbandSelection)
        {
            _StopRubberbandSelection();
        }
        WorkspaceController.MouseUp(this, modifierKeys);
    }

    //--------------------------------------------------------------------------------------------------

    void _SetMouseMoveMode(MouseMoveMode mode)
    {
        if (!IsVisible)
            return;

        switch (mode)
        {
            case MouseMoveMode.Panning:
                _CurrentMouseMoveMode = MouseMoveMode.Panning;
                break;

            case MouseMoveMode.Rotating:
                _CurrentMouseMoveMode = MouseMoveMode.Rotating;
                _GravityPoint ??= V3dView.GravityPoint();
                break;

            case MouseMoveMode.Twisting:
                _CurrentMouseMoveMode = MouseMoveMode.Twisting;
                break;

            case MouseMoveMode.Zooming:
                V3dView.StartZoomAtPoint((int) (_StartedMousePosition.X), (int) (_StartedMousePosition.Y));
                _CurrentMouseMoveMode = MouseMoveMode.Zooming;
                break;
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _ResetMouseMoveMode()
    {
        _GravityPoint = null;
        _CurrentMouseMoveMode = MouseMoveMode.None;
    }

    //--------------------------------------------------------------------------------------------------

    public void Rotate(double yawDeg, double pitchDeg, double rollDeg)
    {
        if (!IsVisible)
            return;

        if (_LockedToPlane) 
            return;

        if (Math.Abs(yawDeg) > 0.001 || Math.Abs(pitchDeg) > 0.001)
        {
            var pitch = pitchDeg.ToRad();
            var yaw = yawDeg.ToRad();

            // Constraint polar regions, do not go 'overhead'
            var upDir = Viewport.GetUpDirection();
            var viewDir = Viewport.GetViewDirection();
            var angleLeft = _OrbitProjectionConstraint - Ax2.XOY.Angle(new Ax2(Pnt.Origin, upDir));
            if (viewDir.Z < 0 && pitch < -angleLeft)
            {
                pitch = -angleLeft;
            }
            else if (viewDir.Z > 0 && pitch > angleLeft)
            {
                pitch = angleLeft;
            }
                
            var gravityPoint = _GravityPoint ?? V3dView.GravityPoint();
            Trsf trsf1 = new Trsf(new Ax1(gravityPoint, Viewport.GetRightDirection()), pitch);
            V3dView.Camera().Transform(trsf1);
            Trsf trsf2 = new Trsf(new Ax1(gravityPoint, Dir.DZ), yaw);
            V3dView.Camera().Transform(trsf2);
        }

        if (Math.Abs(rollDeg) > 0.001)
        {
            V3dView.Turn(V3d_TypeOfAxe.Z, rollDeg.ToRad(), true);
        }

        WorkspaceController.Invalidate();
        _SyncViewportFromV3d();
    }

    //--------------------------------------------------------------------------------------------------

    public void Pan(double dX, double dY)
    {
        if (!IsVisible)
            return;

        V3dView.Panning(dX, dY, 1.0, true);
        WorkspaceController.Invalidate();
        _SyncViewportFromV3d();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Pans the viewport center on the specified position.
    /// </summary>
    /// <param name="position">The target position to center the viewport on.</param>
    public void PanToCenter(Pnt position)
    {
        if (!IsVisible)
            return;

        Vec panVec = new(Viewport.TargetPoint, position);
        Viewport.TargetPoint = Viewport.TargetPoint.Translated(panVec);
        Viewport.EyePoint = Viewport.EyePoint.Translated(panVec);

        WorkspaceController.Invalidate();
        _SyncViewportFromV3d();
    }

    //--------------------------------------------------------------------------------------------------

    public void Zoom(Point pos, double value)
    {
        if (!IsVisible)
            return;

        double delta = value * 20.0;
        if (_CurrentMouseMoveMode != MouseMoveMode.Zooming)
        {
            V3dView.StartZoomAtPoint((int) pos.X, (int) (pos.Y - delta));
        }

        V3dView.ZoomAtPoint((int) pos.X, (int) (pos.Y - delta), (int) pos.X, (int) (pos.Y + delta));
        WorkspaceController.Invalidate();
        _SyncViewportFromV3d();
    }

    //--------------------------------------------------------------------------------------------------

    public void Zoom(double value)
    {
        if (!IsVisible)
            return;

        if (value > 0)
        {
            V3dView.SetZoom(1.0 + value, true);
        }
        else if (value < 0)
        {
            V3dView.SetZoom(1.0 / (1.0-value), true);
        }
        WorkspaceController.Invalidate();
        _SyncViewportFromV3d();
    }

    //--------------------------------------------------------------------------------------------------

    public void ZoomFitAll()
    {
        if (!IsVisible)
            return;

        if (!V3dView.IfWindow())
        {
            // We need a window, defer call
            _ZoomFitAllOnInit = true;
            return;
        }
        WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        V3dView.FitAll(0.1, false);
        // Dispose the wrapper at once, it must never hold the last reference to the view: The view would then be deleted
        // by the finalizer thread together with its OpenGL context, which crashes in the graphics driver.
        using (var graphicView = V3dView.View())
        {
            _FitScreenSizedParts(graphicView.MinMaxValues(), WorkspaceController.VisualObjects.GetAll());
        }
        V3dView.ZFitAll(1.0);
        WorkspaceController.Invalidate();
        _SyncViewportFromV3d();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adjusts the view to fit the specified bounding box within the viewport.
    /// </summary>
    /// <remarks>If the bounding box has a too small square extent, the method does nothing.
    /// A margin of 10% will be added around the bounding box.</remarks>
    /// <param name="boxToFit">The bounding box to fit within the viewport. Must have a positive square extent.</param>
    /// <param name="visualToFit">An optional visual object whose parts with a constant size in pixels,
    /// like labels, are fitted too.</param>
    public void ZoomFit(Bnd_Box boxToFit, VisualObject visualToFit = null)
    {
        if (!IsVisible)
            return;

        if (boxToFit.SquareExtent() < 0.00001)
        {
            return;
        }

        V3dView.FitAll(boxToFit, 0.1);
        if (visualToFit != null)
        {
            _FitScreenSizedParts(boxToFit, [visualToFit]);
        }
        WorkspaceController.Invalidate();
        _SyncViewportFromV3d();
    }

    //--------------------------------------------------------------------------------------------------

    void _FitScreenSizedParts(Bnd_Box box, IEnumerable<VisualObject> visuals)
    {
        if (box.IsVoid())
            return;

        // The size of these parts in world units shrinks while zooming in, a few passes converge
        var visualList = visuals.ToList();
        for (int pass = 0; pass < 3; pass++)
        {
            var extendedBox = new Bnd_Box();
            extendedBox.Add(box);
            foreach (var visual in visualList)
            {
                visual.AddScreenSizedPartsToBox(extendedBox, V3dView);
            }

            if (extendedBox.SquareExtent() <= box.SquareExtent())
                return;

            V3dView.FitAll(extendedBox, 0.1, false);
        }
    }

    //--------------------------------------------------------------------------------------------------

    public void ZoomFitSelected()
    {
        if (!IsVisible)
            return;

        WorkspaceController.VisualObjects.UpdateInvalidatedEntities();
        WorkspaceController.AisContext.FitSelected(V3dView, 0.1, false);
        WorkspaceController.Invalidate();
        _SyncViewportFromV3d();
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Usability Tools

    void _UpdateViewCube(bool show=true)
    {
        if (!IsVisible)
            return;

        if (_AisViewCube == null)
            return;

        bool toDisplay = show && _ShowViewCube && !_LockedToPlane && IsActive;
        var aisContext = WorkspaceController.AisContext;
        bool isDisplayed = aisContext.IsDisplayed(_AisViewCube);

        if (toDisplay && !isDisplayed)
        {
            aisContext.Display(_AisViewCube, false);
            _AisViewCube.ViewAffinity().SetVisible(false);
            aisContext.SetViewAffinity(_AisViewCube, V3dView, true);
            WorkspaceController.Invalidate(true);
        }
        else if (!toDisplay && isDisplayed)
        {
            aisContext.Remove(_AisViewCube, false);
            WorkspaceController.Invalidate(true);
        }
        else if (toDisplay)
        {
            aisContext.Redisplay(_AisViewCube, false);
            _AisViewCube.ViewAffinity().SetVisible(false);
            aisContext.SetViewAffinity(_AisViewCube, V3dView, true);
            WorkspaceController.Invalidate(true);
        }

        IsViewCubeVisible = toDisplay;
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateViewCube(uint size, double duration, ViewUtils.ViewForwardDirection forwardDir)
    {
        if(!IsVisible)
            return;

        duration += 0.001; // Avoid zero duration to force at least one frame of updating

        if (_AisViewCube != null)
        {
            __SetSize(size);
            __SetTexture(forwardDir);
            _AisViewCube.SetDuration(duration);
            _UpdateViewCube();
            return;
        }

        if (!_ShowViewCube)
            return;

        _AisViewCube = new();
        __SetSize(size);
        __SetTexture(forwardDir);
        _AisViewCube.SetViewAnimation(_AisAnimationCamera);
        _AisViewCube.SetFixedAnimationLoop(false);
        _AisViewCube.SetDrawAxes(false);
        _AisViewCube.SetDuration(duration);
        _AisViewCube.SetResetCamera(true);
        _AisViewCube.SetFitSelected(true);

        var color = new Quantity_Color();
        Quantity_Color.ColorFromHex("d9dfe5", color);
        _AisViewCube.BoxSideStyle().SetColor(color);

        Quantity_Color.ColorFromHex("93a4b6", color);
        _AisViewCube.BoxEdgeStyle().SetColor(color);

        Quantity_Color.ColorFromHex("a6b4c3", color);
        _AisViewCube.BoxCornerStyle().SetColor(color);

        var material = new Graphic3d_MaterialAspect(Graphic3d_NameOfMaterial.DEFAULT);
        material.SetAmbientColor(new Color(0.8f, 0.8f, 0.8f).ToQuantityColor());
        material.SetDiffuseColor(new Color(0.2f, 0.2f, 0.2f).ToQuantityColor());
        material.SetEmissiveColor(Color.Black.ToQuantityColor());
        material.SetSpecularColor(Color.Black.ToQuantityColor());
        _AisViewCube.SetMaterial(material);

        _AisViewCube.DynamicHilightAttributes().ShadingAspect().SetColor(Colors.Highlight.ToQuantityColor());
        _AisViewCube.DynamicHilightAttributes().ShadingAspect().SetMaterial(material);

        _UpdateViewCube();

        //--------------------------------------------------------------------------------------------------

        void __SetSize(uint size)
        {
            _AisViewCube.SetSize(size * 0.5 * DpiScale);
            _AisViewCube.SetBoxFacetExtension(size * DpiScale * 0.075);
            int margin = (int)(size * 0.75 + 25);
            _AisViewCube.SetTransformPersistence(new(Graphic3d_TransModeFlags.TriedronPers, Aspect_TypeOfTriedronPosition.RIGHT_UPPER, new(margin, margin)));
        }

        //--------------------------------------------------------------------------------------------------

        void __SetTexture(ViewUtils.ViewForwardDirection forwardDir)
        {
            string textureResourceName = forwardDir switch
            {
                ViewUtils.ViewForwardDirection.XNeg => @"Visual\ViewCubeSides_XNeg.png",
                ViewUtils.ViewForwardDirection.YPos => @"Visual\ViewCubeSides_YPos.png",
                ViewUtils.ViewForwardDirection.YNeg => @"Visual\ViewCubeSides_YNeg.png",
                _ => @"Visual\ViewCubeSides_XPos.png"
            };

            var bitmap = ResourceUtils.ReadBitmapFromResource(textureResourceName);
            if (bitmap == null)
            {
                Messages.Error($"Could not load view cube texture from resource.");
                return;
            }

            var pixmap = PixMapHelper.ConvertFromBitmap(bitmap);
            if (pixmap == null)
            {
                Messages.Error($"Could not load view cube texture into pixmap.");
                return;
            }

            _AisViewCube.SetTexture(pixmap);
        }
    }

    //--------------------------------------------------------------------------------------------------
        
    void _UpdateTrihedron(bool show=true)
    {
        if (show && _ShowTrihedron && !LockedToPlane)
        {
            V3dView?.TriedronDisplay(Aspect_TypeOfTriedronPosition.LEFT_LOWER, new Color(0.941f, 0.973f, 1.0f).ToQuantityColor(), 0.1, V3d_TypeOfVisualization.ZBUFFER);
        }
        else
        {
            V3dView?.TriedronErase();
        }
        WorkspaceController.Invalidate(true);
    }

    //--------------------------------------------------------------------------------------------------
        
    #endregion

    #region Rubberband Selection

    int[] _CalcRectangleSelectionPoints(bool bottomUp)
    {
        var screenSize = ScreenSize;
        int left = Math.Max(0, Math.Min((int) _StartedMousePosition.X, (int) _LastMousePosition.X));
        int right = Math.Min(screenSize.Width, Math.Max((int) _StartedMousePosition.X, (int) _LastMousePosition.X));
        int top = Math.Max(0, Math.Min((int) _StartedMousePosition.Y, (int) _LastMousePosition.Y));
        int bottom = Math.Min(screenSize.Height, Math.Max((int) _StartedMousePosition.Y, (int) _LastMousePosition.Y));

        if (bottomUp)
        {
            top = screenSize.Height - top;
            bottom = screenSize.Height - bottom;
        }

        return new[] {left, bottom, right, top};
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateRubberbandSelection()
    {
        if(!IsVisible)
            return;

        switch (_RubberbandMode)
        {
            case RubberbandSelectionMode.Rectangle:
                var points = _CalcRectangleSelectionPoints(true);
                _AisRubberBand.SetRectangle(points[0], points[1], points[2], points[3]);
                break;

            case RubberbandSelectionMode.Freehand:
                var screenSize = ScreenSize;
                int currentPointX = (int) _LastMousePosition.X.Clamp(0, screenSize.Width);
                int currentPointY = (int) _LastMousePosition.Y.Clamp(0, screenSize.Height);
                var (lastPointX, lastPointY) = _RubberbandPoints[_RubberbandPoints.Count - 2];
                var distX = currentPointX - lastPointX;
                var distY = currentPointY - lastPointY;
                if (distX * distX + distY * distY > RubberbandFreehandSelectionThresholdSquared)
                {
                    _RubberbandPoints.Add((currentPointX, currentPointY));
                }
                else
                {
                    _RubberbandPoints[^1] = (currentPointX, currentPointY);
                }
                AisHelper.SetRubberbandPoints(_AisRubberBand, _RubberbandPoints, screenSize.Height);
                break;
        }

        WorkspaceController.AisContext.Redisplay(_AisRubberBand, false);
    }

    //--------------------------------------------------------------------------------------------------

    public void StartRubberbandSelection(RubberbandSelectionMode mode, bool includeTouched, Point? position=null)
    {
        if (_AisRubberBand != null) 
            return;

        _StartedMousePosition = position ?? _LastMousePosition;
        _RubberbandIncludeTouched = includeTouched;

        var aisContext = WorkspaceController.AisContext;
        _AisRubberBand = new AIS_RubberBand(
            new Color(0.0f, 0.0f, 1.0f).ToQuantityColor(), 
            Aspect_TypeOfLine.DASH, 
            new Color(0.0f, 0.0f, 1.0f).ToQuantityColor(), 
            0.9, 2, true);
        _AisRubberBand.SetLocalTransformation(Trsf.Identity);

        _RubberbandMode = mode;
        _RubberbandPoints.Clear();
        if (_RubberbandMode != RubberbandSelectionMode.Rectangle)
        {
            var startPoint = ((int) _StartedMousePosition.X, (int) _StartedMousePosition.Y);
            _RubberbandPoints.Add(startPoint);
            _RubberbandPoints.Add(startPoint);
        }
        _UpdateRubberbandSelection();

        aisContext.Display(_AisRubberBand, false);
        _AisRubberBand.ViewAffinity().SetVisible(false);
        aisContext.SetViewAffinity(_AisRubberBand, V3dView, true);

        WorkspaceController.Invalidate(true);
    }
        
    //--------------------------------------------------------------------------------------------------

    void _StopRubberbandSelection()
    {
        if (_AisRubberBand != null)
        {
            WorkspaceController.AisContext.Remove(_AisRubberBand, false);
            _AisRubberBand = null;

            switch (_RubberbandMode)
            {
                case RubberbandSelectionMode.Rectangle:
                    WorkspaceController.SelectByRectangle(_CalcRectangleSelectionPoints(false), _RubberbandIncludeTouched, this);
                    break;
                case RubberbandSelectionMode.Freehand:
                    // Close polyline
                    _RubberbandPoints.Add(_RubberbandPoints[0]);
                    WorkspaceController.SelectByPolyline(_RubberbandPoints, _RubberbandIncludeTouched, this);
                    break;
            }

            _RubberbandPoints.Clear();
            WorkspaceController.Invalidate(true);
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Rendering

    /// <summary>
    /// Determines whether the viewport requires a redraw.
    /// It is intended to be used by the render loop to decide whether a redraw is required.
    /// </summary>
    /// <returns>
    /// <see langword="true"/> if viewport needs to be redrawn; otherwise <see langword="false"/>.
    /// </returns>
    internal bool NeedsRedraw()
    {
        if (!IsVisible)
            return false;

        return !_AisAnimationCamera.IsStopped();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Prepares the viewport for a draw pass.
    /// </summary>
    internal void PrepareDraw()
    {
        if(!IsVisible)
            return;

        if (!_AisAnimationCamera.IsStopped())
        {
            _AisAnimationCamera.UpdateTimer();
            _SyncViewportFromV3d();
        }

        // Call update for HLR to refresh hidden lines
        // this is not needed for other render modes
        if (Viewport.RenderMode == Viewport.RenderModes.HLR)
        {
            V3dView?.Update();
        }
    }

    //--------------------------------------------------------------------------------------------------

    public Bitmap RenderToBitmap(uint width, uint height)
    {
        if (!IsVisible
            || !V3dView.IfWindow()
            || width == 0 || height == 0)
            return null;

        try
        {
            _UpdateTrihedron(false);
            _UpdateViewCube(false);
            var pixmap = new Image_AlienPixMap();
            pixmap.InitZero(Image_Format.RGB, width, height);
            V3dView?.ToPixMap(pixmap, (int)width, (int)height);
            _UpdateTrihedron();
            _UpdateViewCube();

            return PixMapHelper.ConvertToBitmap(pixmap);
        }
        catch (Exception)
        {
            _UpdateTrihedron();
            _UpdateViewCube();
            return null;
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region View Properties

    void _ParameterChanged(ParameterSet set, string key)
    {
        _UpdateFromViewParameterSet();
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateFromViewParameterSet()
    {
        var parameterSet = InteractiveContext.Current.Parameters.Get<ViewportParameterSet>();
        _ShowTrihedron = parameterSet.ShowTrihedron;
        _ShowViewCube = parameterSet.ShowViewCube;
        _AisAnimationCamera.SetOwnDuration(parameterSet.CameraAnimationDuration);

        _UpdateViewCube(parameterSet.ViewCubeSize, parameterSet.CameraAnimationDuration, parameterSet.ForwardDirection);
        _UpdateTrihedron();
        _UpdateInternalLabel();
    }

    //--------------------------------------------------------------------------------------------------

    void _Viewport_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Viewport.RenderMode))
        {
            _UpdateRenderMode();
            return;
        }

        if (e.PropertyName == nameof(Viewport.Background))
        {
            UpdateBackground();
            return;
        }

        if (!_IsSyncingViewport && IsVisible)
        {
            switch (e.PropertyName)
            {
                case nameof(Viewport.EyePoint):
                    V3dView.SetEye(Viewport.EyePoint.X, Viewport.EyePoint.Y, Viewport.EyePoint.Z);
                    _UpdateInternalLabel();
                    break;
                case nameof(Viewport.TargetPoint):
                    V3dView.SetAt(Viewport.TargetPoint.X, Viewport.TargetPoint.Y, Viewport.TargetPoint.Z);
                    _UpdateInternalLabel();
                    break;
                case nameof(Viewport.Scale):
                    V3dView.SetScale(Viewport.Scale);
                    _SyncViewportSizeFromV3d();
                    break;
                case nameof(Viewport.Twist):
                    V3dView.SetTwist(Viewport.Twist.ToRad());
                    break;
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateInternalLabel()
    {
        var forward = InteractiveContext.Current.Parameters.Get<ViewportParameterSet>().ForwardDirection;
        Dir viewDir = Viewport.GetViewDirection();
        var predefinedView = ViewUtils.GuessPredefinedView(viewDir, forward, 0.1);
        _InternalLabel = predefinedView.HasValue ? predefinedView.Value.ToString() : "";
        RaisePropertyChanged(nameof(Label));
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateRenderMode()
    {
        if (!IsVisible)
            return;

        V3dView.SetComputedMode(Viewport.RenderMode == Viewport.RenderModes.HLR);

        var renderParams = V3dView.ChangeRenderingParams();
        if (Viewport.RenderMode == Viewport.RenderModes.Raytraced)
        {
            renderParams.Method = Graphic3d_RenderingMode.RAYTRACING;
        }
        else
        {
            renderParams.Method = Graphic3d_RenderingMode.RASTERIZATION;
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Applies the background of the viewport again.
    /// </summary>
    /// <param name="reloadImage">Reads the image of an image background again, e.g. after the file has changed.</param>
    internal void UpdateBackground(bool reloadImage = false)
    {
        BackgroundRenderer.SetBackground(Viewport.EffectiveBackground, reloadImage);
        if (!IsVisible)
            return;

        BackgroundRenderer.Apply(V3dView);
        WorkspaceController.Invalidate();
    }

    //--------------------------------------------------------------------------------------------------

    void _ViewportBackgroundDefaults_Changed()
    {
        if (Viewport.Background == null)
        {
            UpdateBackground();
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _SyncViewportFromV3d()
    {
        if (!IsVisible)
            return;

        _IsSyncingViewport = true;

        _ValidateViewGeometry();

        double xEye = 0, yEye = 0, zEye = 0;
        V3dView.Eye(ref xEye, ref yEye, ref zEye);
        double xAt = 0, yAt = 0, zAt = 0;
        V3dView.At(ref xAt, ref yAt, ref zAt);
        double scale = V3dView.Scale();
        double twist = V3dView.Twist().ToDeg();
        double width = 100, height = 100;
        V3dView.Size(ref width, ref height);

        Viewport.SetViewParameters(new(xEye, yEye, zEye), new Pnt(xAt, yAt, zAt), twist, scale, width, height);
        RaisePropertyChanged(nameof(ScreenSize));
        RaisePropertyChanged(nameof(PixelSize));

        _IsSyncingViewport = false;
        _UpdateInternalLabel();
    }

    //--------------------------------------------------------------------------------------------------

    void _SyncV3dFromViewport()
    {
        if (!IsVisible)
            return;

        V3dView.SetEye(Viewport.EyePoint.X, Viewport.EyePoint.Y, Viewport.EyePoint.Z);
        V3dView.SetAt(Viewport.TargetPoint.X, Viewport.TargetPoint.Y, Viewport.TargetPoint.Z);
        V3dView.SetScale(Viewport.Scale);
        V3dView.SetTwist(Viewport.Twist.ToRad());
        _SyncViewportSizeFromV3d();
    }

    //--------------------------------------------------------------------------------------------------

    void _SyncViewportSizeFromV3d()
    {
        double width = 100, height = 100;
        V3dView.Size(ref width, ref height);
        Viewport.Size = (width, height);
        RaisePropertyChanged(nameof(ScreenSize));
        RaisePropertyChanged(nameof(PixelSize));
    }

    //--------------------------------------------------------------------------------------------------

    void _ValidateViewGeometry()
    {
        if (!IsVisible)
            return;

        // If distance is 0, the parameters cannot be restored
        if (V3dView.Camera().Distance() == 0.0)
            V3dView.Camera().SetDistance(0.00001);
    }

    //--------------------------------------------------------------------------------------------------

    public void Resize()
    {
        if (!IsVisible)
            return;

        V3dView.MustBeResized();
        _SyncViewportSizeFromV3d();
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Screen Space Conversions

    public bool ScreenToPoint(int screenX, int screenY, out Pnt resultPnt)
    {
        if (IsVisible)
        {
            try
            {
                var viewPlane = Viewport.GetViewPlane();
                double x = 0, y = 0, z = 0;
                V3dView.Convert(screenX, screenY, ref x, ref y, ref z);
                Pnt convertedPoint = new Pnt(x, y, z);
                Pnt2d convertedPointOnPlane = ProjLib.Project(viewPlane, convertedPoint);

                resultPnt = ElSLib.Value(convertedPointOnPlane.X, convertedPointOnPlane.Y, viewPlane);
                return true;
            }
            catch (Exception)
            {
                Debug.Assert(false);
            }
        }

        resultPnt = Pnt.Origin;
        return false;
    }

    //--------------------------------------------------------------------------------------------------

    public bool ScreenToPoint(Pln plane, int screenX, int screenY, out Pnt resultPnt)
    {
        if (IsVisible)
        {
            try
            {
                _ValidateViewGeometry();

                if (V3dView.IfWindow())
                {
                    double xv = 0, yv = 0, zv = 0;
                    double vx = 0, vy = 0, vz = 0;

                    V3dView.Convert(screenX, screenY, ref xv, ref yv, ref zv);
                    V3dView.Proj(ref vx, ref vy, ref vz);

                    gp_Lin line = new gp_Lin(new Pnt(xv, yv, zv), new Dir(vx, vy, vz));
                    IntAna_IntConicQuad intersection = new IntAna_IntConicQuad(line, plane, Precision.Angular(), 0, 0);

                    if (intersection.IsDone()
                        && !intersection.IsParallel()
                        && intersection.NbPoints() > 0)
                    {
                        resultPnt = intersection.Point(1);
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                Debug.Assert(false, e.Message);
            }
        }

        resultPnt = new Pnt();
        return false;
    }

    //--------------------------------------------------------------------------------------------------

    public bool PointToScreen(Pnt pnt, out int screenX, out int screenY)
    {
        if (IsVisible)
        {
            try
            {
                int x = 0, y = 0;
                V3dView.Convert(pnt.X, pnt.Y, pnt.Z, ref x, ref y);
                screenX = x;
                screenY = y;
                return true;
            }
            catch (Exception)
            {
                Debug.Assert(false);
            }
        }

        screenX = 0;
        screenY = 0;
        return false;
    }

    //--------------------------------------------------------------------------------------------------

    public Ax1 ScreenToViewAxis(int screenX, int screenY)
    {
        if (!IsVisible)
            return Ax1.OX;

        double px = 0, py = 0, pz = 0;
        V3dView.Convert(screenX, screenY, ref px, ref py, ref pz);
        return new Ax1(new Pnt(px, py, pz), Viewport.GetViewDirection());
    }

    //--------------------------------------------------------------------------------------------------

    public bool ScreenToPointOnCurve(int screenX, int screenY, Geom_Curve curve, out Pnt resultPnt)
    {
        if (IsVisible)
        {
            double px = 0, py = 0, pz = 0;
            V3dView.Convert(screenX, screenY, ref px, ref py, ref pz);
            var ray = new Geom_Line(new Pnt(px, py, pz), Viewport.GetViewDirection());
            var extrema = new GeomAPI_ExtremaCurveCurve(curve, ray);
            if (extrema.NbExtrema() >= 1)
            {
                Pnt p1 = new Pnt();
                Pnt p2 = new Pnt();
                if (extrema.TotalNearestPoints(ref p1, ref p2))
                {
                    resultPnt = p1;
                    return true;
                }
            }
        }
        resultPnt = Pnt.Origin;
        return false;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

}