using System.Windows;
using Macad.Core.Annotations;
using Macad.Presentation;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// The property panel of a Symbol, below the list of its set: the symbol, the border shape and the point.
/// </summary>
public partial class SymbolPropertyPanel : AnnotationPropertyPanel
{
    #region Properties

    SymbolAnnotation _Symbol
    {
        get { return Item?.Annotation as SymbolAnnotation; }
    }


    /// <summary>
    /// The symbol as it is drawn, which is a placeholder for one this version does not know.
    /// </summary>
    public AnnotationSymbol DrawnSymbol
    {
        get { return _Symbol?.Symbol ?? AnnotationSymbol.Unknown; }
    }


    /// <summary>
    /// The name of the symbol, which is the stored one if this version does not know it.
    /// </summary>
    public string SymbolTitle
    {
        get { return _Symbol?.Title; }
    }


    /// <summary>
    /// Whether this version does not know the symbol.
    /// </summary>
    public bool IsUnknownSymbol
    {
        get { return _Symbol != null && _Symbol.Symbol == null; }
    }


    /// <summary>
    /// The stored name of the border shape, or an empty string for none. The next Symbol of the same kind takes
    /// over the one set here.
    /// </summary>
    public string BorderShapeName
    {
        get { return _Symbol?.BorderShapeName; }
        set
        {
            var symbol = _Symbol;
            if (symbol == null || value == null)
                return;

            InteractiveContext.Current.EditorState.SetSymbolBorderShape(symbol.Symbol, value);
            if (symbol.BorderShapeName == value)
                return;

            symbol.BorderShapeName = value;
            InteractiveContext.Current.UndoHandler.Commit();
        }
    }


    /// <summary>
    /// Changes the symbol. The border shape stays.
    /// </summary>
    public RelayCommand<AnnotationSymbol> SelectSymbolCommand { get; }

    #endregion

    #region Initialization and Updates

    public SymbolPropertyPanel()
    {
        SelectSymbolCommand = new RelayCommand<AnnotationSymbol>(_SelectSymbol);
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override void OnInitialize()
    {
        if (Application.Current != null)
            InitializeComponent();
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override void OnItemChanged()
    {
        RaisePropertyChanged(nameof(DrawnSymbol));
        RaisePropertyChanged(nameof(SymbolTitle));
        RaisePropertyChanged(nameof(IsUnknownSymbol));
        RaisePropertyChanged(nameof(BorderShapeName));
    }

    //--------------------------------------------------------------------------------------------------

    void _SelectSymbol(AnnotationSymbol selected)
    {
        var symbol = _Symbol;
        if (symbol == null || selected == null || symbol.SymbolName == selected.Name)
            return;

        symbol.SymbolName = selected.Name;
        InteractiveContext.Current.UndoHandler.Commit();
    }

    //--------------------------------------------------------------------------------------------------

    void _SymbolTileMenu_Click(object sender, RoutedEventArgs e)
    {
        SymbolPopup.IsOpen = false;
    }

    #endregion
}
