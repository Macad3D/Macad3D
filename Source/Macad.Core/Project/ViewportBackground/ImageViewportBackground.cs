using Macad.Common;
using Macad.Common.Serialization;

namespace Macad.Core;

/// <summary>
/// A background showing an image file. The image is linked by its path, it is not stored in the document.
/// </summary>
[SerializeType]
public sealed class ImageViewportBackground : BaseObject, IViewportBackground
{
    /// <summary>
    /// Placement of the image, mirrors Aspect_FillMethod without NONE.
    /// </summary>
    public enum FillMethods
    {
        Centered,
        Tiled,
        Stretch
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly Color DefaultColor = new(0.624f, 0.714f, 0.804f);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Absolute path of the image file.
    /// </summary>
    [SerializeMember]
    public string ImageFilePath
    {
        get { return _ImageFilePath; }
        set
        {
            if (_ImageFilePath != value)
            {
                _ImageFilePath = value;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public FillMethods FillMethod
    {
        get { return _FillMethod; }
        set
        {
            if (_FillMethod != value)
            {
                _FillMethod = value;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Color shown around and behind the image, and instead of the image if it cannot be loaded.
    /// </summary>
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

    string _ImageFilePath;
    FillMethods _FillMethod = FillMethods.Stretch;
    Color _Color = DefaultColor;

    //--------------------------------------------------------------------------------------------------

    public IViewportBackground Clone()
    {
        return new ImageViewportBackground
        {
            ImageFilePath = ImageFilePath,
            FillMethod = FillMethod,
            Color = Color
        };
    }
}
