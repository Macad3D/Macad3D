using System;
using System.ComponentModel;
using Macad.Common;
using Macad.Core.Topology;

namespace Macad.Core;

/// <summary>
/// Builds the effective <see cref="UnitSettings"/> and assigns <see cref="UnitSettings.Current"/> whenever
/// one of its inputs changes: the active document, its document settings, the <see cref="UnitsParameterSet"/>,
/// the active workspace or its display mode. This is the only code that assigns <see cref="UnitSettings.Current"/>.
/// See docs/adr/0003-formatting-snapshot-in-common.md.
/// </summary>
internal sealed class UnitSettingsPublisher : IDisposable
{
    readonly CoreContext _Context;
    ParameterSets _Parameters;
    DocumentSettings _DocumentSettings;
    Workspace _Workspace;

    //--------------------------------------------------------------------------------------------------

    public UnitSettingsPublisher(CoreContext context)
    {
        _Context = context;
        _Context.PropertyChanged += _Context_PropertyChanged;
    }

    //--------------------------------------------------------------------------------------------------

    public void Dispose()
    {
        _Context.PropertyChanged -= _Context_PropertyChanged;
        if (_Parameters != null)
            _Parameters.ParameterChanged -= _Parameters_ParameterChanged;
        _Parameters = null;
        _AttachDocumentSettings(null);
        _AttachWorkspace(null);
        UnitSettings.Current = UnitSettings.Default;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Called by the context when its parameter sets were created or loaded. Does not update
    /// <see cref="UnitSettings.Current"/> by itself, since this may happen while the context is constructed.
    /// </summary>
    public void AttachParameters(ParameterSets parameters)
    {
        if (_Parameters != null)
            _Parameters.ParameterChanged -= _Parameters_ParameterChanged;
        _Parameters = parameters;
        if (_Parameters != null)
            _Parameters.ParameterChanged += _Parameters_ParameterChanged;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Rebuilds the snapshot from the current state and assigns it. <see cref="UnitSettings.CurrentChanged"/>
    /// is only raised if the result differs.
    /// </summary>
    public void Update()
    {
        _AttachDocumentSettings(_Context.Document?.Settings);
        _AttachWorkspace(_Context.Workspace);
        UnitSettings.Current = Build(_Context.Parameters.Get<UnitsParameterSet>(), _Context.Document?.Settings, _Context.Workspace);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Builds the effective settings: the length groups the document defines, the defaults for the others.
    /// Invalid values, e.g. from a damaged settings file, are replaced by the built-in defaults.
    /// </summary>
    public static UnitSettings Build(UnitsParameterSet defaults, DocumentSettings documentSettings, Workspace workspace)
    {
        var builtIn = UnitSettings.Default;

        var model = documentSettings?.ModelLength ?? defaults?.ModelLength;
        if (model == null || !model.IsValidForModelSize)
            model = builtIn.Model;

        var original = documentSettings?.OriginalLength ?? defaults?.OriginalLength;
        if (original == null || !original.IsValidForOriginalSize)
            original = builtIn.Original;

        double angleResolution = defaults?.AngleResolution ?? builtIn.AngleResolution;
        if (!(angleResolution > 0) || double.IsInfinity(angleResolution))
            angleResolution = builtIn.AngleResolution;

        return new UnitSettings(model, original, angleResolution, documentSettings?.Scale,
                                workspace?.DisplayMode ?? DisplayMode.Model, !(defaults?.HideUnits ?? false));
    }

    //--------------------------------------------------------------------------------------------------

    void _AttachDocumentSettings(DocumentSettings settings)
    {
        if (_DocumentSettings == settings)
            return;
        if (_DocumentSettings != null)
            _DocumentSettings.Changed -= _DocumentSettings_Changed;
        _DocumentSettings = settings;
        if (_DocumentSettings != null)
            _DocumentSettings.Changed += _DocumentSettings_Changed;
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
        if (e.PropertyName is nameof(CoreContext.Document) or nameof(CoreContext.Workspace))
            Update();
    }

    //--------------------------------------------------------------------------------------------------

    void _DocumentSettings_Changed(object sender, EventArgs e)
    {
        Update();
    }

    //--------------------------------------------------------------------------------------------------

    void _Workspace_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Workspace.DisplayMode))
            Update();
    }

    //--------------------------------------------------------------------------------------------------

    void _Parameters_ParameterChanged(ParameterSet parameterSet, string parameterKey)
    {
        if (parameterSet is UnitsParameterSet)
            Update();
    }
}
