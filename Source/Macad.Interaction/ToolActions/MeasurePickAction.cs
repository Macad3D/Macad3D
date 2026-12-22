using System;
using System.Linq;
using Macad.Common;
using Macad.Core;
using Macad.Core.Geom;
using Macad.Core.Measurements;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction.Visual;
using Macad.Occt;

namespace Macad.Interaction;

/// <summary>
/// What a measure tool asks for in one step.
/// </summary>
public enum MeasureInput
{
    /// <summary>A point: a vertex, a point on an edge or a face, or a snap point.</summary>
    Point,
    /// <summary>Any edge.</summary>
    Edge,
    /// <summary>A circular edge: a full circle or an arc.</summary>
    Circle,
    /// <summary>A straight or circular edge, for Auto.</summary>
    LineOrCircle,
    /// <summary>A straight edge.</summary>
    Line,
    /// <summary>A planar face.</summary>
    Plane,
    /// <summary>A straight edge or a planar face.</summary>
    LineOrPlane,
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// A picked input of a measure tool.
/// </summary>
/// <param name="Reference">The picked element: a <see cref="MeasurePoint"/> for <see cref="MeasureInput.Point"/>,
/// otherwise a reference to the edge, with the picked spot as <see cref="MeasureReference.EdgeParameter"/>,
/// or to the face.</param>
/// <param name="Position">Where it was picked, in world coordinates.</param>
public sealed record MeasurePick(MeasureReference Reference, Pnt Position);

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Picks one input of a measure tool under the mouse: hovering reports the candidate, a click picks it.
/// Points use the snapping of the workspace and refer to the vertex, edge or face they are on;
/// a snap point that lies on none of them, like the centre of a circle or a grid point, becomes a free point,
/// and so does a point on the working plane where there is no geometry.
/// Measurements are not pickable meanwhile, so they do not cover the geometry.
/// </summary>
public sealed class MeasurePickAction : ToolAction
{
    #region Events

    public delegate void EventHandler(MeasurePickAction sender, MeasurePick pick, MouseEventData mouseEventData);

    /// <summary>Raised on every mouse move with the candidate under the mouse, or null if there is none.</summary>
    public event EventHandler Preview;

    /// <summary>Raised on a click on a candidate. Clicks beside any candidate are ignored.</summary>
    public event EventHandler Finished;

    #endregion

    #region Members

    /// <summary>What is picked.</summary>
    public MeasureInput Input { get; }

    /// <summary>
    /// Decides whether a candidate can be picked, e.g. to refuse a point picked before. A refused candidate
    /// is neither previewed nor picked. Null accepts every candidate.
    /// </summary>
    public Func<MeasurePick, bool> Accept { get; init; }

    const double _OnShapeTolerance = 1e-5;

    Snap3D _SnapHandler;
    Marker _Marker;
    MeasurePick _Candidate;

    #endregion

    //--------------------------------------------------------------------------------------------------

    public MeasurePickAction(MeasureInput input)
    {
        Input = input;
    }

    //--------------------------------------------------------------------------------------------------

    protected override bool OnStart()
    {
        var selectionContext = OpenSelectionContext(SelectionContext.Options.IncludeAll);
        selectionContext.SetSubshapeSelection(Input switch
        {
            MeasureInput.Point => SubshapeTypes.Vertex | SubshapeTypes.Edge | SubshapeTypes.Face,
            MeasureInput.Plane => SubshapeTypes.Face,
            MeasureInput.LineOrPlane => SubshapeTypes.Edge | SubshapeTypes.Face,
            _ => SubshapeTypes.Edge
        });
        ISelectionFilter filter = Input switch
        {
            MeasureInput.Circle => new EdgeSelectionFilter(EdgeSelectionFilter.EdgeType.Circle),
            MeasureInput.Line => new EdgeSelectionFilter(EdgeSelectionFilter.EdgeType.Line),
            MeasureInput.LineOrCircle => new OrSelectionFilter(new EdgeSelectionFilter(EdgeSelectionFilter.EdgeType.Line),
                                                               new EdgeSelectionFilter(EdgeSelectionFilter.EdgeType.Circle)),
            MeasureInput.Plane => new FaceSelectionFilter(FaceSelectionFilter.FaceType.Plane),
            MeasureInput.LineOrPlane => new OrSelectionFilter(new EdgeSelectionFilter(EdgeSelectionFilter.EdgeType.Line),
                                                              new FaceSelectionFilter(FaceSelectionFilter.FaceType.Plane)),
            _ => null
        };
        if (filter != null)
        {
            selectionContext.SetSelectionFilter(filter);
        }
        foreach (var visual in WorkspaceController.VisualObjects.GetAll().OfType<VisualMeasurementSet>())
        {
            selectionContext.Exclude(visual);
        }

        if (Input == MeasureInput.Point)
        {
            _SnapHandler = SetSnapHandler(new Snap3D());
        }
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    protected override void Cleanup()
    {
        // The status bar shows the last snap, which is gone with the action
        _SnapHandler?.Reset();
        Preview = null;
        Finished = null;
        base.Cleanup();
    }

    //--------------------------------------------------------------------------------------------------

    public override bool OnMouseMove(MouseEventData data)
    {
        if (IsFinished)
            return false;

        _Candidate = _FindCandidate(data);
        _UpdateMarker();
        Preview?.Invoke(this, _Candidate, data);
        return base.OnMouseMove(data);
    }

    //--------------------------------------------------------------------------------------------------

    public override bool OnMouseDown(MouseEventData data)
    {
        return true; // No rubberband selection
    }

    //--------------------------------------------------------------------------------------------------

    public override bool OnMouseUp(MouseEventData data)
    {
        if (IsFinished)
            return true;

        _Candidate = _FindCandidate(data);
        if (_Candidate != null)
        {
            IsFinished = true;
            Finished?.Invoke(this, _Candidate, data);
        }
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateMarker()
    {
        if (Input != MeasureInput.Point)
            return;

        if (_Candidate == null)
        {
            Remove(_Marker);
            _Marker = null;
            return;
        }

        if (_Marker == null)
        {
            _Marker = new Marker(WorkspaceController, Marker.Styles.Bitmap | Marker.Styles.Topmost, Marker.BallImage);
            Add(_Marker);
        }
        _Marker.Set(_Candidate.Position);
    }

    #region Candidates

    MeasurePick _FindCandidate(MouseEventData data)
    {
        try
        {
            var candidate = Input switch
            {
                MeasureInput.Point => _FindPoint(data),
                MeasureInput.Plane => _FindFace(data),
                MeasureInput.LineOrPlane => _FindEdge(data) ?? _FindFace(data),
                _ => _FindEdge(data)
            };
            return candidate != null && (Accept?.Invoke(candidate) ?? true) ? candidate : null;
        }
        catch (Exception e)
        {
            Messages.Exception("Picking an element to measure failed.", e);
            return null;
        }
    }

    //--------------------------------------------------------------------------------------------------

    MeasurePick _FindPoint(MouseEventData data)
    {
        var snapInfo = _SnapHandler?.Snap(data) ?? SnapInfo3D.Empty;
        bool snapped = snapInfo.Mode is not (SnapModes.None or SnapModes.Grid);

        if (data.DetectedEntity is Body body && data.DetectedBrepShape is { } subshape)
        {
            var reference = _GetSubshapeReference(body, subshape);
            if (reference != null)
            {
                switch (subshape.ShapeType())
                {
                    case TopAbs_ShapeEnum.VERTEX:
                        var vertexPosition = BRep_Tool.Pnt(subshape.ToVertex());
                        return new MeasurePick(MeasurePoint.CreateAtVertex(body, reference), vertexPosition);

                    case TopAbs_ShapeEnum.EDGE:
                        var edge = subshape.ToEdge();
                        var edgePosition = snapped ? snapInfo.Point : _PointOnEdge(edge, data.PickAxis);
                        if (_IsOnShape(edgePosition, edge))
                            return new MeasurePick(MeasurePoint.CreateOnEdge(body, reference, edgePosition), edgePosition);
                        break;

                    case TopAbs_ShapeEnum.FACE:
                        if (!snapped && _PointOnFace(subshape.ToFace(), data.PickAxis) is { } facePosition)
                            return new MeasurePick(MeasurePoint.CreateOnFace(body, reference, facePosition), facePosition);
                        break;
                }
            }
        }

        // A snap point beside the geometry, like the centre of a circle or a grid point
        if (snapInfo.Mode != SnapModes.None)
            return new MeasurePick(MeasurePoint.CreateFree(snapInfo.Point), snapInfo.Point);

        // Otherwise a free point on the working plane
        var viewportController = data.ViewportController;
        if (viewportController != null
            && viewportController.ScreenToPoint(WorkspaceController.Workspace.WorkingPlane, (int)data.ScreenPoint.X, (int)data.ScreenPoint.Y, out var onPlane))
            return new MeasurePick(MeasurePoint.CreateFree(onPlane), onPlane);
        return null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The pick of an element that is already known, e.g. the one under the cursor when a context menu
    /// opened: a vertex for <see cref="MeasureInput.Point"/>, otherwise an edge or a face of the input's kind.
    /// Points are not snapped.
    /// </summary>
    /// <param name="input">What is picked.</param>
    /// <param name="body">The body the element belongs to.</param>
    /// <param name="subshape">The vertex, edge or face, in world coordinates.</param>
    /// <param name="pickAxis">The ray through the cursor, for the spot on an edge or a face.</param>
    /// <returns>The pick, or null if the element does not fit the input.</returns>
    public static MeasurePick CreatePick(MeasureInput input, Body body, TopoDS_Shape subshape, Ax1 pickAxis)
    {
        if (body == null || subshape == null)
            return null;

        switch (input)
        {
            case MeasureInput.Point:
                if (subshape.ShapeType() != TopAbs_ShapeEnum.VERTEX || _GetSubshapeReference(body, subshape) is not { } reference)
                    return null;
                return new MeasurePick(MeasurePoint.CreateAtVertex(body, reference), BRep_Tool.Pnt(subshape.ToVertex()));

            case MeasureInput.Plane:
                return _FindFace(body, subshape, pickAxis);

            case MeasureInput.LineOrPlane:
                return _FindEdge(input, body, subshape, pickAxis) ?? _FindFace(body, subshape, pickAxis);

            default:
                return _FindEdge(input, body, subshape, pickAxis);
        }
    }

    //--------------------------------------------------------------------------------------------------

    MeasurePick _FindEdge(MouseEventData data)
    {
        return _FindEdge(Input, data.DetectedEntity as Body, data.DetectedBrepShape, data.PickAxis);
    }

    //--------------------------------------------------------------------------------------------------

    static MeasurePick _FindEdge(MeasureInput input, Body body, TopoDS_Shape subshape, Ax1 pickAxis)
    {
        if (body == null
            || subshape == null
            || subshape.ShapeType() != TopAbs_ShapeEnum.EDGE)
            return null;

        var edge = subshape.ToEdge();
        var adaptor = new BRepAdaptor_Curve(edge);
        var curveType = adaptor.GetCurveType();
        bool accepted = input switch
        {
            MeasureInput.Circle => curveType == GeomAbs_CurveType.Circle,
            MeasureInput.LineOrCircle => curveType is GeomAbs_CurveType.Line or GeomAbs_CurveType.Circle,
            MeasureInput.Line or MeasureInput.LineOrPlane => curveType == GeomAbs_CurveType.Line,
            _ => true
        };
        if (!accepted)
            return null;

        var reference = _GetSubshapeReference(body, subshape);
        if (reference == null)
            return null;

        double first = adaptor.FirstParameter();
        double last = adaptor.LastParameter();
        double parameter = EdgeAlgo.FindEdgeParameter(edge, pickAxis);
        double normalized = Math.Abs(last - first) > double.Epsilon ? Math.Clamp((parameter - first) / (last - first), 0.0, 1.0) : 0.0;
        return new MeasurePick(new MeasureReference(body, reference, null, normalized), adaptor.Value(parameter));
    }

    //--------------------------------------------------------------------------------------------------

    MeasurePick _FindFace(MouseEventData data)
    {
        return _FindFace(data.DetectedEntity as Body, data.DetectedBrepShape, data.PickAxis);
    }

    //--------------------------------------------------------------------------------------------------

    static MeasurePick _FindFace(Body body, TopoDS_Shape subshape, Ax1 pickAxis)
    {
        if (body == null
            || subshape == null
            || subshape.ShapeType() != TopAbs_ShapeEnum.FACE)
            return null;

        var face = subshape.ToFace();
        if (new BRepAdaptor_Surface(face).GetSurfaceType() != GeomAbs_SurfaceType.Plane)
            return null;

        var reference = _GetSubshapeReference(body, subshape);
        if (reference == null || _PointOnFace(face, pickAxis) is not { } position)
            return null;

        return new MeasurePick(new MeasureReference(body, reference), position);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The reference to a picked subshape of the shape the body shows.
    /// </summary>
    static SubshapeReference _GetSubshapeReference(Body body, TopoDS_Shape subshape)
    {
        var brep = body.Shape?.GetTransformedBRep();
        return brep == null ? null : body.Shape.GetSubshapeReference(brep, subshape);
    }

    //--------------------------------------------------------------------------------------------------

    static Pnt _PointOnEdge(TopoDS_Edge edge, Ax1 pickAxis)
    {
        return new BRepAdaptor_Curve(edge).Value(EdgeAlgo.FindEdgeParameter(edge, pickAxis));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Where the pick ray enters the face first, seen from the viewer.
    /// </summary>
    static Pnt? _PointOnFace(TopoDS_Face face, Ax1 pickAxis)
    {
        var intersector = new IntCurvesFace_Intersector(face, _OnShapeTolerance);
        intersector.Perform(new gp_Lin(pickAxis), double.MinValue, double.MaxValue);
        if (!intersector.IsDone() || intersector.NbPnt() == 0)
            return null;

        int nearest = 1;
        for (int i = 2; i <= intersector.NbPnt(); i++)
        {
            if (intersector.WParameter(i) < intersector.WParameter(nearest))
                nearest = i;
        }
        return intersector.Pnt(nearest);
    }

    //--------------------------------------------------------------------------------------------------

    static bool _IsOnShape(Pnt point, TopoDS_Shape shape)
    {
        var vertex = new BRepBuilderAPI_MakeVertex(point).Vertex();
        var distance = new BRepExtrema_DistShapeShape(vertex, shape);
        return distance.IsDone() && distance.Value() < _OnShapeTolerance * 100;
    }

    #endregion
}
