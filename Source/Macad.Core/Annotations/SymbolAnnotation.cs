using System;
using Macad.Common.Serialization;

namespace Macad.Core.Annotations;

/// <summary>
/// What a Symbol shows: its pictogram, with or without a border.
/// </summary>
/// <param name="Symbol">The pictogram.</param>
/// <param name="Border">The border shape around it, or null for none.</param>
public sealed record SymbolContent(AnnotationSymbol Symbol, BorderShape Border) : AnnotationContent;

//--------------------------------------------------------------------------------------------------

/// <summary>
/// A built-in pictogram for a work step or property, such as cut or glue, with or without a border shape.
/// </summary>
[SerializeType]
public sealed class SymbolAnnotation : PointAnnotation
{
    #region Properties

    /// <summary>
    /// The stored name of the symbol, see <see cref="AnnotationSymbol.Name"/>. A name this version does not
    /// know is kept, a placeholder is drawn for it. Recorded for undo.
    /// </summary>
    [SerializeMember]
    public string SymbolName
    {
        get { return _SymbolName; }
        set
        {
            if (string.IsNullOrEmpty(value) || value == _SymbolName)
                return;

            ChangeProperty(() => _SymbolName = value);
        }
    }

    string _SymbolName = AnnotationSymbol.Glue.Name;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The stored name of the border shape, see <see cref="BorderShape.Name"/>, or an empty string for none. A
    /// name this version does not know is kept, but no border is drawn for it. Recorded for undo.
    /// </summary>
    [SerializeMember]
    public string BorderShapeName
    {
        get { return _BorderShapeName; }
        set
        {
            if (value == null || value == _BorderShapeName)
                return;

            ChangeProperty(() => _BorderShapeName = value);
        }
    }

    string _BorderShapeName = string.Empty;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The symbol, or null if this version does not know its name.
    /// </summary>
    public AnnotationSymbol Symbol
    {
        get { return AnnotationSymbol.Find(_SymbolName); }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The name shown to the user. For a symbol this version does not know, it is the stored one.
    /// </summary>
    public string Title
    {
        get { return Symbol?.Title ?? _SymbolName; }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Creation

    /// <summary>
    /// Creates a Symbol on a point, with the border shape this symbol starts with and without an offset.
    /// </summary>
    /// <param name="point">The point.</param>
    /// <param name="symbol">The symbol.</param>
    /// <exception cref="ArgumentNullException"><paramref name="point"/> or <paramref name="symbol"/> is <c>null</c>.</exception>
    public SymbolAnnotation(MeasurePoint point, AnnotationSymbol symbol)
        : base(point)
    {
        ArgumentNullException.ThrowIfNull(symbol);
        _SymbolName = symbol.Name;
        _BorderShapeName = symbol.DefaultBorder.Name;
    }

    //--------------------------------------------------------------------------------------------------

    SymbolAnnotation()
    {
        // needed for serialization
    }

    //--------------------------------------------------------------------------------------------------

    protected override AnnotationContent CreateContent()
    {
        return new SymbolContent(Symbol ?? AnnotationSymbol.Unknown, BorderShape.Find(_BorderShapeName));
    }

    #endregion
}
