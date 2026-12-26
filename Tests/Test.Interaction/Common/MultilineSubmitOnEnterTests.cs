using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Interop;
using Macad.Common;
using Macad.Presentation;
using NUnit.Framework;

namespace Macad.Test.Interaction.Common;

[TestFixture, Apartment(ApartmentState.STA)]
public class MultilineSubmitOnEnterTests
{
    class _Source : BaseObject
    {
        public int Changes;

        public string Text
        {
            get { return field; }
            set
            {
                field = value;
                Changes++;
                RaisePropertyChanged();
            }
        } = "Note";
    }

    _Source _Text;
    TextBox _TextBox;
    CheckBox _Next;
    HwndSource _Window;
    int _KeysPassedOn;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        _Text = new _Source();
        _KeysPassedOn = 0;
        _TextBox = new TextBox { AcceptsReturn = true };
        _TextBox.SetBinding(TextBox.TextProperty, new Binding(nameof(_Source.Text)) { Source = _Text });
        Behaviors.SetBehavior(_TextBox, new MultilineSubmitOnEnterBehaviour());
        _Next = new CheckBox();

        // A window that is never shown
        var panel = new StackPanel { Children = { _TextBox, _Next } };
        panel.KeyDown += (_, e) => _KeysPassedOn += e.Handled ? 0 : 1;
        _Window = new HwndSource(new HwndSourceParameters("Test", 200, 200) { WindowStyle = 0 }) { RootVisual = panel };
        _TextBox.Focus();
        Assert.That(_TextBox.IsKeyboardFocused, Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        _SetShift(false);
        _Window.Dispose();
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    [DllImport("user32.dll")]
    static extern bool GetKeyboardState(byte[] keyState);

    [DllImport("user32.dll")]
    static extern bool SetKeyboardState(byte[] keyState);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Sets the key as this thread sees it. The keyboard and other programs are not affected.
    /// </summary>
    static void _SetShift(bool isDown)
    {
        var state = new byte[256];
        GetKeyboardState(state);
        foreach (var key in new[] { 0x10, 0xA0 }) // VK_SHIFT, VK_LSHIFT
        {
            state[key] = (byte)(isDown ? 0x80 : 0);
        }
        SetKeyboardState(state);
        Assert.That(Keyboard.Modifiers.HasFlag(ModifierKeys.Shift), Is.EqualTo(isDown));
    }

    //--------------------------------------------------------------------------------------------------

    void _Press(Key key)
    {
        foreach (var routedEvent in new[] { Keyboard.PreviewKeyDownEvent, Keyboard.KeyDownEvent })
        {
            var args = new KeyEventArgs(Keyboard.PrimaryDevice, _Window, 0, key) { RoutedEvent = routedEvent };
            ((UIElement)Keyboard.FocusedElement).RaiseEvent(args);
            if (args.Handled)
                return; // The real input does not go on either
        }
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EnterTakesTheTextAndMovesOn()
    {
        _TextBox.Text = "Glue here";
        Assert.That(_Text.Text, Is.EqualTo("Note"));

        _Press(Key.Enter);
        Assert.That(_Text.Text, Is.EqualTo("Glue here"));
        Assert.That(_Text.Changes, Is.EqualTo(1), "Not again when the focus is lost");
        Assert.That(_Next.IsKeyboardFocused, Is.True);
        Assert.That(_Next.IsChecked, Is.False);
        Assert.That(_KeysPassedOn, Is.Zero, "No shortcut gets the key");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EnterWithoutAChangeOnlyMovesOn()
    {
        _Press(Key.Enter);
        Assert.That(_Text.Changes, Is.Zero);
        Assert.That(_TextBox.Text, Is.EqualTo("Note"));
        Assert.That(_Next.IsKeyboardFocused, Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShiftEnterStartsANewLine()
    {
        _TextBox.Text = "Glue here";
        _TextBox.Select(4, 1); // It replaces the selection
        _SetShift(true);
        _Press(Key.Enter);
        _SetShift(false);

        Assert.That(_TextBox.Text, Is.EqualTo("Glue\r\nhere"));
        Assert.That(_TextBox.CaretIndex, Is.EqualTo(6));
        Assert.That(_TextBox.IsKeyboardFocused, Is.True);
        Assert.That(_Text.Changes, Is.Zero, "Not taken over yet");
        Assert.That(_KeysPassedOn, Is.Zero);

        _Press(Key.Enter);
        Assert.That(_Text.Text, Is.EqualTo("Glue\r\nhere"));
        Assert.That(_Text.Changes, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Like after pasting. The clipboard itself belongs to the user, so it is not used here.
    /// </summary>
    [Test]
    public void InsertedLinesAreTakenOver()
    {
        _TextBox.SelectAll();
        _TextBox.SelectedText = "One\r\nTwo\r\nThree";
        _Press(Key.Enter);
        Assert.That(_Text.Text, Is.EqualTo("One\r\nTwo\r\nThree"));
        Assert.That(_Text.Changes, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EnterOfAnInputMethodIsIgnored()
    {
        _TextBox.Text = "Glue";
        _Press(Key.ImeProcessed);
        Assert.That(_Text.Changes, Is.Zero);
        Assert.That(_TextBox.IsKeyboardFocused, Is.True);
    }
}
