using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using Macad.Common;

namespace Macad.Presentation;

public class ValueEditBox : TextBox
{
    #region Dependency Properties

    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof (double), typeof (ValueEditBox),
                                    new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, PropertyChangedCallbackStatic));

    public double Value
    {
        get { return (double) GetValue(ValueProperty); }
        set { SetValue(ValueProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly DependencyProperty PrecisionProperty =
        DependencyProperty.Register(nameof(Precision), typeof(int), typeof(ValueEditBox), new FrameworkPropertyMetadata(2, PropertyChangedCallbackStatic));

    public int Precision
    {
        get { return (int)GetValue(PrecisionProperty); }
        set { SetValue(PrecisionProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly DependencyProperty MinValueProperty =
        DependencyProperty.Register(nameof(MinValue), typeof (double), typeof (ValueEditBox), new(double.MinValue));

    public double MinValue
    {
        get { return (double) GetValue(MinValueProperty); }
        set { SetValue(MinValueProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly DependencyProperty MaxValueProperty =
        DependencyProperty.Register(nameof(MaxValue), typeof (double), typeof (ValueEditBox), new(double.MaxValue));

    public double MaxValue
    {
        get { return (double) GetValue(MaxValueProperty); }
        set { SetValue(MaxValueProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly DependencyProperty QuantityProperty =
        DependencyProperty.Register(nameof(Quantity), typeof(QuantityKind?), typeof(ValueEditBox), new(null, PropertyChangedCallbackStatic));

    /// <summary>
    /// What the value means. If set, the value is formatted and parsed by the <see cref="QuantityFormatter"/>
    /// and <see cref="Precision"/> is ignored. If not set, the value is a plain number without a unit,
    /// shown with <see cref="Precision"/> decimals.
    /// </summary>
    public QuantityKind? Quantity
    {
        get { return (QuantityKind?) GetValue(QuantityProperty); }
        set { SetValue(QuantityProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly DependencyProperty SettingsProperty =
        DependencyProperty.Register(nameof(Settings), typeof(UnitSettings), typeof(ValueEditBox), new(null, PropertyChangedCallbackStatic));

    /// <summary>
    /// The unit settings used for <see cref="Quantity"/>. If null, <see cref="UnitSettings.Current"/> is used.
    /// </summary>
    public UnitSettings Settings
    {
        get { return (UnitSettings) GetValue(SettingsProperty); }
        set { SetValue(SettingsProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    static readonly DependencyPropertyKey UnitTextPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(UnitText), typeof(string), typeof(ValueEditBox), new(""));

    public static readonly DependencyProperty UnitTextProperty = UnitTextPropertyKey.DependencyProperty;

    /// <summary>
    /// The unit shown after the value.
    /// </summary>
    public string UnitText
    {
        get { return (string) GetValue(UnitTextProperty); }
        private set { SetValue(UnitTextPropertyKey, value); }
    }

    //--------------------------------------------------------------------------------------------------

    static readonly DependencyPropertyKey DisplayModePropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(DisplayMode), typeof(DisplayMode), typeof(ValueEditBox), new(DisplayMode.Model));

    public static readonly DependencyProperty DisplayModeProperty = DisplayModePropertyKey.DependencyProperty;

    /// <summary>
    /// Whether the value is shown at model or original size. An original size is dot-underlined.
    /// </summary>
    public DisplayMode DisplayMode
    {
        get { return (DisplayMode) GetValue(DisplayModeProperty); }
        private set { SetValue(DisplayModePropertyKey, value); }
    }

    //--------------------------------------------------------------------------------------------------

    static readonly DependencyPropertyKey OtherSizeTextPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(OtherSizeText), typeof(string), typeof(ValueEditBox), new(null));

    public static readonly DependencyProperty OtherSizeTextProperty = OtherSizeTextPropertyKey.DependencyProperty;

    /// <summary>
    /// The size that is not displayed, like <c>Model size: 0.30 mm</c>, shown as tooltip. Null if there is none.
    /// </summary>
    public string OtherSizeText
    {
        get { return (string) GetValue(OtherSizeTextProperty); }
        private set { SetValue(OtherSizeTextPropertyKey, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly DependencyProperty EvaluationErrorProperty = 
        DependencyProperty.Register(nameof(EvaluationError), typeof (bool), typeof (ValueEditBox), new(false));

    public bool EvaluationError
    {
        get { return (bool) GetValue(EvaluationErrorProperty); }
        set { SetValue(EvaluationErrorProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly DependencyProperty IsHighlightedProperty = 
        DependencyProperty.Register(nameof(IsHighlighted), typeof (bool), typeof (ValueEditBox), new(false));

    public bool IsHighlighted
    {
        get { return (bool) GetValue(IsHighlightedProperty); }
        set { SetValue(IsHighlightedProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly DependencyProperty IncDecButtonsProperty = 
        DependencyProperty.Register(nameof(IncDecButtons), typeof(bool), typeof(ValueEditBox), new(false));

    public bool IncDecButtons
    {
        get { return (bool) GetValue(IncDecButtonsProperty); }
        set { SetValue(IncDecButtonsProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly DependencyProperty IncDecStepProperty = 
        DependencyProperty.Register(nameof(IncDecStep), typeof(double), typeof(ValueEditBox), new(1.0));

    public double IncDecStep
    {
        get { return (double) GetValue(IncDecStepProperty); }
        set { SetValue(IncDecStepProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly DependencyProperty SourceUpdateThresholdProperty = 
        DependencyProperty.Register(nameof(SourceUpdateThreshold), typeof(double), typeof(ValueEditBox), new( 1e-10 ));

    public double SourceUpdateThreshold
    {
        get { return (double) GetValue(SourceUpdateThresholdProperty); }
        set { SetValue(SourceUpdateThresholdProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    static void PropertyChangedCallbackStatic(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs e)
    {
        var instance = dependencyObject as ValueEditBox;
        instance?.PropertyChangedCallback(e);
    }

    void PropertyChangedCallback(DependencyPropertyChangedEventArgs e)
    {
        if (e.Property == ValueProperty)
        {
            _UpdateText((double) e.NewValue);
        }
        else if (e.Property == PrecisionProperty || e.Property == QuantityProperty || e.Property == SettingsProperty)
        {
            _UpdateText(Value);
        }
    }

    //--------------------------------------------------------------------------------------------------

    public bool IsEvaluating
    {
        get
        {
            return Text.StartsWith("=");
        }
    }

    #endregion

    #region Mouse Control

    FrameworkElement _TextBoxElement;
        
    public override void OnApplyTemplate()
    {
        _ClearTemplateBindings();
        base.OnApplyTemplate();
        _TextBoxElement = GetTemplateChild("PART_TextBox") as FrameworkElement;
        if (_TextBoxElement != null)
        {
            _TextBoxElement.PreviewMouseLeftButtonDown += _TextBoxElement_OnPreviewMouseLeftButtonDown;
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _ClearTemplateBindings()
    {
        if (_TextBoxElement != null)
        {
            _TextBoxElement.PreviewMouseLeftButtonDown -= _TextBoxElement_OnPreviewMouseLeftButtonDown;
            _TextBoxElement = null;
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _TextBoxElement_OnPreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        // If text is selected, each mouse click starts new selection
        // only if already focused
        if (IsFocused)
        {
            Select(0, 0);
            base.OnPreviewMouseLeftButtonDown(e);
        }
        else
        {
            // Manually set focus, to skip caret positioning and selection clearing
            Focus();

            var origSource = e.OriginalSource as FrameworkElement;
            if (origSource ==_TextBoxElement || (origSource?.IsDescendantOf(_TextBoxElement) ?? false))
            {
                e.Handled = true;
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Commands

    public static RelayCommand<ValueEditBox> DecCommand { get; } = new(
        (box) =>
        {
            box.Value = box.Value - box.IncDecStep; 
            box.SelectAll();
        },
        (box) => (box.Value-box.IncDecStep) >= box.MinValue
    );

    //--------------------------------------------------------------------------------------------------

    public static RelayCommand<ValueEditBox> IncCommand { get; } = new(
        (box) =>
        {
            box.Value = box.Value + box.IncDecStep; 
            box.SelectAll();
        },
        (box) => (box.Value+box.IncDecStep) <= box.MaxValue
    );

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region n'tor

    static ValueEditBox()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ValueEditBox), new FrameworkPropertyMetadata(typeof(ValueEditBox)));
    }

    //--------------------------------------------------------------------------------------------------

    public ValueEditBox()
    {
        DataObject.AddPastingHandler(this, _PastingHandler);
        DataObject.AddCopyingHandler(this, (sender, e) => { if (e.IsDragDrop) e.CancelCommand(); });
        Text = "0";
        Loaded += _OnLoaded;
        Unloaded += _OnUnloaded;
    }

    //--------------------------------------------------------------------------------------------------

    ~ValueEditBox()
    {
        _ClearTemplateBindings();
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Quantity formatting

    // True while the text is changed by code, not by the user
    bool _IsUpdatingText;

    // True if the user changed the text since it was last formatted. Only text the user changed is committed.
    bool _HasUserText;

    //--------------------------------------------------------------------------------------------------

    void _UpdateText(double value)
    {
        _IsUpdatingText = true;
        try
        {
            if (Quantity is { } kind)
            {
                var formatted = QuantityFormatter.Format(value, kind, Settings);
                Text = formatted.Number;
                _UpdateUnitInfo(value, kind, formatted);
                SetCurrentValue(EvaluationErrorProperty, false); // keeps a binding
            }
            else
            {
                int precision = Precision;
                // A negative precision shows as many decimals as needed, like 87 or 22.5
                Text = precision >= 0
                           ? value.ToString("F" + precision, CultureInfo.InvariantCulture)
                           : value.ToString("0.##########", CultureInfo.InvariantCulture);
                UnitText = "";
                DisplayMode = DisplayMode.Model;
                OtherSizeText = null;
            }
        }
        finally
        {
            _IsUpdatingText = false;
        }
        _HasUserText = false;
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateUnitInfo(double value, QuantityKind kind, FormattedQuantity formatted)
    {
        UnitText = formatted.Unit;
        DisplayMode = formatted.DisplayMode;
        OtherSizeText = QuantityFormatter.FormatOtherSize(value, kind, Settings);
    }

    //--------------------------------------------------------------------------------------------------

    void _OnLoaded(object sender, RoutedEventArgs e)
    {
        UnitSettings.CurrentChanged -= _UnitSettings_CurrentChanged;
        UnitSettings.CurrentChanged += _UnitSettings_CurrentChanged;
        RefreshFromUnitSettings();
    }

    //--------------------------------------------------------------------------------------------------

    void _OnUnloaded(object sender, RoutedEventArgs e)
    {
        UnitSettings.CurrentChanged -= _UnitSettings_CurrentChanged;
    }

    //--------------------------------------------------------------------------------------------------

    void _UnitSettings_CurrentChanged(object sender, EventArgs e)
    {
        RefreshFromUnitSettings();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Formats the value again with the current unit settings. Text the user is typing is kept; it is
    /// read with the settings that apply when it is committed.
    /// </summary>
    internal void RefreshFromUnitSettings()
    {
        if (Quantity is not { } kind)
            return;

        if (_HasUserText)
        {
            _UpdateUnitInfo(Value, kind, QuantityFormatter.Format(Value, kind, Settings));
            return;
        }

        _UpdateText(Value);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Commits the text the user typed, as on Enter or when the box loses the focus.
    /// </summary>
    internal void CommitText()
    {
        _CommitTextChange();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Discards the text the user typed and shows the value again, as on Escape.
    /// </summary>
    internal void CancelText()
    {
        _UpdateText(Value);
    }

    //--------------------------------------------------------------------------------------------------

    void _CommitQuantity(QuantityKind kind)
    {
        // Text that was only formatted, never edited, is not written back: a rounded value would replace the exact one
        if (!_HasUserText)
            return;

        if (!QuantityFormatter.TryParse(Text, kind, out double newValue, out _, Settings))
        {
            // Keep the text, so the user can correct it
            SetCurrentValue(EvaluationErrorProperty, true); // keeps a binding
            return;
        }

        newValue = newValue.Clamp(MinValue, MaxValue);
        if (Math.Abs(Value - newValue) >= SourceUpdateThreshold)
        {
            Value = newValue;
        }
        _UpdateText(Value);
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    void _CommitTextChange()
    {
        if (Quantity is { } kind)
        {
            _CommitQuantity(kind);
            return;
        }

        BindingExpression exp = GetBindingExpression(TextBox.TextProperty);
        exp?.UpdateSource();

        if (BindingHelper.HasBinding(this, ValueProperty))
        {
            double newValue = Value;
            if (Text.StartsWith("="))
            {
                // Evaluate Expression
                double? result = _EvaluateExpression();
                if (!result.HasValue)
                {
                    return;
                }
                if (Math.Abs(newValue - result.Value) > 1e-10)
                    newValue = result.Value;
                else
                    _UpdateText(newValue);
            }
            else
            {
                if (!double.TryParse(Text, NumberStyles.Any, CultureInfo.InvariantCulture, out newValue))
                    return;
            }

            newValue = newValue.Clamp(MinValue, MaxValue);
            if(Math.Abs(Value - newValue) >= SourceUpdateThreshold)
            {
                Value = newValue;
            }
            _UpdateText(Value);
        }
    }

    //--------------------------------------------------------------------------------------------------

    double? _EvaluateExpression()
    {
        if (Text.StartsWith("="))
        {
            // Evaluate Expression
            double? result = Common.Evaluator.Evaluator.EvaluateExpression(Text.Remove(0, 1), out _);
            SetCurrentValue(EvaluationErrorProperty, !result.HasValue); // keeps a binding
            return result;
        }
        SetCurrentValue(EvaluationErrorProperty, false); // keeps a binding
        return null;
    }

    //--------------------------------------------------------------------------------------------------

    void _PastingHandler(object sender, DataObjectPastingEventArgs e)
    {
        if (e.DataObject.GetDataPresent(typeof(String)))
        {
            String text = (String)e.DataObject.GetData(typeof(String));
            if (!_IsTextAllowed(text))
            {
                e.CancelCommand();
            }
        }
        else
        {
            e.CancelCommand();
        }
    }

    //--------------------------------------------------------------------------------------------------

    bool _IsTextAllowed(string text)
    {
        // Units, fractions and feet-inches need letters, spaces, ', " and /. The parser checks the text on commit.
        if (Quantity.HasValue)
            return true;

        if (Text.StartsWith("=") || ((CaretIndex==0) && text.StartsWith("=")))
            return true;

        Regex regex = new Regex("[0-9.,-]+"); //regex that matches allowed text
        return regex.IsMatch(text);
    }

    //--------------------------------------------------------------------------------------------------

    protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
    {
        base.OnGotKeyboardFocus(e);
        SelectAll();
    }

    //--------------------------------------------------------------------------------------------------

    protected override void OnLostFocus(RoutedEventArgs e)
    {
        base.OnLostFocus(e);
        _CommitTextChange();
    }

    //--------------------------------------------------------------------------------------------------

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Return)
        {
            _CommitTextChange();

            TraversalRequest tRequest = new TraversalRequest(FocusNavigationDirection.Next);
            UIElement keyboardFocus = Keyboard.FocusedElement as UIElement;

            keyboardFocus?.MoveFocus(tRequest);

            e.Handled = true;
        }
        else if (Quantity.HasValue)
        {
            if (e.Key == Key.Escape && _HasUserText)
            {
                CancelText();
                SelectAll();
                e.Handled = true;
            }
        }
        else if (e.Key is Key.OemPeriod or Key.OemComma or Key.Decimal)
        {
            if (Text.Contains(".") && !IsEvaluating)
            {
                e.Handled = true;
            }
        }
        else if (e.Key is Key.OemMinus or Key.Subtract)
        {
            if ((CaretIndex != 0 && SelectionStart != 0 || Text.Contains("-") && ! SelectedText.Contains("-")) 
                && !IsEvaluating)
            {
                e.Handled = true;
            }
        }

        base.OnKeyDown(e);
    }

    //--------------------------------------------------------------------------------------------------

    protected override void OnPreviewTextInput(TextCompositionEventArgs e)
    {
        e.Handled = !_IsTextAllowed(e.Text); 
        base.OnTextInput(e);
    }

    //--------------------------------------------------------------------------------------------------

    public void SimulatedKeyDown(KeyEventArgs e, bool clearTextOnValidEntry)
    {
        if ((e.IsRepeat) || (e.SystemKey != Key.None))
            return;

        if (e.Key == Key.Back)
        {
            if (Text.Length > 0)
                Text = Text.Remove(Text.Length - 1);
            e.Handled = true;
            return;
        }

        if (e.Key == Key.Enter)
        {
            // Enter value
            _CommitTextChange();
            e.Handled = true;
            return;
        }
            
        if (Text == "0")
        {
            clearTextOnValidEntry = true;
        }

        if (Quantity.HasValue)
        {
            // No restrictions while typing, the parser checks the text on commit
        }
        else if (e.Key is Key.OemPeriod or Key.OemComma or Key.Decimal)
        {
            if (Text.Contains(".") && !IsEvaluating && !clearTextOnValidEntry)
            {
                return;
            }
        }
        else if (e.Key is Key.OemMinus or Key.Subtract)
        {
            if ((CaretIndex != 0 && SelectionStart != 0 || Text.Contains("-") && SelectedText.Contains("-")) 
                && !IsEvaluating
                && !clearTextOnValidEntry)
            {
                return;
            }
        }

        if (clearTextOnValidEntry || Text == "0")
        {
            SelectAll();
        }

        // Keys that type no text (Escape, Tab, arrows, function keys, Ctrl shortcuts) belong to the tool and the shortcuts
        string keyText = InputHelper.ConvertKeyToText(e);
        if (keyText.Length == 0 || keyText.Any(char.IsControl))
            return;

        if (!_IsTextAllowed((clearTextOnValidEntry ? "" : Text) + keyText))
            return;

        TextCompositionManager.StartComposition(new(InputManager.Current, this, keyText));
        e.Handled = true;
    }

    //--------------------------------------------------------------------------------------------------

    protected override void OnTextChanged(TextChangedEventArgs e)
    {
        using (DeclareChangeBlock())
        {
            foreach (var c in e.Changes)
            {
                if (c.AddedLength == 0) continue;
                Select(c.Offset, c.AddedLength);
                if (SelectedText.Contains(","))
                {
                    SelectedText = SelectedText.Replace(',', '.');
                }
                Select(c.Offset + c.AddedLength, 0);
            }
        }

        var text = Text;
        if (text.Length == 0)
        {
            Text = "0";
        }
        else
        {
            if (text[0] == '.')
            {
                Text.Insert(0, "0");
            }
        }

        if (Quantity is { } kind)
        {
            if (!_IsUpdatingText)
            {
                _HasUserText = true;
                // Expressions are checked while typing; plain text is checked on commit
                SetCurrentValue(EvaluationErrorProperty, IsEvaluating && !QuantityFormatter.TryParse(Text, kind, out _, out _, Settings)); // keeps a binding
            }
        }
        else
        {
            _EvaluateExpression();
        }

        base.OnTextChanged(e);
    }

    //--------------------------------------------------------------------------------------------------

}