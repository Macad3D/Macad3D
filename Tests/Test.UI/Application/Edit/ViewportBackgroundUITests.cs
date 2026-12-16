using System;
using System.IO;
using System.Runtime.InteropServices;
using FlaUI.Core.WindowsAPI;
using Macad.Test.UI.Framework;
using NUnit.Framework;

namespace Macad.Test.UI.Application.Edit;

[TestFixture]
public class ViewportBackgroundUITests : UITestBase
{
    [SetUp]
    public void SetUp()
    {
        Reset();
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        // Close the panel, if a test left it open
        for (int i = 0; i < 2 && ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportBackgroundPanel"); i++)
        {
            Pipe.TypeKey(VirtualKeyShort.ESCAPE);
        }
    }

    //--------------------------------------------------------------------------------------------------

    ContextMenuAdaptor _OpenPanel()
    {
        // The button toggles the panel, it can still be open from the previous test
        if (!ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportBackgroundPanel"))
        {
            MainWindow.Ribbon.SelectTab(RibbonTabs.View);
            MainWindow.Ribbon.ClickButton("ViewportBackground");
        }
        Assert.That(ContextMenuAdaptor.IsContextMenuOpen(MainWindow, "ViewportBackgroundPanel"), Is.True);
        return new ContextMenuAdaptor(MainWindow, "ViewportBackgroundPanel");
    }

    //--------------------------------------------------------------------------------------------------

    string _GetBackground(string member = null)
    {
        return Pipe.GetValue("$Context.Workspace.Viewport.Background" + (member != null ? "." + member : ""));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OpenPanel()
    {
        var panel = _OpenPanel();
        Assert.That(panel.IsChecked("StyleGradient"), Is.True, "The default is a gradient.");
        Assert.That(_GetBackground(), Does.Not.Contain("ViewportBackground"), "Opening must not define a background.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SwitchStyle()
    {
        var panel = _OpenPanel();

        panel.Click("StyleColor");
        Assert.That(_GetBackground(), Does.Contain("ColorViewportBackground"));
        Assert.That(panel.IsChecked("StyleColor"), Is.True);
        Assert.That(panel.IsChecked("StyleGradient"), Is.False);

        panel.Click("StyleImage");
        Assert.That(_GetBackground(), Does.Contain("ImageViewportBackground"));
        Assert.That(panel.Exists("LoadImage"), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SwitchStyleRestoresLastSettings()
    {
        var panel = _OpenPanel();

        panel.Click("StyleImage");
        panel.Click("FillTiled");
        Assert.That(_GetBackground("FillMethod"), Is.EqualTo("Tiled"));

        panel.Click("StyleColor");
        panel.Click("StyleImage");
        Assert.That(_GetBackground("FillMethod"), Is.EqualTo("Tiled"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RevertedColorPickerKeepsDefault()
    {
        var panel = _OpenPanel();
        var colorPicker = new ColorPickerAdaptor(MainWindow, panel, "Color1");
        colorPicker.Open();
        // The default color is no palette color, so the picker opens on the custom tab
        colorPicker.SelectTab("PaletteTab");
        colorPicker.ClickPaletteItem("Red 500");
        Assert.That(_GetBackground(), Does.Contain("GradientViewportBackground"), "The preview defines the background.");

        colorPicker.Cancel();
        Assert.That(_GetBackground(), Does.Not.Contain("ViewportBackground"), "Reverting must restore the default.");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ImageEditor()
    {
        var panel = _OpenPanel();
        panel.Click("StyleImage");
        panel.Click("LoadImage");

        Assert.That(FileDialogAdaptor.WaitForDialog(MainWindow), Is.True, "The load command must open the file dialog.");
        var path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UnitTests\SourceData\Images\coat-of-arms.png"));
        new FileDialogAdaptor(MainWindow).Load(path);
        Assert.That(_GetBackground("ImageFilePath"), Does.EndWith("coat-of-arms.png\""));

        panel = _OpenPanel();
        panel.Click("FillTiled");
        Assert.That(_GetBackground("FillMethod"), Is.EqualTo("Tiled"));
        Assert.That(panel.IsChecked("FillTiled"), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FileDialogIsAbovePanel()
    {
        var panel = _OpenPanel();
        panel.Click("StyleImage");
        panel.Click("LoadImage");
        Assert.That(FileDialogAdaptor.WaitForDialog(MainWindow), Is.True);

        var dialog = new FileDialogAdaptor(MainWindow);
        try
        {
            Assert.That(_IsAbove(dialog.Window.Properties.NativeWindowHandle.Value, panel.Window.Properties.NativeWindowHandle.Value),
                        Is.True, "The panel must not cover the file dialog.");
        }
        finally
        {
            dialog.Cancel();
        }
    }

    //--------------------------------------------------------------------------------------------------

    static bool _IsAbove(IntPtr window, IntPtr other)
    {
        const uint GW_HWNDPREV = 3;
        for (var hwnd = GetWindow(other, GW_HWNDPREV); hwnd != IntPtr.Zero; hwnd = GetWindow(hwnd, GW_HWNDPREV))
        {
            if (hwnd == window)
                return true;
        }
        return false;
    }

    [DllImport("user32.dll")]
    static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ResetToDefault()
    {
        var panel = _OpenPanel();
        panel.Click("StyleColor");
        Assert.That(_GetBackground(), Does.Contain("ColorViewportBackground"));

        panel.ClickMenuItem("ResetViewportBackground");
        Assert.That(_GetBackground(), Does.Not.Contain("ViewportBackground"));
    }
}
