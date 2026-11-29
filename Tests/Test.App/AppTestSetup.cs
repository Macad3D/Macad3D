using System.Threading;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.App;

[SetUpFixture, Apartment(ApartmentState.STA)]
public class AppTestSetup
{
    [OneTimeSetUp]
    public void SetUp()
    {
        TestSetup.SetupWpf();
        TestSetup.SetupRendering();

        Context.InitWithDefault();
    }

    //--------------------------------------------------------------------------------------------------

    [OneTimeTearDown]
    public void TearDown()
    {
            
    }
}
