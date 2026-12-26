using Macad.Core;
using Macad.Core.Annotations;
using Macad.Core.Drawing;
using Macad.Core.Shapes;
using Macad.Core.Toolkits;
using Macad.Core.Topology;
using Macad.Interaction.Panels;
using Macad.Occt;
using Macad.Occt.Helper;
using Macad.Test.Utils;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Xml;
using Macad.Common;

namespace Macad.Test.Interaction.Drawing;

[TestFixture]
public class WpfDrawingRendererTests
{
    const string _BasePath = @"Interaction\Drawing\WpfDrawingRenderer";

    readonly Ax3 _Projection = new Ax3(Pnt.Origin, new Vec(1, 1, 1).ToDir(), new Vec(-2, 0, -1).ToDir());
    readonly Ax3 _TopProjection = new Ax3(Pnt.Origin, Dir.DZ, Dir.DX);

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitEmpty();
        TestSetup.SetupWpf();
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        Context.Current.Deinit();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Simple()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Create WPF preview
        var xaml = RenderHlrToXaml(false, _Projection, null, imprint.Body);

        // Compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Simple.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PolySimple()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Create WPF preview
        var xaml = RenderHlrToXaml(true, _Projection, null, imprint.Body);

        // Compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "PolySimple.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Complex()
    {
        // Load geometry
        var body = TestData.GetBodyFromBRep(@"SourceData\Brep\Motor-c.brep");

        // Create WPF preview
        var xaml = RenderHlrToXaml(false, _Projection, null, body);

        // Compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Complex.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RudderBlade()
    {
        // Load geometry
        var body = TestData.GetBodyFromBRep(@"SourceData\Brep\Rudder.brep");

        // Create WPF preview
        var xaml = RenderHlrToXaml(false, _Projection, null, body);

        // Compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "RudderBlade.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Circle()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint();
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Create WPF preview
        var xaml = RenderHlrToXaml(false, _TopProjection, null, imprint.Body);

        // Compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Circle.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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

        // Create WPF preview
        var xaml = RenderHlrToXaml(false, _TopProjection, null, imprint.Body, box.Body);

        // Compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "CircleArc.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Ellipse()
    {
        // Create simple geometry
        var imprint = TestGeomGenerator.CreateImprint(TestSketchGenerator.SketchType.Ellipse);
        Assert.That(imprint.Make(Shape.MakeFlags.None), Is.True);

        // Create WPF preview
        var xaml = RenderHlrToXaml(false, _TopProjection, null, imprint.Body);

        // Compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "Ellipse.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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
        var svg = RenderHlrToXaml(false, _TopProjection, HlrEdgeTypes.VisibleSharp, imprint.Body);

        // Write to file and compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "EllipseTranslated.xaml"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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

        // Create WPF preview
        var xaml = RenderHlrToXaml(false, _TopProjection, null, imprint.Body, box.Body);

        // Compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "EllipseArc.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("OCCT 28242")]
    public void PolyComplex()
    {
        // Load geometry
        var body = TestData.GetBodyFromBRep(@"SourceData\Brep\Motor-c.brep");

        // Create WPF preview
        var xaml = RenderHlrToXaml(true, _Projection, null, body);

        // Compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "PolyComplex.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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

        var xaml = SerializeToXaml(WpfDrawingRenderer.CreateDrawingGroup(template.CreateDrawing()));
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "SimpleContour.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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

        var xaml = SerializeToXaml(WpfDrawingRenderer.CreateDrawingGroup(template.CreateDrawing()));
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "TwoLayerCutout.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void HolesInPaths()
    {
        var source = TestData.GetBodyFromBRep(Path.Combine(@"Exchange\Svg\ExportDrawing", "HolesInPaths_Source.brep"));
        Assert.That(source?.GetBRep() != null);

        var component = new EtchingMaskComponent()
        {
            Owner = source,
            LayerCount = 1
        };
        Assert.That(component.Make(), Is.True);

        var xaml = SerializeToXaml(WpfDrawingRenderer.CreateDrawingGroup(component.CreateDrawing()));
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "HolesInPaths.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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

        var xaml = SerializeToXaml(WpfDrawingRenderer.CreateDrawingGroup(component.CreateDrawing()));
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "TwoLayerEtchMask.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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

        var xaml = SerializeToXaml(WpfDrawingRenderer.CreateDrawingGroup(template.CreateDrawing()));
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "MultipleHoles.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BoundaryIsClosed()
    {
        var source = TestData.GetBodyFromBRep(Path.Combine(@"Exchange\Svg\ExportDrawing", "BoundaryIsClosed_Source.brep"));
        Assert.That(source?.GetBRep() != null);

        var template = new SliceContourComponent()
        {
            Owner = source,
            LayerCount = 1,
        };
        Assert.That(template.Make(), Is.True);

        var xaml = SerializeToXaml(WpfDrawingRenderer.CreateDrawingGroup(template.CreateDrawing()));
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "BoundaryIsClosed.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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

        var xaml = SerializeToXaml(WpfDrawingRenderer.CreateDrawingGroup(template.CreateDrawing()));
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "LocatedWire.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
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

        var drawing = new Macad.Core.Drawing.Drawing();
        drawing.Add(dim);

        var xaml = SerializeToXaml(WpfDrawingRenderer.CreateDrawingGroup(drawing));
        Assert.That(xaml, Is.Not.Null);

        // Compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "LengthDimension.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The arc is followed by lines that do not start at its end, to the arrows and below the text.
    /// </summary>
    [TestCase(38, 8, null)] // Arrows outside
    [TestCase(38, 40, "A long text that does not fit into the arc")]
    [TestCase(5, 10, null)] // Both
    [TestCase(90, 40, null)] // Neither
    public void AngleDimensionHasNoExtraLines(double angle, double radius, string text)
    {
        var dim = new AngleDimension()
        {
            CenterPoint = Pnt2d.Origin,
            FirstPoint = new Pnt2d(3, 0),
            SecondPoint = new Pnt2d(3 * Math.Cos(angle.ToRad()), 3 * Math.Sin(angle.ToRad())),
            Position = new Pnt2d(radius * Math.Cos(angle.ToRad() / 2), radius * Math.Sin(angle.ToRad() / 2)),
            AutoText = text == null,
            Text = text
        };
        var hasOutsideLines = _AssertNoExtraLines(dim) > 2; // Besides the extension lines
        Assert.That(hasOutsideLines, Is.EqualTo(angle < 90));
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(20, 5)] // Arrows and text outside
    [TestCase(60, 60)] // Neither
    public void ArcLengthDimensionHasNoExtraLines(double angle, double radius)
    {
        var dim = new ArcLengthDimension
        {
            CenterPoint = Pnt2d.Origin,
            FirstPoint = new Pnt2d(radius, 0),
            SecondPoint = new Pnt2d(radius * Math.Cos(angle.ToRad()), radius * Math.Sin(angle.ToRad())),
            Position = new Pnt2d((radius + 3) * Math.Cos(angle.ToRad() / 2), (radius + 3) * Math.Sin(angle.ToRad() / 2))
        };
        _AssertNoExtraLines(dim);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The border hides what is behind it, but does not stand out from what the drawing is shown on.
    /// </summary>
    [Test]
    public void BordersAreFilledWithThePaper()
    {
        foreach (var element in new DrawingElement[]
                 {
                     new NumberElement(new Pnt2d(10, 10), "1", BorderShape.Circle),
                     new SymbolElement(new Pnt2d(10, 10), AnnotationSymbol.Glue, BorderShape.Square),
                     new NoteElement(new Pnt2d(10, 10), ["Note"], true)
                 })
        {
            var drawing = new Macad.Core.Drawing.Drawing();
            drawing.Add(element);

            var byDefault = __Fills(WpfDrawingRenderer.CreateDrawingGroup(drawing)).ToList();
            Assert.That(((SolidColorBrush)byDefault.First()).Color, Is.EqualTo(System.Windows.Media.Colors.White), element.GetType().Name);

            var onGrey = __Fills(WpfDrawingRenderer.CreateDrawingGroup(drawing, Brushes.Gray)).ToList();
            Assert.That(onGrey.First(), Is.SameAs(Brushes.Gray), element.GetType().Name);
            Assert.That(onGrey.Skip(1).Select(brush => ((SolidColorBrush)brush).Color), Is.All.EqualTo(System.Windows.Media.Colors.Black), "The text");
            Assert.That(onGrey.Count, Is.EqualTo(byDefault.Count));
        }

        //----

        static IEnumerable<Brush> __Fills(System.Windows.Media.Drawing drawing)
        {
            return drawing switch
            {
                DrawingGroup group => group.Children.SelectMany(__Fills),
                GeometryDrawing { Brush: { } brush } => [brush],
                _ => []
            };
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PipeDrawingWithASmallBendHasNoExtraLines()
    {
        var sketch = Macad.Core.Shapes.Sketch.Create();
        var body = Body.Create(sketch);
        var sb = new SketchBuilder(sketch);
        sb.StartPath(0, 0);
        sb.LineTo(30, 0);
        sb.LineTo(53.6, 18.5); // 38 degrees
        var pipe = Pipe.Create(body);
        Assert.That(pipe.Make(Shape.MakeFlags.None), Is.True);

        _AssertNoExtraLines(Core.Drawing.PipeDrawing.Create(pipe.Body));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PipeDrawing()
    {
        var pipe = TestGeomGenerator.CreatePipe();
        var pipeDrawing = Core.Drawing.PipeDrawing.Create(pipe.Body);
        Assert.That(pipeDrawing.Extents, Is.Not.Null);

        var drawing = new Macad.Core.Drawing.Drawing
        {
            DimensionTextFormat = Macad.Core.Drawing.DimensionTextFormat.Classic
        };
        drawing.Add(pipeDrawing);

        var xaml = SerializeToXaml(WpfDrawingRenderer.CreateDrawingGroup(drawing));
        Assert.That(xaml, Is.Not.Null);

        // Compare
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "PipeDrawing.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [Description("Tests rendering of an elliptical curve with first parameter <0. This led to a construction exception.")]
    public void EllipseWrappedAsCurve()
    {
        var box = TestGeomGenerator.CreateBox();
        var offset = Offset.Create(box.Body);
        Assert.That(box.Make(Shape.MakeFlags.None), Is.True);

        // This test is a bit flaky, so we run it multiple times to catch the crashes
        Ax3 projection = new Ax3(new(-10.55, -0.19, 152.55), new(0.4, 0.8, 0.46));
        MemoryStream xaml = null;
        Assert.That(() => xaml = RenderHlrToXaml(false, projection, HlrEdgeTypes.HiddenSmooth, offset.Body), Throws.Nothing);
        Assert.That(xaml, Is.Not.Null);
    }

    //--------------------------------------------------------------------------------------------------
    
    [Test]
    public void EllipseWrapped()
    {
        var body = TestGeomGenerator.CreateHollowCylinder()?.Body;
        Assert.That(body, Is.Not.Null);

        var section = CrossSection.Create(body, Pln.XOY.Translated(new Vec(0, 0, 5)));
        Assert.That(section, Is.Not.Null);
        AssertHelper.IsMade(section);

        MemoryStream xaml = RenderHlrToXaml(false, _Projection, null, section.Body);
        Assert.That(xaml, Is.Not.Null);

        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "EllipseWrapped.xaml"), xaml, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------
    //--------------------------------------------------------------------------------------------------

    #region Helper Methods

    /// <summary>
    /// Compares the straight lines of the preview with the lines the element draws, without the arrows.
    /// </summary>
    /// <returns>The number of lines.</returns>
    static int _AssertNoExtraLines(DrawingElement element)
    {
        var drawing = new Macad.Core.Drawing.Drawing();
        drawing.Add(element);
        var recorder = new TestDrawingRenderer();
        drawing.Render(recorder);

        var lines = new List<(Point Start, Point End)>();
        __Collect(WpfDrawingRenderer.CreateDrawingGroup(drawing));
        Assert.That(lines.Select(line => __Format(line.Start, line.End)),
                    Is.EquivalentTo(recorder.Lines.Select(line => __Format(new Point(line.Start.X, -line.Start.Y), new Point(line.End.X, -line.End.Y)))));
        return lines.Count;

        //----

        string __Format(Point start, Point end)
        {
            return FormattableString.Invariant($"{start.X + 0.0:F3},{start.Y + 0.0:F3} to {end.X + 0.0:F3},{end.Y + 0.0:F3}").Replace("-0.000", "0.000");
        }

        void __Collect(System.Windows.Media.Drawing node)
        {
            switch (node)
            {
                case DrawingGroup group:
                    foreach (var child in group.Children)
                    {
                        __Collect(child);
                    }
                    break;

                case GeometryDrawing { Geometry: LineGeometry line }:
                    lines.Add((line.StartPoint, line.EndPoint));
                    break;

                case GeometryDrawing { Geometry: PathGeometry path }:
                    foreach (var figure in path.Figures.Where(figure => !figure.IsClosed))
                    {
                        var position = figure.StartPoint;
                        foreach (var segment in figure.Segments)
                        {
                            if (segment is LineSegment lineSegment)
                            {
                                lines.Add((position, lineSegment.Point));
                            }
                            position = segment switch
                            {
                                LineSegment s => s.Point,
                                ArcSegment s => s.Point,
                                BezierSegment s => s.Point3,
                                _ => throw new NotSupportedException()
                            };
                        }
                    }
                    break;
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    MemoryStream RenderHlrToXaml(bool useTriangulation, Ax3 projection, HlrEdgeTypes? hlrEdgeTypes, params Body[] bodies)
    {
        hlrEdgeTypes ??= HlrEdgeTypes.VisibleSharp | HlrEdgeTypes.VisibleOutline | HlrEdgeTypes.VisibleSmooth
                         | HlrEdgeTypes.HiddenSharp | HlrEdgeTypes.HiddenOutline;
        IBrepSource[] sources = bodies.Select(body => (IBrepSource)new BodyBrepSource(body)).ToArray();
        var hlrBrepDrawing = HlrDrawing.Create(projection, hlrEdgeTypes.Value, sources);
        hlrBrepDrawing.UseTriangulation = useTriangulation;

        var drawing = new Macad.Core.Drawing.Drawing();
        drawing.Add(hlrBrepDrawing);

        return SerializeToXaml(WpfDrawingRenderer.CreateDrawingGroup(drawing));
    }

    //--------------------------------------------------------------------------------------------------

    static MemoryStream SerializeToXaml(System.Windows.Media.Drawing drawing)
    {
        var sb = new StringBuilder();
        using var writer = new StringWriter(sb);
        using var xmlWriter = new XmlTextWriter(writer);
        xmlWriter.Formatting = Formatting.Indented;
        xmlWriter.Indentation = 2;
        System.Windows.Markup.XamlWriter.Save(drawing, xmlWriter);
        return new(Encoding.UTF8.GetBytes(sb.ToString()));
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}
