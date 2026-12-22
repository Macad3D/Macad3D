using Macad.Common;
using Macad.Core;
using Macad.Core.Measurements;
using Macad.Core.Topology;
using Macad.Interaction.Dialogs;
using Macad.Interaction.Panels;
using Macad.Presentation;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using static Macad.Interaction.Editors.Toolkits.SliceContourPropertyPanel;

namespace Macad.Interaction.Editors.Measurements;

/// <summary>
/// One reference of a measurement in its property panel: what it refers to, the shape of the body's
/// shape stack it is resolved in, and Reselect.
/// </summary>
public sealed class MeasureReferenceViewModel : BaseObject
{
    /// <summary>
    /// The reference slot.
    /// </summary>
    public MeasureReferenceSlot Slot { get; }


    /// <summary>
    /// The name of the reference, like "Start Point".
    /// </summary>
    public string Name
    {
        get { return Slot.Name; }
    }


    /// <summary>
    /// The referenced body, or null for a free point.
    /// </summary>
    public Body Body
    {
        get { return Slot.Reference?.Body; }
    }


    /// <summary>
    /// Whether the reference refers to a body, so a shape of its shape stack can be pinned.
    /// </summary>
    public bool HasBody
    {
        get { return Body != null; }
    }


    /// <summary>
    /// The body the reference refers to, like "Box_1"; "Free point" for a point in space. The kind of
    /// element is told by <see cref="Name"/>.
    /// </summary>
    public string Description
    {
        get
        {
            var reference = Slot.Reference;
            if (reference == null || reference is MeasurePoint { Kind: MeasurePointKind.Free })
                return "Free point";

            return reference.Body?.Name ?? "Deleted body";
        }
    }


    /// <summary>
    /// The guid of the pinned shape, or <see cref="Guid.Empty"/> for the body's current shape. Setting it
    /// replaces the reference, as one undo step.
    /// </summary>
    public Guid ShapeGuid
    {
        get { return Slot.Reference?.ShapeId ?? Guid.Empty; }
        set
        {
            var reference = Slot.Reference;
            if (reference == null || reference.ShapeId == value)
                return;

            Slot.Measurement.ReplaceReference(Slot.Index, reference.WithPinnedShape(value));
            InteractiveContext.Current.UndoHandler.Commit();
            RaisePropertyChanged();
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the view model of a reference slot.
    /// </summary>
    /// <param name="slot">The reference slot.</param>
    public MeasureReferenceViewModel(MeasureReferenceSlot slot)
    {
        Slot = slot;
    }
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// The property panel of a measurement, below the list of its set: the measured value, the value
/// override, the toggle of its type, the secondary values and the references.
/// </summary>
public partial class MeasurementPropertyPanel : PropertyPanel
{
    #region Properties

    /// <summary>
    /// The item of the measurement shown.
    /// </summary>
    public MeasurementItem Item
    {
        get { return _Item; }
        private set
        {
            if (_Item == value)
                return;

            if (_Item != null)
            {
                _Item.PropertyChanged -= _Item_PropertyChanged;
            }
            _Item = value;
            if (_Item != null)
            {
                _Item.PropertyChanged += _Item_PropertyChanged;
            }
            _UpdateReferences();
            RaisePropertyChanged();
        }
    }

    MeasurementItem _Item;


    /// <summary>
    /// Whether a value is shown instead of the measured one. Switching it on starts with the measured value.
    /// </summary>
    public bool HasOverride
    {
        get { return Item?.Measurement.ValueOverride != null; }
        set
        {
            var measurement = Item?.Measurement;
            if (measurement == null || HasOverride == value)
                return;

            measurement.ValueOverride = value ? measurement.Evaluate().Value : null;
            InteractiveContext.Current.UndoHandler.Commit();
        }
    }


    /// <summary>
    /// The value shown instead of the measured one, at model size.
    /// </summary>
    public double OverrideValue
    {
        get { return Item?.Measurement.ValueOverride ?? Item?.Measurement.Evaluate().Value ?? 0.0; }
        set
        {
            var measurement = Item?.Measurement;
            if (measurement == null || measurement.ValueOverride == value)
                return;

            measurement.ValueOverride = value;
            InteractiveContext.Current.UndoHandler.Commit();
        }
    }


    /// <summary>
    /// The quantity of the value, for the value box.
    /// </summary>
    public QuantityKind Quantity
    {
        get { return Item?.Measurement.Quantity ?? QuantityKind.ScalableLength; }
    }


    /// <summary>
    /// Whether the measurement has secondary values, like dX, dY and dZ of a distance.
    /// </summary>
    public bool HasSecondaryValues
    {
        get { return Item?.Measurement is PointDistanceMeasurement; }
    }


    /// <summary>
    /// Whether the secondary values are shown.
    /// </summary>
    public bool ShowSecondaryValues
    {
        get { return Item?.Measurement.ShowSecondaryValues ?? false; }
        set
        {
            var measurement = Item?.Measurement;
            if (measurement == null || measurement.ShowSecondaryValues == value)
                return;

            measurement.ShowSecondaryValues = value;
            InteractiveContext.Current.UndoHandler.Commit();
        }
    }


    /// <summary>
    /// Whether the measurement is a radius, which can be shown as a diameter.
    /// </summary>
    public bool IsRadius
    {
        get { return Item?.Measurement is RadiusMeasurement; }
    }


    /// <summary>
    /// Whether a radius is shown as a diameter.
    /// </summary>
    public bool IsDiameter
    {
        get { return (Item?.Measurement as RadiusMeasurement)?.Mode == RadiusMode.Diameter; }
        set
        {
            if (Item?.Measurement is not RadiusMeasurement radius || IsDiameter == value)
                return;

            radius.Mode = value ? RadiusMode.Diameter : RadiusMode.Radius;
            InteractiveContext.Current.UndoHandler.Commit();
        }
    }


    /// <summary>
    /// Whether the measurement is an angle from three points, which can be the reflex angle.
    /// </summary>
    public bool IsPointAngle
    {
        get { return Item?.Measurement is PointAngleMeasurement; }
    }


    /// <summary>
    /// Whether an angle from three points is the reflex angle.
    /// </summary>
    public bool IsMajorArc
    {
        get { return (Item?.Measurement as PointAngleMeasurement)?.Reflex ?? false; }
        set
        {
            if (Item?.Measurement is not PointAngleMeasurement angle || angle.Reflex == value)
                return;

            angle.Reflex = value;
            InteractiveContext.Current.UndoHandler.Commit();
        }
    }


    /// <summary>
    /// Whether the legs of an angle from three points are drawn.
    /// </summary>
    public bool ShowLegs
    {
        get { return (Item?.Measurement as PointAngleMeasurement)?.ShowLegs ?? false; }
        set
        {
            if (Item?.Measurement is not PointAngleMeasurement angle || angle.ShowLegs == value)
                return;

            angle.ShowLegs = value;
            InteractiveContext.Current.UndoHandler.Commit();
        }
    }


    /// <summary>
    /// The references of the measurement.
    /// </summary>
    public IReadOnlyList<MeasureReferenceViewModel> References
    {
        get { return field; }
        private set
        {
            field = value;
            RaisePropertyChanged();
        }
    } = [];

    #endregion

    #region Initialization

    /// <inheritdoc/>
    public override void Initialize(BaseObject instance)
    {
        Item = instance as MeasurementItem;
        Debug.Assert(Item != null);

        _CreateCommands();

        if (Application.Current != null)
            InitializeComponent();
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override void Cleanup()
    {
        Item = null;
    }

    #endregion

    #region Commands

    public ICommand SetRadiusAsDiameterCommand { get; private set; }

    void ExecuteSetRadiusModeCommand(bool isDiameter)
    {
        IsDiameter = isDiameter;
        RaisePropertyChanged(nameof(IsDiameter));
    }

    //--------------------------------------------------------------------------------------------------

    public ICommand SetMajorArcCommand { get; private set; }

    void ExecuteSetMajorArcCommand(bool isMajorArc)
    {
        IsMajorArc = isMajorArc;
        RaisePropertyChanged(nameof(IsMajorArc));
    }

    //--------------------------------------------------------------------------------------------------

    public void _CreateCommands()
    {
        SetRadiusAsDiameterCommand = new RelayCommand<bool>(ExecuteSetRadiusModeCommand);
        SetMajorArcCommand = new RelayCommand<bool>(ExecuteSetMajorArcCommand);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Updates

    void _Item_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(MeasurementItem.ReferenceSlots))
        {
            _UpdateReferences();
        }
        RaisePropertyChanged(nameof(HasOverride));
        RaisePropertyChanged(nameof(OverrideValue));
        RaisePropertyChanged(nameof(ShowSecondaryValues));
        RaisePropertyChanged(nameof(IsDiameter));
        RaisePropertyChanged(nameof(IsMajorArc));
        RaisePropertyChanged(nameof(ShowLegs));
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateReferences()
    {
        References = _Item?.ReferenceSlots.Select(slot => new MeasureReferenceViewModel(slot)).ToList() ?? [];
    }

    #endregion
}
