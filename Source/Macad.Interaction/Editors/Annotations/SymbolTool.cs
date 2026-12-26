using Macad.Core.Annotations;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// Places Symbols of one kind. Each one takes over the border shape chosen last for this symbol.
/// </summary>
public sealed class SymbolTool : PointAnnotationTool
{
    /// <summary>
    /// The symbol being placed.
    /// </summary>
    public AnnotationSymbol Symbol { get; }

    protected override string ToolName => "Symbol";

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the tool for a symbol.
    /// </summary>
    /// <param name="symbol">The symbol to place.</param>
    public SymbolTool(AnnotationSymbol symbol)
    {
        Symbol = symbol;
    }

    //--------------------------------------------------------------------------------------------------

    protected override PointAnnotation CreateAnnotation(MeasurePoint point)
    {
        return new SymbolAnnotation(point, Symbol)
        {
            BorderShapeName = InteractiveContext.Current.EditorState.GetSymbolBorderShape(Symbol)
        };
    }
}
