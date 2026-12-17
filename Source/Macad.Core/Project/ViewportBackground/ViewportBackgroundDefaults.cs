using System;
using Macad.Common;

namespace Macad.Core;

/// <summary>
/// The background used by viewports which do not define their own: the user default if one is saved,
/// otherwise the built-in default, a <see cref="GradientViewportBackground"/> in the colors of the
/// selected <see cref="Variant"/>.
/// </summary>
public static class ViewportBackgroundDefaults
{
    /// <summary>
    /// The look of the built-in default, matching the application theme.
    /// </summary>
    public enum Variants
    {
        Light,
        Dark
    }

    //--------------------------------------------------------------------------------------------------

    public const string LocalSettingsName = "ViewportBackground";

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// A new instance of the built-in default.
    /// </summary>
    public static GradientViewportBackground BuiltIn => (GradientViewportBackground)_BuiltIn.Clone();

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The variant of the built-in default, <see cref="Variants.Light"/> unless set otherwise.
    /// </summary>
    public static Variants Variant
    {
        get { return _Variant; }
        set
        {
            if (_Variant == value)
                return;

            _Variant = value;
            _BuiltIn = _CreateBuiltIn(value);
            Changed?.Invoke();
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The default in effect. The instance is shared, so it must not be changed; clone it before editing.
    /// </summary>
    public static IViewportBackground Current => _GetUserDefault() ?? _BuiltIn;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether the user has saved an own default.
    /// </summary>
    public static bool HasUserDefault => _GetUserDefault() != null;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Raised when the user default is saved or cleared, or the variant of the built-in default changes.
    /// </summary>
    public static event Action Changed;

    //--------------------------------------------------------------------------------------------------

    static Variants _Variant = Variants.Light;
    static GradientViewportBackground _BuiltIn = _CreateBuiltIn(Variants.Light);
    static IViewportBackground _UserDefault;
    // Weak, the context must not be kept alive by this cache
    static readonly WeakReference<CoreContext> _UserDefaultContext = new(null);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Saves a copy of the background as the user default in the local settings.
    /// </summary>
    public static void SaveUserDefault(IViewportBackground background)
    {
        var context = CoreContext.Current;
        _UserDefault = background?.Clone();
        _UserDefaultContext.SetTarget(context);
        context?.SaveLocalSettings(LocalSettingsName, _UserDefault);
        Changed?.Invoke();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Removes the user default, the built-in default is used again.
    /// </summary>
    public static void ClearUserDefault()
    {
        SaveUserDefault(null);
    }

    //--------------------------------------------------------------------------------------------------

    static GradientViewportBackground _CreateBuiltIn(Variants variant)
    {
        return variant == Variants.Dark
            ? new GradientViewportBackground
            {
                Color1 = GradientViewportBackground.DefaultDarkColor1,
                Color2 = GradientViewportBackground.DefaultDarkColor2
            }
            : new GradientViewportBackground();
    }

    //--------------------------------------------------------------------------------------------------

    static IViewportBackground _GetUserDefault()
    {
        var context = CoreContext.Current;
        if (!_UserDefaultContext.TryGetTarget(out var cachedContext) || cachedContext != context)
        {
            _UserDefaultContext.SetTarget(context);
            _UserDefault = context?.LoadLocalSettings<IViewportBackground>(LocalSettingsName);
        }
        return _UserDefault;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates a background of the given type, taking over what fits from another one.
    /// </summary>
    public static IViewportBackground Create(Type type, IViewportBackground seed)
    {
        Color? seedColor = seed switch
        {
            ColorViewportBackground color => color.Color,
            GradientViewportBackground gradient => gradient.Color1,
            ImageViewportBackground image => image.Color,
            _ => null
        };

        if (type == typeof(ColorViewportBackground))
        {
            var background = new ColorViewportBackground();
            if (seedColor.HasValue)
                background.Color = seedColor.Value;
            return background;
        }

        if (type == typeof(GradientViewportBackground))
        {
            // Start from the built-in default, so the second color matches the theme
            var background = BuiltIn;
            if (seedColor.HasValue)
                background.Color1 = seedColor.Value;
            return background;
        }

        if (type == typeof(ImageViewportBackground))
        {
            var background = new ImageViewportBackground();
            if (seedColor.HasValue)
                background.Color = seedColor.Value;
            return background;
        }

        throw new ArgumentException($"Unknown viewport background type {type?.Name}.", nameof(type));
    }
}
