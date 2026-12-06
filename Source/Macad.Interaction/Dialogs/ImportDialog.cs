using System.Linq;
using Macad.Common;
using Macad.Core;

namespace Macad.Interaction.Dialogs;

public static class ImportDialog
{
    static int _LastFilterIndex = 1;

    //--------------------------------------------------------------------------------------------------

    public static bool Execute<T>(out string fileName, out T importer) where T: class, IExchanger
    {
        fileName = null;
        importer = null;

        var exchangers = ExchangeRegistry.EnumerateExchanger<T>()?.ToArray();
        if (exchangers == null || exchangers.Length == 0)
            return false;

        // Create Filter
        var filter =
            $"All supported files|{string.Join(";", exchangers.SelectMany(exchanger => exchanger.Extensions.Select(s => "*." + s)))}|"
            + string.Join("|",
                          exchangers.Select(exchanger =>
                          {
                              var extensions = string.Join(";", exchanger.Extensions.Select(s => "*." + s));
                              return string.Format("{0} ({1})|{1}", exchanger.Description, extensions);
                          }));

        // Execute dialog
        var result = InteractiveContext.Current.Dialogs.AskOpenFile(new FileDialogOptions
        {
            Title = "Import...",
            Filter = filter,
            FilterIndex = _LastFilterIndex
        });
        if (result == null)
            return false;

        // Filter index 1 is "All supported files", find importer by extension in this case or if the filter is unknown
        importer = result.FilterIndex is int filterIndex && filterIndex >= 2 && filterIndex - 2 < exchangers.Length
                       ? exchangers[filterIndex - 2]
                       : ExchangeRegistry.FindExchanger<T>(PathUtils.GetExtensionWithoutPoint(result.FileName));
        if (importer == null)
        {
            InteractiveContext.Current.Dialogs.CannotImport(result.FileName);
            return false;
        }

        fileName = result.FileName;
        _LastFilterIndex = result.FilterIndex ?? _LastFilterIndex;

        return true;
    }

    //--------------------------------------------------------------------------------------------------
}
