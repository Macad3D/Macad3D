using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Media;
using System.Xml.Linq;

namespace Macad.Build.Xaml;

public class CreateIconsVariantTool : BuildTool
{
    public override bool Execute(Parameters parameters)
    {
        // Input list
        string inputFile = parameters.GetValueOrDefault("In");
        if (string.IsNullOrEmpty(inputFile))
        {
            LogError($"No input list file specified.");
            return false;
        }

        if (!File.Exists(inputFile))
        {
            LogError($"Input file does not exist: {inputFile}.");
            return false;
        }
        
        // load the doc
        var doc = XDocument.Load(inputFile);
        Dictionary<string, XElement> drawingGroups = new();
        foreach (var element in doc.Root.Elements(XamlUtils.PresentationNameSpace + "DrawingGroup"))
        {
            string key = element.Attribute(XamlUtils.XamlNameSpace + "Key")?.Value;
            if(string.IsNullOrEmpty(key))
                continue;
            drawingGroups[key] = element;
        }
        if(drawingGroups.Count == 0)
        {
            LogError("Input file does not have any icons (DrawingGroup elements).");
            return false;
        }

        // Output file
        string outputFileName = parameters.GetValueOrDefault("Out");
        if (string.IsNullOrEmpty(outputFileName))
        {
            LogError($"Output for variant icon dictionary not specified.");
            return false;
        }

        // Config file
        string configFileName = parameters.GetValueOrDefault("Config");
        if (string.IsNullOrEmpty(configFileName))
        {
            LogError($"No config file specified.");
            return false;
        }
        if (!File.Exists(configFileName))
        {
            LogError($"Config file does not exist: {configFileName}.");
            return false;
        }

        IconVariantConfig config;
        try
        {
            config = IconVariantConfig.Load(configFileName);
        }
        catch (JsonException e)
        {
            LogError($"{Path.GetFileName(configFileName)} is not a valid icon variant configuration: {e.Message}");
            return false;
        }

        bool result = true;

        // iterate through icons
        foreach (var (key, element) in drawingGroups)
        {
            var rule = config.GetRule(key);
            if (!rule.IsComplete)
            {
                LogError($"{Path.GetFileName(configFileName)} does not define all color ranges for icon {key}.");
                result = false;
                continue;
            }

            if (rule.Unchanged != true)
            {
                _ModifyElement(element, rule);
            }
        }

        if (!result)
        {
            return false;
        }

        // Write
        doc.Save(outputFileName);

        LogInfo($"{Path.GetFileName(outputFileName)} generated with {drawingGroups.Count} icons.");

        return true;
    }

    //--------------------------------------------------------------------------------------------------

    static void _ModifyElement(XElement element, IconVariantRule rule)
    {
        switch (element.Name.LocalName)
        {
            case "GeometryDrawing":
                bool hasOutline = element.Element(XamlUtils.PresentationNameSpace + "GeometryDrawing.Pen") != null;
                _ModifyBrush(element, rule, hasOutline ? [rule.Fill] : [rule.PlainFill, rule.Fill]);
                break;

            case "Pen":
                _ModifyBrush(element, rule, [rule.Stroke]);
                break;
        }

        foreach (var child in element.Elements())
        {
            _ModifyElement(child, rule);
        }
    }

    //--------------------------------------------------------------------------------------------------

    static void _ModifyBrush(XElement owner, IconVariantRule rule, Dictionary<string, string>[] colorMaps)
    {
        // Simple brushes are specified as attribute
        _ModifyColorAttribute(owner, "Brush", rule, colorMaps);

        // All others as element: SolidColorBrush has the color itself, gradient brushes have it in their stops
        var brushElement = owner.Element(XamlUtils.PresentationNameSpace + (owner.Name.LocalName + ".Brush"));
        if (brushElement == null)
            return;

        foreach (var element in brushElement.Descendants())
        {
            _ModifyColorAttribute(element, "Color", rule, colorMaps);
        }
    }

    //--------------------------------------------------------------------------------------------------

    static void _ModifyColorAttribute(XElement element, string attributeName, IconVariantRule rule, Dictionary<string, string>[] colorMaps)
    {
        var attribute = element.Attribute(attributeName);
        if (attribute == null || attribute.Value == "Transparent")
            return;

        var color = (Color)ColorConverter.ConvertFromString(attribute.Value);

        // A direct mapping for this color precedes the common translation
        foreach (var colorMap in colorMaps)
        {
            if (colorMap.TryGetValue(color.ToString(), out string mappedColor))
            {
                attribute.Value = mappedColor;
                return;
            }
        }

        attribute.Value = rule.Translate(color).ToString();
    }

    //--------------------------------------------------------------------------------------------------

}
