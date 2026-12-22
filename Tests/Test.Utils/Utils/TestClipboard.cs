using System.IO;
using Macad.Core;

namespace Macad.Test.Utils;

public class TestClipboard : Clipboard
{
    byte[] _Data;
    string _Format;
    string _Text;

    //--------------------------------------------------------------------------------------------------

    protected override bool ContainsDataCore(string format)
    {
        return format == _Format;
    }

    //--------------------------------------------------------------------------------------------------

    protected override MemoryStream GetDataStreamCore(string format)
    {
        if(format == _Format)
            return new MemoryStream(_Data);
        return null;
    }

    //--------------------------------------------------------------------------------------------------

    protected override void SetDataCore(string format, MemoryStream data)
    {
        _Format = format;
        _Data = data.ToArray();
        _Text = null;
    }

    //--------------------------------------------------------------------------------------------------

    protected override void SetDataAndTextCore(string format, MemoryStream data, string text)
    {
        SetDataCore(format, data);
        _Text = text;
    }

    //--------------------------------------------------------------------------------------------------

    protected override string GetTextCore()
    {
        return _Text;
    }

    //--------------------------------------------------------------------------------------------------

}
