using System.Windows;
using Macad.Core;
using Macad.Core.Topology;
using Macad.Presentation;

namespace Macad.Interaction.Dialogs;

/// <summary>
/// Edits the document settings: description, Scale and length groups. The Scale is only set here.
/// </summary>
public partial class DocumentSettingsDialog : Dialog
{
    /// <summary>
    /// Shows the dialog for the settings of a model and applies them on OK.
    /// </summary>
    public static bool Execute(Model model)
    {
        if (model == null)
            return false;

        var dialogModel = new DocumentSettingsDialogModel(model.Settings, CoreContext.Current.Parameters.Get<UnitsParameterSet>());
        var dialog = new DocumentSettingsDialog(dialogModel);
        return dialog.ShowDialog() && dialogModel.Apply();
    }

    //--------------------------------------------------------------------------------------------------

    public DocumentSettingsDialogModel Model { get; }

    //--------------------------------------------------------------------------------------------------

    public DocumentSettingsDialog(DocumentSettingsDialogModel model)
    {
        Model = model;
        DataContext = model;
        InitializeComponent();
    }

    //--------------------------------------------------------------------------------------------------

    void OkButton_Click(object sender, RoutedEventArgs e)
    {
        if (Model.CanApply)
            DialogResult = true;
    }
}
