using System;
using System.Collections.Generic;
using System.Linq;
using Macad.Core.Annotations;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Annotations;

[TestFixture]
public class AnnotationSymbolTests
{
    const double _Precision = 1e-9;
    const double _Size = 20; // As in the viewport

    static IEnumerable<AnnotationSymbol> _AllAndUnknown => AnnotationSymbol.All.Append(AnnotationSymbol.Unknown);

    //--------------------------------------------------------------------------------------------------

    static IEnumerable<Pnt2d> _Points(AnnotationSymbol symbol, double size)
    {
        return symbol.GetStrokes(size).SelectMany(stroke => stroke.Flatten());
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NamesAreStable()
    {
        // Stored in files, must not change after a release
        Assert.That(AnnotationSymbol.All.Select(symbol => symbol.Name), Is.EqualTo(new[]
        {
            "Glue", "NoGlue", "Cut", "Score", "Drill", "Sand", "Paint", "MountainFold", "ValleyFold", "BothSides", "TurnOver", "Optional", "Attention"
        }));
        Assert.That(AnnotationSymbol.Find("Glue"), Is.SameAs(AnnotationSymbol.Glue));
        Assert.That(AnnotationSymbol.Find("Weld"), Is.Null);
        Assert.That(AnnotationSymbol.Find(""), Is.Null, "The placeholder is not found");
        Assert.That(AnnotationSymbol.Find(null), Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [TestCaseSource(nameof(_AllAndUnknown))]
    public void LiesWithinTheGrid(AnnotationSymbol symbol)
    {
        foreach (var point in _Points(symbol, AnnotationSymbol.GridSize))
        {
            Assert.That(Math.Max(Math.Abs(point.X), Math.Abs(point.Y)), Is.LessThanOrEqualTo(12 + _Precision), symbol.Name);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void StrokesAreScaledAndPointUp()
    {
        // A bar from (12, 3) to (12, 16) and a dot at (12, 20.5), from the upper left corner of the grid
        var strokes = AnnotationSymbol.Attention.GetStrokes(48);
        var bar = (LineStroke)strokes[0];
        Assert.That(bar.Points[0].Distance(new Pnt2d(0, 18)), Is.LessThan(_Precision));
        Assert.That(bar.Points[1].Distance(new Pnt2d(0, -8)), Is.LessThan(_Precision));
        var dot = (CircleStroke)strokes[1];
        Assert.That(dot.Center.Distance(new Pnt2d(0, -17)), Is.LessThan(_Precision));
        Assert.That(dot.Radius, Is.EqualTo(2).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ArcsMeetTheirLines()
    {
        // The drop of the tube: the ends of the arc are those of the line to its tip, the arc runs below them
        var strokes = AnnotationSymbol.Glue.GetStrokes(AnnotationSymbol.GridSize);
        var tip = strokes[3].Flatten();
        var arc = strokes[4].Flatten();
        Assert.That(new[] { arc[0].Distance(tip[0]), arc[^1].Distance(tip[^1]) }, Is.All.LessThan(0.02));
        Assert.That(arc.Min(point => point.Y), Is.EqualTo(12 - 22.5).Within(0.02));

        // The question mark: the arc goes over the top to where the line starts
        strokes = AnnotationSymbol.Optional.GetStrokes(AnnotationSymbol.GridSize);
        arc = strokes[0].Flatten();
        Assert.That(arc[0].Distance(strokes[1].Flatten()[0]), Is.LessThan(0.02));
        Assert.That(arc.Max(point => point.Y), Is.EqualTo(12 - 2.5).Within(0.02));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The dashes are strokes, so every target can draw them in its only line style.
    /// </summary>
    [Test]
    public void UnknownIsMadeOfSeparateDashes()
    {
        var strokes = AnnotationSymbol.Unknown.GetStrokes(AnnotationSymbol.GridSize);
        Assert.That(strokes.Count, Is.GreaterThan(12));
        foreach (var stroke in strokes)
        {
            var points = stroke.Flatten();
            double length = Enumerable.Range(1, points.Count - 1).Sum(i => points[i - 1].Distance(points[i]));
            Assert.That(length, Is.LessThan(3.6 + _Precision));
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EveryBorderGoesAroundEverySymbol([ValueSource(nameof(_AllAndUnknown))] AnnotationSymbol symbol, [Range(0, 4)] int borderIndex)
    {
        var border = BorderShape.All[borderIndex];
        var (width, height, size) = symbol.GetBorderSize(border, _Size);
        var outline = border.GetOutline(width, height, size);
        double margin = double.MaxValue;
        for (int i = 0; i < outline.Count; i++)
        {
            // Counterclockwise, so the inside is on the left
            var start = outline[i];
            var end = outline[(i + 1) % outline.Count];
            foreach (var point in _Points(symbol, _Size))
            {
                double cross = (end.X - start.X) * (point.Y - start.Y) - (end.Y - start.Y) * (point.X - start.X);
                margin = Math.Min(margin, cross / start.Distance(end));
            }
        }
        Assert.That(margin, Is.GreaterThan(1.3), "At least a line width");
    }
}
