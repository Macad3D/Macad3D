using System.Threading;
using System.ComponentModel;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using Macad.Common;
using Macad.Presentation;
using NUnit.Framework;

namespace Macad.Test.Interaction.Common;

[TestFixture, Apartment(ApartmentState.STA)]
public class ValueEditBoxTests
{
    UnitSettings _PreviousSettings;
    HwndSource _KeySource;

    [SetUp]
    public void SetUp()
    {
        _PreviousSettings = UnitSettings.Current;
        UnitSettings.Current = UnitSettings.Default;
    }

    [TearDown]
    public void TearDown()
    {
        UnitSettings.Current = _PreviousSettings;
        _KeySource?.Dispose();
        _KeySource = null;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FormatsWithCurrentSettings()
    {
        var box = _CreateBox(12.5);
        Assert.That(box.Text, Is.EqualTo("12.50"));
        Assert.That(box.UnitText, Is.EqualTo("mm"));
        Assert.That(box.DisplayMode, Is.EqualTo(DisplayMode.Model));
        Assert.That(box.OtherSizeText, Is.Null, "no tooltip without a scale");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShowsOriginalSize()
    {
        var box = _CreateBox(30);
        UnitSettings.Current = _OriginalSettings();
        box.RefreshFromUnitSettings();

        Assert.That(box.Text, Is.EqualTo("2.6100"));
        Assert.That(box.UnitText, Is.EqualTo("m"));
        Assert.That(box.DisplayMode, Is.EqualTo(DisplayMode.Original));
        Assert.That(box.OtherSizeText, Is.EqualTo("Model size: 30.00 mm"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AcceptsDecimalComma()
    {
        var box = _CreateBox(0);
        box.Text = "1,5";
        box.CommitText();
        Assert.That(box.Value, Is.EqualTo(1.5).Within(1e-9));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AcceptsUnits()
    {
        var box = _CreateBox(0);
        box.Text = "1 in";
        box.CommitText();
        Assert.That(box.Value, Is.EqualTo(25.4).Within(1e-9));
        Assert.That(box.Text, Is.EqualTo("25.40"));

        box.Text = "=10mm + 1cm";
        box.CommitText();
        Assert.That(box.Value, Is.EqualTo(20).Within(1e-9));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UnchangedTextIsNotCommitted()
    {
        var box = _CreateBox(12.004);
        Assert.That(box.Text, Is.EqualTo("12.00"));

        // Like tabbing through the field: the rounded text must not replace the exact value
        box.CommitText();
        Assert.That(box.Value, Is.EqualTo(12.004));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RefreshKeepsTypedText()
    {
        var box = _CreateBox(30);
        box.Text = "7";

        UnitSettings.Current = _OriginalSettings();
        box.RefreshFromUnitSettings();
        Assert.That(box.Text, Is.EqualTo("7"), "typed text is kept");
        Assert.That(box.UnitText, Is.EqualTo("m"), "the unit follows the settings");

        // The typed text is read with the settings that apply when it is committed: 7 m at 1:87
        box.CommitText();
        Assert.That(box.Value, Is.EqualTo(7000.0 / 87).Within(1e-9));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RefreshReformatsUntypedText()
    {
        var box = _CreateBox(30);
        UnitSettings.Current = _OriginalSettings();
        box.RefreshFromUnitSettings();
        Assert.That(box.Text, Is.EqualTo("2.6100"));

        UnitSettings.Current = UnitSettings.Default;
        box.RefreshFromUnitSettings();
        Assert.That(box.Text, Is.EqualTo("30.00"));
        Assert.That(box.DisplayMode, Is.EqualTo(DisplayMode.Model));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void InvalidInputStaysRed()
    {
        var box = _CreateBox(12.5);
        box.Text = "12 apples";
        box.CommitText();
        Assert.That(box.EvaluationError, Is.True);
        Assert.That(box.Text, Is.EqualTo("12 apples"), "the text is kept for correction");
        Assert.That(box.Value, Is.EqualTo(12.5));

        // Escape restores the value
        box.CancelText();
        Assert.That(box.EvaluationError, Is.False);
        Assert.That(box.Text, Is.EqualTo("12.50"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void InvalidExpressionIsRedWhileTyping()
    {
        var box = _CreateBox(12.5);
        box.Text = "=2 +* 3";
        Assert.That(box.EvaluationError, Is.True);
        box.Text = "=2 + 3";
        Assert.That(box.EvaluationError, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ClampsModelSize()
    {
        var box = _CreateBox(10);
        box.MinValue = 1;

        UnitSettings.Current = _OriginalSettings();
        box.RefreshFromUnitSettings();
        box.Text = "0.05"; // 0.05 m at 1:87 is 0.57 mm, below the minimum of 1 mm
        box.CommitText();
        Assert.That(box.Value, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FixedLengthIgnoresScale()
    {
        var box = _CreateBox(3.5, QuantityKind.FixedLength);
        UnitSettings.Current = _OriginalSettings();
        box.RefreshFromUnitSettings();
        Assert.That(box.Text, Is.EqualTo("3.50"));
        Assert.That(box.UnitText, Is.EqualTo("mm"));
        Assert.That(box.DisplayMode, Is.EqualTo(DisplayMode.Model));
        Assert.That(box.OtherSizeText, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WithoutQuantityIsPlainNumber()
    {
        var box = new ValueEditBox
        {
            Precision = 3,
            Value = 1.23456
        };
        Assert.That(box.Text, Is.EqualTo("1.235"));
        Assert.That(box.UnitText, Is.EqualTo(""));
        Assert.That(box.DisplayMode, Is.EqualTo(DisplayMode.Model));

        UnitSettings.Current = _OriginalSettings();
        box.RefreshFromUnitSettings();
        Assert.That(box.Text, Is.EqualTo("1.235"), "the settings don't apply without a quantity");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OwnSettingsWinOverCurrent()
    {
        UnitSettings.Current = _OriginalSettings();
        var box = _CreateBox(25.4);
        box.Settings = new UnitSettings(new LengthSettings(LengthUnit.Inch, Resolution.Decimal(0.01)),
                                        new LengthSettings(LengthUnit.Meter, Resolution.Auto),
                                        0.1, null, DisplayMode.Model);
        Assert.That(box.Text, Is.EqualTo("1.00"));
        Assert.That(box.UnitText, Is.EqualTo("\""));
        Assert.That(box.OtherSizeText, Is.Null);

        box.Text = "2";
        box.CommitText();
        Assert.That(box.Value, Is.EqualTo(50.8).Within(1e-9), "typed text is read with the own settings");

        box.Settings = null;
        Assert.That(box.Text, Is.EqualTo("4.4195"), "back to the current settings");
        Assert.That(box.UnitText, Is.EqualTo("m"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BoundEvaluationErrorSurvivesOwnUpdates()
    {
        var source = new _ErrorSource();
        var box = new ValueEditBox { Precision = -1 };
        BindingOperations.SetBinding(box, ValueEditBox.EvaluationErrorProperty, new Binding(nameof(_ErrorSource.IsInvalid)) { Source = source, Mode = BindingMode.OneWay });

        source.IsInvalid = true;
        Assert.That(box.EvaluationError, Is.True);

        // The box resets its own error state when it shows a new value, but keeps the binding
        box.Value = 22.5;
        Assert.That(box.Text, Is.EqualTo("22.5"), "a negative precision shows as many decimals as needed");
        Assert.That(BindingOperations.IsDataBound(box, ValueEditBox.EvaluationErrorProperty), Is.True);
        source.IsInvalid = false;
        source.IsInvalid = true;
        Assert.That(box.EvaluationError, Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(Key.Escape)]
    [TestCase(Key.Tab)]
    [TestCase(Key.Left)]
    [TestCase(Key.Delete)]
    [TestCase(Key.F5)]
    public void SimulatedKeyDownPassesOnKeysWithoutText(Key key)
    {
        // Keys forwarded from the viewport: a key that types no text must reach the tool, e.g. Escape to stop it
        var box = _CreateBox(12.5);
        var args = _CreateKeyDownArgs(key);
        box.SimulatedKeyDown(args, true);
        Assert.That(args.Handled, Is.False);
        Assert.That(box.Text, Is.EqualTo("12.50"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SimulatedKeyDownTakesDigits()
    {
        var box = _CreateBox(12.5);
        var args = _CreateKeyDownArgs(Key.D7);
        box.SimulatedKeyDown(args, true);
        Assert.That(args.Handled, Is.True);
    }

    //--------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------

    #region Helper

    KeyEventArgs _CreateKeyDownArgs(Key key)
    {
        _KeySource ??= new HwndSource(new HwndSourceParameters());
        return new KeyEventArgs(Keyboard.PrimaryDevice, _KeySource, 0, key)
        {
            RoutedEvent = Keyboard.KeyDownEvent
        };
    }

    //--------------------------------------------------------------------------------------------------


    sealed class _ErrorSource : INotifyPropertyChanged
    {
        bool _IsInvalid;

        public bool IsInvalid
        {
            get { return _IsInvalid; }
            set
            {
                _IsInvalid = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsInvalid)));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }

    //--------------------------------------------------------------------------------------------------


    static ValueEditBox _CreateBox(double value, QuantityKind kind = QuantityKind.ScalableLength)
    {
        return new ValueEditBox
        {
            Quantity = kind,
            Value = value
        };
    }

    //--------------------------------------------------------------------------------------------------

    static UnitSettings _OriginalSettings()
    {
        return new UnitSettings(new LengthSettings(LengthUnit.Millimeter, Resolution.Decimal(0.01)),
                                new LengthSettings(LengthUnit.Meter, Resolution.Auto),
                                0.1, 87, DisplayMode.Original);
    }

    #endregion
}
