using Macad.Common;
using Macad.Presentation;

namespace Macad.Interaction;

public partial class DeltaHudElement : HudElement
{
    public double Delta
    {
        get { return _Delta; }
        set
        {
            if (_Delta != value)
            {
                _Delta = value;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// What <see cref="Delta"/> means. It is formatted with the current unit settings.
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

    double _Delta;
    QuantityKind? _Quantity;

    //--------------------------------------------------------------------------------------------------

    public DeltaHudElement()
    {
        InitializeComponent();
    }
        
    //--------------------------------------------------------------------------------------------------

    public void SetValue(double value)
    {
        Delta = value;
    }
}