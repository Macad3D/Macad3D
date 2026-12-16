using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using Macad.Common.Interop;
using Macad.Core;
using Macad.Interaction.Dialogs;
using Macad.Interaction.Visual;
using Macad.Presentation;

namespace Macad.Interaction.Panels;

/// <summary>
/// Edits the background of the active viewport. Shown as drop down content in the ribbon.
/// </summary>
public partial class ViewportBackgroundPanel : UserControl, INotifyPropertyChanged
{
    #region Properties

    /// <summary>
    /// The edited background. If the viewport has none, this is a copy of the default,
    /// which becomes the background of the viewport with the first change.
    /// </summary>
    public IViewportBackground EditedBackground
    {
        get => _Background;
        private set
        {
            if (_Background == value)
                return;

            _Background = value;
            RaisePropertyChanged();
            RaisePropertyChanged(nameof(BackgroundStyle));
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Name of the style of the edited background, for the style buttons.
    /// </summary>
    public string BackgroundStyle => _Background switch
    {
        ColorViewportBackground => "Color",
        GradientViewportBackground => "Gradient",
        ImageViewportBackground => "Image",
        _ => null
    };

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The gradient directions with their display names.
    /// </summary>
    public static KeyValuePair<GradientViewportBackground.Methods, string>[] GradientMethods { get; } =
    [
        new(GradientViewportBackground.Methods.Vertical, "Top to Bottom"),
        new(GradientViewportBackground.Methods.Horizontal, "Left to Right"),
        new(GradientViewportBackground.Methods.DiagonalFromTopLeft, "Top-Left to Bottom-Right"),
        new(GradientViewportBackground.Methods.DiagonalFromTopRight, "Top-Right to Bottom-Left"),
        new(GradientViewportBackground.Methods.TopLeftCorner, "Top-Left Corner"),
        new(GradientViewportBackground.Methods.TopRightCorner, "Top-Right Corner"),
        new(GradientViewportBackground.Methods.BottomRightCorner, "Bottom-Right Corner"),
        new(GradientViewportBackground.Methods.BottomLeftCorner, "Bottom-Left Corner"),
        new(GradientViewportBackground.Methods.Elliptical, "Center to Border"),
    ];

    //--------------------------------------------------------------------------------------------------

    public ICommand SwitchStyleCommand { get; }
    public ICommand LoadImageCommand { get; }
    public ICommand SetFillMethodCommand { get; }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Member

    IViewportBackground _Background;
    IViewportBackground _PendingDefaultCopy;
    IViewportBackground _AssignedInPickerSession;
    Viewport _Viewport;

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Initialization

    public ViewportBackgroundPanel()
    {
        SwitchStyleCommand = new RelayCommand<string>(_SwitchStyle);
        LoadImageCommand = new RelayCommand(_LoadImage);
        SetFillMethodCommand = new RelayCommand<ImageViewportBackground.FillMethods>(_SetFillMethod);

        InitializeComponent();

        IsVisibleChanged += _IsVisibleChanged;
        AddHandler(ColorPicker.PickerSessionEndedEvent, new EventHandler<PickerSessionEndedEventArgs>(_ColorPicker_PickerSessionEnded));
    }

    //--------------------------------------------------------------------------------------------------

    void _IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (IsVisible)
        {
            InteractiveContext.Current.PropertyChanged += _Context_PropertyChanged;
            ViewportBackgroundDefaults.Changed += _ViewportBackgroundDefaults_Changed;
            _Attach();
        }
        else
        {
            InteractiveContext.Current.PropertyChanged -= _Context_PropertyChanged;
            ViewportBackgroundDefaults.Changed -= _ViewportBackgroundDefaults_Changed;
            _Detach();
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _Context_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        // Another document was opened or another viewport activated while the panel is shown
        if (e.PropertyName is nameof(InteractiveContext.WorkspaceController) or nameof(InteractiveContext.ViewportController))
        {
            _Attach();
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _ViewportBackgroundDefaults_Changed()
    {
        // Show the new default, if the viewport follows it
        _SetPendingDefaultCopy(null);
        _UpdateBackground();
    }

    //--------------------------------------------------------------------------------------------------

    void _Attach()
    {
        _Detach();

        _Viewport = InteractiveContext.Current?.ViewportController?.Viewport;
        if (_Viewport == null)
        {
            EditedBackground = null;
            return;
        }

        _Viewport.PropertyChanged += _Viewport_PropertyChanged;
        _UpdateBackground();
    }

    //--------------------------------------------------------------------------------------------------

    void _Detach()
    {
        _SetPendingDefaultCopy(null);
        _AssignedInPickerSession = null;
        if (_Viewport == null)
            return;

        _Viewport.PropertyChanged -= _Viewport_PropertyChanged;
        _Viewport = null;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Background

    void _UpdateBackground()
    {
        if (_Viewport == null)
        {
            EditedBackground = null;
            return;
        }

        if (_Viewport.Background != null)
        {
            _SetPendingDefaultCopy(null);
            EditedBackground = _Viewport.Background;
            return;
        }

        // The default must not be changed, so edit a copy, which is assigned with the first change
        if (_PendingDefaultCopy == null || _PendingDefaultCopy.GetType() != _Viewport.EffectiveBackground.GetType())
        {
            _SetPendingDefaultCopy(_Viewport.EffectiveBackground.Clone());
        }
        EditedBackground = _PendingDefaultCopy;
    }

    //--------------------------------------------------------------------------------------------------

    void _SetPendingDefaultCopy(IViewportBackground copy)
    {
        if (_PendingDefaultCopy != null)
            _PendingDefaultCopy.PropertyChanged -= _PendingDefaultCopy_PropertyChanged;

        _PendingDefaultCopy = copy;

        if (_PendingDefaultCopy != null)
            _PendingDefaultCopy.PropertyChanged += _PendingDefaultCopy_PropertyChanged;
    }

    //--------------------------------------------------------------------------------------------------

    void _PendingDefaultCopy_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        var copy = _PendingDefaultCopy;
        _SetPendingDefaultCopy(null);
        if (_Viewport != null)
        {
            // A color picker previews live, remember the copy to withdraw it if the picker is reverted
            _AssignedInPickerSession = _IsColorPickerOpen(this) ? copy : null;
            _Viewport.Background = copy;
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _ColorPicker_PickerSessionEnded(object sender, PickerSessionEndedEventArgs e)
    {
        var assigned = _AssignedInPickerSession;
        _AssignedInPickerSession = null;

        if (assigned != null && !e.IsChanged && _Viewport?.Background == assigned)
        {
            // Nothing was chosen, so the viewport follows the default again
            _Viewport.Background = null;
        }
    }

    //--------------------------------------------------------------------------------------------------

    static bool _IsColorPickerOpen(DependencyObject element)
    {
        if (element is ColorPicker { IsDropDownOpen: true })
            return true;

        int count = VisualTreeHelper.GetChildrenCount(element);
        for (int i = 0; i < count; i++)
        {
            if (_IsColorPickerOpen(VisualTreeHelper.GetChild(element, i)))
                return true;
        }
        return false;
    }

    //--------------------------------------------------------------------------------------------------

    void _Viewport_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Viewport.Background))
        {
            _UpdateBackground();
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _SwitchStyle(string style)
    {
        Type type = style switch
        {
            "Color" => typeof(ColorViewportBackground),
            "Gradient" => typeof(GradientViewportBackground),
            "Image" => typeof(ImageViewportBackground),
            _ => null
        };
        if (type == null || _Viewport == null)
            return;

        _Viewport.SwitchBackground(type);
    }

    //--------------------------------------------------------------------------------------------------

    void _LoadImage()
    {
        if (_Background is not ImageViewportBackground image || _Viewport == null)
            return;

        FileDialogResult result;
        bool wasTopmost = _SetOverlayTopmost(false);
        try
        {
            result = InteractiveContext.Current.Dialogs.AskOpenFile(new FileDialogOptions
            {
                Filter = ImageCache.FileDialogFilter,
                FilterIndex = 1
            });
        }
        finally
        {
            if (wasTopmost)
                _SetOverlayTopmost(true);
        }
        if (result == null)
            return;

        if (image.ImageFilePath == result.FileName)
        {
            // The same file again, it may have been changed meanwhile
            InteractiveContext.Current.WorkspaceController?.GetViewportController(_Viewport)?.UpdateBackground(reloadImage: true);
            return;
        }
        image.ImageFilePath = result.FileName;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The panel is shown in a popup, which is a topmost window and would cover a dialog.
    /// Takes the popup out of the topmost band, or puts it back.
    /// </summary>
    /// <returns>True if the popup was topmost before.</returns>
    bool _SetOverlayTopmost(bool topmost)
    {
        if (PresentationSource.FromVisual(this) is not HwndSource source)
            return false;

        var handle = new HandleRef(this, source.Handle);
        bool wasTopmost = (Win32Api.GetWindowLong(handle, Win32Api.GWL_EXSTYLE) & Win32Api.WS_EX_TOPMOST) != 0;
        if (wasTopmost != topmost)
        {
            const uint flags = Win32Api.SWP_NOMOVE | Win32Api.SWP_NOSIZE | Win32Api.SWP_NOACTIVATE;
            Win32Api.SetWindowPos(handle, new HandleRef(null, topmost ? Win32Api.HWND_TOPMOST : Win32Api.HWND_NOTOPMOST),
                                  0, 0, 0, 0, flags);
        }
        return wasTopmost;
    }

    //--------------------------------------------------------------------------------------------------

    void _SetFillMethod(ImageViewportBackground.FillMethods fillMethod)
    {
        if (_Background is not ImageViewportBackground image)
            return;

        image.FillMethod = fillMethod;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region INotifyPropertyChanged

    public event PropertyChangedEventHandler PropertyChanged;

    void RaisePropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}
