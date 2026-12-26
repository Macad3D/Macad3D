using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Macad.Core;
using Macad.Test.Utils;
using Macad.Common;
using Macad.Core.Drawing;
using Macad.Exchange.Dxf;
using Macad.Core.Shapes;
using Macad.Core.Toolkits;
using Macad.Core.Topology;
using Macad.Interop;
using Macad.Occt;
using Macad.Occt.Helper;
using NUnit.Framework;
using Macad.Exchange;

namespace Macad.Test.Exchange;

[TestFixture]
public class DxfExportDrawingTests
{
    const string _BasePath = @"Exchange\Dxf\ExportDrawing";

    //--------------------------------------------------------------------------------------------------
    
    [SetUp]
    public void Setup()
    {
        Context.InitWithDefault();
    }

    //--------------------------------------------------------------------------------------------------

    readonly Ax3 _Projection = new Ax3(Pnt.Origin, new Vec(1, 1, 1).ToDir(), new Vec(-2, 0, -1).ToDir());
    readonly Ax3 _TopProjection = new Ax3(Pnt.Origin, Dir.DZ, Dir.DX);

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Simple()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Create Hlr Exporter
        var dxf = RunExporter(false, _Projection, DxfVersion.Latest, DxfFlags.None, imprint.Body);
            
        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Simple.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("OCCT 28242")]
    public void PolySimple()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);
        var ocShape = imprint.GetTransformedBRep();

        // Create Hlr Exporter
        var dxf = RunExporter(true, _Projection, DxfVersion.Latest, DxfFlags.None, imprint.Body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "PolySimple.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void RudderBlade()
    {
        // Load geometry
        var body = TestData.GetBodyFromBRep(@"SourceData\Brep\Rudder.brep");

        // Create Hlr Exporter
        var dxf = RunExporter(false, _Projection, DxfVersion.Latest, DxfFlags.None, body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "RudderBlade.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Circle()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Create Hlr Exporter
        var dxf = RunExporter(false, _TopProjection, DxfVersion.Latest, DxfFlags.None, imprint.Body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Circle.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CircleArc()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Cut circle
        var box = TestGeomGenerator.CreateBox();

        // Create Hlr Exporter
        var dxf = RunExporter(false, _TopProjection, DxfVersion.Latest, DxfFlags.None, imprint.Body, box.Body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "CircleArc.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Ellipse()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint(TestSketchGenerator.SketchType.Ellipse);
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Create Hlr Exporter
        var dxf = RunExporter(false, _TopProjection, DxfVersion.Latest, DxfFlags.None, imprint.Body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Ellipse.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EllipseArc()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint(TestSketchGenerator.SketchType.Ellipse);
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Cut circle
        var box = TestGeomGenerator.CreateBox();

        // Create Hlr Exporter
        var dxf = RunExporter(false, _TopProjection, DxfVersion.Latest, DxfFlags.None, imprint.Body, box.Body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "EllipseArc.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ComplexAC1015()
    {
        // Load geometry
        var body = TestData.GetBodyFromBRep(@"SourceData\Brep\Motor-c.brep");

        // Create Hlr Exporter
        var dxf = RunExporter(false, _Projection, DxfVersion.AC1015, DxfFlags.None, body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Complex_AC1015.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ComplexAC1015Bin()
    {
        // Load geometry
        var body = TestData.GetBodyFromBRep(@"SourceData\Brep\Motor-c.brep");

        // Create Hlr Exporter
        var dxf = RunExporter(false, _Projection, DxfVersion.AC1015, DxfFlags.ExportBinaryFile, body);

        // Write to file and compare
        TestData.FileCompare(dxf.ToArray(), Path.Combine(_BasePath, "Complex_AC1015_Bin.dxf"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ComplexAC1012()
    {
        // Load geometry
        var body = TestData.GetBodyFromBRep(@"SourceData\Brep\Motor-c.brep");

        // Create Hlr Exporter
        var dxf = RunExporter(false, _Projection, DxfVersion.AC1012, DxfFlags.None, body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Complex_AC1012.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ComplexAC1012Bin()
    {
        // Load geometry
        var body = TestData.GetBodyFromBRep(@"SourceData\Brep\Motor-c.brep");

        // Create Hlr Exporter
        var dxf = RunExporter(false, _Projection, DxfVersion.AC1012, DxfFlags.ExportBinaryFile, body);

        // Write to file and compare
        TestData.FileCompare(dxf.ToArray(), Path.Combine(_BasePath, "Complex_AC1012_Bin.dxf"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ComplexAC1009()
    {
        // Load geometry
        var body = TestData.GetBodyFromBRep(@"SourceData\Brep\Motor-c.brep");

        // Create Hlr Exporter
        var dxf = RunExporter(false, _Projection, DxfVersion.AC1009, DxfFlags.None, body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Complex_AC1009.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ComplexAC1009Bin()
    {
        // Load geometry
        var body = TestData.GetBodyFromBRep(@"SourceData\Brep\Motor-c.brep");

        // Create Hlr Exporter
        var dxf = RunExporter(false, _Projection, DxfVersion.AC1009, DxfFlags.ExportBinaryFile, body);

        // Write to file and compare
        TestData.FileCompare(dxf.ToArray(), Path.Combine(_BasePath, "Complex_AC1009_Bin.dxf"));
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void SimpleContour()
    {
        var source = TestData.GetBodyFromBRep(@"SourceData\Brep\SheetWithOneLayer.brep");
        Assert.That(source?.GetBRep() != null);

        var template = new SliceContourComponent
        {
            Owner = source,
            LayerCount = 1,
        };
        Assert.That(template.Make(), Is.True);
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "SimpleContour_TestResult.dxf"));
        Assert.That(template.Export(path, new DxfExchanger()), Is.True);

        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "SimpleContour.dxf"), path, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TwoLayerCutout()
    {
        var source = TestData.GetBodyFromBRep(@"SourceData\Brep\SheetWithTwoLayers.brep");
        Assert.That(source?.GetBRep() != null);

        var template = new SliceContourComponent
        {
            Owner = source,
            LayerCount = 2,
        };
        Assert.That(template.Make(), Is.True);
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "TwoLayerContour_TestResult.dxf"));
        Assert.That(template.Export(path, new DxfExchanger()), Is.True);

        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "TwoLayerContour.dxf"), path, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TwoLayerEtchMask()
    {
        var source = TestData.GetBodyFromBRep(@"SourceData\Brep\SheetWithTwoLayers.brep");
        Assert.That(source?.GetBRep() != null);

        var component = new EtchingMaskComponent()
        {
            Owner = source,
            LayerCount = 2
        };
        Assert.That(component.Make(), Is.True);
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "TwoLayerEtchMask_TestResult.dxf"));
        Assert.That(component.Export(path, new DxfExchanger()), Is.True);

        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "TwoLayerEtchMask.dxf"), path, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MultipleHoles()
    {
        var source = TestData.GetBodyFromBRep(@"SourceData\Brep\ContourMultipleHoles.brep");
        Assert.That(source?.GetBRep() != null);

        var template = new SliceContourComponent()
        {
            Owner = source,
            LayerCount = 2,
        };
        Assert.That(template.Make(), Is.True);
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "MultipleHoles_TestResult.dxf"));
        Assert.That(template.Export(path, new DxfExchanger()), Is.True);

        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "MultipleHoles.dxf"), path, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LocatedWire()
    {
        var source = TestData.GetBodyFromBRep(@"SourceData\Brep\ContourLocatedWire.brep");
        Assert.That(source?.GetBRep() != null);

        var template = new SliceContourComponent()
        {
            Owner = source,
            LayerCount = 1,
            ReferenceFace = source.Shape.GetSubshapeReference(SubshapeType.Face, 2)
        };

        Assert.That(template.Make(), Is.True);
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "LocatedWire_TestResult.dxf"));

        try
        {
            Assert.That(template.Export(path, new DxfExchanger()), Is.True);
        }
        catch (SEHException)
        {
            var info = ExceptionHelper.GetNativeExceptionInfo(Marshal.GetExceptionPointers());
            TestContext.Out.WriteLine(info.Message);
            throw;
        }

        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "LocatedWire.dxf"), path, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void LengthDimension()
    {
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(-10, 5),
            SecondPoint = new Pnt2d(10, 10),
        };

        Drawing drawing = new();
        drawing.Add(dim);

        var dxf = DxfDrawingExporter.Export(drawing, DxfVersion.AC1009);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "LengthDimension.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
            
        dxf = DxfDrawingExporter.Export(drawing, DxfVersion.AC1012);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "LengthDimension_AC1012.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
            
        dxf = DxfDrawingExporter.Export(drawing, DxfVersion.AC1015);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "LengthDimension_AC1015.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AngleDimension()
    {
        var dim = new AngleDimension()
        {
            FirstPoint = new Pnt2d(-8, 5),
            SecondPoint = new Pnt2d(10, 10),
            CenterPoint = new Pnt2d(0, 30),
        };

        Drawing drawing = new();
        drawing.Add(dim);

        var dxf = DxfDrawingExporter.Export(drawing, DxfVersion.AC1009);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "AngleDimension.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
            
        dxf = DxfDrawingExporter.Export(drawing, DxfVersion.AC1012);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "AngleDimension_AC1012.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
            
        dxf = DxfDrawingExporter.Export(drawing, DxfVersion.AC1015);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "AngleDimension_AC1015.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TextWithUmlauts()
    {
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(-10, 5),
            SecondPoint = new Pnt2d(10, 10),
            AutoText = false,
            Text = "ö 23°"
        };

        Drawing drawing = new();
        drawing.Add(dim);

        var dxf = DxfDrawingExporter.Export(drawing, DxfVersion.AC1009);
        Assert.That(dxf, Is.Not.Null);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "TextWithUmlauts.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MultipleDimensionEntities()
    {
        var sketch = Sketch.Create();
        SketchBuilder sb = new SketchBuilder(sketch);
        sb.StartPath(0.0, -48.0);
        sb.LineTo(0.0, 5.0);
        sb.LineTo(-9.0, 4.0);
        sb.LineTo(-18.0, -7.0);
        var body = Body.Create(sketch);
        var pipe = Pipe.Create(body);
        Assert.That(pipe.Make(Shape.MakeFlags.None));

        var pipeDrawing = PipeDrawing.Create(pipe.Body);
        Drawing drawing = new()
        {
            DimensionTextFormat = DimensionTextFormat.Classic
        };
        drawing.Add(pipeDrawing);

        var dxf = DxfDrawingExporter.Export(drawing, DxfVersion.AC1015);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "MultipleDimensionEntities.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LengthMeasurements()
    {
        var drawing = TestMeasurementGenerator.Create();

        var dxf = DxfDrawingExporter.Export(drawing, DxfVersion.AC1015);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "LengthMeasurements.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);

        // The dimensions are on the layer of their set
        var dimensionLayers = _ReadEntities(DxfDrawingExporter.Export(drawing, DxfVersion.AC1015))
                              .Where(entity => entity.Type == "DIMENSION")
                              .Select(entity => entity.Layer);
        Assert.That(dimensionLayers, Is.EqualTo(new[] { "Box sizes", "Box sizes", "Box sizes" }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AngleMeasurements()
    {
        var drawing = TestMeasurementGenerator.CreateAngles();

        var dxf = DxfDrawingExporter.Export(drawing, DxfVersion.AC1015);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "AngleMeasurements.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);

        // Native 3-point angular dimensions on the layer of their set, showing the true values
        var entities = _ReadEntities(DxfDrawingExporter.Export(drawing, DxfVersion.AC1015));
        var dimensions = entities.Where(entity => entity.Type == "DIMENSION").ToList();
        Assert.That(dimensions.Select(entity => entity.Layer), Is.EqualTo(new[] { "Angles", "Angles", "Angles" }));
        Assert.That(dimensions.Select(entity => entity.Codes.Single(code => code.Code == 70).Value % 32), Is.All.EqualTo(5));

        // The marks of the virtual intersection: two lines and the dot, also on the set's layer
        var dot = entities.Single(entity => entity.Type == "CIRCLE");
        Assert.That(dot.Layer, Is.EqualTo("Angles"));
        Assert.That(dot.Codes.Single(code => code.Code == 40).Value, Is.EqualTo(0.25).Within(1e-9));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusMeasurements()
    {
        var drawing = TestMeasurementGenerator.CreateRadii();

        var dxf = DxfDrawingExporter.Export(drawing, DxfVersion.AC1015);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "RadiusMeasurements.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);

        // A radius and a diameter dimension on the layer of their set
        var dimensions = _ReadEntities(DxfDrawingExporter.Export(drawing, DxfVersion.AC1015))
                         .Where(entity => entity.Type == "DIMENSION").ToList();
        Assert.That(dimensions.Select(entity => entity.Layer), Is.EqualTo(new[] { "Radii", "Radii" }));
        Assert.That(dimensions.Select(entity => entity.Codes.Single(code => code.Code == 70).Value % 32), Is.EqualTo(new[] { 4, 3 }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CurvedLengthMeasurements()
    {
        var drawing = TestMeasurementGenerator.CreateCurvedLengths();

        var dxf = DxfDrawingExporter.Export(drawing, DxfVersion.AC1015);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "CurvedLengthMeasurements.dxf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);

        // The leader of the circle and the arc length dimension, on the layer of their set
        var dimensions = _ReadEntities(DxfDrawingExporter.Export(drawing, DxfVersion.AC1015))
                         .Where(entity => entity.Type == "DIMENSION").ToList();
        Assert.That(dimensions.Select(entity => entity.Layer), Is.EqualTo(new[] { "Curved lengths", "Curved lengths" }));
        Assert.That(dimensions.Select(entity => entity.Codes.Single(code => code.Code == 70).Value % 32), Is.EqualTo(new[] { 4, 5 }));
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(DxfVersion.AC1009)]
    [TestCase(DxfVersion.AC1015)]
    public void Annotations(DxfVersion version)
    {
        var drawing = TestAnnotationGenerator.Create();

        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, $"Annotations_{version}.dxf"), DxfDrawingExporter.Export(drawing, version), AssertHelper.TextCompareFlags.IgnoreFloatPrecision);

        // Only plain entities on the layer of the set, outside of blocks. The only block is the one of the measurement.
        var lines = Encoding.UTF8.GetString(DxfDrawingExporter.Export(drawing, version).ToArray()).Split('\n').Select(line => line.Trim()).ToArray();
        var types = lines.Where((_, index) => index % 2 == 1 && lines[index - 1] == "0").ToHashSet();
        Assert.That(types.Intersect(["MTEXT", "LEADER", "POINT", "INSERT", "HATCH"]), Is.Empty);
        Assert.That(types.IsSupersetOf(["LINE", "ARC", "CIRCLE", "TEXT"]));

        var entities = _ReadEntities(DxfDrawingExporter.Export(drawing, version)).Where(entity => entity.Block == null && entity.Layer == "Build steps").ToList();
        Assert.That(entities.Select(entity => entity.Type).Distinct(), Is.EquivalentTo(new[] { "LINE", "ARC", "CIRCLE", "TEXT", "DIMENSION" }));
        Assert.That(entities.Count(entity => entity.Type == "DIMENSION"), Is.EqualTo(1));
        Assert.That(entities.Count(entity => entity.Type == "TEXT"), Is.EqualTo(20), "16 Numbers and one per line of a Note");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CharactersOutsideOfTheEncodingAreEscaped()
    {
        Drawing drawing = new();
        drawing.Add(new NoteElement(new Pnt2d(20, 20), ["\u00fc \u2013 5 \u20ac"], true));

        var dxf = Encoding.Latin1.GetString(DxfDrawingExporter.Export(drawing, DxfVersion.AC1015).ToArray());
        Assert.That(dxf, Does.Contain("\u00fc \\U+2013 5 \\U+20AC"));
    }

    //--------------------------------------------------------------------------------------------------

    // The caret starts a control character, and two percent signs a control code. Three are the code for one of them.
    [TestCase("x^2", "x^ 2")]
    [TestCase("^ ^", "^  ^ ")]
    [TestCase("100% 5%d", "100% 5%d")]
    [TestCase("100%%d", "100%%%%%%d")]
    [TestCase("%%%", "%%%%%%%%%")]
    public void ControlCodesAreEscaped(string text, string expected)
    {
        Drawing drawing = new();
        drawing.Add(new NoteElement(new Pnt2d(20, 20), [text], true));

        foreach (var version in new[] { DxfVersion.AC1009, DxfVersion.AC1015 })
        {
            var lines = Encoding.Latin1.GetString(DxfDrawingExporter.Export(drawing, version).ToArray()).Split('\n').Select(line => line.TrimEnd('\r'));
            Assert.That(lines, Has.One.EqualTo(expected));
        }
    }

    //--------------------------------------------------------------------------------------------------

    // The part of the font size that the letter A is high, from the outlines of the fonts
    [TestCase("Arial", 0.716)]
    [TestCase("Courier New", 0.571)]
    [TestCase("Times New Roman", 0.677)]
    public void TextHeightIsTheHeightOfACapitalLetter(string family, double factor)
    {
        Drawing drawing = new();
        drawing.Add(new _TextElement("Text", new FontStyle(family, 5.0f)));

        var text = _ReadEntities(DxfDrawingExporter.Export(drawing, DxfVersion.AC1015)).Single(entity => entity.Type == "TEXT");
        Assert.That(text.Codes.Single(code => code.Code == 40).Value, Is.EqualTo(5.0 * factor).Within(0.01));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EachFontHasATextStyle([Values(DxfVersion.AC1009, DxfVersion.AC1012, DxfVersion.AC1015)] DxfVersion version)
    {
        Drawing drawing = new();
        drawing.Add(new _TextElement("Other", new FontStyle("Courier New", 3.0f)));
        drawing.Add(new _TextElement("Default", new FontStyle("Arial", 3.0f)));
        drawing.Add(new _TextElement("Same", new FontStyle("Courier New", 5.0f)));

        var pairs = _ReadPairs(DxfDrawingExporter.Export(drawing, version));
        var styles = _ReadRecords(pairs, "STYLE");
        Assert.That(styles.Select(style => (_Value(style, 2), _Value(style, 3))),
                    Is.EqualTo(new[] { ("Standard", "arial.ttf"), ("Courier_New", "cour.ttf") }));
        // AC1009 has no extended data in tables; it and AC1012 allow no spaces in names
        Assert.That(styles.Select(style => _Value(style, 1000)),
                    Is.EqualTo(version == DxfVersion.AC1009 ? new string[] { null, null } : ["Arial", "Courier New"]));
        // No style is the standard one
        Assert.That(_ReadRecords(pairs, "TEXT").Select(text => (_Value(text, 1), _Value(text, 7))),
                    Is.EqualTo(new[] { ("Other", "Courier_New"), ("Default", null), ("Same", "Courier_New") }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("AC1009 and AC1012 allow no more than 31 characters in names")]
    public void TextStylesOfFontsWithLongNamesAreUnique()
    {
        Drawing drawing = new();
        drawing.Add(new _TextElement("1", new FontStyle("A font with a name longer than allowed 1", 3.0f)));
        drawing.Add(new _TextElement("2", new FontStyle("A font with a name longer than allowed 2", 3.0f)));
        drawing.Add(new _TextElement("3", new FontStyle("A font with a name longer than allowed 1", 3.0f)));

        var pairs = _ReadPairs(DxfDrawingExporter.Export(drawing, DxfVersion.AC1012));
        var names = _ReadRecords(pairs, "STYLE").Select(style => _Value(style, 2)).ToArray();
        Assert.That(names, Has.Length.EqualTo(3).And.Unique);
        Assert.That(names, Has.All.Length.LessThanOrEqualTo(31));
        Assert.That(_ReadRecords(pairs, "TEXT").Select(text => _Value(text, 7)), Is.EqualTo(new[] { names[1], names[2], names[1] }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("A reader which draws the dimension itself makes the same text as the one in the block")]
    public void DimensionStyleMatchesTheTextInTheBlock()
    {
        var parameters = CoreContext.Current.Parameters.Get<DrawingParameterSet>();
        parameters.DefaultFontFamily = "Courier New";
        parameters.DefaultFontSize = 4.0f;

        Drawing drawing = new();
        drawing.Add(new LengthDimension()
        {
            FirstPoint = new Pnt2d(0, 0),
            SecondPoint = new Pnt2d(20, 0),
            Position = new Pnt2d(10, 5),
        });

        var pairs = _ReadPairs(DxfDrawingExporter.Export(drawing, DxfVersion.AC1015));
        var text = _ReadRecords(pairs, "TEXT").Single();
        var dimensionStyle = _ReadRecords(pairs, "DIMSTYLE").Single();
        Assert.That(_Value(dimensionStyle, 140), Is.EqualTo(_Value(text, 40)).And.EqualTo("2.284"));
        Assert.That(_Value(text, 7), Is.Null, "Standard");
        Assert.That(_Value(_ReadRecords(pairs, "STYLE").Single(), 3), Is.EqualTo("cour.ttf"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AnnotationsAreTheSameInAllVersions()
    {
        var drawing = TestAnnotationGenerator.Create();
        string[] __Export(DxfVersion version)
        {
            return _ReadEntities(DxfDrawingExporter.Export(drawing, version))
                   .Where(entity => entity.Block == null && entity.Layer == "Build steps" && entity.Type != "DIMENSION")
                   .Select(entity => $"{entity.Type} {string.Join(" ", entity.Codes.Where(code => code.Code != 5))}") // Without the handle
                   .ToArray();
        }

        Assert.That(__Export(DxfVersion.AC1009), Is.EqualTo(__Export(DxfVersion.AC1015)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TopLevelDimensionIsOnDimensionLayer()
    {
        Drawing drawing = new();
        drawing.Add(new LengthDimension()
        {
            FirstPoint = new Pnt2d(0, 0),
            SecondPoint = new Pnt2d(20, 0),
            Position = new Pnt2d(10, 5),
        });

        var entities = _ReadEntities(DxfDrawingExporter.Export(drawing, DxfVersion.AC1015));
        Assert.That(entities.Where(entity => entity.Type == "DIMENSION").Select(entity => entity.Layer), Is.EqualTo(new[] { "Dimension" }));
        Assert.That(entities.Where(entity => entity.Type == "LINE").Select(entity => entity.Layer).Distinct(), Is.EqualTo(new[] { "Dimension" }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DimensionInGroupIsOnLayerOfGroup()
    {
        Drawing drawing = new();
        drawing.Add(new _GroupElement("Set A", new LengthDimension()
        {
            FirstPoint = new Pnt2d(0, 0),
            SecondPoint = new Pnt2d(20, 0),
            Position = new Pnt2d(10, 5),
        }));
        // After the group, a dimension is on its own layer again
        drawing.Add(new LengthDimension()
        {
            FirstPoint = new Pnt2d(0, 20),
            SecondPoint = new Pnt2d(20, 20),
            Position = new Pnt2d(10, 25),
        });

        var entities = _ReadEntities(DxfDrawingExporter.Export(drawing, DxfVersion.AC1015));
        Assert.That(entities.Where(entity => entity.Type == "DIMENSION").Select(entity => entity.Layer), Is.EqualTo(new[] { "Set A", "Dimension" }));
        var lineLayers = entities.Where(entity => entity.Type == "LINE").Select(entity => entity.Layer).Distinct();
        Assert.That(lineLayers, Is.EquivalentTo(new[] { "Set A", "Dimension" }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ObliqueLengthDimension()
    {
        Drawing drawing = new();
        drawing.Add(new LengthDimension()
        {
            FirstPoint = new Pnt2d(0, 0),
            SecondPoint = new Pnt2d(20, 0),
            Position = new Pnt2d(10, 5),
            ExtensionDirection = new Dir2d(-1, 1),
        });
        drawing.Add(new LengthDimension()
        {
            FirstPoint = new Pnt2d(0, 20),
            SecondPoint = new Pnt2d(20, 20),
            Position = new Pnt2d(10, 25),
        });

        // Vertical span, extension lines along (1, 1)
        drawing.Add(new LengthDimension()
        {
            FirstPoint = new Pnt2d(40, 0),
            SecondPoint = new Pnt2d(40, 20),
            Position = new Pnt2d(45, 10),
            ExtensionDirection = new Dir2d(1, 1),
        });

        var entities = _ReadEntities(DxfDrawingExporter.Export(drawing, DxfVersion.AC1015));
        var dimensions = entities.Where(entity => entity.Type == "DIMENSION").ToList();
        Assert.That(dimensions.Count, Is.EqualTo(3));

        // Oblique: a rotated linear dimension; readers add 52 to 50 for the angle of the extension lines
        double __Code(int index, int code) => dimensions[index].Codes.Single(pair => pair.Code == code).Value;
        Assert.That(__Code(0, 70), Is.EqualTo(32), "Linear");
        Assert.That(__Code(0, 50), Is.EqualTo(0).Within(1e-9));
        Assert.That(__Code(0, 52), Is.EqualTo(135).Within(1e-9));
        Assert.That(__Code(2, 70), Is.EqualTo(32), "Linear");
        Assert.That(__Code(2, 50), Is.EqualTo(90).Within(1e-9));
        Assert.That((__Code(2, 50) + __Code(2, 52)) % 180, Is.EqualTo(45).Within(1e-9));

        // Square: an aligned dimension
        Assert.That(__Code(1, 70), Is.EqualTo(33), "Aligned");
        Assert.That(dimensions[1].Codes.Any(pair => pair.Code is 50 or 52), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("Autodesk rejects the file if the oblique angle is in the subclass of the aligned or rotated dimension")]
    public void ObliqueAngleIsInTheCommonPartOfTheDimension([Values(DxfVersion.AC1012, DxfVersion.AC1015)] DxfVersion version)
    {
        Drawing drawing = new();
        drawing.Add(new LengthDimension()
        {
            FirstPoint = new Pnt2d(0, 0),
            SecondPoint = new Pnt2d(20, 0),
            Position = new Pnt2d(10, 5),
            ExtensionDirection = new Dir2d(-1, 1),
        });

        var pairs = _ReadPairs(DxfDrawingExporter.Export(drawing, version));
        var obliqueAngle = pairs.FindIndex(pairs.IndexOf((0, "DIMENSION")), pair => pair.Code == 52);
        var subclass = pairs.FindLastIndex(obliqueAngle, pair => pair.Code == 100);
        Assert.That(pairs[subclass].Value, Is.EqualTo("AcDbDimension"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusAndDiameterDimensions()
    {
        Drawing drawing = new();
        drawing.Add(new _GroupElement("Set A", new RadiusDimension()
        {
            CenterPoint = new Pnt2d(10, 10),
            CurvePoint = new Pnt2d(16, 18),
            Position = new Pnt2d(22, 26),
        }));
        drawing.Add(new _GroupElement("Set A", new DiameterDimension()
        {
            FirstPoint = new Pnt2d(50, 15),
            SecondPoint = new Pnt2d(40, 5),
            Position = new Pnt2d(60, 25),
            MeasuredValue = 20
        }));

        var entities = _ReadEntities(DxfDrawingExporter.Export(drawing, DxfVersion.AC1015));
        var dimensions = entities.Where(entity => entity.Type == "DIMENSION").ToList();
        Assert.That(dimensions.Count, Is.EqualTo(2));
        Assert.That(dimensions.Select(entity => entity.Layer), Is.All.EqualTo("Set A"));
        double __Code(int index, int code) => dimensions[index].Codes.Single(pair => pair.Code == code).Value;

        // Radius: the centre and the point on the curve
        Assert.That(__Code(0, 70) % 32, Is.EqualTo(4), "Radius");
        Assert.That(__Code(0, 10), Is.EqualTo(10).Within(1e-9));
        Assert.That(__Code(0, 20), Is.EqualTo(10).Within(1e-9));
        Assert.That(__Code(0, 15), Is.EqualTo(16).Within(1e-9));
        Assert.That(__Code(0, 25), Is.EqualTo(18).Within(1e-9));

        // Diameter: the two opposite points, the one next to the text in 15
        Assert.That(__Code(1, 70) % 32, Is.EqualTo(3), "Diameter");
        Assert.That(__Code(1, 10), Is.EqualTo(40).Within(1e-9));
        Assert.That(__Code(1, 20), Is.EqualTo(5).Within(1e-9));
        Assert.That(__Code(1, 15), Is.EqualTo(50).Within(1e-9));
        Assert.That(__Code(1, 25), Is.EqualTo(15).Within(1e-9));

        // Our graphics are in the block of each dimension, on the set's layer
        foreach (var dimension in dimensions)
        {
            var graphics = entities.Where(entity => entity.Block == dimension.BlockName).ToList();
            Assert.That(dimension.BlockName, Does.StartWith("*D"));
            Assert.That(graphics.Select(entity => entity.Type), Does.Contain("LINE").And.Contain("TEXT"));
            Assert.That(graphics.Select(entity => entity.Layer), Is.All.EqualTo("Set A"));
        }
        Assert.That(entities.Where(entity => entity.Block == null).Select(entity => entity.Type), Is.All.EqualTo("DIMENSION"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DiameterWithTextBeyondTheSecondPoint()
    {
        Drawing drawing = new();
        drawing.Add(new DiameterDimension()
        {
            FirstPoint = new Pnt2d(10, 0),
            SecondPoint = new Pnt2d(-10, 0),
            Position = new Pnt2d(-30, 0),
        });

        var dimension = _ReadEntities(DxfDrawingExporter.Export(drawing, DxfVersion.AC1015)).Single(entity => entity.Type == "DIMENSION");
        double __Code(int code) => dimension.Codes.Single(pair => pair.Code == code).Value;

        // The point next to the text is group 15, the leader reaches from it to the text
        Assert.That(__Code(10), Is.EqualTo(10).Within(1e-9));
        Assert.That(__Code(15), Is.EqualTo(-10).Within(1e-9));
        Assert.That(__Code(40), Is.EqualTo(20).Within(1e-9));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ArcLengthDimensionAndLeader()
    {
        Drawing drawing = new();
        drawing.Add(new _GroupElement("Set A", new ArcLengthDimension()
        {
            CenterPoint = new Pnt2d(10, 10),
            FirstPoint = new Pnt2d(40, 10),
            SecondPoint = new Pnt2d(10, 40),
            Position = new Pnt2d(48, 10),
        }));
        drawing.Add(new _GroupElement("Set A", new Leader()
        {
            TipPoint = new Pnt2d(80, 10),
            Position = new Pnt2d(90, 20),
            MeasuredValue = 125.66,
            ArcSymbol = true
        }));

        var dxf = DxfDrawingExporter.Export(drawing, DxfVersion.AC1015);
        var entities = _ReadEntities(dxf);
        var dimensions = entities.Where(entity => entity.Type == "DIMENSION").ToList();
        Assert.That(dimensions.Count, Is.EqualTo(2));
        Assert.That(dimensions.Select(entity => entity.Layer), Is.All.EqualTo("Set A"));
        Pnt2d __Point(int index, int code) => new(dimensions[index].Codes.Single(pair => pair.Code == code).Value,
                                                  dimensions[index].Codes.Single(pair => pair.Code == code + 10).Value);

        // Arc length: the ends, the centre and a point on the dimension arc
        Assert.That(dimensions[0].Codes.Single(pair => pair.Code == 70).Value % 32, Is.EqualTo(5));
        Assert.That(__Point(0, 13).IsEqual(new Pnt2d(40, 10), 1e-6));
        Assert.That(__Point(0, 14).IsEqual(new Pnt2d(10, 40), 1e-6));
        Assert.That(__Point(0, 15).IsEqual(new Pnt2d(10, 10), 1e-6));
        Assert.That(__Point(0, 10).Distance(new Pnt2d(10, 10)), Is.EqualTo(38).Within(1e-6));

        // Leader: from the knee to the tip
        Assert.That(dimensions[1].Codes.Single(pair => pair.Code == 70).Value % 32, Is.EqualTo(4));
        Assert.That(__Point(1, 10).IsEqual(new Pnt2d(90, 20), 1e-6));
        Assert.That(__Point(1, 15).IsEqual(new Pnt2d(80, 10), 1e-6));

        // Our graphics are in the block of each dimension, the arc symbol as lines
        foreach (var dimension in dimensions)
        {
            var graphics = entities.Where(entity => entity.Block == dimension.BlockName).ToList();
            Assert.That(dimension.BlockName, Does.StartWith("*D"));
            Assert.That(graphics.Count(entity => entity.Type == "TEXT"), Is.EqualTo(1));
            Assert.That(graphics.Count(entity => entity.Type == "LINE"), Is.GreaterThan(12));
            Assert.That(graphics.Select(entity => entity.Layer), Is.All.EqualTo("Set A"));
        }
        Assert.That(entities.Where(entity => entity.Block == null).Select(entity => entity.Type), Is.All.EqualTo("DIMENSION"));

        // The entities carry the values as text: once in the entity, once in its block
        var text = Encoding.UTF8.GetString(dxf.ToArray());
        Assert.That(text.Split('\n').Count(line => line.Trim() == "47.12 mm"), Is.EqualTo(2));
        Assert.That(text.Split('\n').Count(line => line.Trim() == "125.66 mm"), Is.EqualTo(2));
    }


    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TextPointOfALengthDimensionIsTheMiddleOfItsText([Values(0, 30, 90, 135, 180, 225, 270, 315)] double direction,
                                                                [Values(8, -8)] double offset, [Values(4, 40)] double length)
    {
        Pnt2d __Rotated(double x, double y) => new Pnt2d(x, y).Rotated(Pnt2d.Origin, direction.ToRad());
        var dimension = new LengthDimension
        {
            FirstPoint = __Rotated(0, 0),
            SecondPoint = __Rotated(length, 0),
            Position = __Rotated(length / 2, offset)
        };
        Drawing drawing = new();
        drawing.Add(dimension);
        var native = _ReadEntities(DxfDrawingExporter.Export(drawing, DxfVersion.AC1015)).Single(entity => entity.Type == "DIMENSION");
        double __Code(int code) => native.Codes.Single(pair => pair.Code == code).Value;

        // The middle of the text as it is drawn
        var recorder = new TestDrawingRenderer();
        Assert.That(dimension.Render(recorder));
        var topRight = recorder.TextCorners[3];
        var middle = recorder.TextOrigins[0].Lerped(topRight, 0.5);
        Assert.That(new Pnt2d(__Code(11), __Code(21)).Distance(middle), Is.LessThan(1e-4));
    }

    //--------------------------------------------------------------------------------------------------

    static IEnumerable<TestCaseData> _ShortDimensions()
    {
        // Each 4 mm wide between X = -2 and X = 2, the arrows outside reach about 3 mm farther
        yield return new TestCaseData(new LengthDimension { FirstPoint = new(-2, 0), SecondPoint = new(2, 0), Position = new(0, 10) }).SetArgDisplayNames("Length");
        yield return new TestCaseData(new AngleDimension { CenterPoint = new(0, -100), FirstPoint = new(2, 0), SecondPoint = new(-2, 0), Position = new(0, 0) }).SetArgDisplayNames("Angle");
        yield return new TestCaseData(new ArcLengthDimension { CenterPoint = new(0, -100), FirstPoint = new(2, 0), SecondPoint = new(-2, 0), Position = new(0, 0) }).SetArgDisplayNames("ArcLength");
        yield return new TestCaseData(new DiameterDimension { FirstPoint = new(-2, 0), SecondPoint = new(2, 0), Position = new(0, 0) }).SetArgDisplayNames("Diameter");
    }

    [Test]
    [TestCaseSource(nameof(_ShortDimensions))]
    public void ShortDimensionHasItsArrowsOutsideInTheBlock(DrawingElement dimension)
    {
        Drawing drawing = new();
        drawing.Add(dimension);
        var entities = _ReadEntities(DxfDrawingExporter.Export(drawing, DxfVersion.AC1015));

        // Still a native dimension, and nothing beside it
        var native = entities.Single(entity => entity.Block == null);
        Assert.That(native.Type, Is.EqualTo("DIMENSION"));

        // The arrows are outlined in its block; the lines at their backs are as long as the arrows are wide
        var width = DrawingRenderHelper.GetArrowSize().Width;
        var backs = entities.Where(entity => entity.Block == native.BlockName && entity.Type == "LINE")
                            .Select(entity =>
                            {
                                double __Code(int code) => entity.Codes.Single(pair => pair.Code == code).Value;
                                return (Start: new Pnt2d(__Code(10), __Code(20)), End: new Pnt2d(__Code(11), __Code(21)));
                            })
                            .Where(line => Math.Abs(line.Start.Distance(line.End) - width) < 1e-4)
                            .Select(line => line.Start.Lerped(line.End, 0.5).X)
                            .Order()
                            .ToArray();
        Assert.That(backs, Is.EqualTo(new[] { -5.0, 5.0 }).Within(0.05));
    }

    //--------------------------------------------------------------------------------------------------

    #region Helper

    /// <summary>
    /// Renders its child inside a group, like the group of an annotation set.
    /// </summary>
    sealed class _GroupElement(string groupName, DrawingElement child) : DrawingElement
    {
        public override bool Render(IDrawingRenderer renderer)
        {
            renderer.BeginGroup(groupName);
            var result = child.Render(renderer);
            renderer.EndGroup();
            return result;
        }

        protected override void CalculateExtents()
        {
            Extents = child.Extents;
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <param name="Block">The name of the block the entity is in, or null in the ENTITIES section.</param>
    /// <param name="BlockName">The name of the block a DIMENSION draws, or null.</param>
    sealed record _DxfEntity(string Type, string Layer, List<(int Code, double Value)> Codes, string Block = null, string BlockName = null);

    sealed class _TextElement(string text, FontStyle font) : DrawingElement
    {
        public override bool Render(IDrawingRenderer renderer)
        {
            renderer.SetStyle(null, new FillStyle(Color.Black), font);
            renderer.Text(text, Pnt2d.Origin, 0);
            return true;
        }

        protected override void CalculateExtents()
        {
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// All entities or table entries of a type, without the tables themselves.
    /// </summary>
    static List<List<(int Code, string Value)>> _ReadRecords(List<(int Code, string Value)> pairs, string type)
    {
        return pairs.Select((pair, index) => (pair, index))
                    .Where(item => item.pair == (0, type))
                    .Select(item => pairs.Skip(item.index + 1).TakeWhile(pair => pair.Code != 0).ToList())
                    .ToList();
    }

    //--------------------------------------------------------------------------------------------------

    static string _Value(List<(int Code, string Value)> record, int code)
    {
        return record.Where(pair => pair.Code == code).Select(pair => pair.Value).FirstOrDefault();
    }

    //--------------------------------------------------------------------------------------------------

    static List<(int Code, string Value)> _ReadPairs(MemoryStream dxf)
    {
        var lines = Encoding.Latin1.GetString(dxf.ToArray()).Split('\n').Select(line => line.Trim()).ToArray();
        return Enumerable.Range(0, lines.Length / 2)
                         .Select(index => (int.Parse(lines[index * 2], CultureInfo.InvariantCulture), lines[index * 2 + 1]))
                         .ToList();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The entities of the ENTITIES section and of all blocks, with their layer and numeric group codes.
    /// </summary>
    static List<_DxfEntity> _ReadEntities(MemoryStream dxf)
    {
        var lines = Encoding.UTF8.GetString(dxf.ToArray()).Split('\n').Select(line => line.Trim()).ToArray();
        var entities = new List<_DxfEntity>();
        _DxfEntity current = null;
        string block = null;
        bool inBlockHeader = false;
        for (int i = 0; i + 1 < lines.Length; i += 2)
        {
            int code = int.Parse(lines[i], CultureInfo.InvariantCulture);
            var value = lines[i + 1];
            if (code == 0)
            {
                inBlockHeader = value == "BLOCK";
                if (value is "ENDBLK" or "ENDSEC")
                {
                    block = null;
                }
                current = value is "LINE" or "DIMENSION" or "TEXT" or "CIRCLE" or "ARC" or "SOLID" or "LWPOLYLINE"
                              ? new _DxfEntity(value, null, new(), block)
                              : null;
                if (current != null)
                {
                    entities.Add(current);
                }
                continue;
            }
            if (inBlockHeader && code == 2)
            {
                block = value;
                continue;
            }
            if (current == null)
                continue;

            if (code == 8)
            {
                entities[^1] = current = current with { Layer = value };
            }
            else if (code == 2 && current.Type == "DIMENSION")
            {
                entities[^1] = current = current with { BlockName = value };
            }
            else if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var number))
            {
                current.Codes.Add((code, number));
            }
        }
        return entities;
    }

    //--------------------------------------------------------------------------------------------------

    MemoryStream RunExporter(bool useTriangulation, Ax3 projection, DxfVersion version, DxfFlags flags, params Body[] bodies)
    {
        var hlrEdgeTypes = HlrEdgeTypes.VisibleSharp | HlrEdgeTypes.VisibleOutline | HlrEdgeTypes.VisibleSmooth 
                           | HlrEdgeTypes.HiddenSharp | HlrEdgeTypes.HiddenOutline;
        IBrepSource[] sources = bodies.Select(body => (IBrepSource)new BodyBrepSource(body)).ToArray();
        var hlrBrepDrawing = HlrDrawing.Create(projection, hlrEdgeTypes, sources);
        hlrBrepDrawing.UseTriangulation = useTriangulation;

        var drawing = new Drawing();
        drawing.Add(hlrBrepDrawing);

        return DxfDrawingExporter.Export(drawing, version, flags);
    }

    #endregion
}