using System;
using System.IO;
using System.Linq;
using Macad.Common;
using Macad.Core.Drawing;
using Macad.Exchange.Svg;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Drawings.Dimension;

[TestFixture]
public class LengthDimensionTests
{
    const string _BasePath = @"Drawing\Dimension\Length";

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        // Without a document, the drawing keeps its default name (no numbered suffix in the SVG ids).
        Context.InitEmpty();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExtentToBottom()
    {
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(-10, 5),
            SecondPoint = new Pnt2d(10, 10),
        };

        Drawing drawing = new();
        drawing.Add(dim);

        var svg = SvgDrawingExporter.Export(drawing);
        Assert.That(svg, Is.Not.Null);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "ExtentToBottom.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExtentToTop()
    {
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(-10, -5),
            SecondPoint = new Pnt2d(10, -10),
        };

        Drawing drawing = new();
        drawing.Add(dim);

        var svg = SvgDrawingExporter.Export(drawing);
        Assert.That(svg, Is.Not.Null);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "ExtentToTop.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ScaleLabeling()
    {
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(-3, -0.5),
            SecondPoint = new Pnt2d(3, -3),
        };

        Drawing drawing = new();
        drawing.Add(dim);

        var svg = SvgDrawingExporter.Export(drawing);
        Assert.That(svg, Is.Not.Null);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "ScaleLabeling.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IsNotToScale()
    {
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(-10, -5),
            SecondPoint = new Pnt2d(10, -10),
            IsNotToScale = true
        };

        Drawing drawing = new();
        drawing.Add(dim);

        var svg = SvgDrawingExporter.Export(drawing);
        Assert.That(svg, Is.Not.Null);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "IsNotToScale.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReversedCoordinates()
    {
        var dim = new LengthDimension()
        {
            SecondPoint = new Pnt2d(-10, 5),
            FirstPoint = new Pnt2d(10, 10),
        };

        Drawing drawing = new();
        drawing.Add(dim);

        var svg = SvgDrawingExporter.Export(drawing);
        Assert.That(svg, Is.Not.Null);
        AssertHelper.IsSameTextFile(Path.Combine(_BasePath, "ReversedCoordinates.svg"), svg, AssertHelper.TextCompareFlags.IgnoreFloatPrecision);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TextUsesModelSizeSettings()
    {
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(0, 0),
            SecondPoint = new Pnt2d(30, 0),
        };
        Drawing drawing = new();
        drawing.Add(dim);

        var previous = UnitSettings.Current;
        try
        {
            SvgDrawingExporter.Export(drawing);
            Assert.That(dim.Text, Is.EqualTo("30.00 mm"));

            // An inch document in Original mode: the text is in the model unit, never at original size
            UnitSettings.Current = new UnitSettings(new LengthSettings(LengthUnit.Inch, Resolution.Fraction(16)),
                                                    new LengthSettings(LengthUnit.Meter, Resolution.Auto),
                                                    0.1, 87, DisplayMode.Original);
            SvgDrawingExporter.Export(drawing);
            Assert.That(dim.Text, Is.EqualTo("1 3/16\""));
        }
        finally
        {
            UnitSettings.Current = previous;
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TextFormatComesFromDrawing()
    {
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(0, 0),
            SecondPoint = new Pnt2d(30, 0),
        };
        Drawing drawing = new()
        {
            DimensionTextFormat = DimensionTextFormat.Classic
        };
        drawing.Add(dim);
        Assert.That(dim.Drawing, Is.SameAs(drawing));

        SvgDrawingExporter.Export(drawing);
        Assert.That(dim.Text, Is.EqualTo("30.0"));

        // A change of the drawing's format applies to its dimensions
        drawing.DimensionTextFormat = null;
        SvgDrawingExporter.Export(drawing);
        Assert.That(dim.Text, Is.EqualTo("30.00 mm"));

        // The own format of a dimension wins
        drawing.DimensionTextFormat = DimensionTextFormat.Classic;
        dim.TextFormat = DimensionTextFormat.Default;
        SvgDrawingExporter.Export(drawing);
        Assert.That(dim.Text, Is.EqualTo("30.00 mm"));

        drawing.Remove(dim);
        Assert.That(dim.Drawing, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CustomTextIsKept()
    {
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(0, 0),
            SecondPoint = new Pnt2d(30, 0),
            AutoText = false,
            Text = "Custom"
        };
        Drawing drawing = new();
        drawing.Add(dim);

        SvgDrawingExporter.Export(drawing);
        Assert.That(dim.Text, Is.EqualTo("Custom"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ZeroOffset()
    {
        // The position lies on the span, in its middle
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(-10, 0),
            SecondPoint = new Pnt2d(10, 0),
            Position = new Pnt2d(0, 0),
        };

        Assert.That(dim.ComputeParameters(out var p));
        Assert.That(p.DimensionOffset.Magnitude(), Is.EqualTo(0).Within(1e-9));
        Assert.That(p.ExtensionVector.Magnitude(), Is.EqualTo(2.0).Within(1e-9));

        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder));
        Assert.That(dim.Extents.IsVoid(), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ObliqueExtensionLines()
    {
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(0, 0),
            SecondPoint = new Pnt2d(20, 0),
            Position = new Pnt2d(10, 5),
            ExtensionDirection = new Dir2d(1, 1),
        };

        Assert.That(dim.ComputeParameters(out var p));
        // The dimension line goes through the position, the extension lines run along the direction
        Assert.That(p.DimensionOffset.X, Is.EqualTo(5).Within(1e-9));
        Assert.That(p.DimensionOffset.Y, Is.EqualTo(5).Within(1e-9));
        Assert.That(p.ExtensionVector.ToDir().IsEqual(new Dir2d(1, 1), 1e-9));
        Assert.That(p.ExtensionVector.Magnitude(), Is.EqualTo(Math.Sqrt(50) + 2.0).Within(1e-9));
        // The text stands square above the dimension line
        Assert.That(p.Normal.IsEqual(Dir2d.DY, 1e-9));

        var recorder = new TestDrawingRenderer();
        Assert.That(dim.Render(recorder));
        var extensionEnd = new Pnt2d(5, 5).Translated(new Dir2d(1, 1).ToVec(2.0));
        Assert.That(recorder.Points.Any(point => point.IsEqual(extensionEnd, 1e-9)));
        Assert.That(recorder.Points.Any(point => point.IsEqual(new Pnt2d(25, 5).Translated(new Dir2d(1, 1).ToVec(2.0)), 1e-9)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ObliqueExtensionLinesPointToThePosition()
    {
        // The direction points away from the position, the extension lines still reach the dimension line
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(0, 0),
            SecondPoint = new Pnt2d(20, 0),
            Position = new Pnt2d(10, 5),
            ExtensionDirection = new Dir2d(-1, -1),
        };

        Assert.That(dim.ComputeParameters(out var p));
        Assert.That(p.DimensionOffset.X, Is.EqualTo(5).Within(1e-9));
        Assert.That(p.DimensionOffset.Y, Is.EqualTo(5).Within(1e-9));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ObliqueExtensionLinesWithZeroOffset()
    {
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(0, 0),
            SecondPoint = new Pnt2d(20, 0),
            Position = new Pnt2d(10, 0),
            ExtensionDirection = new Dir2d(-1, -1),
        };

        Assert.That(dim.ComputeParameters(out var p));
        Assert.That(p.DimensionOffset.Magnitude(), Is.EqualTo(0).Within(1e-9));
        Assert.That(p.ExtensionVector.ToDir().IsEqual(new Dir2d(-1, -1), 1e-9));
        Assert.That(p.Normal.IsEqual(Dir2d.DY.Reversed(), 1e-9));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExtensionDirectionAlongTheSpanIsSquare()
    {
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(0, 0),
            SecondPoint = new Pnt2d(20, 0),
            Position = new Pnt2d(10, 5),
            ExtensionDirection = new Dir2d(1, 0),
        };

        Assert.That(dim.ComputeParameters(out var p));
        Assert.That(p.ExtensionVector.ToDir().IsEqual(Dir2d.DY, 1e-9));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MeasuredValueIsShown()
    {
        // Drawn 20 long, but the true value is 30
        var dim = new LengthDimension()
        {
            FirstPoint = new Pnt2d(0, 0),
            SecondPoint = new Pnt2d(20, 0),
            Position = new Pnt2d(10, 5),
            MeasuredValue = 30.0
        };
        Drawing drawing = new();
        drawing.Add(dim);

        SvgDrawingExporter.Export(drawing);
        Assert.That(dim.Text, Is.EqualTo("30.00 mm"));

        // The format of the drawing applies
        drawing.DimensionTextFormat = DimensionTextFormat.Classic;
        SvgDrawingExporter.Export(drawing);
        Assert.That(dim.Text, Is.EqualTo("30.0"));

        // Without a true value, the drawn length is shown
        dim.MeasuredValue = null;
        SvgDrawingExporter.Export(drawing);
        Assert.That(dim.Text, Is.EqualTo("20.0"));
    }

    //--------------------------------------------------------------------------------------------------

}
