using System.Windows.Controls;
using System.Windows.Input;

namespace Macad.Presentation;

/// <summary>
/// For a text box with several lines: Enter takes over the text and moves on to the next element, like in a text box
/// with a single line. Shift+Enter starts a new line. The text box must have AcceptsReturn set, otherwise it would
/// also cut off pasted text after its first line.
/// </summary>
public class MultilineSubmitOnEnterBehaviour : Behavior<TextBox>
{
    public override void OnAttached(TextBox target)
    {
        // The text box itself handles the key when it is not a preview anymore
        target.PreviewKeyDown += _Target_PreviewKeyDown;
    }

    //--------------------------------------------------------------------------------------------------

    public override void OnDetached(TextBox target)
    {
        target.PreviewKeyDown -= _Target_PreviewKeyDown;
    }

    //--------------------------------------------------------------------------------------------------

    static void _Target_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        // While an input method composes text, its Enter arrives as Key.ImeProcessed
        if (e.Key != Key.Enter || e.KeyboardDevice.Modifiers != ModifierKeys.None)
            return;

        var textBox = (TextBox)sender;
        PresentationHelper.CommitTextBox(textBox);
        textBox.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next));
        e.Handled = true;
    }
}
