using System.Collections.Generic;
using System.Linq;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Topology;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Infrastructure;

[TestFixture]
public class ViewportBackgroundTests
{
    [SetUp]
    public void SetUp()
    {
        Context.InitWithDefault();
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        ViewportBackgroundDefaults.ClearUserDefault();
        ViewportBackgroundDefaults.Variant = ViewportBackgroundDefaults.Variants.Light;
    }

    //--------------------------------------------------------------------------------------------------

    Viewport _Viewport => Context.Current.Workspace.Viewport;

    //--------------------------------------------------------------------------------------------------

    #region Defaults

    [Test]
    public void UndefinedBackgroundUsesBuiltInDefault()
    {
        Assert.That(_Viewport.Background, Is.Null);

        var effective = _Viewport.EffectiveBackground as GradientViewportBackground;
        Assert.That(effective, Is.Not.Null);
        Assert.That(effective.Color1, Is.EqualTo(GradientViewportBackground.DefaultColor1));
        Assert.That(effective.Color2, Is.EqualTo(GradientViewportBackground.DefaultColor2));
        Assert.That(effective.Method, Is.EqualTo(GradientViewportBackground.Methods.Vertical));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UserDefaultOverridesBuiltInDefault()
    {
        ViewportBackgroundDefaults.SaveUserDefault(new ColorViewportBackground { Color = new Color(0.1f, 0.2f, 0.3f) });

        var effective = _Viewport.EffectiveBackground as ColorViewportBackground;
        Assert.That(effective, Is.Not.Null);
        Assert.That(effective.Color, Is.EqualTo(new Color(0.1f, 0.2f, 0.3f)));

        ViewportBackgroundDefaults.ClearUserDefault();
        Assert.That(_Viewport.EffectiveBackground, Is.InstanceOf<GradientViewportBackground>());
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UserDefaultIsReadFromLocalSettings()
    {
        ViewportBackgroundDefaults.SaveUserDefault(new ColorViewportBackground { Color = new Color(0.1f, 0.2f, 0.3f) });

        // A new context of the same session reads the stored setting again
        var stored = Context.Current.LoadLocalSettings<IViewportBackground>(ViewportBackgroundDefaults.LocalSettingsName);
        Assert.That(stored, Is.InstanceOf<ColorViewportBackground>());
        Assert.That(((ColorViewportBackground)stored).Color, Is.EqualTo(new Color(0.1f, 0.2f, 0.3f)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SavedUserDefaultIsDecoupledFromSource()
    {
        var source = new ColorViewportBackground { Color = new Color(0.1f, 0.2f, 0.3f) };
        ViewportBackgroundDefaults.SaveUserDefault(source);
        source.Color = new Color(1.0f, 0.0f, 0.0f);

        var effective = (ColorViewportBackground)_Viewport.EffectiveBackground;
        Assert.That(effective.Color, Is.EqualTo(new Color(0.1f, 0.2f, 0.3f)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UserDefaultChangeRaisesEvent()
    {
        int count = 0;
        void Handler() => count++;
        ViewportBackgroundDefaults.Changed += Handler;
        try
        {
            ViewportBackgroundDefaults.SaveUserDefault(new ColorViewportBackground());
            ViewportBackgroundDefaults.ClearUserDefault();
        }
        finally
        {
            ViewportBackgroundDefaults.Changed -= Handler;
        }

        Assert.That(count, Is.EqualTo(2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DarkVariantChangesBuiltInDefault()
    {
        ViewportBackgroundDefaults.Variant = ViewportBackgroundDefaults.Variants.Dark;

        var effective = _Viewport.EffectiveBackground as GradientViewportBackground;
        Assert.That(effective, Is.Not.Null);
        Assert.That(effective.Color1, Is.EqualTo(GradientViewportBackground.DefaultDarkColor1));
        Assert.That(effective.Color2, Is.EqualTo(GradientViewportBackground.DefaultDarkColor2));
        Assert.That(effective.Method, Is.EqualTo(GradientViewportBackground.Methods.Vertical));
        Assert.That(ViewportBackgroundDefaults.BuiltIn.Color1, Is.EqualTo(GradientViewportBackground.DefaultDarkColor1));

        ViewportBackgroundDefaults.Variant = ViewportBackgroundDefaults.Variants.Light;
        effective = (GradientViewportBackground)_Viewport.EffectiveBackground;
        Assert.That(effective.Color1, Is.EqualTo(GradientViewportBackground.DefaultColor1));
        Assert.That(effective.Color2, Is.EqualTo(GradientViewportBackground.DefaultColor2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DarkVariantColorsMatchSpecification()
    {
        Assert.That(_ToBytes(GradientViewportBackground.DefaultDarkColor1), Is.EqualTo(new[] { 0x3A, 0x3F, 0x48 }));
        Assert.That(_ToBytes(GradientViewportBackground.DefaultDarkColor2), Is.EqualTo(new[] { 0x1D, 0x20, 0x25 }));

        static int[] _ToBytes(Color color) => [(int)System.Math.Round(color.Red * 255), (int)System.Math.Round(color.Green * 255), (int)System.Math.Round(color.Blue * 255)];
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UserDefaultOverridesDarkVariant()
    {
        ViewportBackgroundDefaults.Variant = ViewportBackgroundDefaults.Variants.Dark;
        ViewportBackgroundDefaults.SaveUserDefault(new ColorViewportBackground { Color = new Color(0.1f, 0.2f, 0.3f) });

        var effective = _Viewport.EffectiveBackground as ColorViewportBackground;
        Assert.That(effective, Is.Not.Null);
        Assert.That(effective.Color, Is.EqualTo(new Color(0.1f, 0.2f, 0.3f)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void VariantChangeRaisesEvent()
    {
        int count = 0;
        void Handler() => count++;
        ViewportBackgroundDefaults.Changed += Handler;
        try
        {
            ViewportBackgroundDefaults.Variant = ViewportBackgroundDefaults.Variants.Dark;
            ViewportBackgroundDefaults.Variant = ViewportBackgroundDefaults.Variants.Dark;
        }
        finally
        {
            ViewportBackgroundDefaults.Changed -= Handler;
        }

        Assert.That(count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Switching styles

    [Test]
    public void SwitchingFromUndefinedDoesNotChangeDefault()
    {
        var gradient = (GradientViewportBackground)_Viewport.SwitchBackground(typeof(GradientViewportBackground));
        Assert.That(_Viewport.Background, Is.SameAs(gradient));

        gradient.Color1 = new Color(1.0f, 0.0f, 0.0f);

        Assert.That(ViewportBackgroundDefaults.BuiltIn.Color1, Is.EqualTo(GradientViewportBackground.DefaultColor1));
        var defaultAgain = (GradientViewportBackground)ViewportBackgroundDefaults.Current;
        Assert.That(defaultAgain.Color1, Is.EqualTo(GradientViewportBackground.DefaultColor1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SwitchingSeedsFromCurrentBackground()
    {
        _Viewport.Background = new GradientViewportBackground
        {
            Color1 = new Color(0.1f, 0.2f, 0.3f),
            Color2 = new Color(0.4f, 0.5f, 0.6f)
        };

        var color = (ColorViewportBackground)_Viewport.SwitchBackground(typeof(ColorViewportBackground));
        Assert.That(color.Color, Is.EqualTo(new Color(0.1f, 0.2f, 0.3f)));

        var image = (ImageViewportBackground)_Viewport.SwitchBackground(typeof(ImageViewportBackground));
        Assert.That(image.Color, Is.EqualTo(new Color(0.1f, 0.2f, 0.3f)));
        Assert.That(image.ImageFilePath, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SwitchingToGradientSeedsFirstColor()
    {
        _Viewport.Background = new ColorViewportBackground { Color = new Color(0.1f, 0.2f, 0.3f) };

        var gradient = (GradientViewportBackground)_Viewport.SwitchBackground(typeof(GradientViewportBackground));
        Assert.That(gradient.Color1, Is.EqualTo(new Color(0.1f, 0.2f, 0.3f)));
        Assert.That(gradient.Color2, Is.EqualTo(GradientViewportBackground.DefaultColor2));
        Assert.That(gradient.Method, Is.EqualTo(GradientViewportBackground.Methods.Vertical));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SwitchingToGradientTakesSecondColorFromVariant()
    {
        ViewportBackgroundDefaults.Variant = ViewportBackgroundDefaults.Variants.Dark;
        _Viewport.Background = new ColorViewportBackground { Color = new Color(0.1f, 0.2f, 0.3f) };

        var gradient = (GradientViewportBackground)_Viewport.SwitchBackground(typeof(GradientViewportBackground));
        Assert.That(gradient.Color1, Is.EqualTo(new Color(0.1f, 0.2f, 0.3f)));
        Assert.That(gradient.Color2, Is.EqualTo(GradientViewportBackground.DefaultDarkColor2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SwitchingBackRestoresLastSettings()
    {
        var color = (ColorViewportBackground)_Viewport.SwitchBackground(typeof(ColorViewportBackground));
        color.Color = new Color(0.7f, 0.1f, 0.1f);

        var gradient = (GradientViewportBackground)_Viewport.SwitchBackground(typeof(GradientViewportBackground));
        gradient.Method = GradientViewportBackground.Methods.Horizontal;

        Assert.That(_Viewport.SwitchBackground(typeof(ColorViewportBackground)), Is.SameAs(color));
        Assert.That(color.Color, Is.EqualTo(new Color(0.7f, 0.1f, 0.1f)));
        Assert.That(_Viewport.SwitchBackground(typeof(GradientViewportBackground)), Is.SameAs(gradient));
        Assert.That(gradient.Method, Is.EqualTo(GradientViewportBackground.Methods.Horizontal));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ResetToDefaultKeepsCache()
    {
        var image = (ImageViewportBackground)_Viewport.SwitchBackground(typeof(ImageViewportBackground));
        image.ImageFilePath = @"C:\Images\Sky.png";

        _Viewport.Background = null;
        Assert.That(_Viewport.EffectiveBackground, Is.InstanceOf<GradientViewportBackground>());

        Assert.That(_Viewport.SwitchBackground(typeof(ImageViewportBackground)), Is.SameAs(image));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ViewportsHaveIndependentBackgrounds()
    {
        _SplitIntoTwoViewports();
        var first = Context.Current.Workspace.Viewports[0];
        var second = Context.Current.Workspace.Viewports[1];

        var color = (ColorViewportBackground)first.SwitchBackground(typeof(ColorViewportBackground));
        color.Color = new Color(0.7f, 0.1f, 0.1f);

        Assert.That(second.Background, Is.Null);
        Assert.That(second.EffectiveBackground, Is.InstanceOf<GradientViewportBackground>());

        // The other viewport has its own cache, so it does not reuse the background of the first
        var secondColor = (ColorViewportBackground)second.SwitchBackground(typeof(ColorViewportBackground));
        Assert.That(secondColor, Is.Not.SameAs(color));
        Assert.That(secondColor.Color, Is.EqualTo(GradientViewportBackground.DefaultColor1));
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Change notification

    [Test]
    public void ChangeInsideBackgroundIsForwarded()
    {
        var color = (ColorViewportBackground)_Viewport.SwitchBackground(typeof(ColorViewportBackground));
        Context.Current.Document.ResetUnsavedChanges();

        var changed = new List<string>();
        _Viewport.PropertyChanged += (_, e) => changed.Add(e.PropertyName);
        color.Color = new Color(0.5f, 0.5f, 0.5f);

        Assert.That(changed, Does.Contain(nameof(Viewport.Background)));
        Assert.That(Context.Current.Document.HasUnsavedChanges, Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void InactiveBackgroundIsNotForwarded()
    {
        var color = (ColorViewportBackground)_Viewport.SwitchBackground(typeof(ColorViewportBackground));
        _Viewport.SwitchBackground(typeof(GradientViewportBackground));

        var changed = new List<string>();
        _Viewport.PropertyChanged += (_, e) => changed.Add(e.PropertyName);
        color.Color = new Color(0.5f, 0.5f, 0.5f);

        Assert.That(changed, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SettingBackgroundMarksUnsaved()
    {
        Context.Current.Document.ResetUnsavedChanges();
        _Viewport.Background = new ColorViewportBackground();
        Assert.That(Context.Current.Document.HasUnsavedChanges, Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Clone

    [Test]
    public void CloneCopiesAllValues()
    {
        IViewportBackground[] backgrounds =
        [
            new ColorViewportBackground { Color = new Color(0.1f, 0.2f, 0.3f) },
            new GradientViewportBackground { Color1 = new Color(0.1f, 0.2f, 0.3f), Color2 = new Color(0.4f, 0.5f, 0.6f), Method = GradientViewportBackground.Methods.Elliptical },
            new ImageViewportBackground { ImageFilePath = @"C:\Images\Sky.png", FillMethod = ImageViewportBackground.FillMethods.Tiled, Color = new Color(0.1f, 0.2f, 0.3f) }
        ];

        foreach (var background in backgrounds)
        {
            var clone = background.Clone();
            Assert.That(clone, Is.Not.SameAs(background));
            Assert.That(clone.GetType(), Is.EqualTo(background.GetType()));
            Assert.That(Serializer.Serialize(clone), Is.EqualTo(Serializer.Serialize(background)));
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Serialization

    static IEnumerable<IViewportBackground> _SerializationCases()
    {
        yield return new ColorViewportBackground { Color = new Color(0.1f, 0.2f, 0.3f) };
        yield return new GradientViewportBackground { Color1 = new Color(0.1f, 0.2f, 0.3f), Color2 = new Color(0.4f, 0.5f, 0.6f), Method = GradientViewportBackground.Methods.BottomRightCorner };
        yield return new ImageViewportBackground { ImageFilePath = @"C:\Images\Sky.png", FillMethod = ImageViewportBackground.FillMethods.Centered, Color = new Color(0.1f, 0.2f, 0.3f) };
    }

    [TestCaseSource(nameof(_SerializationCases))]
    public void BackgroundSurvivesSaveAndLoad(IViewportBackground background)
    {
        _Viewport.Background = background;
        string expected = Serializer.Serialize(background);

        var model = _SaveAndLoad();

        var loaded = model.Workspaces.First().Viewports[0].Background;
        Assert.That(loaded, Is.Not.Null);
        Assert.That(loaded.GetType(), Is.EqualTo(background.GetType()));
        Assert.That(Serializer.Serialize(loaded), Is.EqualTo(expected));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UndefinedBackgroundStaysUndefined()
    {
        var model = _SaveAndLoad();
        Assert.That(model.Workspaces.First().Viewports[0].Background, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CacheIsNotSaved()
    {
        var image = (ImageViewportBackground)_Viewport.SwitchBackground(typeof(ImageViewportBackground));
        image.ImageFilePath = @"C:\Images\Sky.png";
        _Viewport.SwitchBackground(typeof(ColorViewportBackground));

        string serialized = Serializer.Serialize(Context.Current.Document, new SerializationContext());
        Assert.That(serialized, Does.Not.Contain("Sky.png"));

        var model = Serializer.Deserialize<Model>(serialized, new SerializationContext());
        var viewport = model.Workspaces.First().Viewports[0];
        Assert.That(viewport.Background, Is.InstanceOf<ColorViewportBackground>());

        var newImage = (ImageViewportBackground)viewport.SwitchBackground(typeof(ImageViewportBackground));
        Assert.That(newImage.ImageFilePath, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EachViewportSavesItsOwnBackground()
    {
        _SplitIntoTwoViewports();
        Context.Current.Workspace.Viewports[0].Background = new ColorViewportBackground { Color = new Color(0.1f, 0.2f, 0.3f) };

        var model = _SaveAndLoad();

        var viewports = model.Workspaces.First().Viewports;
        Assert.That(viewports, Has.Count.EqualTo(2));
        Assert.That(((ColorViewportBackground)viewports[0].Background).Color, Is.EqualTo(new Color(0.1f, 0.2f, 0.3f)));
        Assert.That(viewports[1].Background, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LoadingDoesNotMarkUnsaved()
    {
        _Viewport.Background = new ColorViewportBackground();
        var model = _SaveAndLoad();
        Assert.That(model.HasUnsavedChanges, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    static void _SplitIntoTwoViewports()
    {
        Context.Current.Workspace.ViewportLayout = new ViewportHorizontalSplitFrame
        {
            TopFrame = new ViewportContentFrame { ViewportIndex = 0 },
            BottomFrame = new ViewportContentFrame { ViewportIndex = 1 }
        };
    }

    //--------------------------------------------------------------------------------------------------

    static Model _SaveAndLoad()
    {
        string serialized = Serializer.Serialize(Context.Current.Document, new SerializationContext());
        return Serializer.Deserialize<Model>(serialized, new SerializationContext());
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}
