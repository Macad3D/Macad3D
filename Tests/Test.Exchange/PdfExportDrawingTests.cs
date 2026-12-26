using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Macad.Common;
using Macad.Core.Drawing;
using Macad.Core;
using Macad.Core.Shapes;
using Macad.Core.Toolkits;
using Macad.Core.Topology;
using Macad.Exchange;
using Macad.Exchange.Pdf;
using Macad.Occt;
using Macad.Occt.Helper;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Exchange;

[TestFixture]
public class PdfExportDrawingTests
{
    const string _BasePath = @"Exchange\Pdf\ExportDrawing";

    //--------------------------------------------------------------------------------------------------

    readonly Ax3 _Projection = new Ax3(Pnt.Origin, new Vec(1, 1, 1).ToDir(), new Vec(-2, 0, -1).ToDir());
    readonly Ax3 _TopProjection = new Ax3(Pnt.Origin, Dir.DZ, Dir.DX);

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        PdfDomDocument.UseCompression = false;
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        PdfDomDocument.UseCompression = true;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Simple()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Create Hlr Exporter
        var pdf = RunExporter(false, _Projection, imprint.Body);
            
        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Simple.pdf"), pdf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SimpleCompressed()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Create Hlr Exporter
        PdfDomDocument.UseCompression = true;
        var pdf = RunExporter(false, _Projection, imprint.Body);
            
        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "SimpleCompressed.pdf"), pdf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Circle()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Create Hlr Exporter
        var pdf = RunExporter(false, _TopProjection, imprint.Body );

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Circle.pdf"), pdf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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
        Assert.That(box.Make(Shape.MakeFlags.None), Is.True);

        // Create Hlr Exporter
        var pdf = RunExporter(false, _TopProjection, imprint.Body, box.Body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "CircleArc.pdf"), pdf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Ellipse()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint(TestSketchGenerator.SketchType.Ellipse);
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Create Hlr Exporter
        var pdf = RunExporter(false, _TopProjection, imprint.Body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Ellipse.pdf"), pdf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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
        Assert.That(box.Make(Shape.MakeFlags.None), Is.True);

        // Create Hlr Exporter
        var pdf = RunExporter(false, _TopProjection, imprint.Body, box.Body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "EllipseArc.pdf"), pdf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Complex()
    {
        // Load geometry
        var body = TestData.GetBodyFromBRep(@"SourceData\Brep\Motor-c.brep");

        // Create Hlr Exporter
        var pdf = RunExporter(false, _Projection, body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Complex.pdf"), pdf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void RudderBlade()
    {
        // Load geometry
        var body = TestData.GetBodyFromBRep(@"SourceData\Brep\Rudder.brep");

        // Create Hlr Exporter
        var pdf = RunExporter(false, _Projection, body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "RudderBlade.pdf"), pdf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void BoundaryIsClosed()
    {
        var source = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "BoundaryIsClosed_Source.brep"));
        Assert.That(source?.GetBRep() != null);

        var template = new SliceContourComponent()
        {
            Owner = source,
            LayerCount = 1,
        };
        Assert.That(template.Make(), Is.True);
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "BoundaryIsClosed_TestResult.pdf"));
        Assert.That(template.Export(path, new PdfExchanger()), Is.True);

        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "BoundaryIsClosed.pdf"), path, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void HolesInPaths()
    {
        var source = TestData.GetBodyFromBRep(Path.Combine(_BasePath, "HolesInPaths_Source.brep"));
        Assert.That(source?.GetBRep() != null);

        var component = new EtchingMaskComponent()
        {
            Owner = source,
            LayerCount = 1
        };
        Assert.That(component.Make(), Is.True);

        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "HolesInPaths_TestResult.pdf"));
        Assert.That(component.Export(path, new PdfExchanger()), Is.True);

        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "HolesInPaths.pdf"), path, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void Dimension()
    {
        // Create simple geometry
        // The classic text without unit: the embedded font subset differs between machines,
        // and the reference variants are made for these characters
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(-10, 5),
            SecondPoint = new Pnt2d(10, 10),
        };

        Drawing drawing = new()
        {
            DimensionTextFormat = DimensionTextFormat.Classic
        };
        drawing.Add(dim);

        var pdf = PdfDrawingExporter.Export(drawing);
        Assert.That(pdf, Is.Not.Null);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Dimension.pdf"), pdf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    static IEnumerable<TestCaseData> _DimensionTypes()
    {
        yield return new TestCaseData(typeof(LengthDimension));
        yield return new TestCaseData(typeof(AngleDimension));
        yield return new TestCaseData(typeof(RadiusDimension));
        yield return new TestCaseData(typeof(DiameterDimension));
        yield return new TestCaseData(typeof(ArcLengthDimension));
        yield return new TestCaseData(typeof(Leader));
    }

    //--------------------------------------------------------------------------------------------------

    [TestCaseSource(nameof(_DimensionTypes))]
    public void NotToScaleUnderlineIsStroked(System.Type type)
    {
        // One more line is stroked in black than without the underline
        Assert.That(_CountStrokes(true), Is.EqualTo(_CountStrokes(false) + 1));

        int _CountStrokes(bool isNotToScale)
        {
            Drawing drawing = new();
            drawing.Add(_CreateDimension(type, isNotToScale));
            var pdf = PdfDrawingExporter.Export(drawing);
            var text = Encoding.Latin1.GetString(pdf.ToArray());
            return Regex.Matches(text, @"^S\r?$", RegexOptions.Multiline).Count;
        }
    }

    //--------------------------------------------------------------------------------------------------

    static DrawingElement _CreateDimension(System.Type type, bool isNotToScale)
    {
        if (type == typeof(LengthDimension))
            return new LengthDimension { FirstPoint = new(-10, 5), SecondPoint = new(10, 10), IsNotToScale = isNotToScale };
        if (type == typeof(AngleDimension))
            return new AngleDimension { CenterPoint = new(0, 0), FirstPoint = new(20, 0), SecondPoint = new(0, 20), Position = new(20, 20), IsNotToScale = isNotToScale };
        if (type == typeof(RadiusDimension))
            return new RadiusDimension { CenterPoint = new(0, 0), CurvePoint = new(10, 0), Position = new(20, 0), IsNotToScale = isNotToScale };
        if (type == typeof(DiameterDimension))
            return new DiameterDimension { FirstPoint = new(-10, 0), SecondPoint = new(10, 0), Position = new(20, 0), IsNotToScale = isNotToScale };
        if (type == typeof(ArcLengthDimension))
            return new ArcLengthDimension { CenterPoint = new(0, 0), FirstPoint = new(20, 0), SecondPoint = new(0, 20), Position = new(20, 20), IsNotToScale = isNotToScale };
        return new Leader { TipPoint = new(0, 0), Position = new(10, 10), Text = "12.5 mm", IsNotToScale = isNotToScale };
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void MultipleDimensions()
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

        var dxf = PdfDrawingExporter.Export(drawing);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "MultipleDimensions.pdf"), dxf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void TextWithUmlauts()
    {
        Drawing drawing = new();
        drawing.Add(new TextElement("ö 23°", DrawingRenderHelper.GetDefaultFontStyle()));

        var pdf = PdfDrawingExporter.Export(drawing);
        Assert.That(pdf, Is.Not.Null);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "TextWithUmlauts.pdf"), pdf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TextWithUnicode()
    {
        Drawing drawing = new();
        drawing.Add(new TextElement("κόσμε", DrawingRenderHelper.GetDefaultFontStyle()));

        var pdf = PdfDrawingExporter.Export(drawing);
        Assert.That(pdf, Is.Not.Null);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "TextWithUnicode.pdf"), pdf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FontIsNonStandard()
    {
        Drawing drawing = new();
        drawing.Add(new TextElement("Hello World!", new FontStyle("Comic Sans MS", 3.0f)));

        var pdf = PdfDrawingExporter.Export(drawing);
        Assert.That(pdf, Is.Not.Null);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "FontIsNonStandard.pdf"), pdf, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }
                
    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void FontSharedAcrossSizes()
    {
        Drawing drawing = new();
        drawing.Add(new TextElement("Small", new FontStyle("Arial", 3.0f)));
        drawing.Add(new TextElement("Large", new FontStyle("Arial", 3.5f)));
        drawing.Add(new TextElement("Other", new FontStyle("Comic Sans MS", 3.0f)));

        var pdf = PdfDrawingExporter.Export(drawing);
        Assert.That(pdf, Is.Not.Null);
        string text = Encoding.Latin1.GetString(pdf.ToArray());

        // One font resource and one embedded font program per family
        Assert.That(Regex.Matches(text, @"/Type /Font\b").Count, Is.EqualTo(2));
        Assert.That(Regex.Matches(text, @"/FontFile2\b").Count, Is.EqualTo(2));

        // Size is set per text in the content stream
        Assert.That(text, Does.Contain("/F1 3 Tf"));
        Assert.That(text, Does.Contain("/F1 3.5 Tf"));
        Assert.That(text, Does.Contain("/F2 3 Tf"));

        // Characters of all sizes are collected into the shared font: "Small" + "Large" spans 'L' to 'r'
        Assert.That(text, Does.Contain($"/FirstChar {(int)'L'}\n"));
        Assert.That(text, Does.Contain($"/LastChar {(int)'r'}\n"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UnicodePath()
    {
        // Write
        Drawing drawing = new();
        drawing.Add(new TextElement("Hello World!", new FontStyle("Comic Sans MS", 3.0f)));
        var exchanger = new PdfExchanger();
        var path = Path.Combine(TestData.TempDirectory, $"Pdf_Unicode_{TestData.UnicodeTestString}.pdf");
        File.Delete(path);
        Assert.That((exchanger as IDrawingExporter).DoExport(path, drawing), Is.True);
        Assert.That(File.Exists(path));
        File.Delete(path);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DegenerateAngleDimensions()
    {
        // PDF draws arcs as curves, which cannot be made from an empty arc
        Drawing drawing = new();
        drawing.Add(new AngleDimension { CenterPoint = Pnt2d.Origin, FirstPoint = new Pnt2d(3, 0), SecondPoint = new Pnt2d(3, 0), Position = new Pnt2d(5, 5) });
        drawing.Add(new AngleDimension { CenterPoint = Pnt2d.Origin, FirstPoint = new Pnt2d(3, 0), SecondPoint = new Pnt2d(6, 0), Position = new Pnt2d(5, 0) });
        drawing.Add(new AngleDimension { CenterPoint = Pnt2d.Origin, FirstPoint = Pnt2d.Origin, SecondPoint = new Pnt2d(0, 3), Position = new Pnt2d(5, 5) });
        drawing.Add(new AngleDimension { CenterPoint = Pnt2d.Origin, FirstPoint = new Pnt2d(3, 0), SecondPoint = new Pnt2d(0, 3), Position = Pnt2d.Origin });

        // And one to draw: reflex and elliptical
        drawing.Add(new AngleDimension
        {
            CenterPoint = new Pnt2d(20, 20), FirstPoint = new Pnt2d(23, 20), SecondPoint = new Pnt2d(20, 23), Position = new Pnt2d(10, 20),
            ArcXAxis = new Vec2d(1, 0), ArcYAxis = new Vec2d(0.3, 0.5), Reflex = true
        });

        var pdf = PdfDrawingExporter.Export(drawing);
        Assert.That(pdf, Is.Not.Null);
        Assert.That(pdf.Length, Is.GreaterThan(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Annotations()
    {
        Context.InitWithDefault();
        var drawing = TestAnnotationGenerator.Create();
        var pdf = PdfDrawingExporter.Export(drawing).ToArray();

        // Only the content of the page is compared: the embedded font differs between machines
        const string path = _BasePath + @"\Annotations.pdf";
        var reference = TestData.GetTestData(path);
        var message = "Reference file not found: " + path;
        if (reference == null
            || !AssertHelper._IsSameText(_GetPageContent(reference), _GetPageContent(pdf), AssertHelper.TextCompareFlags.IgnoreFloatPrecision, out message))
        {
            TestData.WriteTestResult(pdf, _BasePath + @"\Annotations_TestResult.pdf");
            Assert.Fail(message);
        }
    }

    //--------------------------------------------------------------------------------------------------

    static string[] _GetPageContent(byte[] pdf)
    {
        // The first stream of the file
        return Encoding.Latin1.GetString(pdf).Split('\n').SkipWhile(line => line != "stream").TakeWhile(line => line != "endstream").ToArray();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TypographicCharactersHaveAGlyph()
    {
        // In WinAnsiEncoding, these are not at the place they have in Unicode
        Drawing drawing = new();
        drawing.Add(new NoteElement(new Pnt2d(20, 20), ["\u20ac"], true));

        var text = Encoding.Latin1.GetString(PdfDrawingExporter.Export(drawing).ToArray());
        Assert.That(text, Does.Contain("/FirstChar 128\n"));
        Assert.That(Regex.Match(text, @"/Widths \[(\d+)\]").Groups[1].Value, Is.Not.EqualTo("0").And.Not.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    #region Helper

    MemoryStream RunExporter(bool useTriangulation, Ax3 projection, params Body[] bodies)
    {
        var hlrEdgeTypes = HlrEdgeTypes.VisibleSharp | HlrEdgeTypes.VisibleOutline | HlrEdgeTypes.VisibleSmooth 
                           | HlrEdgeTypes.HiddenSharp | HlrEdgeTypes.HiddenOutline;
        IBrepSource[] sources = bodies.Select(body => (IBrepSource)new BodyBrepSource(body)).ToArray();
        var hlrBrepDrawing = HlrDrawing.Create(projection, hlrEdgeTypes, sources);
        hlrBrepDrawing.UseTriangulation = useTriangulation;

        var drawing = new Drawing();
        drawing.Add(hlrBrepDrawing);

        return PdfDrawingExporter.Export(drawing);
    }

    //--------------------------------------------------------------------------------------------------

    class TextElement : DrawingElement
    {
        public string Text { get; set; }
        public FontStyle Style { get; set; }
            
        public TextElement(string text, FontStyle style)
        {
            Text = text;
            Style = style;
        }

        public override bool Render(IDrawingRenderer renderer)
        {
            renderer.BeginGroup("Text");
            renderer.SetStyle(null, new FillStyle(Color.Black), Style);
            renderer.Text(Text, Pnt2d.Origin, 0.0);
            renderer.EndGroup();
            return true;
        }

        protected override void CalculateExtents()
        {
            var aabb = new Bnd_Box2d();
            aabb.Add(Pnt2d.Origin);
            aabb.Add(DrawingRenderHelper.MeasureText(Text, Style).ToPnt());
            Extents = aabb;
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}