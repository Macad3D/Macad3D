using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Macad.Common;
using Macad.Interaction;
using Macad.Presentation;
using NUnit.Framework;

namespace Macad.Test.Interaction.Common;

[TestFixture, Apartment(ApartmentState.STA)]
public class QuantityTextTests
{
    UnitSettings _PreviousSettings;

    [SetUp]
    public void SetUp()
    {
        _PreviousSettings = UnitSettings.Current;
        UnitSettings.Current = UnitSettings.Default;
    }

    [TearDown]
    public void TearDown()
    {
        UnitSettings.Current = _PreviousSettings;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TextBlockShowsQuantity()
    {
        var textBlock = _CreateTextBlock(12.5);
        Assert.That(_Text(textBlock), Is.EqualTo("12.50 mm"));
        Assert.That(textBlock.ToolTip, Is.Null, "no tooltip without a scale");

        QuantityText.SetQuantity(textBlock, null);
        Assert.That(_Text(textBlock), Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OriginalSizeIsUnderlinedAsAWhole()
    {
        UnitSettings.Current = _OriginalSettings();
        var textBlock = _CreateTextBlock(30);

        Assert.That(_Text(textBlock), Is.EqualTo("2.6100 m"));
        var valueRun = textBlock.Inlines.OfType<Run>().Single();
        Assert.That(valueRun.Text, Is.EqualTo("2.6100 m"), "number and unit in one run");
        Assert.That(valueRun.TextDecorations, Is.Not.Null.And.Not.Empty);
        Assert.That(textBlock.ToolTip, Is.EqualTo("Model size: 30.00 mm"));

        // A model size has no underline at all
        UnitSettings.Current = UnitSettings.Default;
        QuantityText.Update(textBlock);
        Assert.That(textBlock.Inlines.OfType<Run>().All(run => run.TextDecorations == null || run.TextDecorations.Count == 0), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OriginalSizeMarkerHasTextColor()
    {
        UnitSettings.Current = _OriginalSettings();
        var textBlock = _CreateTextBlock(30);
        textBlock.Foreground = Brushes.White; // like on a HUD
        var valueRun = textBlock.Inlines.OfType<Run>().Single();

        var pen = valueRun.TextDecorations.Single().Pen;
        Assert.That(pen.Brush, Is.SameAs(Brushes.White));
        Assert.That(pen.DashStyle.Dashes, Is.EqualTo(new[] { 1.0, 1.0 }), "dots as long as the pen is thick");
        Assert.That(valueRun.TextDecorations.Single().PenThicknessUnit, Is.EqualTo(TextDecorationUnit.FontRenderingEmSize), "scales with the font");

        textBlock.Foreground = Brushes.Black;
        Assert.That(valueRun.TextDecorations.Single().Pen.Brush, Is.SameAs(Brushes.Black));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoTooltipIfOtherSizeIsHidden()
    {
        UnitSettings.Current = _OriginalSettings();
        var textBlock = _CreateTextBlock(30);
        QuantityText.SetShowOtherSize(textBlock, false);
        Assert.That(textBlock.ToolTip, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TextBlockRefreshesOnlyWhileLoaded()
    {
        var textBlock = _CreateTextBlock(30);
        textBlock.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));

        UnitSettings.Current = _OriginalSettings();
        Assert.That(_Text(textBlock), Is.EqualTo("2.6100 m"), "updated without any other trigger");

        textBlock.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent));
        UnitSettings.Current = UnitSettings.Default;
        Assert.That(_Text(textBlock), Is.EqualTo("2.6100 m"), "not updated while unloaded");

        textBlock.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
        Assert.That(_Text(textBlock), Is.EqualTo("30.00 mm"), "updated when loaded again");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RichTextTag()
    {
        var richTextBlock = new RichTextBlock
        {
            RichText = "Length: " + QuantityText.ToRichText(30, QuantityKind.ScalableLength) + " _end_"
        };
        Assert.That(_Text(richTextBlock), Is.EqualTo("Length: 30.00 mm end"));

        richTextBlock.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
        UnitSettings.Current = _OriginalSettings();
        Assert.That(_Text(richTextBlock), Is.EqualTo("Length: 2.6100 m end"));
        Assert.That(richTextBlock.Inlines.OfType<Run>().First(run => run.Text == "2.6100 m").TextDecorations, Is.Not.Null.And.Not.Empty);

        richTextBlock.RaiseEvent(new RoutedEventArgs(FrameworkElement.UnloadedEvent));
        UnitSettings.Current = UnitSettings.Default;
        Assert.That(_Text(richTextBlock), Is.EqualTo("Length: 2.6100 m end"), "not updated while unloaded");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RichTextTagWithInvalidContentIsShownAsText()
    {
        var richTextBlock = new RichTextBlock { RichText = "Value: `q:abc;Nothing`" };
        Assert.That(_Text(richTextBlock), Is.EqualTo("Value: abc;Nothing"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RichTextMouseButtonTag()
    {
        var richTextBlock = new RichTextBlock();
        var mouseStyle = new Style(typeof(Label));
        richTextBlock.Resources["Macad.Styles.Label.Mouse"] = mouseStyle;
        richTextBlock.RichText = "`m:Right` Options";

        var container = richTextBlock.Inlines.OfType<InlineUIContainer>().Single();
        var label = (Label)container.Child;
        Assert.That(label.Content, Is.EqualTo("Right"));
        Assert.That(label.Style, Is.SameAs(mouseStyle));
        Assert.That(_Text(richTextBlock), Is.EqualTo(" Options"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LabelHudElementWithQuantity()
    {
        var element = new LabelHudElement();
        element.SetValue("Length:", 30, QuantityKind.ScalableLength);
        var textBlocks = _TextBlocks(element);
        Assert.That(textBlocks[0].Text, Is.EqualTo("Length:"));
        Assert.That(_Text(textBlocks[1]), Is.EqualTo("30.00 mm"));
        Assert.That(textBlocks[1].ToolTip, Is.Null, "no tooltips in HUDs");

        textBlocks[1].RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
        UnitSettings.Current = _OriginalSettings();
        Assert.That(_Text(textBlocks[1]), Is.EqualTo("2.6100 m"), "updated without a new SetValue");
        Assert.That(textBlocks[1].ToolTip, Is.Null, "no tooltips in HUDs");

        // Free text clears the value
        element.SetValue("Free text");
        Assert.That(textBlocks[0].Text, Is.EqualTo("Free text"));
        Assert.That(_Text(textBlocks[1]), Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CoordinateHudShowsUnits()
    {
        var element = new Coord3DHudElement();
        element.SetValues(84.317, -12.5, 0);
        var texts = _TextBlocks(element).Select(_Text).ToArray();
        Assert.That(texts, Is.EqualTo(new[] { "84.32 mm", "-12.50 mm", "0.00 mm" }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DeltaHudFormatsWithQuantity()
    {
        var element = new DeltaHudElement
        {
            Quantity = QuantityKind.Angle
        };
        element.SetValue(1.23456);
        var texts = _TextBlocks(element).Select(_Text).ToArray();
        Assert.That(texts, Is.EqualTo(new[] { "Δ", "1.2°" }));
    }

    //--------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------

    #region Helper

    static TextBlock _CreateTextBlock(double value)
    {
        var textBlock = new TextBlock();
        QuantityText.SetValue(textBlock, value);
        QuantityText.SetQuantity(textBlock, QuantityKind.ScalableLength);
        return textBlock;
    }

    //--------------------------------------------------------------------------------------------------

    static string _Text(TextBlock textBlock)
    {
        var sb = new StringBuilder();
        foreach (var inline in textBlock.Inlines)
        {
            if (inline is Run run)
                sb.Append(run.Text);
        }
        return sb.ToString();
    }

    //--------------------------------------------------------------------------------------------------

    static TextBlock[] _TextBlocks(DependencyObject root)
    {
        return LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>()
                                .SelectMany(child => child is TextBlock textBlock ? new[] { textBlock } : _TextBlocks(child))
                                .ToArray();
    }

    //--------------------------------------------------------------------------------------------------

    static UnitSettings _OriginalSettings()
    {
        return new UnitSettings(new LengthSettings(LengthUnit.Millimeter, Resolution.Decimal(0.01)),
                                new LengthSettings(LengthUnit.Meter, Resolution.Auto),
                                0.1, 87, DisplayMode.Original);
    }

    #endregion
}
