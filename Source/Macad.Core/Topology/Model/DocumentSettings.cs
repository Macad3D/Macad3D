using System;
using System.IO;
using Macad.Common;
using Macad.Common.Serialization;

namespace Macad.Core.Topology;

/// <summary>
/// Settings saved with a document: its description, its Scale, and the units and resolutions of its lengths.
/// A length group left undefined (null) uses the application default from <see cref="UnitsParameterSet"/>.
/// </summary>
/// <remarks>
/// Stored as its own entry in the model file, so it can be read without loading the model
/// (see docs/adr/0002-document-settings-separate-file-entry.md). Not an Entity: changes are not undoable,
/// they only mark the document as unsaved.
/// </remarks>
[SerializeType]
public sealed class DocumentSettings : BaseObject
{
    /// <summary>
    /// The name of the entry in the model file.
    /// </summary>
    public const string FileEntryName = "DocumentSettings";

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    public string Description
    {
        get { return _Description; }
        set
        {
            value ??= "";
            if (_Description == value)
                return;

            _Description = value;
            _OnChanged();
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The ratio original : model (87 means 1:87; below 1 is an enlargement), or null if the document has no scale.
    /// </summary>
    [SerializeMember]
    public double? Scale
    {
        get { return _Scale; }
        set
        {
            if (value.HasValue && !(value.Value > 0 && !double.IsInfinity(value.Value)))
                throw new ArgumentOutOfRangeException(nameof(value), "The scale must be a positive number.");
            if (_Scale == value)
                return;

            _Scale = value;
            if (!value.HasValue && _Model != null)
            {
                // Without a scale there is no original size: views go back to model size
                foreach (var workspace in _Model.Workspaces)
                {
                    workspace.DisplayMode = DisplayMode.Model;
                }
            }
            _OnChanged();
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Unit and resolution of model sizes, or null to use the application default.
    /// </summary>
    [SerializeMember]
    public LengthSettings ModelLength
    {
        get { return _ModelLength; }
        set
        {
            if (value != null && !value.IsValidForModelSize)
                throw new ArgumentException($"Invalid model length settings: {value}.", nameof(value));
            if (_ModelLength == value)
                return;

            _ModelLength = value;
            _OnChanged();
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Unit and resolution of original sizes, or null to use the application default.
    /// </summary>
    [SerializeMember]
    public LengthSettings OriginalLength
    {
        get { return _OriginalLength; }
        set
        {
            if (value != null && !value.IsValidForOriginalSize)
                throw new ArgumentException($"Invalid original length settings: {value}.", nameof(value));
            if (_OriginalLength == value)
                return;

            _OriginalLength = value;
            _OnChanged();
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Raised after any setting changed.
    /// </summary>
    public event EventHandler Changed;

    //--------------------------------------------------------------------------------------------------

    string _Description = "";
    double? _Scale;
    LengthSettings _ModelLength;
    LengthSettings _OriginalLength;
    Model _Model;

    //--------------------------------------------------------------------------------------------------

    public DocumentSettings()
    {
    }

    //--------------------------------------------------------------------------------------------------

    internal void SetModel(Model model)
    {
        _Model = model;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Defines the model length group with this unit. The resolution is reset to the default of the unit.
    /// </summary>
    public void SetModelLengthUnit(LengthUnit unit)
    {
        ModelLength = new LengthSettings(unit, LengthSettings.DefaultResolution(unit));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Defines the original length group with this unit. The resolution is reset to Auto.
    /// </summary>
    public void SetOriginalLengthUnit(LengthUnit unit)
    {
        OriginalLength = new LengthSettings(unit, Resolution.Auto);
    }

    //--------------------------------------------------------------------------------------------------

    void _OnChanged([System.Runtime.CompilerServices.CallerMemberName] string propertyName = null)
    {
        RaisePropertyChanged(propertyName);
        _Model?.MarkAsUnsaved();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    #region File I/O

    /// <summary>
    /// Reads the settings entry. Returns empty settings if the entry is missing (files written before
    /// document settings existed) or damaged; a damaged entry must not prevent loading the model.
    /// </summary>
    internal static DocumentSettings Read(FileSystem fileSystem)
    {
        try
        {
            return _ReadEntry(fileSystem) ?? new DocumentSettings();
        }
        catch (Exception e)
        {
            Messages.Exception("The document settings cannot be read, the defaults are used.", e);
            return new DocumentSettings();
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Reads the settings entry, or returns null if there is none. Throws if the entry or file can't be read.
    /// </summary>
    static DocumentSettings _ReadEntry(FileSystem fileSystem)
    {
        var context = new SerializationContext(SerializationScope.Storage);
        var settings = fileSystem.Deserialize<DocumentSettings>(FileEntryName, context, null);
        if (settings != null && context.HasErrors)
        {
            Messages.Warning("The document settings were partially read and may be incomplete.", string.Join("\n", context.Errors));
        }
        return settings;
    }

    //--------------------------------------------------------------------------------------------------

    internal bool Write(FileSystem fileSystem, Version version)
    {
        var context = new SerializationContext(SerializationScope.Storage)
        {
            Version = version
        };
        return fileSystem.Serialize(FileEntryName, this, context);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Reads the settings of a model file without loading the model.
    /// Returns empty settings if the file has none, and null if the file can't be read.
    /// </summary>
    public static DocumentSettings ReadFromFile(string filePath)
    {
        if (!File.Exists(filePath))
            return null;

        try
        {
            using FileSystem fileSystem = new(filePath);
            return _ReadEntry(fileSystem) ?? new DocumentSettings();
        }
        catch (Exception e)
        {
            Messages.Exception($"The document settings of {filePath} cannot be read.", e);
            return null;
        }
    }

    #endregion
}
