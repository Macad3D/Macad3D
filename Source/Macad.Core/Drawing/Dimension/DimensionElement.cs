using System;
using System.Runtime.CompilerServices;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// The base of the drawing elements that show a value as text: the text and its format, the true value,
/// and an optional arc symbol before the text. The text always keeps its full size.
/// </summary>
public abstract class DimensionElement : DrawingElement
{
    #region Properties

    [SerializeMember]
    public string Text
    {
        get { return _Text; }
        set
        {
            if (_Text != value)
            {
                SaveUndo();
                _Text = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public bool AutoText
    {
        get { return _AutoText; }
        set
        {
            if (_AutoText != value)
            {
                SaveUndo();
                _AutoText = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// How the automatic text is formatted, or null to use the format of the drawing.
    /// </summary>
    [SerializeMember]
    public DimensionTextFormat TextFormat
    {
        get { return _TextFormat; }
        set
        {
            if (_TextFormat != value)
            {
                SaveUndo();
                _TextFormat = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public bool IsNotToScale
    {
        get { return _IsNotToScale; }
        set
        {
            if (_IsNotToScale != value)
            {
                SaveUndo();
                _IsNotToScale = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The true value the automatic text shows, at model size, or null to show the drawn one.
    /// A circle seen at an angle shows its 3D value, even where the view shortens it.
    /// </summary>
    [SerializeMember]
    public double? MeasuredValue
    {
        get { return _MeasuredValue; }
        set
        {
            if (_MeasuredValue != value)
            {
                SaveUndo();
                _MeasuredValue = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The format the automatic text uses: the own one, else the one of the drawing, else the default.
    /// </summary>
    public DimensionTextFormat EffectiveTextFormat
    {
        get { return _TextFormat ?? Drawing?.DimensionTextFormat ?? DimensionTextFormat.Default; }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    string _Text;
    bool _AutoText = true;
    bool _IsNotToScale;
    DimensionTextFormat _TextFormat;
    double? _MeasuredValue;

    /// <summary>
    /// The gap between a dimension line and the text next to it, in mm.
    /// </summary>
    protected const double TextGap = DimensionPlacement.TextGap;

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Invalidation

    protected internal override void OnDrawingSettingsChanged()
    {
        Invalidate();
    }

    //--------------------------------------------------------------------------------------------------

    protected override void RaisePropertyChanged([CallerMemberName] string propertyName = "")
    {
        if (propertyName == nameof(Position))
        {
            Invalidate();
        }
        base.RaisePropertyChanged(propertyName);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Forgets the extents, to be computed again.
    /// </summary>
    protected void Invalidate()
    {
        Extents = null;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Text

    /// <summary>
    /// Whether the arc symbol of ISO 129 is drawn before the text.
    /// </summary>
    protected virtual bool HasArcSymbol
    {
        get { return false; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The size of the text, with the arc symbol if there is one; zero if there is no text.
    /// </summary>
    protected (double Width, double Height) MeasureText()
    {
        if (Text.IsNullOrWhiteSpace())
            return (0, 0);

        var font = DrawingRenderHelper.GetDefaultFontStyle();
        var size = DrawingRenderHelper.MeasureText(Text, font);
        return (size.X + _GetArcSymbolAdvance(font), size.Y);
    }

    //--------------------------------------------------------------------------------------------------

    double _GetArcSymbolAdvance(FontStyle font)
    {
        return HasArcSymbol ? DrawingRenderHelper.GetArcSymbolAdvance(font) : 0;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Renders the text, with the arc symbol before it if there is one.
    /// </summary>
    /// <param name="renderer">The renderer to draw with.</param>
    /// <param name="origin">The left end of the baseline, where the arc symbol or the text starts.</param>
    /// <param name="rotation">The rotation, clockwise as in <see cref="IDrawingRenderer.Text"/>.</param>
    /// <param name="width">The width from <see cref="MeasureText"/>.</param>
    protected void RenderText(IDrawingRenderer renderer, Pnt2d origin, double rotation, double width)
    {
        if (Text.IsNullOrWhiteSpace())
            return;

        var font = DrawingRenderHelper.GetDefaultFontStyle();
        var along = Dir2d.DX.Rotated(-rotation);
        if (HasArcSymbol)
        {
            DrawingRenderHelper.RenderArcSymbol(renderer, origin, rotation, font);
        }

        renderer.SetStyle(null, new FillStyle(Color.Black), font);
        renderer.Text(Text, origin.Translated(along.ToVec(_GetArcSymbolAdvance(font))), rotation);
        if (_IsNotToScale)
        {
            DrawingRenderHelper.RenderTextUnderline(renderer, origin, rotation, width);
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}
