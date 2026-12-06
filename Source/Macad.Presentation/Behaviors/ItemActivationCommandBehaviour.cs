using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace Macad.Presentation;

/// <summary>
/// Executes a command when an item of a list is activated, either by clicking it
/// or by pressing Enter while it is selected. The activated item is passed as command parameter.
/// </summary>
public class ItemActivationCommandBehaviour : Behavior<Selector>
{
    public static DependencyProperty CommandProperty =
        DependencyProperty.Register("Command", typeof(ICommand), typeof(ItemActivationCommandBehaviour), new UIPropertyMetadata(null));

    public ICommand Command
    {
        get => (ICommand)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    //--------------------------------------------------------------------------------------------------

    public override void OnAttached(Selector target)
    {
        target.PreviewMouseLeftButtonDown += _Target_PreviewMouseLeftButtonDown;
        target.PreviewMouseLeftButtonUp += _Target_PreviewMouseLeftButtonUp;
        target.PreviewKeyDown += _Target_PreviewKeyDown;
    }

    //--------------------------------------------------------------------------------------------------

    public override void OnDetached(Selector target)
    {
        target.PreviewMouseLeftButtonDown -= _Target_PreviewMouseLeftButtonDown;
        target.PreviewMouseLeftButtonUp -= _Target_PreviewMouseLeftButtonUp;
        target.PreviewKeyDown -= _Target_PreviewKeyDown;
    }

    //--------------------------------------------------------------------------------------------------

    object _PressedItem;

    //--------------------------------------------------------------------------------------------------

    void _Target_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _PressedItem = _ItemFromEvent(sender, e);
    }

    //--------------------------------------------------------------------------------------------------

    void _Target_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        var pressedItem = _PressedItem;
        _PressedItem = null;

        // Only activate if button was pressed and released on the same item
        var item = _ItemFromEvent(sender, e);
        if (item == null || item != pressedItem)
            return;

        if (_Execute(item))
        {
            e.Handled = true;
        }
    }

    //--------------------------------------------------------------------------------------------------

    static object _ItemFromEvent(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Selector selector
            || e.OriginalSource is not DependencyObject source)
        {
            return null;
        }

        // Only react on items, not on scrollbars or empty space
        if (ItemsControl.ContainerFromElement(selector, source) is not FrameworkElement container)
            return null;

        var item = selector.ItemContainerGenerator.ItemFromContainer(container);
        return item == DependencyProperty.UnsetValue ? null : item;
    }

    //--------------------------------------------------------------------------------------------------

    void _Target_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter
            || Keyboard.Modifiers != ModifierKeys.None
            || sender is not Selector selector
            || selector.SelectedItem == null)
        {
            return;
        }

        if (_Execute(selector.SelectedItem))
        {
            e.Handled = true;
        }
    }

    //--------------------------------------------------------------------------------------------------

    bool _Execute(object item)
    {
        if (Command == null || !Command.CanExecute(item))
            return false;

        Command.Execute(item);
        return true;
    }
}
