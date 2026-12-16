using System.IO;
using Macad.Common;
using Macad.Core;
using Macad.Interaction.Visual;
using Macad.Occt;

namespace Macad.Interaction;

/// <summary>
/// Applies an <see cref="IViewportBackground"/> to the view of a viewport.
/// </summary>
internal sealed class ViewportBackgroundRenderer
{
    IViewportBackground _Background;
    string _ImagePath;
    Graphic3d_Texture2D _ImageTexture;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Sets the background to apply. Loads the image of an image background, if not loaded before.
    /// If the image cannot be loaded, an error is reported to the user and only the color is shown.
    /// </summary>
    public void SetBackground(IViewportBackground background, bool reloadImage = false)
    {
        _Background = background;

        string imagePath = (background as ImageViewportBackground)?.ImageFilePath;
        if (!reloadImage && imagePath == _ImagePath)
            return;

        _ImagePath = imagePath;
        _ImageTexture = null;

        if (imagePath.IsNullOrEmpty())
            return;

        var pixmap = File.Exists(imagePath) ? ImageCache.LoadCachedImage(imagePath, reloadImage) : null;
        if (pixmap != null)
        {
            _ImageTexture = new Graphic3d_Texture2D(pixmap);
        }
        else
        {
            Messages.Error(File.Exists(imagePath)
                               ? $"The background image could not be read: {imagePath}"
                               : $"The background image was not found: {imagePath}");
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Applies the background to a view.
    /// </summary>
    public void Apply(V3d_View view)
    {
        if (view == null || _Background == null)
            return;

        // Some setters redraw in immediate update mode, which fails while the view has no window yet.
        bool wasImmediateUpdate = view.SetImmediateUpdate(false);
        try
        {
            _ApplyLayers(view);
        }
        finally
        {
            view.SetImmediateUpdate(wasImmediateUpdate);
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _ApplyLayers(V3d_View view)
    {
        // OCCT keeps color, gradient and image as independent layers. Gradient and image are drawn
        // whenever their fill style is set, so all layers not used by the style are switched off.
        // Dispose the wrapper at once, it must never hold the last reference to the view:
        // the view would then be deleted by the finalizer thread, which crashes.
        using var graphicView = view.View();

        if (_Background is not ImageViewportBackground)
            view.SetBgImageStyle(Aspect_FillMethod.NONE, false);
        if (_Background is not GradientViewportBackground)
            view.SetBgGradientStyle(Aspect_GradientFillMethod.NONE, false);

        switch (_Background)
        {
            case ColorViewportBackground color:
                view.SetBackgroundColor(color.Color.ToQuantityColor());
                graphicView.SetBackgroundType(Graphic3d_TypeOfBackground.NONE);
                break;

            case GradientViewportBackground gradient:
                view.SetBgGradientColors(gradient.Color1.ToQuantityColor(), gradient.Color2.ToQuantityColor(),
                                         _ToOcct(gradient.Method), false);
                graphicView.SetBackgroundType(Graphic3d_TypeOfBackground.GRADIENT);
                break;

            case ImageViewportBackground image:
                view.SetBackgroundColor(image.Color.ToQuantityColor());
                if (_ImageTexture != null)
                {
                    view.SetBackgroundImage(_ImageTexture, _ToOcct(image.FillMethod), false);
                    graphicView.SetBackgroundType(Graphic3d_TypeOfBackground.TEXTURE);
                }
                else
                {
                    view.SetBgImageStyle(Aspect_FillMethod.NONE, false);
                    graphicView.SetBackgroundType(Graphic3d_TypeOfBackground.NONE);
                }
                break;
        }
    }

    //--------------------------------------------------------------------------------------------------

    static Aspect_GradientFillMethod _ToOcct(GradientViewportBackground.Methods method)
    {
        return method switch
        {
            GradientViewportBackground.Methods.Horizontal => Aspect_GradientFillMethod.Horizontal,
            GradientViewportBackground.Methods.Vertical => Aspect_GradientFillMethod.Vertical,
            GradientViewportBackground.Methods.DiagonalFromTopLeft => Aspect_GradientFillMethod.Diagonal1,
            GradientViewportBackground.Methods.DiagonalFromTopRight => Aspect_GradientFillMethod.Diagonal2,
            GradientViewportBackground.Methods.TopLeftCorner => Aspect_GradientFillMethod.Corner1,
            GradientViewportBackground.Methods.TopRightCorner => Aspect_GradientFillMethod.Corner2,
            GradientViewportBackground.Methods.BottomRightCorner => Aspect_GradientFillMethod.Corner3,
            GradientViewportBackground.Methods.BottomLeftCorner => Aspect_GradientFillMethod.Corner4,
            GradientViewportBackground.Methods.Elliptical => Aspect_GradientFillMethod.Elliptical,
            _ => Aspect_GradientFillMethod.Vertical
        };
    }

    //--------------------------------------------------------------------------------------------------

    static Aspect_FillMethod _ToOcct(ImageViewportBackground.FillMethods method)
    {
        return method switch
        {
            ImageViewportBackground.FillMethods.Centered => Aspect_FillMethod.CENTERED,
            ImageViewportBackground.FillMethods.Tiled => Aspect_FillMethod.TILED,
            ImageViewportBackground.FillMethods.Stretch => Aspect_FillMethod.STRETCH,
            _ => Aspect_FillMethod.STRETCH
        };
    }
}
