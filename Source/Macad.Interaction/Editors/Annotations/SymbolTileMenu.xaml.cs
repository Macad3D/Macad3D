using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Macad.Core.Annotations;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// The content of a menu with a tile for each symbol, with its icon and name. Clicking a tile executes
/// <see cref="Command"/> with the <see cref="AnnotationSymbol"/> as parameter. The menu around it closes on
/// the bubbling Click event of the tiles.
/// </summary>
public partial class SymbolTileMenu : UserControl
{
    public static readonly DependencyProperty CommandProperty = DependencyProperty.Register(
        nameof(Command), typeof(ICommand), typeof(SymbolTileMenu), new PropertyMetadata(null));

    /// <summary>
    /// The command executed with the clicked symbol.
    /// </summary>
    public ICommand Command
    {
        get { return (ICommand)GetValue(CommandProperty); }
        set { SetValue(CommandProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public SymbolTileMenu()
    {
        InitializeComponent();
    }
}
