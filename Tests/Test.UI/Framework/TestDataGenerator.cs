using System.IO;
using NUnit.Framework;

namespace Macad.Test.UI.Framework;

public static class TestDataGenerator
{
    public static void GenerateBox(MainWindowAdaptor mainWindow)
    {
        // Start tool
        mainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        mainWindow.Ribbon.ClickButton("CreateBox");
        Assert.That(mainWindow.Ribbon.IsChecked("CreateBox"), Is.True);

        // Three point creation
        var viewport = mainWindow.Viewport;
        viewport.ClickRelative(0.3, 0.3);
        viewport.ClickRelative(0.6, 0.6);
        viewport.ClickRelative(0.6, 0.3);
    }

    //--------------------------------------------------------------------------------------------------
        
    public static void GenerateCylinder(MainWindowAdaptor mainWindow)
    {
        // Start tool
        mainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        mainWindow.Ribbon.ClickButton("CreateCylinder");
        Assert.That(mainWindow.Ribbon.IsChecked("CreateCylinder"), Is.True);

        // Three point creation
        var viewport = mainWindow.Viewport;
        viewport.ClickRelative(0.5, 0.5);
        viewport.ClickRelative(0.6, 0.6);
        viewport.ClickRelative(0.6, 0.3);
    }

    //--------------------------------------------------------------------------------------------------

    public static void GenerateBodyReference(MainWindowAdaptor mainWindow)
    {
        var viewport = mainWindow.Viewport;

        // Create Box
        mainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        mainWindow.Ribbon.ClickButton("CreateBox");
        Assert.That(mainWindow.Ribbon.IsChecked("CreateBox"), Is.True);
        viewport.ClickRelative(0.3, 0.3);
        viewport.ClickRelative(0.6, 0.6);
        viewport.ClickRelative(0.6, 0.3);

        // Create Second Box
        mainWindow.Ribbon.ClickButton("CreateBox");
        Assert.That(mainWindow.Ribbon.IsChecked("CreateBox"), Is.True);
        viewport.ClickRelative(0.4, 0.6);
        viewport.ClickRelative(0.5, 0.5);
        viewport.ClickRelative(0.5, 0.4);

        // Bool Op
        mainWindow.Ribbon.ClickButton("CreateBooleanCut");
        Assert.That(mainWindow.Ribbon.IsChecked("CreateBooleanCut"), Is.True);
        viewport.ClickRelative(0.33, 0.33);
    }

    //--------------------------------------------------------------------------------------------------

    public static void GenerateSketch(MainWindowAdaptor mainWindow)
    {
        var viewport = mainWindow.Viewport;

        // Create Sketch
        mainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        mainWindow.Ribbon.ClickButton("CreateSketch");
        viewport.ClickRelative(0.5, 0.55);

        // Draw
        mainWindow.Ribbon.SelectTab(RibbonTabs.Sketch);
        mainWindow.Ribbon.ClickButton("CreatePolyLineSegment");
        Assert.That(mainWindow.Ribbon.IsChecked("CreatePolyLineSegment"), Is.True);
        viewport.ClickRelative(0.3, 0.3);
        viewport.ClickRelative(0.3, 0.6);
        viewport.ClickRelative(0.6, 0.6);
        viewport.ClickRelative(0.6, 0.3);
        viewport.ClickRelative(0.3, 0.3);
        Assert.That(mainWindow.Ribbon.IsChecked("CreatePolyLineSegment"), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    public static void GenerateDatumPlane(MainWindowAdaptor mainWindow)
    {
        mainWindow.Ribbon.SelectTab(RibbonTabs.Model);
        mainWindow.Ribbon.ClickButton("CreateDatumPlane");
    }

    //--------------------------------------------------------------------------------------------------

    public static void GenerateMesh(MainWindowAdaptor mainWindow)
    {
        string path = Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, @"..\..\Data\UITests\SourceData\ImportMesh.stl"));
        mainWindow.Ribbon.ClickFileMenuItem("Exchange", "ImportFileToModel");

        var fileDlg = new FileDialogAdaptor(mainWindow);
        fileDlg.SelectFileType(".stl");
        fileDlg.Load(path);
    }

    //--------------------------------------------------------------------------------------------------

}