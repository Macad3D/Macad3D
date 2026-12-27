using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Markup;
using System.Windows.Media;
using System.Xml.Linq;
using Macad.Build.Imaging;

namespace Macad.Build.Xaml;

public class CreateIconsVariantTool : BuildTool
{
    // Lines and glyphs covering faces with at least this share of their area belong to the face
    const double _MinCoverageOnFace = 0.45;
    // Darker fills are not perceived as face, lines on them need to be light
    const double _MinFaceLightness = 0.5;
    const double _MinFaceArea = 0.01;
    const double _MaxGlassOpacity = 0.9;
    const double _GeometryTolerance = 0.01;

    //--------------------------------------------------------------------------------------------------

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
                _ModifyElement(element, rule, Matrix.Identity, []);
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

    /// <param name="faces">Area covered by all faces drawn so far, the elements are visited in drawing order.</param>
    static void _ModifyElement(XElement element, IconVariantRule rule, Matrix transform, List<Geometry> faces)
    {
        switch (element.Name.LocalName)
        {
            case "DrawingGroup":
                transform = _GetTransform(element) * transform;
                break;

            case "GeometryDrawing":
                _ModifyGeometryDrawing(element, rule, transform, faces);
                return;
        }

        foreach (var child in element.Elements())
        {
            _ModifyElement(child, rule, transform, faces);
        }
    }

    //--------------------------------------------------------------------------------------------------

    static void _ModifyGeometryDrawing(XElement element, IconVariantRule rule, Matrix transform, List<Geometry> faces)
    {
        var geometryElement = element.Element(XamlUtils.PresentationNameSpace + "GeometryDrawing.Geometry")?.Elements().FirstOrDefault();
        if (geometryElement == null)
            return;

        var penElement = element.Element(XamlUtils.PresentationNameSpace + "GeometryDrawing.Pen")
                                ?.Element(XamlUtils.PresentationNameSpace + "Pen");
        var geometry = _Parse<Geometry>(geometryElement);

        // Fill, which can be a face or a glyph
        var fillColors = _GetColorAttributes(element);
        bool isInkFill = fillColors.Count > 0 && fillColors.All(attribute => rule.IsInk(_GetColor(attribute)));
        bool isOnFace = isInkFill && _IsOnFace(geometry, transform, faces);
        _ModifyColors(fillColors, rule, isOnFace, penElement != null ? [rule.Fill] : [rule.PlainFill, rule.Fill]);

        bool isGlass = !isInkFill && _ModifyGlass(element, rule);
        bool isFace = !isInkFill && !isGlass
                      && fillColors.Any(attribute => _GetColor(attribute) is { A: > 0 } color && OklchColor.FromColor(color).Lightness >= _MinFaceLightness)
                      && geometry.GetArea(_GeometryTolerance, ToleranceType.Absolute) >= _MinFaceArea;
        if (isFace)
        {
            faces.Add(_Combine(new PathGeometry(), geometry, GeometryCombineMode.Union, transform));
        }

        // Stroke, which can be the contour of a face, the bold outline of a glyph, or a line
        if (penElement != null)
        {
            if (isFace)
            {
                isOnFace = true;
            }
            else if (!isInkFill)
            {
                isOnFace = _IsOnFace(geometry.GetWidenedPathGeometry(_GetPen(penElement)), transform, faces);
            }
            _ModifyColors(_GetColorAttributes(penElement), rule, isOnFace, [rule.Stroke]);
        }
    }

    //--------------------------------------------------------------------------------------------------

    static bool _ModifyGlass(XElement element, IconVariantRule rule)
    {
        if (!rule.GlassOpacity.HasValue)
            return false;

        var opacity = element.Element(XamlUtils.PresentationNameSpace + "GeometryDrawing.Brush")
                             ?.Elements().Attributes("Opacity").FirstOrDefault();
        if (opacity == null || (double)opacity > _MaxGlassOpacity)
            return false;

        opacity.SetValue((double)opacity * rule.GlassOpacity.Value);
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    static bool _IsOnFace(Geometry geometry, Matrix transform, List<Geometry> faces)
    {
        var shape = _Combine(new PathGeometry(), geometry, GeometryCombineMode.Union, transform);
        double area = shape.GetArea(_GeometryTolerance, ToleranceType.Absolute);

        // Take away everything covered by a face
        var uncovered = faces.Where(face => face.Bounds.IntersectsWith(shape.Bounds))
                             .Aggregate(shape, (rest, face) => _Combine(rest, face, GeometryCombineMode.Exclude));
        return area > 0 && uncovered.GetArea(_GeometryTolerance, ToleranceType.Absolute) <= area * (1.0 - _MinCoverageOnFace);
    }

    //--------------------------------------------------------------------------------------------------

    static Geometry _Combine(Geometry first, Geometry second, GeometryCombineMode mode, Matrix? secondTransform = null)
    {
        if (secondTransform.HasValue)
        {
            second = second.Clone();
            second.Transform = new MatrixTransform((second.Transform?.Value ?? Matrix.Identity) * secondTransform.Value);
        }
        return Geometry.Combine(first, second, mode, null, _GeometryTolerance, ToleranceType.Absolute);
    }

    //--------------------------------------------------------------------------------------------------

    static Matrix _GetTransform(XElement group)
    {
        var attribute = group.Attribute("Transform");
        if (attribute != null)
            return Matrix.Parse(attribute.Value);

        var element = group.Element(XamlUtils.PresentationNameSpace + "DrawingGroup.Transform")?.Elements().FirstOrDefault();
        return element != null ? _Parse<Transform>(element).Value : Matrix.Identity;
    }

    //--------------------------------------------------------------------------------------------------

    static Pen _GetPen(XElement penElement)
    {
        // The dashes are part of the line, the gaps would only change the size of the area
        var pen = _Parse<Pen>(penElement).Clone();
        pen.DashStyle = DashStyles.Solid;
        return pen;
    }

    //--------------------------------------------------------------------------------------------------

    static T _Parse<T>(XElement element)
    {
        return (T)XamlReader.Parse(element.ToString());
    }

    //--------------------------------------------------------------------------------------------------

    static List<XAttribute> _GetColorAttributes(XElement owner)
    {
        // Simple brushes are specified as attribute, all others as element: 
        // SolidColorBrush has the color itself, gradient brushes have it in their stops
        var brushElement = owner.Element(XamlUtils.PresentationNameSpace + (owner.Name.LocalName + ".Brush"));
        return owner.Attributes("Brush")
                    .Concat(brushElement?.Descendants().Attributes("Color") ?? [])
                    .Where(attribute => attribute.Value != "Transparent")
                    .ToList();
    }

    //--------------------------------------------------------------------------------------------------

    static Color _GetColor(XAttribute attribute)
    {
        return (Color)ColorConverter.ConvertFromString(attribute.Value);
    }

    //--------------------------------------------------------------------------------------------------

    static void _ModifyColors(List<XAttribute> attributes, IconVariantRule rule, bool onFace, Dictionary<string, string>[] colorMaps)
    {
        foreach (var attribute in attributes)
        {
            // A direct mapping for this color precedes the common translation
            var color = _GetColor(attribute);
            string mappedColor = colorMaps.Select(colorMap => colorMap.GetValueOrDefault(color.ToString()))
                                          .FirstOrDefault(value => value != null);
            attribute.Value = mappedColor ?? rule.Translate(color, onFace).ToString();
        }
    }

    //--------------------------------------------------------------------------------------------------

}
