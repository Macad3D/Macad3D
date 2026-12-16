using System.Collections.Generic;
using System.IO;
using Macad.Common;
using Macad.Core;
using Macad.Interaction;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Infrastructure;

[TestFixture]
public class ViewportBackgroundTests
{
    [SetUp]
    public void SetUp()
    {
        Context.InitWithView(200);
        Context.Current.Workspace.GridEnabled = false;
    }

    [TearDown]
    public void TearDown()
    {
        ViewportBackgroundDefaults.ClearUserDefault();
        Context.Current.Deinit();
    }

    //--------------------------------------------------------------------------------------------------

    const string _BasePath = @"Interaction\Infrastructure\ViewportBackground";

    static string _ImagePath => Path.Combine(TestData.TestDataDirectory, @"SourceData\Images\coat-of-arms.png");

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DefaultGradient()
    {
        // The test context paints the view black after init, so apply the background again
        Context.Current.ViewportController.UpdateBackground();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "DefaultGradient"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DefaultIsAppliedOnInit()
    {
        // The test context paints the view black after init, so check the view of a new viewport directly
        var viewController = Context.Current.ViewportController;
        viewController.ReleaseWindow();
        Context.Current.WorkspaceController.ViewportLayoutManager.UpdateLayout();

        var view = viewController.V3dView;
        Assert.That(view.View().BackgroundType(), Is.EqualTo(Graphic3d_TypeOfBackground.GRADIENT));
        Assert.That(view.GradientBackground().BgGradientFillMethod(), Is.EqualTo(Aspect_GradientFillMethod.Vertical));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SingleColor()
    {
        Context.Current.Workspace.Viewport.Background = new ColorViewportBackground { Color = new Color(0.8f, 0.3f, 0.2f) };
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "SingleColor"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Gradient()
    {
        Context.Current.Workspace.Viewport.Background = new GradientViewportBackground
        {
            Color1 = new Color(0.9f, 0.9f, 0.2f),
            Color2 = new Color(0.2f, 0.2f, 0.9f),
            Method = GradientViewportBackground.Methods.DiagonalFromTopLeft
        };
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "Gradient"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ImageCentered()
    {
        // Larger than the image (300x250), so that the color around it is visible
        Context.InitWithView(400);
        Context.Current.Workspace.Viewport.Background = new ImageViewportBackground
        {
            ImageFilePath = _ImagePath,
            FillMethod = ImageViewportBackground.FillMethods.Centered,
            Color = new Color(0.2f, 0.6f, 0.2f)
        };
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "ImageCentered"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ImageStretch()
    {
        Context.Current.Workspace.Viewport.Background = new ImageViewportBackground
        {
            ImageFilePath = _ImagePath,
            FillMethod = ImageViewportBackground.FillMethods.Stretch
        };
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "ImageStretch"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MissingImageFallsBackToColor()
    {
        var errors = new List<string>();
        void Handler(object sender, MessageItem item)
        {
            if (item.Severity == MessageSeverity.Error)
                errors.Add(item.Text);
        }

        string missingPath = Path.Combine(TestData.TestDataDirectory, @"SourceData\Images\does-not-exist.png");
        Context.Current.MessageHandler.MessageThrown += Handler;
        try
        {
            Context.Current.Workspace.Viewport.Background = new ImageViewportBackground
            {
                ImageFilePath = missingPath,
                Color = new Color(0.8f, 0.3f, 0.2f)
            };
        }
        finally
        {
            Context.Current.MessageHandler.MessageThrown -= Handler;
        }

        Assert.That(errors, Has.Count.EqualTo(1));
        Assert.That(errors[0], Does.Contain(missingPath));
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "SingleColor"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoRemnantLayers()
    {
        var viewport = Context.Current.Workspace.Viewport;
        viewport.Background = new ImageViewportBackground { ImageFilePath = _ImagePath };
        viewport.Background = new GradientViewportBackground
        {
            Color1 = new Color(0.9f, 0.9f, 0.2f),
            Color2 = new Color(0.2f, 0.2f, 0.9f),
            Method = GradientViewportBackground.Methods.DiagonalFromTopLeft
        };
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "Gradient"));

        viewport.Background = new ColorViewportBackground { Color = new Color(0.8f, 0.3f, 0.2f) };
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "SingleColor"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ChangeInsideBackgroundIsRendered()
    {
        var color = (ColorViewportBackground)Context.Current.Workspace.Viewport.SwitchBackground(typeof(ColorViewportBackground));
        color.Color = new Color(0.8f, 0.3f, 0.2f);
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "SingleColor"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ResetToDefault()
    {
        Context.Current.Workspace.Viewport.Background = new ColorViewportBackground { Color = new Color(0.8f, 0.3f, 0.2f) };
        Context.Current.Workspace.Viewport.Background = null;
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "DefaultGradient"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UserDefaultIsRendered()
    {
        ViewportBackgroundDefaults.SaveUserDefault(new ColorViewportBackground { Color = new Color(0.8f, 0.3f, 0.2f) });
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "SingleColor"));

        ViewportBackgroundDefaults.ClearUserDefault();
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "DefaultGradient"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SwitchingToRaytracedKeepsBackground()
    {
        Context.Current.Workspace.Viewport.Background = new ColorViewportBackground { Color = new Color(0.8f, 0.3f, 0.2f) };
        Context.Current.Workspace.Viewport.RenderMode = Viewport.RenderModes.Raytraced;
        Context.Current.Workspace.Viewport.RenderMode = Viewport.RenderModes.SolidShaded;
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "SingleColor"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EachViewportRendersItsOwnBackground()
    {
        var workspaceController = Context.Current.WorkspaceController;
        Context.Current.Workspace.ViewportLayout = new ViewportHorizontalSplitFrame
        {
            TopFrame = new ViewportContentFrame { ViewportIndex = 0 },
            BottomFrame = new ViewportContentFrame { ViewportIndex = 1 }
        };
        workspaceController.ViewportLayoutManager.UpdateLayout();

        var first = workspaceController.GetViewportController(0);
        var second = workspaceController.GetViewportController(1);
        Assume.That(first.IsVisible && second.IsVisible, "Both viewports must have a view.");
        Assert.That(first.BackgroundRenderer, Is.Not.SameAs(second.BackgroundRenderer));

        first.Viewport.Background = new ColorViewportBackground { Color = new Color(0.8f, 0.3f, 0.2f) };

        Assert.That(first.V3dView.View().BackgroundType(), Is.EqualTo(Graphic3d_TypeOfBackground.NONE));
        Assert.That(second.V3dView.View().BackgroundType(), Is.EqualTo(Graphic3d_TypeOfBackground.GRADIENT));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UserDefaultIsNotRenderedInViewportWithOwnBackground()
    {
        Context.Current.Workspace.Viewport.Background = new ColorViewportBackground { Color = new Color(0.8f, 0.3f, 0.2f) };
        ViewportBackgroundDefaults.SaveUserDefault(new GradientViewportBackground
        {
            Color1 = new Color(0.9f, 0.9f, 0.2f),
            Color2 = new Color(0.2f, 0.2f, 0.9f),
            Method = GradientViewportBackground.Methods.DiagonalFromTopLeft
        });
        AssertHelper.IsSameViewport(Path.Combine(_BasePath, "SingleColor"));
    }
}
