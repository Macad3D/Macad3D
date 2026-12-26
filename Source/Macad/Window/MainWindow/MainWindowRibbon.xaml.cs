using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using Fluent;
using Macad.Presentation;

namespace Macad.Window;

/// <summary>
/// Interaction logic for MainWindowRibbon.xaml
/// </summary>
public partial class MainWindowRibbon : UserControl
{
    public MainWindowRibbon()
    {
        InitializeComponent();
        RibbonLocalization.Current.Culture = CultureInfo.InvariantCulture;
        Ribbon.Loaded += _Ribbon_Loaded;
    }

    //--------------------------------------------------------------------------------------------------

    void _Ribbon_Loaded(object sender, RoutedEventArgs e)
    {
        // The quick access toolbar is measured with exactly its own desired width, and then
        // checks whether the sum of its items exceeds that width. With layout rounding at
        // fractional display scales (e.g. 175%), the sum of rounded item widths can exceed the
        // rounded total by a tiny amount, so the last item is moved to the overflow menu
        // although there is enough space. One extra pixel of slack prevents that.
        var toolBar = Ribbon.QuickAccessToolBar;
        if (toolBar?.Template?.FindName("PART_RootPanel", toolBar) is FrameworkElement rootPanel)
        {
            rootPanel.Margin = new Thickness(0, 0, 1, 0);
            toolBar.Refresh();
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _CloseMenuOnSourceUpdated(object sender, DataTransferEventArgs e)
    {
        _CloseMenu(sender);
    }

    //--------------------------------------------------------------------------------------------------

    void _CloseMenuOnClick(object sender, RoutedEventArgs e)
    {
        _CloseMenu(sender);
    }

    //--------------------------------------------------------------------------------------------------

    void _CloseMenu(object itemInMenu)
    {
        var element = PresentationHelper.FindLogicalParent<DropDownButton>(itemInMenu as FrameworkElement);
        if (element != null)
        {
            element.IsDropDownOpen = false;
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _RecentFilesMenuItem_Click(object sender, RoutedEventArgs e)
    {
        RibbonFileMenu.IsDropDownOpen = false;
    }

    //--------------------------------------------------------------------------------------------------

    void _KeyDown(object sender, KeyEventArgs e)
    {
        if (e.OriginalSource is TextBoxBase)
            return;

        // Forward to workspace
        e.Handled = AppContext.Current.ShortcutHandler.KeyPressed("Workspace", e.Key, Keyboard.Modifiers);
    }

    //--------------------------------------------------------------------------------------------------

}