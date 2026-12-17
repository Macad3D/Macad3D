using System;
using System.ComponentModel;
using System.Globalization;
using Macad.Common;
using Macad.Core;
using Macad.Core.Topology;

namespace Macad.Interaction.Panels;

/// <summary>
/// The state shown by the scale chip in the status bar and the scale menus: the scale of the active
/// document and the display mode of the active workspace.
/// </summary>
public sealed class ScaleIndicatorModel : BaseObject, IDisposable
{
    /// <summary>
    /// The instance used by the main window.
    /// </summary>
    public static ScaleIndicatorModel Instance
    {
        get { return _Instance ??= new ScaleIndicatorModel(); }
    }

    static ScaleIndicatorModel _Instance;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// True if the active document has a scale.
    /// </summary>
    public bool HasScale
    {
        get { return _Settings?.Scale.HasValue ?? false; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The scale like <c>1:87</c>, or an empty string without a scale.
    /// </summary>
    public string ScaleText
    {
        get { return _Settings?.Scale is { } scale ? "1:" + scale.ToString("0.####", CultureInfo.InvariantCulture) : ""; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The header of the scale menu: <c>Scale 1:87</c> or <c>No scale set</c>.
    /// </summary>
    public string MenuHeader
    {
        get { return HasScale ? "Scale " + ScaleText : "No scale set"; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// True if lengths are shown at original size. Never true without a scale.
    /// </summary>
    public bool IsOriginal
    {
        get { return HasScale && _Workspace?.DisplayMode == DisplayMode.Original; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The tooltip of the chip, as rich text.
    /// </summary>
    public string ToolTipText
    {
        get
        {
            if (!HasScale)
                return "";

            string shortcut = InteractiveContext.Current?.ShortcutHandler.GetShortcutForCommand(WorkspaceCommands.ToggleDisplayMode, null);
            string shortcutText = shortcut.IsNullOrEmpty() ? "" : $" `k:{shortcut}`";
            return $"__Scale {ScaleText}__\n"
                   + $"Showing {(IsOriginal ? "original" : "model")} sizes.\n"
                   + $"`m:Left`{shortcutText} Toggle model / original\n"
                   + "`m:Right` Options";
        }
    }

    //--------------------------------------------------------------------------------------------------

    readonly InteractiveContext _Context;
    DocumentSettings _Settings;
    Workspace _Workspace;

    //--------------------------------------------------------------------------------------------------

    public ScaleIndicatorModel()
    {
        _Context = InteractiveContext.Current;
        if (_Context != null)
        {
            _Context.PropertyChanged += _Context_PropertyChanged;
        }
        _Attach();
    }

    //--------------------------------------------------------------------------------------------------

    public void Dispose()
    {
        if (_Context != null)
        {
            _Context.PropertyChanged -= _Context_PropertyChanged;
        }
        _AttachSettings(null);
        _AttachWorkspace(null);
        if (_Instance == this)
        {
            _Instance = null;
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _Attach()
    {
        _AttachSettings(_Context?.Document?.Settings);
        _AttachWorkspace(_Context?.Workspace);
        _RaiseAllChanged();
    }

    //--------------------------------------------------------------------------------------------------

    void _AttachSettings(DocumentSettings settings)
    {
        if (_Settings == settings)
            return;
        if (_Settings != null)
            _Settings.PropertyChanged -= _Settings_PropertyChanged;
        _Settings = settings;
        if (_Settings != null)
            _Settings.PropertyChanged += _Settings_PropertyChanged;
    }

    //--------------------------------------------------------------------------------------------------

    void _AttachWorkspace(Workspace workspace)
    {
        if (_Workspace == workspace)
            return;
        if (_Workspace != null)
            _Workspace.PropertyChanged -= _Workspace_PropertyChanged;
        _Workspace = workspace;
        if (_Workspace != null)
            _Workspace.PropertyChanged += _Workspace_PropertyChanged;
    }

    //--------------------------------------------------------------------------------------------------

    void _Context_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(InteractiveContext.Document) or nameof(InteractiveContext.Workspace))
        {
            _Attach();
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _Settings_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(DocumentSettings.Scale))
        {
            _RaiseAllChanged();
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _Workspace_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Workspace.DisplayMode))
        {
            _RaiseAllChanged();
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _RaiseAllChanged()
    {
        RaisePropertyChanged(nameof(HasScale));
        RaisePropertyChanged(nameof(ScaleText));
        RaisePropertyChanged(nameof(MenuHeader));
        RaisePropertyChanged(nameof(IsOriginal));
        RaisePropertyChanged(nameof(ToolTipText));
    }
}
