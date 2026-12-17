using Macad.Common;

namespace Macad.Interaction;

public partial class LabelHudElement : HudElement
{
    public string Text
    {
        get { return _Text; }
        set
        {
            if (_Text != value)
            {
                _Text = value;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The value shown after <see cref="Text"/>, if <see cref="Quantity"/> is set.
    /// </summary>
    public double Value
    {
        get { return _Value; }
        private set
        {
            if (_Value != value)
            {
                _Value = value;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// What <see cref="Value"/> means, or null for a label of free text.
    /// </summary>
    public QuantityKind? Quantity
    {
        get { return _Quantity; }
        private set
        {
            if (_Quantity != value)
            {
                _Quantity = value;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    string _Text;
    double _Value;
    QuantityKind? _Quantity;

    //--------------------------------------------------------------------------------------------------

    public LabelHudElement()
    {
        InitializeComponent();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Shows free text.
    /// </summary>
    public void SetValue(string text)
    {
        Text = text;
        Quantity = null;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Shows a label and a value, like <c>Length: 12.50 mm</c>. The value is formatted with the
    /// current unit settings, and formatted again whenever they change.
    /// </summary>
    public void SetValue(string label, double value, QuantityKind quantity)
    {
        Text = label;
        Value = value;
        Quantity = quantity;
    }
}