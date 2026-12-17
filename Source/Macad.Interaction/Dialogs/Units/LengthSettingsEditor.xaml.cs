using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Macad.Common;

namespace Macad.Interaction.Dialogs;

/// <summary>
/// Edits a length group: its unit and its resolution. Choosing another unit resets the resolution
/// (see <see cref="LengthSettingsOptions.ForUnit"/>).
/// </summary>
public partial class LengthSettingsEditor : UserControl
{
    public static readonly DependencyProperty SettingsProperty = DependencyProperty.Register(
        nameof(Settings), typeof(LengthSettings), typeof(LengthSettingsEditor),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, _OnPropertyChanged));

    public LengthSettings Settings
    {
        get { return (LengthSettings)GetValue(SettingsProperty); }
        set { SetValue(SettingsProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public static readonly DependencyProperty GroupKindProperty = DependencyProperty.Register(
        nameof(GroupKind), typeof(LengthGroupKind), typeof(LengthSettingsEditor),
        new PropertyMetadata(LengthGroupKind.Model, _OnPropertyChanged));

    public LengthGroupKind GroupKind
    {
        get { return (LengthGroupKind)GetValue(GroupKindProperty); }
        set { SetValue(GroupKindProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    bool _IsPopulating;

    //--------------------------------------------------------------------------------------------------

    public LengthSettingsEditor()
    {
        InitializeComponent();
        _Populate();
    }

    //--------------------------------------------------------------------------------------------------

    static void _OnPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        (d as LengthSettingsEditor)?._Populate();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Fills both lists for the group kind and selects the entries of <see cref="Settings"/>.
    /// </summary>
    void _Populate()
    {
        if (UnitBox == null)
            return; // Not initialized yet

        _IsPopulating = true;
        try
        {
            var settings = Settings;
            var units = LengthSettingsOptions.GetUnits();
            UnitBox.ItemsSource = units;
            UnitBox.SelectedItem = units.FirstOrDefault(option => settings != null && option.Value == settings.Unit);

            if (settings == null)
            {
                ResolutionBox.ItemsSource = null;
                return;
            }

            var resolutions = LengthSettingsOptions.GetResolutions(GroupKind, settings.Unit).ToList();
            var selected = resolutions.FirstOrDefault(option => option.Value == settings.Resolution);
            if (selected == null)
            {
                // A resolution that is not offered, e.g. from a file or another version: keep it selectable
                selected = new LengthOption<Resolution>(settings.Resolution, LengthSettingsOptions.ResolutionLabel(settings.Unit, settings.Resolution));
                resolutions.Insert(0, selected);
            }
            ResolutionBox.ItemsSource = resolutions;
            ResolutionBox.SelectedItem = selected;
        }
        finally
        {
            _IsPopulating = false;
        }
    }

    //--------------------------------------------------------------------------------------------------

    void UnitBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_IsPopulating || UnitBox.SelectedItem is not LengthOption<LengthUnit> option)
            return;
        if (Settings?.Unit == option.Value)
            return;

        Settings = LengthSettingsOptions.ForUnit(GroupKind, option.Value);
    }

    //--------------------------------------------------------------------------------------------------

    void ResolutionBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_IsPopulating || ResolutionBox.SelectedItem is not LengthOption<Resolution> option || Settings == null)
            return;
        if (Settings.Resolution == option.Value)
            return;

        Settings = new LengthSettings(Settings.Unit, option.Value);
    }
}
