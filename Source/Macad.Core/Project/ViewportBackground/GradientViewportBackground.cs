using Macad.Common;
using Macad.Common.Serialization;

namespace Macad.Core;

/// <summary>
/// A background with a gradient between two colors.
/// </summary>
[SerializeType]
public sealed class GradientViewportBackground : BaseObject, IViewportBackground
{
    /// <summary>
    /// Direction of the gradient, mirrors Aspect_GradientFillMethod without NONE.
    /// </summary>
    public enum Methods
    {
        /// <summary>From <see cref="Color1"/> on the left to <see cref="Color2"/> on the right.</summary>
        Horizontal,
        /// <summary>From <see cref="Color1"/> at the top to <see cref="Color2"/> at the bottom.</summary>
        Vertical,
        /// <summary>From <see cref="Color1"/> in the top-left corner to <see cref="Color2"/> in the bottom-right corner.</summary>
        DiagonalFromTopLeft,
        /// <summary>From <see cref="Color1"/> in the top-right corner to <see cref="Color2"/> in the bottom-left corner.</summary>
        DiagonalFromTopRight,
        /// <summary><see cref="Color1"/> in the top-left corner, fading to <see cref="Color2"/>.</summary>
        TopLeftCorner,
        /// <summary><see cref="Color1"/> in the top-right corner, fading to <see cref="Color2"/>.</summary>
        TopRightCorner,
        /// <summary><see cref="Color1"/> in the bottom-right corner, fading to <see cref="Color2"/>.</summary>
        BottomRightCorner,
        /// <summary><see cref="Color1"/> in the bottom-left corner, fading to <see cref="Color2"/>.</summary>
        BottomLeftCorner,
        /// <summary>From <see cref="Color1"/> in the center to <see cref="Color2"/> at the border.</summary>
        Elliptical
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly Color DefaultColor1 = new(0.624f, 0.714f, 0.804f);
    public static readonly Color DefaultColor2 = new(0.424f, 0.482f, 0.545f);
    public static readonly Color DefaultDarkColor1 = new("#3A3F48");
    public static readonly Color DefaultDarkColor2 = new("#1D2025");

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public Color Color1
    {
        get { return _Color1; }
        set
        {
            if (_Color1 != value)
            {
                _Color1 = value;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public Color Color2
    {
        get { return _Color2; }
        set
        {
            if (_Color2 != value)
            {
                _Color2 = value;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public Methods Method
    {
        get { return _Method; }
        set
        {
            if (_Method != value)
            {
                _Method = value;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    Color _Color1 = DefaultColor1;
    Color _Color2 = DefaultColor2;
    Methods _Method = Methods.Vertical;

    //--------------------------------------------------------------------------------------------------

    public IViewportBackground Clone()
    {
        return new GradientViewportBackground
        {
            Color1 = Color1,
            Color2 = Color2,
            Method = Method
        };
    }
}
