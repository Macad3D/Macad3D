using System;
using Macad.Common;

namespace Macad.Core;

/// <summary>
/// The background used by viewports which do not define their own: the user default if one is saved,
/// otherwise the built-in default, a <see cref="GradientViewportBackground"/> with its default values.
/// </summary>
public static class ViewportBackgroundDefaults
{
    public const string LocalSettingsName = "ViewportBackground";

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// A new instance of the built-in default.
    /// </summary>
    public static GradientViewportBackground BuiltIn => new();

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
    /// Raised when the user default is saved or cleared.
    /// </summary>
    public static event Action Changed;

    //--------------------------------------------------------------------------------------------------

    static readonly GradientViewportBackground _BuiltIn = new();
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
            var background = new GradientViewportBackground();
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
