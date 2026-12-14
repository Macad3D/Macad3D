using System.Collections.Generic;
using System.Linq;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using NUnit.Framework;

namespace Macad.Test.UI.Framework;

/// <summary>
/// Drives a color picker: the closed combo box in a form, and its popup panel when opened.
/// </summary>
public class ColorPickerAdaptor
{
    readonly MainWindowAdaptor _MainWindow;
    readonly FormAdaptor _Form;
    readonly string _PickerId;

    //--------------------------------------------------------------------------------------------------

    public ColorPickerAdaptor(MainWindowAdaptor mainWindow, FormAdaptor form, string pickerId)
    {
        _MainWindow = mainWindow;
        _Form = form;
        _PickerId = pickerId;
    }

    //--------------------------------------------------------------------------------------------------

    #region Closed picker

    /// <summary>
    /// The color name shown in the closed picker.
    /// </summary>
    public string Text
    {
        get
        {
            // The closed picker exposes the color name as help text
            var text = _FindPicker().HelpText;
            Assert.That(text, Is.Not.Empty, $"No color name found in color picker {_PickerId}.");
            return text;
        }
    }

    //--------------------------------------------------------------------------------------------------

    public void Open()
    {
        _Form.ExpandComboBox(_PickerId);
        Assert.That(IsOpen, Is.True, "Color picker popup did not open.");
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Closes the popup normally, which applies the picker session.
    /// </summary>
    public void Close()
    {
        _Form.ExpandComboBox(_PickerId, false);
        Wait.UntilInputIsProcessed();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Closes the popup with Escape, which reverts the picker session.
    /// </summary>
    public void Cancel()
    {
        DebugPipeClient.Current.TypeKey(VirtualKeyShort.ESCAPE);
        Wait.UntilInputIsProcessed();
        Wait.UntilResponsive(_MainWindow.Window);
    }

    //--------------------------------------------------------------------------------------------------

    public bool IsOpen
    {
        get
        {
            var picker = _FindPicker();
            return picker.Patterns.ExpandCollapse.Pattern.ExpandCollapseState.Value == ExpandCollapseState.Expanded
                   && _FindPanel() != null;
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Popup

    public bool IsTabSelected(string tabId)
    {
        var tab = _FindInPanel(tabId);
        return tab.Patterns.SelectionItem.Pattern.IsSelected.Value;
    }

    //--------------------------------------------------------------------------------------------------

    public void SelectTab(string tabId)
    {
        var tab = _FindInPanel(tabId);
        tab.Patterns.SelectionItem.Pattern.Select();
        Wait.UntilInputIsProcessed();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The items of the palette, as "name, #RRGGBB".
    /// </summary>
    public List<string> PaletteItems => _GetListItems("PaletteList");

    /// <summary>
    /// The items of the recent colors, as "name, #RRGGBB".
    /// </summary>
    public List<string> RecentItems => _GetListItems("RecentColorList");

    //--------------------------------------------------------------------------------------------------

    public void ClickPaletteItem(string name)
    {
        _ClickListItem("PaletteList", item => item.Name.StartsWith(name + ","));
    }

    //--------------------------------------------------------------------------------------------------

    public bool IsPaletteItemSelected(string name)
    {
        var list = _FindInPanel("PaletteList").AsListBox();
        var item = list.Items.FirstOrDefault(i => i.Name.StartsWith(name + ","));
        Assert.That(item, Is.Not.Null, $"Palette color {name} not found.");
        return item.IsSelected;
    }

    //--------------------------------------------------------------------------------------------------

    public void ClickPaletteItem(int index)
    {
        _ClickListItem("PaletteList", null, index);
    }

    //--------------------------------------------------------------------------------------------------

    public void ClickRecentItem(int index)
    {
        _ClickListItem("RecentColorList", null, index);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Enters a value in one of the input fields of the custom tab and presses Enter.
    /// </summary>
    public void EnterValue(string inputId, string value)
    {
        var input = _FindInPanel(inputId);
        input.Focus();
        Wait.UntilInputIsProcessed();
        input.Patterns.Value.Pattern.SetValue(value);
        DebugPipeClient.Current.TypeKey(VirtualKeyShort.ENTER);
        Wait.UntilInputIsProcessed();
        Wait.UntilResponsive(_MainWindow.Window);
    }

    //--------------------------------------------------------------------------------------------------

    public string GetValue(string inputId)
    {
        return _FindInPanel(inputId).Patterns.Value.Pattern.Value.Value;
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Helper

    /// <summary>
    /// Extracts the hex value of an item string "name, #RRGGBB".
    /// </summary>
    public static string HexOf(string item)
    {
        return item.Substring(item.LastIndexOf(',') + 1).Trim();
    }

    //--------------------------------------------------------------------------------------------------

    AutomationElement _FindPicker()
    {
        var picker = _MainWindow.Window.FindFirstDescendant(cf => cf.ByControlType(ControlType.ComboBox).And(cf.ByAutomationId(_PickerId)));
        Assert.That(picker, Is.Not.Null, $"Color picker {_PickerId} not found.");
        return picker;
    }

    //--------------------------------------------------------------------------------------------------

    AutomationElement _FindPanel()
    {
        return _MainWindow.Window.FindFirstDescendant(cf => cf.ByAutomationId("ColorPickerPanel"));
    }

    //--------------------------------------------------------------------------------------------------

    AutomationElement _FindInPanel(string id)
    {
        var panel = _FindPanel();
        Assert.That(panel, Is.Not.Null, "Color picker panel not found, is the popup open?");
        var element = panel.FindFirstDescendant(cf => cf.ByAutomationId(id));
        Assert.That(element, Is.Not.Null, $"Element {id} not found in color picker panel.");
        return element;
    }

    //--------------------------------------------------------------------------------------------------

    List<string> _GetListItems(string listId)
    {
        var list = _FindInPanel(listId).AsListBox();
        return list.Items.Select(i => i.Name).ToList();
    }

    //--------------------------------------------------------------------------------------------------

    void _ClickListItem(string listId, System.Func<ListBoxItem, bool> predicate, int index = -1)
    {
        var list = _FindInPanel(listId).AsListBox();
        var item = predicate != null ? list.Items.FirstOrDefault(predicate) : list.Items[index];
        Assert.That(item, Is.Not.Null, $"Item not found in {listId}.");
        item.Click();
        Wait.UntilInputIsProcessed();
        Wait.UntilResponsive(_MainWindow.Window);
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}
