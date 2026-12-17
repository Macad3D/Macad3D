using Macad.Common;
using Macad.Core;
using Macad.Core.Topology;

namespace Macad.Interaction.Dialogs;

/// <summary>
/// The state of the Document Settings dialog. It edits a copy; <see cref="Apply"/> writes it to the
/// document settings, so Cancel changes nothing.
/// </summary>
public sealed class DocumentSettingsDialogModel : BaseObject
{
    #region Properties

    public string Description
    {
        get { return _Description; }
        set
        {
            if (_Description != value)
            {
                _Description = value;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The ratio original : model as entered: 87 for 1:87, 22.5, or 0.5 for an enlargement.
    /// 1 is 1:1, which is no scale. Zero and negative values are invalid.
    /// </summary>
    public double ScaleValue
    {
        get { return _ScaleValue; }
        set
        {
            if (_ScaleValue != value)
            {
                _ScaleValue = value;
                RaisePropertyChanged();
                _UpdateScale();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The scale from <see cref="ScaleValue"/>, or null for 1:1 or an invalid value.
    /// </summary>
    public double? Scale { get; private set; }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// True if <see cref="ScaleValue"/> is not a positive number.
    /// </summary>
    public bool IsScaleInvalid { get; private set; }

    //--------------------------------------------------------------------------------------------------

    public bool HasScale => Scale.HasValue;

    //--------------------------------------------------------------------------------------------------

    public bool CanApply => !IsScaleInvalid;

    //--------------------------------------------------------------------------------------------------

    public bool ModelLengthUsesDefault
    {
        get { return _ModelLengthUsesDefault; }
        set
        {
            if (_ModelLengthUsesDefault != value)
            {
                _ModelLengthUsesDefault = value;
                RaisePropertyChanged();
                RaisePropertyChanged(nameof(ModelLengthIsOwn));
                _UpdateAutoInfo();
            }
        }
    }

    public bool ModelLengthIsOwn
    {
        get { return !ModelLengthUsesDefault; }
        set { ModelLengthUsesDefault = !value; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The model length group of the document, used if <see cref="ModelLengthUsesDefault"/> is false.
    /// </summary>
    public LengthSettings ModelLength
    {
        get { return _ModelLength; }
        set
        {
            if (value != null && _ModelLength != value)
            {
                _ModelLength = value;
                RaisePropertyChanged();
                _UpdateAutoInfo();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    public bool OriginalLengthUsesDefault
    {
        get { return _OriginalLengthUsesDefault; }
        set
        {
            if (_OriginalLengthUsesDefault != value)
            {
                _OriginalLengthUsesDefault = value;
                RaisePropertyChanged();
                RaisePropertyChanged(nameof(OriginalLengthIsOwn));
                _UpdateAutoInfo();
            }
        }
    }

    public bool OriginalLengthIsOwn
    {
        get { return !OriginalLengthUsesDefault; }
        set { OriginalLengthUsesDefault = !value; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The original length group of the document, used if <see cref="OriginalLengthUsesDefault"/> is false.
    /// </summary>
    public LengthSettings OriginalLength
    {
        get { return _OriginalLength; }
        set
        {
            if (value != null && _OriginalLength != value)
            {
                _OriginalLength = value;
                RaisePropertyChanged();
                _UpdateAutoInfo();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The default groups from the preferences, as text, like <c>mm, 0.01 mm</c>.
    /// </summary>
    public string ModelLengthDefaultText => LengthSettingsOptions.SettingsLabel(_Defaults.ModelLength);
    public string OriginalLengthDefaultText => LengthSettingsOptions.SettingsLabel(_Defaults.OriginalLength);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// If the effective original resolution is Auto: the step it currently gives, like <c>Auto: 0.0005 m</c>.
    /// </summary>
    public string OriginalAutoInfo
    {
        get { return _OriginalAutoInfo; }
        private set
        {
            if (_OriginalAutoInfo != value)
            {
                _OriginalAutoInfo = value;
                RaisePropertyChanged();
            }
        }
    }

    #endregion

    #region Fields and n'tor

    readonly DocumentSettings _Settings;
    readonly UnitsParameterSet _Defaults;
    string _Description;
    double _ScaleValue;
    bool _ModelLengthUsesDefault;
    LengthSettings _ModelLength;
    bool _OriginalLengthUsesDefault;
    LengthSettings _OriginalLength;
    string _OriginalAutoInfo;

    //--------------------------------------------------------------------------------------------------

    public DocumentSettingsDialogModel(DocumentSettings settings, UnitsParameterSet defaults)
    {
        _Settings = settings;
        _Defaults = defaults;

        _Description = settings.Description;
        _ScaleValue = settings.Scale ?? 1.0;
        _ModelLengthUsesDefault = settings.ModelLength == null;
        _ModelLength = settings.ModelLength ?? defaults.ModelLength;
        _OriginalLengthUsesDefault = settings.OriginalLength == null;
        _OriginalLength = settings.OriginalLength ?? defaults.OriginalLength;

        _UpdateScale();
    }

    #endregion

    #region Logic

    /// <summary>
    /// Writes the edited values to the document settings. Does nothing if <see cref="CanApply"/> is false.
    /// </summary>
    public bool Apply()
    {
        if (!CanApply)
            return false;

        _Settings.Description = Description ?? "";
        _Settings.Scale = Scale;
        _Settings.ModelLength = ModelLengthUsesDefault ? null : ModelLength;
        _Settings.OriginalLength = OriginalLengthUsesDefault ? null : OriginalLength;
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateScale()
    {
        IsScaleInvalid = !(_ScaleValue > 0) || !double.IsFinite(_ScaleValue);
        Scale = IsScaleInvalid || _ScaleValue == 1.0 ? null : _ScaleValue; // 1:1 is unscaled

        RaisePropertyChanged(nameof(Scale));
        RaisePropertyChanged(nameof(IsScaleInvalid));
        RaisePropertyChanged(nameof(HasScale));
        RaisePropertyChanged(nameof(CanApply));
        _UpdateAutoInfo();
    }

    //--------------------------------------------------------------------------------------------------

    void _UpdateAutoInfo()
    {
        var original = OriginalLengthUsesDefault ? _Defaults.OriginalLength : OriginalLength;
        if (!Scale.HasValue || original == null || original.Resolution.Kind != ResolutionKind.Auto)
        {
            OriginalAutoInfo = null;
            return;
        }

        var model = ModelLengthUsesDefault ? _Defaults.ModelLength : ModelLength;
        if (model == null || !model.IsValidForModelSize || !original.IsValidForOriginalSize)
        {
            OriginalAutoInfo = null;
            return;
        }

        var resolution = UnitSettings.AutoResolution(model, original.Unit, Scale.Value);
        OriginalAutoInfo = "Auto: " + LengthSettingsOptions.ResolutionLabel(original.Unit, resolution);
    }

    #endregion
}
