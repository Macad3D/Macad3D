using System;
using System.Collections.Generic;
using System.ComponentModel;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Core.Measurements;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// The measurements of one <see cref="Measurements.MeasurementSet"/>, projected into a drawing as ordinary
/// dimensions (ADR 0008). The element keeps a link to its set and projects it again when it is drawn after
/// a change: of the element, of the set and its measurements, or of a body they refer to. The dimensions
/// are derived and not serialized. The element is the group of its set, named after it, so each set gets
/// its own layer in DXF.
/// </summary>
public sealed class MeasurementSetDrawing : DrawingElement
{
    #region Properties

    /// <summary>
    /// The projected set, or null if it cannot be found.
    /// </summary>
    public MeasurementSet MeasurementSet
    {
        get
        {
            if (_MeasurementSet == null && _MeasurementSetGuid != Guid.Empty)
            {
                // Read from a file: the set is found in the document
                _SetMeasurementSet(CoreContext.Current?.Document?.FindInstance(_MeasurementSetGuid) as MeasurementSet);
            }
            return _MeasurementSet;
        }
        set
        {
            if (_MeasurementSet != value)
            {
                SaveUndo();
                _SetMeasurementSet(value);
                _MeasurementSetGuid = value?.Guid ?? Guid.Empty;
                _Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    // The set is written as a reference, never as a whole
    [SerializeMember]
    Guid MeasurementSetGuid
    {
        get { return _MeasurementSet?.Guid ?? _MeasurementSetGuid; }
        set
        {
            _MeasurementSetGuid = value;
            _SetMeasurementSet(null);
            _Invalidate();
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The projection of the drawing, the same one the <see cref="HlrDrawing"/> uses. The dimensions are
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
    /// The dimensions of the measurements, projected again if anything changed since. Measurements that
    /// cannot be shown give none.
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

    MeasurementSet _MeasurementSet;
    Guid _MeasurementSetGuid;
    Ax3 _Projection;
    List<DrawingElement> _Elements; // null if they are to be projected again
    _SetWatcher _Watcher;

    #endregion

    #region Creation

    /// <summary>
    /// Creates the element of a set.
    /// </summary>
    /// <param name="measurementSet">The set to project.</param>
    /// <param name="projection">The projection of the drawing, see <see cref="Projection"/>.</param>
    /// <exception cref="ArgumentNullException"><paramref name="measurementSet"/> is <c>null</c>.</exception>
    public static MeasurementSetDrawing Create(MeasurementSet measurementSet, Ax3 projection)
    {
        if (measurementSet == null)
            throw new ArgumentNullException(nameof(measurementSet));

        var element = new MeasurementSetDrawing()
        {
            _Projection = projection,
            _MeasurementSetGuid = measurementSet.Guid
        };
        element._SetMeasurementSet(measurementSet);
        return element;
    }

    //--------------------------------------------------------------------------------------------------

    void _SetMeasurementSet(MeasurementSet measurementSet)
    {
        _Watcher?.Detach();
        _Watcher = null;
        _MeasurementSet = measurementSet;
        if (measurementSet != null)
        {
            _Watcher = new _SetWatcher(this, measurementSet);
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
        var measurementSet = MeasurementSet;
        if (measurementSet == null)
            return;

        foreach (var measurement in measurementSet.Measurements)
        {
            foreach (var element in MeasurementDimensionMapper.Map(measurement, _Projection, Drawing?.DimensionTextFormat))
            {
                element.Drawing = Drawing;
                _Elements.Add(element);
            }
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
        var name = MeasurementSet?.Name;
        renderer.BeginGroup(name.IsNullOrWhiteSpace() ? "Measurements" : name);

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
    /// Invalidates the element when its set or a measurement changes, or a body they refer to. It holds
    /// the element weakly, so a drawing that is no longer used is not kept alive by the set.
    /// </summary>
    sealed class _SetWatcher
    {
        readonly WeakReference<MeasurementSetDrawing> _Owner;
        readonly MeasurementSet _MeasurementSet;

        //--------------------------------------------------------------------------------------------------

        public _SetWatcher(MeasurementSetDrawing owner, MeasurementSet measurementSet)
        {
            _Owner = new WeakReference<MeasurementSetDrawing>(owner);
            _MeasurementSet = measurementSet;
            _MeasurementSet.PropertyChanged += _MeasurementSet_PropertyChanged;
            _MeasurementSet.MeasurementsInvalidated += _MeasurementSet_MeasurementsInvalidated;
        }

        //--------------------------------------------------------------------------------------------------

        public void Detach()
        {
            _MeasurementSet.PropertyChanged -= _MeasurementSet_PropertyChanged;
            _MeasurementSet.MeasurementsInvalidated -= _MeasurementSet_MeasurementsInvalidated;
        }

        //--------------------------------------------------------------------------------------------------

        void _MeasurementSet_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            // Measurement changes are raised as a change of the measurements
            _InvalidateOwner();
        }

        //--------------------------------------------------------------------------------------------------

        void _MeasurementSet_MeasurementsInvalidated(MeasurementSet measurementSet)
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
