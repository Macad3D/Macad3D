using Macad.Common;
using Macad.Common.Serialization;

namespace Macad.Core;

/// <summary>
/// A background with a single color.
/// </summary>
[SerializeType]
public sealed class ColorViewportBackground : BaseObject, IViewportBackground
{
    public static readonly Color DefaultColor = new(0.624f, 0.714f, 0.804f);

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public Color Color
    {
        get { return _Color; }
        set
        {
            if (_Color != value)
            {
                _Color = value;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    Color _Color = DefaultColor;

    //--------------------------------------------------------------------------------------------------

    public IViewportBackground Clone()
    {
        return new ColorViewportBackground
        {
            Color = Color
        };
    }
}
