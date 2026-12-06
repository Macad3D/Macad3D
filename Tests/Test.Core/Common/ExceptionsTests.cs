using System.Runtime.InteropServices;
using Macad.Interop;
using NUnit.Framework;

namespace Macad.Test.Core.Common;

[TestFixture]
public class ExceptionsTests
{
    [Test]
    public void NativeExceptionFromOcct()
    {
        try
        {
            ExceptionHelper.RaiseOcctException();
        }
        catch (SEHException)
        {
            var info = ExceptionHelper.GetNativeExceptionInfo(Marshal.GetExceptionPointers());

            Assert.That(info, Is.Not.Null);
            Assert.That(info.Source, Is.EqualTo(ExceptionInfo.ExceptionSource.OCCT));
            Assert.That(info.Message, Is.EqualTo("This is a OCCT exception of type Standard_Failure."));
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NativeExceptionFromStl()
    {
        try
        {
            ExceptionHelper.RaiseStlException();
        }
        catch (SEHException)
        {
            var info = ExceptionHelper.GetNativeExceptionInfo(Marshal.GetExceptionPointers());

            Assert.That(info, Is.Not.Null);
            Assert.That(info.Source, Is.EqualTo(ExceptionInfo.ExceptionSource.STL));
            Assert.That(info.Message, Is.EqualTo("This is a STL exception of type std::exception."));
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NativeExceptionFromUnknown()
    {
        try
        {
            ExceptionHelper.RaiseUnknownException();
        }
        catch (SEHException)
        {
            var info = ExceptionHelper.GetNativeExceptionInfo(Marshal.GetExceptionPointers());

            Assert.That(info, Is.Null);
        }
    }

    //--------------------------------------------------------------------------------------------------

}