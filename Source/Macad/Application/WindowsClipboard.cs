using System.IO;
using Macad.Core;

namespace Macad.Window;

public sealed class WindowsClipboard : Clipboard
{
    protected override bool ContainsDataCore(string format)
    {
        return System.Windows.Clipboard.ContainsData(format);
    }

    //--------------------------------------------------------------------------------------------------

    protected override MemoryStream GetDataStreamCore(string format)
    {
        return System.Windows.Clipboard.GetData(format) as MemoryStream;
    }

    //--------------------------------------------------------------------------------------------------

    protected override void SetDataCore(string format, MemoryStream data)
    {
        System.Windows.Clipboard.SetData(format, data);
    }

    //--------------------------------------------------------------------------------------------------

    protected override void SetDataAndTextCore(string format, MemoryStream data, string text)
    {
        var dataObject = new System.Windows.DataObject();
        dataObject.SetData(format, data);
        dataObject.SetText(text);
        System.Windows.Clipboard.SetDataObject(dataObject, true);
    }

    //--------------------------------------------------------------------------------------------------

    protected override string GetTextCore()
    {
        return System.Windows.Clipboard.ContainsText() ? System.Windows.Clipboard.GetText() : null;
    }

    //--------------------------------------------------------------------------------------------------
}
