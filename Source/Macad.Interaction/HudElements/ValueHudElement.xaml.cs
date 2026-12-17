using System.Windows.Data;
using System.Windows.Input;
using Macad.Common;
using Macad.Presentation;

namespace Macad.Interaction;

public partial class ValueHudElement : HudElement
{
    public string Label
    {
        get { return _Label; }
        set
        {
            if (_Label != value)
            {
                _Label = value;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    public double Value
    {
        get { return _Value; }
        set
        {
            if (_Value != value)
            {
                _Value = value;
                RaisePropertyChanged();
                IsInKeyboardMode = false;
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    public bool IsInKeyboardMode
    {
        get { return _IsInKeyboardMode; }
        set
        {
            if (_IsInKeyboardMode != value)
            {
                _IsInKeyboardMode = value;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------
        
    /// <summary>
    /// What the value means. If set, the value is formatted and parsed with the current unit settings.
    /// </summary>
    public QuantityKind? Quantity
    {
        get { return _Quantity; }
        set
        {
            if (_Quantity != value)
            {
                _Quantity = value;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    QuantityKind? _Quantity;
    string _Label;
    double _Value;
    bool _IsInKeyboardMode;

    //--------------------------------------------------------------------------------------------------

    public override void SimulatedKeyDown(KeyEventArgs eventArgs)
    {
        // Set keyboard mode in assumption that the input is valid
        bool wasKeyboardMode = IsInKeyboardMode;
        _IsInKeyboardMode = true;

        ValueEditBox.SimulatedKeyDown(eventArgs, !wasKeyboardMode);

        if (eventArgs.Handled)
        {
            if (wasKeyboardMode != _IsInKeyboardMode)
            {
                // Key was valid, accept new keyboard mode
                RaisePropertyChanged(nameof(IsInKeyboardMode));
            }
        }
        else
        {
            if (wasKeyboardMode != _IsInKeyboardMode)
            {
                // Reset keyboard mode
                _IsInKeyboardMode = false;
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    public delegate void ValueEnteredEvent(ValueHudElement hudElement, double newValue);

    public event ValueEnteredEvent ValueEntered;

    internal void RaiseValueEntered()
    {
        ValueEntered?.Invoke(this, Value);
    }

    //--------------------------------------------------------------------------------------------------

    public ValueHudElement()
    {
        InitializeComponent();
        SourceUpdated += _OnSourceUpdated;
    }

    //--------------------------------------------------------------------------------------------------

    public override void Cleanup()
    {
        ValueEntered = null;
        base.Cleanup();
    }

    //--------------------------------------------------------------------------------------------------

    void _OnSourceUpdated(object sender, DataTransferEventArgs eventArgs)
    {
        if (eventArgs.TargetObject == ValueEditBox)
        {
            IsInKeyboardMode = false;
            RaiseValueEntered();
        }
    }
        
    //--------------------------------------------------------------------------------------------------

    public void SetValue(double value)
    {
        Value = value;
    }

    //--------------------------------------------------------------------------------------------------

}