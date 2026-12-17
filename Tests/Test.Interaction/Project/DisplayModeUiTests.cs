using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Macad.Common;
using Macad.Interaction;
using Macad.Interaction.Panels;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Project;

[TestFixture, Apartment(ApartmentState.STA)]
public class DisplayModeUiTests
{
    [Test]
    public void IndicatorWithoutScale()
    {
        Context.InitWithDefault();
        using var model = new ScaleIndicatorModel();

        Assert.That(model.HasScale, Is.False);
        Assert.That(model.ScaleText, Is.Empty);
        Assert.That(model.MenuHeader, Is.EqualTo("No scale set"));
        Assert.That(model.IsOriginal, Is.False);
        Assert.That(model.ToolTipText, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IndicatorFollowsScaleAndDisplayMode()
    {
        var ctx = Context.InitWithDefault();
        using var model = new ScaleIndicatorModel();
        var changed = new List<string>();
        model.PropertyChanged += (_, e) => changed.Add(e.PropertyName);

        ctx.Document.Settings.Scale = 87;
        Assert.That(changed, Does.Contain(nameof(ScaleIndicatorModel.HasScale)));
        Assert.That(model.HasScale, Is.True);
        Assert.That(model.ScaleText, Is.EqualTo("1:87"));
        Assert.That(model.MenuHeader, Is.EqualTo("Scale 1:87"));
        Assert.That(model.IsOriginal, Is.False);
        Assert.That(model.ToolTipText, Does.Contain("Showing model sizes."));
        Assert.That(model.ToolTipText, Does.Contain("`m:Left` Toggle model / original"));
        Assert.That(model.ToolTipText, Does.Contain("`m:Right` Options"));

        changed.Clear();
        ctx.Workspace.DisplayMode = DisplayMode.Original;
        Assert.That(changed, Does.Contain(nameof(ScaleIndicatorModel.IsOriginal)));
        Assert.That(model.IsOriginal, Is.True);
        Assert.That(model.ToolTipText, Does.Contain("Showing original sizes."));

        ctx.Document.Settings.Scale = 22.5;
        Assert.That(model.ScaleText, Is.EqualTo("1:22.5"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IndicatorFollowsActiveDocument()
    {
        var ctx = Context.InitWithDefault();
        using var model = new ScaleIndicatorModel();
        ctx.Document.Settings.Scale = 87;
        Assert.That(model.HasScale, Is.True);

        ctx.Document = new Core.Topology.Model();
        Assert.That(model.HasScale, Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CommandsNeedScale()
    {
        var ctx = Context.InitWithDefault();
        Assert.That(WorkspaceCommands.ToggleDisplayMode.CanExecute(), Is.False);
        Assert.That(WorkspaceCommands.SetDisplayMode.CanExecute(DisplayMode.Original), Is.False);

        ctx.Document.Settings.Scale = 87;
        Assert.That(WorkspaceCommands.ToggleDisplayMode.CanExecute(), Is.True);

        WorkspaceCommands.ToggleDisplayMode.Execute();
        Assert.That(ctx.Workspace.DisplayMode, Is.EqualTo(DisplayMode.Original));
        Assert.That(UnitSettings.Current.DisplayMode, Is.EqualTo(DisplayMode.Original), "every visible length updates");
        WorkspaceCommands.ToggleDisplayMode.Execute();
        Assert.That(ctx.Workspace.DisplayMode, Is.EqualTo(DisplayMode.Model));

        WorkspaceCommands.SetDisplayMode.Execute(DisplayMode.Original);
        Assert.That(ctx.Workspace.DisplayMode, Is.EqualTo(DisplayMode.Original));
        WorkspaceCommands.SetDisplayMode.Execute(DisplayMode.Model);
        Assert.That(ctx.Workspace.DisplayMode, Is.EqualTo(DisplayMode.Model));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemovingScaleSwitchesToModel()
    {
        var ctx = Context.InitWithDefault();
        ctx.Document.Settings.Scale = 87;
        ctx.Workspace.DisplayMode = DisplayMode.Original;

        ctx.Document.Settings.Scale = null;
        Assert.That(ctx.Workspace.DisplayMode, Is.EqualTo(DisplayMode.Model));

        // Setting a scale again doesn't bring back the original size
        ctx.Document.Settings.Scale = 87;
        Assert.That(UnitSettings.Current.DisplayMode, Is.EqualTo(DisplayMode.Model));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShortcutTogglesDisplayMode()
    {
        var ctx = Context.InitWithDefault();
        ctx.Document.Settings.Scale = 87;
        var handler = new ShortcutHandler();
        handler.AddShortcuts("Workspace", [
            new(Key.U, WorkspaceCommands.ToggleDisplayMode)
        ]);

        Assert.That(handler.KeyPressed("Workspace", Key.U, ModifierKeys.Shift), Is.False);
        Assert.That(handler.KeyPressed("Workspace", Key.U, ModifierKeys.None), Is.True);
        Assert.That(ctx.Workspace.DisplayMode, Is.EqualTo(DisplayMode.Original));

        // Without a scale, the key is not used
        ctx.Document.Settings.Scale = null;
        Assert.That(handler.KeyPressed("Workspace", Key.U, ModifierKeys.None), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ChipShownOnlyWithScale()
    {
        var ctx = Context.InitWithDefault();
        using var model = new ScaleIndicatorModel();
        var chip = new ScaleStatusChip(model);
        Assert.That(chip.Visibility, Is.EqualTo(Visibility.Collapsed));

        ctx.Document.Settings.Scale = 87;
        Assert.That(chip.Visibility, Is.EqualTo(Visibility.Visible));
        Assert.That(chip.ScaleTextBlock.Text, Is.EqualTo("1:87"));
        Assert.That(chip.ModelTextBlock.Visibility, Is.EqualTo(Visibility.Visible));
        Assert.That(chip.OriginalTextBlock.Visibility, Is.EqualTo(Visibility.Collapsed));

        ctx.Workspace.DisplayMode = DisplayMode.Original;
        Assert.That(chip.ModelTextBlock.Visibility, Is.EqualTo(Visibility.Collapsed));
        Assert.That(chip.OriginalTextBlock.Visibility, Is.EqualTo(Visibility.Visible));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ChipContextMenu()
    {
        var ctx = Context.InitWithDefault();
        ctx.Document.Settings.Scale = 87;
        using var model = new ScaleIndicatorModel();
        var chip = new ScaleStatusChip(model);

        var menu = chip.ChipButton.ContextMenu;
        Assert.That(menu, Is.Not.Null);
        menu.DataContext = model; // Normally inherited from the chip when the menu opens
        _ProcessBindings();
        var items = menu.Items.OfType<MenuItem>().ToArray();
        Assert.That(items.Select(item => item.Header?.ToString()),
                    Is.EqualTo(new[] { "Scale 1:87", "Model size", "Original size", "Document Settings..." }));
        Assert.That(items[1].Command, Is.SameAs(WorkspaceCommands.SetDisplayMode));
        Assert.That(items[3].Command, Is.SameAs(DocumentCommands.ShowDocumentSettings));
        Assert.That(items[1].IsChecked, Is.True);
        Assert.That(items[2].IsChecked, Is.False);

        ctx.Workspace.DisplayMode = DisplayMode.Original;
        _ProcessBindings();
        Assert.That(items[1].IsChecked, Is.False);
        Assert.That(items[2].IsChecked, Is.True);

        ctx.Document.Settings.Scale = null;
        _ProcessBindings();
        Assert.That(items[0].Header, Is.EqualTo("No scale set"));
        // Without a scale, the items stay visible but can't be used
        Assert.That(items[1].Visibility, Is.EqualTo(Visibility.Visible));
        Assert.That(items[2].Visibility, Is.EqualTo(Visibility.Visible));
        Assert.That(items[1].Command.CanExecute(items[1].CommandParameter), Is.False);
        Assert.That(items[2].Command.CanExecute(items[2].CommandParameter), Is.False);
    }

    //--------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------

    #region Helper

    static void _ProcessBindings()
    {
        Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.DataBind);
    }

    #endregion
}
