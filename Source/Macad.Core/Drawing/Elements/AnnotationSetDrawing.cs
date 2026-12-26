using System;
using System.Collections.Generic;
using System.ComponentModel;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Core.Annotations;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// The annotations of one <see cref="Annotations.AnnotationSet"/>, projected into a drawing (ADR 0008):
/// measurements as ordinary dimensions, the other kinds as elements of a fixed size on paper. The element
/// keeps a link to its set and projects it again when it is drawn after a change: of the element, of the set
/// and its annotations, or of a body they refer to. The projected elements are derived and not serialized.
/// The element is the group of its set, named after it, so each set gets its own layer in DXF.
/// </summary>
public sealed class AnnotationSetDrawing : DrawingElement
{
    #region Properties

    /// <summary>
    /// The projected set, or null if it cannot be found.
    /// </summary>
    public AnnotationSet AnnotationSet
    {
        get
        {
            if (_AnnotationSet == null && _AnnotationSetGuid != Guid.Empty)
            {
                // Read from a file: the set is found in the document
                _SetAnnotationSet(CoreContext.Current?.Document?.FindInstance(_AnnotationSetGuid) as AnnotationSet);
            }
            return _AnnotationSet;
        }
        set
        {
            if (_AnnotationSet != value)
            {
                SaveUndo();
                _SetAnnotationSet(value);
                _AnnotationSetGuid = value?.Guid ?? Guid.Empty;
                _Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    // The set is written as a reference, never as a whole
    [SerializeMember]
    Guid AnnotationSetGuid
    {
        get { return _AnnotationSet?.Guid ?? _AnnotationSetGuid; }
        set
        {
            _AnnotationSetGuid = value;
            _SetAnnotationSet(null);
            _Invalidate();
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The projection of the drawing, the same one the <see cref="HlrDrawing"/> uses. The annotations are
    /// drawn in its local x and y.
    /// </summary>
    [SerializeMember]
    public Ax3 Projection
    {
        get { return _Projection; }
        set
        {
            if (_Projection != value)
            {
                SaveUndo();
                _Projection = value;
                _Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The projected annotations, projected again if anything changed since. The leaders of Symbols, Numbers
    /// and Notes come first, so none crosses a label. Everything else follows in the order of the set.
    /// Measurements that cannot be shown give no element.
    /// </summary>
    public IReadOnlyList<DrawingElement> Elements
    {
        get
        {
            _EnsureElements();
            return _Elements;
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    AnnotationSet _AnnotationSet;
    Guid _AnnotationSetGuid;
    Ax3 _Projection;
    List<DrawingElement> _Elements; // null if they are to be projected again
    _SetWatcher _Watcher;

    #endregion

    #region Creation

    /// <summary>
    /// Creates the element of a set.
    /// </summary>
    /// <param name="annotationSet">The set to project.</param>
    /// <param name="projection">The projection of the drawing, see <see cref="Projection"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="annotationSet"/> is <c>null</c>.</exception>
    public static AnnotationSetDrawing Create(AnnotationSet annotationSet, Ax3 projection)
    {
        if (annotationSet == null)
            throw new ArgumentNullException(nameof(annotationSet));

        var element = new AnnotationSetDrawing()
        {
            _Projection = projection,
            _AnnotationSetGuid = annotationSet.Guid
        };
        element._SetAnnotationSet(annotationSet);
        return element;
    }

    //--------------------------------------------------------------------------------------------------

    void _SetAnnotationSet(AnnotationSet annotationSet)
    {
        _Watcher?.Detach();
        _Watcher = null;
        _AnnotationSet = annotationSet;
        if (annotationSet != null)
        {
            _Watcher = new _SetWatcher(this, annotationSet);
        }
    }

    #endregion

    #region Projection

    void _Invalidate()
    {
        _Elements = null;
        Extents = null;
    }

    //--------------------------------------------------------------------------------------------------

    protected internal override void OnDrawingSettingsChanged()
    {
        // The dimensions take the drawing's text format when they are created
        _Invalidate();
    }

    //--------------------------------------------------------------------------------------------------

    void _EnsureElements()
    {
        if (_Elements != null)
            return;

        _Elements = new List<DrawingElement>();
        var annotationSet = AnnotationSet;
        if (annotationSet == null)
            return;

        var leaders = new List<DrawingElement>();
        foreach (var annotation in annotationSet.Annotations)
        {
            switch (annotation)
            {
                case Measurement measurement:
                    _Elements.AddRange(MeasurementDimensionMapper.Map(measurement, _Projection, Drawing?.DimensionTextFormat));
                    break;

                case PointAnnotation pointAnnotation:
                    var (element, leader) = PointAnnotationMapper.Map(pointAnnotation, _Projection);
                    if (element != null)
                    {
                        _Elements.Add(element);
                    }
                    if (leader != null)
                    {
                        leaders.Add(leader);
                    }
                    break;
            }
        }
        _Elements.InsertRange(0, leaders);

        foreach (var element in _Elements)
        {
            element.Drawing = Drawing;
        }
    }

    //--------------------------------------------------------------------------------------------------

    protected override void CalculateExtents()
    {
        var box = new Bnd_Box2d();
        foreach (var element in Elements)
        {
            box.Add(element.Extents);
        }
        Extents = box;
    }

    //--------------------------------------------------------------------------------------------------

    public override bool Render(IDrawingRenderer renderer)
    {
        var elements = Elements;
        if (renderer.RenderElement(this))
            return true;

        // Set the style first, the group takes it, e.g. as the line weight of its DXF layer
        renderer.SetStyle(new StrokeStyle(Color.Black, 0.1f, LineStyle.Solid), null, null);
        var name = AnnotationSet?.Name;
        renderer.BeginGroup(name.IsNullOrWhiteSpace() ? "Annotations" : name);

        bool result = true;
        foreach (var element in elements)
        {
            result &= element.Render(renderer);
        }

        renderer.EndGroup();
        return result;
    }

    #endregion

    #region Following the set

    /// <summary>
    /// Invalidates the element when its set or an annotation changes, or a body they refer to. It holds
    /// the element weakly, so a drawing that is no longer used is not kept alive by the set.
    /// </summary>
    sealed class _SetWatcher
    {
        readonly WeakReference<AnnotationSetDrawing> _Owner;
        readonly AnnotationSet _AnnotationSet;

        //--------------------------------------------------------------------------------------------------

        public _SetWatcher(AnnotationSetDrawing owner, AnnotationSet annotationSet)
        {
            _Owner = new WeakReference<AnnotationSetDrawing>(owner);
            _AnnotationSet = annotationSet;
            _AnnotationSet.PropertyChanged += _AnnotationSet_PropertyChanged;
            _AnnotationSet.AnnotationsInvalidated += _AnnotationSet_AnnotationsInvalidated;
        }

        //--------------------------------------------------------------------------------------------------

        public void Detach()
        {
            _AnnotationSet.PropertyChanged -= _AnnotationSet_PropertyChanged;
            _AnnotationSet.AnnotationsInvalidated -= _AnnotationSet_AnnotationsInvalidated;
        }

        //--------------------------------------------------------------------------------------------------

        void _AnnotationSet_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            // Annotation changes are raised as a change of the list
            _InvalidateOwner();
        }

        //--------------------------------------------------------------------------------------------------

        void _AnnotationSet_AnnotationsInvalidated(AnnotationSet annotationSet)
        {
            _InvalidateOwner();
        }

        //--------------------------------------------------------------------------------------------------

        void _InvalidateOwner()
        {
            if (_Owner.TryGetTarget(out var owner))
            {
                owner._Invalidate();
            }
            else
            {
                Detach();
            }
        }
    }

    #endregion
}
