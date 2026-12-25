using System;
using System.Reflection;
using System.Runtime.InteropServices;
using Macad.Core;
using Macad.Core.Shapes;
using Macad.Interaction;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Memory.Interaction;

/// <summary>
/// The native view owns the OpenGL context. If a temporary wrapper holds the last reference to it, the finalizer thread
/// destroys the context, which crashes in the graphics driver. The Mesa driver used for tests tolerates this,
/// so the reference count is checked instead.
/// </summary>
[TestFixture]
public class ViewportTests
{
    [SetUp]
    public void SetUp()
    {
        Context.InitWithView(500);

        var body = TestGeomGenerator.CreateBody(Box.Create(10, 10, 10));
        Context.Current.Document.Add(body);
        Context.Current.WorkspaceController.Selection.SelectEntity(body);
    }

    [TearDown]
    public void TearDown()
    {
        Context.Current.Deinit();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoWrapperOfNativeViewLeft()
    {
        var controller = Context.Current.ViewportController;
        AssertNoReferenceLeft(() => controller.ZoomFitAll(), nameof(controller.ZoomFitAll));
        AssertNoReferenceLeft(() => controller.ZoomFitSelected(), nameof(controller.ZoomFitSelected));
        AssertNoReferenceLeft(() => controller.SetPredefinedView(ViewUtils.PredefinedView.Top), nameof(controller.SetPredefinedView));
        AssertNoReferenceLeft(() => controller.Zoom(0.5), nameof(controller.Zoom));
        AssertNoReferenceLeft(() => controller.Rotate(10, 10, 10), nameof(controller.Rotate));
        AssertNoReferenceLeft(() => controller.Resize(), nameof(controller.Resize));
        AssertNoReferenceLeft(() => controller.RenderToBitmap(100, 100), nameof(controller.RenderToBitmap));

        //--------------------------------------------------------------------------------------------------

        void AssertNoReferenceLeft(Action action, string name)
        {
            using var graphicView = controller.V3dView.View();
            // Release everything left over by previous actions
            GC.Collect();
            GC.WaitForPendingFinalizers();

            var viewCountBefore = _GetReferenceCount(controller.V3dView);
            var graphicViewCountBefore = _GetReferenceCount(graphicView);

            // Ensure that the count is read from the correct location
            using (controller.V3dView.View())
            {
                Assert.That(_GetReferenceCount(graphicView), Is.EqualTo(graphicViewCountBefore + 1));
            }
            Assert.That(_GetReferenceCount(graphicView), Is.EqualTo(graphicViewCountBefore));

            action();

            Assert.That(_GetReferenceCount(controller.V3dView), Is.EqualTo(viewCountBefore), $"{name}: V3d_View");
            Assert.That(_GetReferenceCount(graphicView), Is.EqualTo(graphicViewCountBefore), $"{name}: Graphic3d_CView");
        }
    }

    //--------------------------------------------------------------------------------------------------

    static unsafe int _GetReferenceCount(Standard_Transient transient)
    {
        FieldInfo field = null;
        for (var type = transient.GetType(); type != null && field == null; type = type.BaseType)
        {
            field = type.GetField("_NativeInstance", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
        }
        Assert.That(field, Is.Not.Null);

        // The counter follows the pointer to the virtual function table
        var nativeInstance = Pointer.Unbox(field.GetValue(transient));
        return Marshal.ReadInt32((IntPtr)nativeInstance, IntPtr.Size);
    }

    //--------------------------------------------------------------------------------------------------

}
