using System.Linq;
using Macad.Common;
using Macad.Core;

namespace Macad.Interaction.Dialogs;

public static class ExportDialog
{
    static int _LastFilterIndex = 1;

    //--------------------------------------------------------------------------------------------------

    public static bool Execute<T>(out string fileName, out T exporter) where T: class, IExchanger
    {
        fileName = null;
        exporter = null;

        var exchangers = ExchangeRegistry.EnumerateExchanger<T>()?.ToArray();
        if (exchangers == null || exchangers.Length == 0)
            return false;

        // Create Filter
        var filter = string.Join("|",
                                 exchangers.Select(exchanger =>
                                 {
                                     var extensions = string.Join(";", exchanger.Extensions.Select(s => "*." + s));
                                     return string.Format("{0} ({1})|{1}", exchanger.Description, extensions);
                                 }));

        // Execute dialog
        var result = InteractiveContext.Current.Dialogs.AskSaveFile(new FileDialogOptions
        {
            Title = "Export...",
            Filter = filter,
            FilterIndex = _LastFilterIndex
        });
        if (result == null)
            return false;

        // Find exporter by extension first, then by the selected filter
        fileName = result.FileName;

        var fileExt = PathUtils.GetExtensionWithoutPoint(fileName);
        if (!fileExt.IsNullOrEmpty())
        {
            exporter = ExchangeRegistry.FindExchanger<T>(fileExt);
        }
        if (exporter == null && result.FilterIndex is int filterIndex && filterIndex >= 1 && filterIndex <= exchangers.Length)
        {
            exporter = exchangers[filterIndex - 1];
        }
        if (exporter == null)
        {
            InteractiveContext.Current.Dialogs.CannotExport(fileName);
            return false;
        }

        _LastFilterIndex = result.FilterIndex ?? _LastFilterIndex;

        return ExchangerSettings.Execute<T>(exporter);
    }

    //--------------------------------------------------------------------------------------------------

}
