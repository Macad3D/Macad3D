using Macad.Common;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Presentation;
using System.Windows;
using System.Windows.Input;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// The property panel of a measurement, below the list of its set: the measured value, the value
/// override, the toggle of its type, the secondary values and the references.
/// </summary>
public partial class MeasurementPropertyPanel : AnnotationPropertyPanel
{
    #region Properties

    /// <summary>
    /// The measurement shown.
    /// </summary>
    public Measurement Measurement
    {
        get { return Item?.Annotation as Measurement; }
    }


    /// <summary>
    /// Whether a value is shown instead of the measured one. Switching it on starts with the measured value.
    /// </summary>
    public bool HasOverride
    {
        get { return Measurement?.ValueOverride != null; }
        set
        {
            var measurement = Measurement;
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
        get { return Measurement?.ValueOverride ?? Measurement?.Evaluate().Value ?? 0.0; }
        set
        {
            var measurement = Measurement;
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
        get { return Measurement?.Quantity ?? QuantityKind.ScalableLength; }
    }


    /// <summary>
    /// Whether the measurement has secondary values, like dX, dY and dZ of a distance.
    /// </summary>
    public bool HasSecondaryValues
    {
        get { return Measurement is PointDistanceMeasurement; }
    }


    /// <summary>
    /// Whether the secondary values are shown.
    /// </summary>
    public bool ShowSecondaryValues
    {
        get { return Measurement?.ShowSecondaryValues ?? false; }
        set
        {
            var measurement = Measurement;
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
        get { return Measurement is RadiusMeasurement; }
    }


    /// <summary>
    /// Whether a radius is shown as a diameter.
    /// </summary>
    public bool IsDiameter
    {
        get { return (Measurement as RadiusMeasurement)?.Mode == RadiusMode.Diameter; }
        set
        {
            if (Measurement is not RadiusMeasurement radius || IsDiameter == value)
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
        get { return Measurement is PointAngleMeasurement; }
    }


    /// <summary>
    /// Whether an angle from three points is the reflex angle.
    /// </summary>
    public bool IsMajorArc
    {
        get { return (Measurement as PointAngleMeasurement)?.Reflex ?? false; }
        set
        {
            if (Measurement is not PointAngleMeasurement angle || angle.Reflex == value)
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
        get { return (Measurement as PointAngleMeasurement)?.ShowLegs ?? false; }
        set
        {
            if (Measurement is not PointAngleMeasurement angle || angle.ShowLegs == value)
                return;

            angle.ShowLegs = value;
            InteractiveContext.Current.UndoHandler.Commit();
        }
    }

    #endregion

    #region Initialization

    /// <inheritdoc/>
    protected override void OnInitialize()
    {
        _CreateCommands();

        if (Application.Current != null)
            InitializeComponent();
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

    /// <inheritdoc/>
    protected override void OnItemChanged()
    {
        RaisePropertyChanged(nameof(HasOverride));
        RaisePropertyChanged(nameof(OverrideValue));
        RaisePropertyChanged(nameof(ShowSecondaryValues));
        RaisePropertyChanged(nameof(IsDiameter));
        RaisePropertyChanged(nameof(IsMajorArc));
        RaisePropertyChanged(nameof(ShowLegs));
    }

    #endregion
}
