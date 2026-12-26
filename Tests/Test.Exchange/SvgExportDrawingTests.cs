using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Test.Utils;
using Macad.Core.Drawing;
using Macad.Exchange.Svg;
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
public class SvgExportDrawingTests
{
    const string _BasePath = @"Exchange\Svg\ExportDrawing";

    //--------------------------------------------------------------------------------------------------

    readonly Ax3 _Projection = new Ax3(Pnt.Origin, new Vec(1, 1, 1).ToDir(), new Vec(-2, 0, -1).ToDir());
    readonly Ax3 _TopProjection = new Ax3(Pnt.Origin, Dir.DZ, Dir.DX);
        
    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void Setup()
    {
        Context.InitEmpty();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Simple()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Create Hlr Exporter
        var svg = RunExporter(false, _Projection, null, imprint.Body);
            
        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Simple.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("OCCT 28242")]
    public void PolySimple()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Create Hlr Exporter
        var svg = RunExporter(true, _Projection, null, imprint.Body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "PolySimple.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Complex()
    {
        // Load geometry
        var body = TestData.GetBodyFromBRep(@"SourceData\Brep\Motor-c.brep");

        // Create Hlr Exporter
        var svg = RunExporter(false, _Projection, null, body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Complex.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void RudderBlade()
    {
        // Load geometry
        var body = TestData.GetBodyFromBRep(@"SourceData\Brep\Rudder.brep");

        // Create Hlr Exporter
        var svg = RunExporter(false, _Projection, null, body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "RudderBlade.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("OCCT 28242")]
    public void PolyComplex()
    {
        // Load geometry
        var body = TestData.GetBodyFromBRep(@"SourceData\Brep\Motor-c.brep");

        // Create Hlr Exporter
        var svg = RunExporter(true, _Projection, null, body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "PolyComplex.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Circle()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Create Hlr Exporter
        var svg = RunExporter(false, _TopProjection, null, imprint.Body );

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Circle.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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
        var svg = RunExporter(false, _TopProjection, null, imprint.Body, box.Body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "CircleArc.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Ellipse()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint(TestSketchGenerator.SketchType.Ellipse);
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Create Hlr Exporter
        var svg = RunExporter(false, _TopProjection, null, imprint.Body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Ellipse.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("Correct transformation of ellipse coordinates if they have a translation")]
    public void EllipseTranslated()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint(TestSketchGenerator.SketchType.Ellipse);
        imprint.Body.Position = new Pnt(20, 30, 40);
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Create Hlr Exporter
        var svg = RunExporter(false, _TopProjection, HlrEdgeTypes.VisibleSharp, imprint.Body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "EllipseTranslated.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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
        var svg = RunExporter(false, _TopProjection, null, imprint.Body, box.Body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "EllipseArc.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "SimpleContour_TestResult.svg"));
        Assert.That(template.Export(path, new SvgExchanger()), Is.True);

        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "SimpleContour.svg"), path, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "TwoLayerContour_TestResult.svg"));
        Assert.That(template.Export(path, new SvgExchanger()), Is.True);

        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "TwoLayerContour.svg"), path, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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
        //AssertHelper.IsSameModel2D(template.Layers[0], Path.Combine(_BasePath, "HolesInPaths"));
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "HolesInPaths_TestResult.svg"));
        Assert.That(component.Export(path, new SvgExchanger()), Is.True);

        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "HolesInPaths.svg"), path, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "TwoLayerEtchMask_TestResult.svg"));
        Assert.That(component.Export(path, new SvgExchanger()), Is.True);

        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "TwoLayerEtchMask.svg"), path, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "MultipleHoles_TestResult.svg"));
        Assert.That(template.Export(path, new SvgExchanger()), Is.True);

        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "MultipleHoles.svg"), path, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "BoundaryIsClosed_TestResult.svg"));
        Assert.That(template.Export(path, new SvgExchanger()), Is.True);

        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "BoundaryIsClosed.svg"), path, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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
        var path = Path.Combine(TestData.TestDataDirectory, Path.Combine(_BasePath, "LocatedWire_TestResult.svg"));

        try
        {
            Assert.That(template.Export(path, new SvgExchanger()), Is.True);
        }
        catch (SEHException)
        {
            var info = ExceptionHelper.GetNativeExceptionInfo(Marshal.GetExceptionPointers());
            TestContext.Out.WriteLine(info.Message);
            throw;
        }

        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "LocatedWire.svg"), path, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------
        
    [Test]
    public void TagGroupsAsLayers()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Create Hlr Exporter
        SvgExporterBase.TagGroupsAsLayers = true;
        var svg = RunExporter(false, _Projection, null, imprint.Body);
        SvgExporterBase.TagGroupsAsLayers = false;
            
        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "TagGroupsAsLayers.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LengthDimension()
    {
        // Create simple geometry
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(-10, 5),
            SecondPoint = new Pnt2d(10, 10),
        };

        Drawing drawing = new();
        drawing.Add(dim);

        var svg = SvgDrawingExporter.Export(drawing);
        Assert.That(svg, Is.Not.Null);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "LengthDimension.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("Edges starting or ending exactly at the drawing origin must be handled like all others")]
    public void EdgesAtOrigin()
    {
        // The box corner at the world origin is projected to the drawing origin
        var box = TestGeomGenerator.CreateBox();
        box.DimensionX = 20;
        Assert.That(box.Make(Shape.MakeFlags.None), Is.True);

        // Create Hlr Exporter
        var isoProjection = new Ax3(Pnt.Origin, new Vec(1, 1, 1).ToDir(), new Vec(-1, 1, 0).ToDir());
        var svg = RunExporter(false, isoProjection, null, box.Body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "EdgesAtOrigin.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LengthMeasurements()
    {
        Context.InitWithDefault();
        var drawing = TestMeasurementGenerator.Create();

        var svg = SvgDrawingExporter.Export(drawing);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "LengthMeasurements.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AngleMeasurements()
    {
        Context.InitWithDefault();
        var drawing = TestMeasurementGenerator.CreateAngles();

        var svg = SvgDrawingExporter.Export(drawing);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "AngleMeasurements.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RadiusMeasurements()
    {
        Context.InitWithDefault();
        var drawing = TestMeasurementGenerator.CreateRadii();

        var svg = SvgDrawingExporter.Export(drawing);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "RadiusMeasurements.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CurvedLengthMeasurements()
    {
        Context.InitWithDefault();
        var drawing = TestMeasurementGenerator.CreateCurvedLengths();

        var svg = SvgDrawingExporter.Export(drawing);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "CurvedLengthMeasurements.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Annotations()
    {
        Context.InitWithDefault();
        var drawing = TestAnnotationGenerator.Create();

        var svg = SvgDrawingExporter.Export(drawing);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Annotations.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoteWithControlCharacters()
    {
        var note = new NoteAnnotation(MeasurePoint.CreateFree(Pnt.Origin), "Glue\vhe\u0001re");
        var drawing = new Drawing();
        drawing.Add(new NoteElement(new Pnt2d(20, 20), ((NoteContent)note.Evaluate().Geometry.Content).Lines, true));

        var svg = Encoding.UTF8.GetString(SvgDrawingExporter.Export(drawing).ToArray());
        Assert.That(svg, Does.Contain(">Glue</text>"));
        Assert.That(svg, Does.Contain(">here</text>"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IndentationOfANoteIsKept()
    {
        var drawing = new Drawing();
        drawing.Add(new NoteElement(new Pnt2d(20, 20), ["Steps:", "   - glue"], true));

        var svg = Encoding.UTF8.GetString(SvgDrawingExporter.Export(drawing).ToArray());
        Assert.That(svg, Does.Match("<text[^>]*xml:space=\"preserve\"[^>]*>   - glue</text>"));
        Assert.That(svg, Does.Match("<text(?![^>]*xml:space)[^>]*>Steps:</text>"));
    }

    //--------------------------------------------------------------------------------------------------

    #region Helper

    MemoryStream RunExporter(bool useTriangulation, Ax3 projection, HlrEdgeTypes? hlrEdgeTypes = null, params Body[] bodies)
    {
        hlrEdgeTypes ??= HlrEdgeTypes.VisibleSharp | HlrEdgeTypes.VisibleOutline | HlrEdgeTypes.VisibleSmooth
                         | HlrEdgeTypes.HiddenSharp | HlrEdgeTypes.HiddenOutline;
        IBrepSource[] sources = bodies.Select(body => (IBrepSource)new BodyBrepSource(body)).ToArray();
        var hlrBrepDrawing = HlrDrawing.Create(projection, hlrEdgeTypes.Value, sources);
        hlrBrepDrawing.UseTriangulation = useTriangulation;

        var drawing = new Drawing();
        drawing.Add(hlrBrepDrawing);

        return SvgDrawingExporter.Export(drawing);
    }

    #endregion
}