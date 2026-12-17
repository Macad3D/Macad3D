using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using Macad.Common;

namespace Macad.Presentation;

[ContentProperty("RichText")]
public class RichTextBlock : TextBlock
{
    public static readonly DependencyProperty RichTextProperty = DependencyProperty.Register(
        nameof(RichText), typeof(string), typeof(RichTextBlock), new PropertyMetadata(default(string), RichTextChangedCallback));

    public string RichText
    {
        get { return (string)GetValue(RichTextProperty); }
        set { SetValue(RichTextProperty, value); }
    }

    static void RichTextChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        (d as RichTextBlock)?._CreateInlines(e.NewValue as string);
    }

    //--------------------------------------------------------------------------------------------------

    public RichTextBlock()
    {
        AddHandler(FrameworkContentElement.LoadedEvent, new RoutedEventHandler(_OnLoaded));
        AddHandler(FrameworkContentElement.UnloadedEvent, new RoutedEventHandler(_OnUnloaded));
    }

    //--------------------------------------------------------------------------------------------------

    void _OnLoaded(object sender, RoutedEventArgs e)
    {
        _IsLoadedByEvent = true;
        _CreateInlines(RichText);
    }

    //--------------------------------------------------------------------------------------------------

    void _OnUnloaded(object sender, RoutedEventArgs e)
    {
        _IsLoadedByEvent = false;
        _SetSubscribedToUnitSettings(false);
    }

    //--------------------------------------------------------------------------------------------------

    // True while subscribed to UnitSettings.CurrentChanged, because the text contains quantities
    bool _IsSubscribedToUnitSettings;

    // True between the Loaded and Unloaded events
    bool _IsLoadedByEvent;

    void _SetSubscribedToUnitSettings(bool subscribe)
    {
        if (subscribe == _IsSubscribedToUnitSettings)
            return;

        if (subscribe)
            UnitSettings.CurrentChanged += _UnitSettings_CurrentChanged;
        else
            UnitSettings.CurrentChanged -= _UnitSettings_CurrentChanged;
        _IsSubscribedToUnitSettings = subscribe;
    }

    void _UnitSettings_CurrentChanged(object sender, System.EventArgs e)
    {
        _CreateInlines(RichText);
    }

    //--------------------------------------------------------------------------------------------------

    const string _RegexString = @"(\b__|\b_|`(.?):)(.*?)(__\b|_\b|`)";
    static readonly Regex _Regex = new (_RegexString, RegexOptions.Compiled);

    void _CreateInlines(string newRichText)
    {
        Inlines.Clear();
        bool hasQuantities = false;

        if (newRichText.IsNullOrEmpty())
        {
            _SetSubscribedToUnitSettings(false);
            return;
        }

        var matches = _Regex.Matches(newRichText);
        int textPos = 0;
        foreach (Match match in matches)
        {
            if (match.Index > textPos)
            {
                Inlines.Add(new Run(newRichText.Substring(textPos, match.Index-textPos)));
            }

            string text = match.Groups[3].Value;
            textPos = match.Index + match.Length;

            switch (match.Groups[1].Value)
            {
                case "_":
                    Inlines.Add(new Run(text)
                    {
                        FontStyle = FontStyles.Italic
                    });
                    break;

                case "__":
                    Inlines.Add(new Run(text)
                    {
                        FontWeight = FontWeights.Bold
                    });
                    break;
                    
                case "`k:":
                    Inlines.Add(new InlineUIContainer(
                                    new Label
                                    {
                                        Style = FindResource("Macad.Styles.Label.Keyboard") as Style, 
                                        Content = text,
                                        VerticalAlignment = VerticalAlignment.Center
                                    })
                                {
                                    BaselineAlignment = BaselineAlignment.Center

                                });
                    break;

                case "`m:":
                    // A mouse with the pressed button highlighted: `m:Left`, `m:Right` or `m:Middle`
                    Inlines.Add(new InlineUIContainer(
                                    new Label
                                    {
                                        Style = FindResource("Macad.Styles.Label.Mouse") as Style,
                                        Content = text,
                                        VerticalAlignment = VerticalAlignment.Center
                                    })
                                {
                                    BaselineAlignment = BaselineAlignment.Center
                                });
                    break;

                case "`q:":
                    // A quantity, formatted with the current unit settings
                    if (QuantityText.TryParseRichText(text, out double value, out QuantityKind kind))
                    {
                        Inlines.AddRange(QuantityText.CreateInlines(QuantityFormatter.Format(value, kind)));
                        hasQuantities = true;
                    }
                    else
                    {
                        Inlines.Add(new Run(text));
                    }
                    break;

                default:
                    Inlines.Add(new Run(text));
                    break;
            }
        }

        if (textPos < newRichText.Length)
        {
            Inlines.Add(new Run(newRichText.Substring(textPos,  newRichText.Length-textPos)));
        }

        // Format again when the settings change, but only while loaded, so the static event doesn't keep it alive
        _SetSubscribedToUnitSettings(hasQuantities && _IsLoadedByEvent);
    }

    //--------------------------------------------------------------------------------------------------


}