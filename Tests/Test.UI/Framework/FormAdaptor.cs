using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.Tools;
using FlaUI.Core.WindowsAPI;
using Macad.Common;
using NUnit.Framework;
using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Macad.Test.UI.Framework;

public class FormAdaptor
{
    protected AutomationElement _FormControl;

    //--------------------------------------------------------------------------------------------------

    public FormAdaptor(AutomationElement formControl)
    {
        _FormControl = formControl;
    }

    //--------------------------------------------------------------------------------------------------

    protected FormAdaptor()
    {
    }

    //--------------------------------------------------------------------------------------------------

    public T GetValue<T>(string id)
    {
        var control = _FormControl.FindFirstDescendant(cf => cf.ByAutomationId(id));
        Assert.That(control, Is.Not.Null, $"Element {id} not found in form.");
        Assert.That(control.Patterns.Value.IsSupported, $"Value pattern not supported on element {id}.");
        return (T)Convert.ChangeType(control.Patterns.Value.Pattern.Value.Value, typeof(T), CultureInfo.InvariantCulture);
    }


    //--------------------------------------------------------------------------------------------------

    public void SetValue<T>(string id, T value) where T : IConvertible
    {
        var control = _FormControl.FindFirstDescendant(cf => cf.ByAutomationId(id));
        Assert.That(control, Is.Not.Null, $"Element {id} not found in form.");
        Assert.That(control.Patterns.Value.IsSupported, $"Value pattern not supported on element {id}.");
        control.Patterns.Value.Pattern.SetValue((string)Convert.ChangeType(value, TypeCode.String));
        Wait.UntilInputIsProcessed();
        Wait.UntilResponsive(_FormControl);
    }

    //--------------------------------------------------------------------------------------------------

    public void EnterValue<T>(string id, T value, bool useKeyboard=false) where T: IConvertible
    {
        var control = _FormControl.FindFirstDescendant(cf => cf.ByAutomationId(id));
        Assert.That(control, Is.Not.Null, $"Element {id} not found in form.");
        Assert.That(control.Patterns.Value.IsSupported, $"Value pattern not supported on element {id}.");

        control.Focus();
        Wait.UntilInputIsProcessed();
        Wait.UntilResponsive(_FormControl);

        var stringValue = (string) Convert.ChangeType(value, TypeCode.String);
        if (useKeyboard)
        {
            DebugPipeClient.Current.TypeText(stringValue);
        }
        else
        {
            control.Patterns.Value.Pattern.SetValue(stringValue);
        }

        DebugPipeClient.Current.TypeKey(VirtualKeyShort.ENTER);
        Wait.UntilInputIsProcessed();
        Wait.UntilResponsive(_FormControl);
    }

    //--------------------------------------------------------------------------------------------------

    public virtual void Click(string id, bool jump = true, bool doubleClick = false)
    {
        var control = _FormControl.FindFirstDescendant(cf => cf.ByAutomationId(id));
        Assert.That(control, Is.Not.Null, $"Button {id} not found in form.");

        var center = control.BoundingRectangle.Center();
        if(!jump)
            Mouse.MoveTo(center);

        if(doubleClick)
            Mouse.LeftDoubleClick(center);
        else
            Mouse.LeftClick(center);

        try
        {
            Wait.UntilInputIsProcessed();
            if(_FormControl.IsAvailable)
                Wait.UntilResponsive(_FormControl);
        }
        catch (COMException e)
        {
            // This can occur when the click leads to closing the form or application.
            // If this is ok or not will be checked by a later assertion of the test case.
            if ((uint)e.HResult != 0x80040201)
            {
                throw;
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    public bool IsChecked(string id)
    {
        var button = _FormControl.FindFirstDescendant(cf => cf.ByAutomationId(id));
        Assert.That(button, Is.Not.Null, $"Control {id} not found in form.");

        if (button.ControlType == ControlType.SplitButton)
        {
            button = button.FindFirstDescendant(cf => cf.ByAutomationId("PART_Button"))?.AsButton();
            Assert.That(button, Is.Not.Null, $"Button {id} is a SplitButton, but the ToggleButton part was not found.");
        }

        return button.Patterns.Toggle.Pattern.ToggleState.Value == ToggleState.On;
    }

    //--------------------------------------------------------------------------------------------------

    public bool IsEnabled(string id)
    {
        var button = _FormControl.FindFirstDescendant(cf => cf.ByAutomationId(id));
        Assert.That(button, Is.Not.Null, $"Control {id} not found in form.");

        if (button.ControlType == ControlType.SplitButton)
        {
            button = button.FindFirstDescendant(cf => cf.ByAutomationId("PART_Button"))?.AsButton();
            Assert.That(button, Is.Not.Null, $"Button {id} is a SplitButton, but the ToggleButton part was not found.");
        }

        return button.IsEnabled;
    }

    //--------------------------------------------------------------------------------------------------

    public bool IsCollapsed()
    {
        if (_FormControl.Patterns.ExpandCollapse.IsSupported)
        {
            return _FormControl.Patterns.ExpandCollapse.Pattern.ExpandCollapseState.Value == ExpandCollapseState.Collapsed;
        }
        if (_FormControl.Parent.Patterns.ExpandCollapse.IsSupported)
        {
            return _FormControl.Parent.Patterns.ExpandCollapse.Pattern.ExpandCollapseState.Value == ExpandCollapseState.Collapsed;
        }
        Assert.Fail("Neither the form nor its parent does support ExpandCollapsePattern.");
        return false;
    }

    //--------------------------------------------------------------------------------------------------

    public bool Exists(string id)
    {
        return _FormControl.FindFirstDescendant(cf => cf.ByAutomationId(id)) != null;
    }

    //--------------------------------------------------------------------------------------------------

    public bool IsVisible(string id)
    {
        var control = _FormControl.FindFirstDescendant(cf => cf.ByAutomationId(id));
        return control != null && !control.IsOffscreen;
    }

    //--------------------------------------------------------------------------------------------------

    public string GetText(string id)
    {
        var control = _FormControl.FindFirstDescendant(cf => cf.ByAutomationId(id));
        Assert.That(control, Is.Not.Null, $"Element {id} not found in form.");
        return control.Name;
    }

    //--------------------------------------------------------------------------------------------------

    public int GetListItemCount(string id)
    {
        var listControl = _FormControl.FindFirstDescendant(cf => cf.ByAutomationId(id))?.AsListBox();
        Assert.That(listControl, Is.Not.Null, $"List {id} not found in form.");
        return listControl.Items.Length;
    }

    //--------------------------------------------------------------------------------------------------

    public int GetListSelectedIndex(string id)
    {
        var listControl = _FormControl.FindFirstDescendant(cf => cf.ByAutomationId(id))?.AsListBox();
        Assert.That(listControl, Is.Not.Null, $"List {id} not found in form.");
        return listControl.Items.IndexOfFirst(item => item.IsSelected);
    }

    //--------------------------------------------------------------------------------------------------

    public void SelectListItem(string id, int index)
    {
        var listControl = _FormControl.FindFirstDescendant(cf => cf.ByAutomationId(id))?.AsListBox();
        Assert.That(listControl, Is.Not.Null, $"List {id} not found in form.");
        Assert.That(index, Is.LessThan(listControl.Items.Length), $"List {id} has no item {index}.");
        Mouse.LeftClick(listControl.Items[index].BoundingRectangle.Center());
        Wait.UntilInputIsProcessed();
        Wait.UntilResponsive(_FormControl);
    }
        
    //--------------------------------------------------------------------------------------------------

    public void SelectTreeItem(string controlId, string itemId)
    {
        var treeControl = _FormControl.FindFirstDescendant(cf => cf.ByAutomationId(controlId)).AsTree();
        Assert.That(treeControl, Is.Not.Null);

        var item = treeControl.Items.First(ti => ti.AutomationId == itemId);
        Assert.That(item, Is.Not.Null, $"No item with id {itemId} found in tree {controlId}");
        SelectTreeItem(item);
    }
        
    //--------------------------------------------------------------------------------------------------

    public void SelectTreeItem(TreeItem item)
    {
        var rect = item.BoundingRectangle;
        var pnt = new Point((int)(rect.Left + rect.Width * 0.5), (int)(rect.Top + rect.Height * 0.5));
        Mouse.Click(pnt, MouseButton.Left);
        Wait.UntilInputIsProcessed();
        Wait.UntilResponsive(_FormControl);
    }

    //--------------------------------------------------------------------------------------------------

        
    public void ExpandComboBox(string id, bool expandOrColapse=true)
    {
        var boxCtrl = _FormControl.FindFirstDescendant(cf => cf.ByControlType(ControlType.ComboBox).And(cf.ByAutomationId(id)))?.AsComboBox();
        Assert.That(boxCtrl, Is.Not.Null, $"ComboBox {id} not found in dialog.");

        if(expandOrColapse)
            boxCtrl.Expand();
        else
            boxCtrl.Collapse();
        Wait.UntilInputIsProcessed();
    }
        
    //--------------------------------------------------------------------------------------------------

    public void SelectComboBoxItem(string boxid, string pattern, bool jump = true)
    {
        var boxCtrl = _FormControl.FindFirstDescendant(cf => cf.ByControlType(ControlType.ComboBox).And(cf.ByAutomationId(boxid)))?.AsComboBox();
        Assert.That(boxCtrl, Is.Not.Null, $"ComboBox {boxid} not found in dialog.");

        boxCtrl.Expand();
        Wait.UntilInputIsProcessed();
        Wait.UntilResponsive(_FormControl);

        bool found = Retry.WhileFalse(() =>
        {
            var listCtrl = _FormControl.FindFirstDescendant(cf => cf.ByControlType(ControlType.List).And(cf.ByName(boxCtrl.Name)))?.AsListBox();
            if (listCtrl != null)
            {
                var index = listCtrl.Items.IndexOfFirst(item => item.Text.Contains(pattern));
                if (index != -1)
                {
                    listCtrl.Items[index].Click(!jump);
                    return true;
                }
            }

            // Try to find item as direct child
            var items = boxCtrl.FindAllDescendants(cf => cf.ByControlType(ControlType.ListItem));
            foreach (var item in items)
            {
                var text = item.FindFirstDescendant(cf => cf.ByControlType(ControlType.Text));
                if (text == null || !text.Name.Contains(pattern))
                    continue;

                var center = item.BoundingRectangle.Center();
                if (!jump)
                    Mouse.MoveTo(center);
                Mouse.LeftClick(center);
                Wait.UntilInputIsProcessed();
                Wait.UntilResponsive(_FormControl);
                return true;
            }

            Assert.Fail($"List index of pattern {pattern} not found in combobox {boxid}.");
            return false;
        }, TimeSpan.FromSeconds(10)).Result;
        Assert.That(found, Is.True, $"Itemlist of combobox {boxid} not found.");
    }

    //--------------------------------------------------------------------------------------------------

}