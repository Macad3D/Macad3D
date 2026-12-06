using System.IO;
using System.Linq;
using FlaUI.Core.Input;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Application.Window;

[TestFixture]
public class WelcomeDialogTests
{
    public ApplicationAdaptor App { get; private set; }
    public WindowAdaptor WelcomeDialog { get; private set; }
    public MainWindowAdaptor MainWindow { get; private set; }

    [SetUp]
    public void SetUp()
    {
        App = new ApplicationAdaptor();
        App.Init("");

        MainWindow = new MainWindowAdaptor(App);
        WelcomeDialog = new WindowAdaptor(MainWindow, "WelcomeDialog");
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void Stop()
    {
        App?.Cleanup();
        App = null;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateNewModel()
    {
        WelcomeDialog.Click("CreateNewButton");
        Wait.UntilResponsive(WelcomeDialog.Window);
        Wait.UntilResponsive(MainWindow.Window);

        Assert.That(WelcomeDialog.IsWindowEnabled(), Is.False);
        Assert.That(MainWindow.Document.GetItems().Count(), Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OpenExistingModel()
    {
        WelcomeDialog.Click("OpenExistingButton");
        var fileDlg = new FileDialogAdaptor(WelcomeDialog);
        Assert.That(fileDlg.Title, Is.EqualTo("Open Model..."));
        fileDlg.ClickButton(FileDialogAdaptor.Button.Cancel);
        Assert.That(WelcomeDialog.IsWindowEnabled(), Is.True);

        WelcomeDialog.Click("OpenExistingButton");
        string path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UITests\SourceData\Cylinder.model"));
        FileDialogAdaptor.DoLoadModel(WelcomeDialog, path);

        Wait.UntilResponsive(WelcomeDialog.Window);
        Wait.UntilResponsive(MainWindow.Window);

        Assert.That(WelcomeDialog.IsWindowEnabled(), Is.False);
        Assert.That(MainWindow.Document.GetItems().Count(), Is.GreaterThan(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OpenSampleModel()
    {
        WelcomeDialog.Click("OpenSampleButton");
        Assert.That(WelcomeDialog.IsVisible("SampleList"), Is.True);

        string samplesPath = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\Samples"));
        int sampleCount = Directory.GetFiles(samplesPath, "*.model").Length;
        var items = WelcomeDialog.GetListBoxItems("SampleList").ToArray();
        Assert.That(items.Length, Is.EqualTo(sampleCount));
        Assert.That(items, Contains.Item("Woodpecker Case (Milling)"));

        // Single click only selects
        WelcomeDialog.ClickListBoxItem("SampleList", "Woodpecker Case (Milling)", doubleClick: false);
        Assert.That(WelcomeDialog.IsWindowEnabled(), Is.True);
        Assert.That(WelcomeDialog.IsVisible("SampleList"), Is.True);

        // Double click opens
        WelcomeDialog.ClickListBoxItem("SampleList", "Woodpecker Case (Milling)", doubleClick: true);

        Wait.UntilResponsive(WelcomeDialog.Window);
        Wait.UntilResponsive(MainWindow.Window);

        Assert.That(WelcomeDialog.IsWindowEnabled(), Is.False);
        Assert.That(MainWindow.Document.GetItems().Count(), Is.GreaterThan(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SampleGalleryBack()
    {
        Assert.That(WelcomeDialog.IsVisible("RecentList"), Is.True);

        WelcomeDialog.Click("OpenSampleButton");
        Assert.That(WelcomeDialog.IsVisible("SampleList"), Is.True);
        Assert.That(WelcomeDialog.IsVisible("RecentList"), Is.False);

        WelcomeDialog.Click("SamplesBackButton");
        Assert.That(WelcomeDialog.IsVisible("RecentList"), Is.True);
        Assert.That(WelcomeDialog.IsVisible("SampleList"), Is.False);
        Assert.That(WelcomeDialog.IsWindowEnabled(), Is.True);
    }

    //--------------------------------------------------------------------------------------------------
}