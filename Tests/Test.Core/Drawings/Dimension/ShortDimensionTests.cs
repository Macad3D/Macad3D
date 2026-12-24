using System;
using System.Collections.Generic;
using System.Linq;
using Macad.Common;
using Macad.Core;
using Macad.Core.Drawing;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Drawings.Dimension;

/// <summary>
/// The rule of ISO 129-1 for spans too short for their arrows or their text, the same for every dimension
/// with two arrows.
/// </summary>
[TestFixture]
public class ShortDimensionTests
{
    const double _Precision = 1e-6;
    const string _LongText = "Long label 12345";

    static double _ArrowLength => DrawingRenderHelper.GetArrowSize().Length;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitEmpty();
    }

    //--------------------------------------------------------------------------------------------------

    #region Cases

    public enum Kind
    {
        Length,
        ReversedLength,
        ObliqueLength,
        Angle,
        SwappedAngle,
        EllipticalAngle,
        ArcLength,
        EllipticalArcLength,
        ArcLengthOfMirroredAxes,
        Diameter
    }

    // A dimension whose line or arc is about as long as the span, and the ends of that line in the order
    // of its arrows
    sealed record Case(DrawingElement Dimension, Pnt2d First, Pnt2d Second)
    {
        public Dir2d Direction => new Vec2d(First, Second).ToDir();

        // How far a point is from the first end, along the line to the second one
        public double Along(Pnt2d point) => new Vec2d(First, point).Dot(Direction.ToVec());

        public double Width => First.Distance(Second);
    }

    //--------------------------------------------------------------------------------------------------

    static Case _Create(Kind kind, double span, string text, double rotationDeg, bool notToScale = false)
    {
        var rotation = rotationDeg.ToRad();
        Pnt2d __Rotated(double x, double y) => new Pnt2d(x, y).Rotated(Pnt2d.Origin, rotation);

        if (kind is Kind.Length or Kind.ReversedLength or Kind.ObliqueLength)
        {
            var sign = kind is Kind.ReversedLength ? -1 : 1;
            var shift = kind is Kind.ObliqueLength ? 8 : 0;
            return new Case(new LengthDimension
            {
                FirstPoint = __Rotated(-span / 2 * sign, 0),
                SecondPoint = __Rotated(span / 2 * sign, 0),
                Position = __Rotated(0, 8),
                ExtensionDirection = kind is Kind.ObliqueLength ? new Dir2d(1, 1).Rotated(rotation) : null,
                AutoText = false,
                Text = text,
                IsNotToScale = notToScale
            }, __Rotated(-span / 2 * sign + shift, 8), __Rotated(span / 2 * sign + shift, 8));
        }

        if (kind is Kind.Diameter)
        {
            return new Case(new DiameterDimension
            {
                FirstPoint = __Rotated(-span / 2, 0),
                SecondPoint = __Rotated(span / 2, 0),
                Position = __Rotated(span / 2 + 20, 0),
                AutoText = false,
                Text = text,
                IsNotToScale = notToScale
            }, __Rotated(-span / 2, 0), __Rotated(span / 2, 0));
        }

        // An arc around the top of a circle of the radius 40, counter-clockwise
        const double radius = 40;
        var isElliptical = kind is Kind.EllipticalAngle or Kind.EllipticalArcLength or Kind.ArcLengthOfMirroredAxes;
        var xAxis = new Vec2d(1, 0).Rotated(rotation);
        var yAxis = (isElliptical ? new Vec2d(0.3, 0.4) : new Vec2d(0, 1)).Rotated(rotation);
        Pnt2d __At(double t, double r) => Pnt2d.Origin.Translated(xAxis.Multiplied(r * Math.Cos(t))).Translated(yAxis.Multiplied(r * Math.Sin(t)));
        var from = Maths.HalfPI - span / radius / 2;
        var to = Maths.HalfPI + span / radius / 2;
        DrawingElement dimension = kind switch
        {
            Kind.Angle or Kind.SwappedAngle or Kind.EllipticalAngle => new AngleDimension
            {
                CenterPoint = Pnt2d.Origin,
                FirstPoint = __At(kind is Kind.SwappedAngle ? to : from, 30),
                SecondPoint = __At(kind is Kind.SwappedAngle ? from : to, 30),
                Position = __At(Maths.HalfPI, radius),
                ArcXAxis = isElliptical ? xAxis : null,
                ArcYAxis = isElliptical ? yAxis : null,
                AutoText = false,
                Text = text,
                IsNotToScale = notToScale
            },
            _ => new ArcLengthDimension
            {
                CenterPoint = Pnt2d.Origin,
                FirstPoint = __At(from, 30),
                SecondPoint = __At(to, 30),
                Position = __At(Maths.HalfPI, radius),
                ArcXAxis = isElliptical ? xAxis : null,
                ArcYAxis = isElliptical ? (kind is Kind.ArcLengthOfMirroredAxes ? yAxis.Reversed() : yAxis) : null,
                AutoText = false,
                Text = text,
                IsNotToScale = notToScale
            }
        };
        return new Case(dimension, __At(from, radius), __At(to, radius));
    }

    //--------------------------------------------------------------------------------------------------

    static TestDrawingRenderer _Render(DrawingElement dimension)
    {
        var recorder = new TestDrawingRenderer();
        Assert.That(dimension.Render(recorder));
        Assert.That(recorder.Paths, Has.Count.EqualTo(2), "Arrows");
        return recorder;
    }

    //--------------------------------------------------------------------------------------------------

    // The arrows with the tip next to the first and to the second end
    static (List<Pnt2d> First, List<Pnt2d> Second) _GetArrows(Case dim, TestDrawingRenderer recorder)
    {
        var first = recorder.Paths.MinBy(path => path[0].Distance(dim.First));
        var second = recorder.Paths.MinBy(path => path[0].Distance(dim.Second));
        Assert.That(first, Is.Not.SameAs(second));
        return (first, second);
    }

    //--------------------------------------------------------------------------------------------------

    static void _AssertDrawnAt(TestDrawingRenderer recorder, Pnt2d point, string message)
    {
        var onLine = recorder.Lines.Any(line =>
        {
            var along = new Vec2d(line.Start, line.End);
            var length = along.Magnitude();
            var at = new Vec2d(line.Start, point).Dot(along.Normalized());
            return at > -0.01 && at < length + 0.01
                && line.Start.Translated(along.Normalized().Multiplied(at)).Distance(point) < 0.01;
        });
        Assert.That(onLine || recorder.CurvePoints.Any(p => p.Distance(point) < 0.05), message + $": {point}");
    }

    //--------------------------------------------------------------------------------------------------

    static void _AssertExtentsCover(DrawingElement dimension, TestDrawingRenderer recorder)
    {
        var (minX, minY, maxX, maxY) = dimension.Extents.MinMax();
        foreach (var point in recorder.Points.Concat(recorder.TextCorners))
        {
            Assert.That(point.X, Is.InRange(minX - _Precision, maxX + _Precision), $"X of {point}");
            Assert.That(point.Y, Is.InRange(minY - _Precision, maxY + _Precision), $"Y of {point}");
        }
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Arrows

    [Test]
    public void ArrowsGoOutsideOfAShortSpan([Values] Kind kind, [Values(0, 90, 135, 200, 290)] double rotation, [Values(0.5, 4, 8.5)] double span)
    {
        var dim = _Create(kind, span, "8", rotation);
        var recorder = _Render(dim.Dimension);
        var (first, second) = _GetArrows(dim, recorder);

        // The tips on the ends, the backs away from each other: pointing inward, and never overlapping
        Assert.That(first[0].IsEqual(dim.First, _Precision));
        Assert.That(second[0].IsEqual(dim.Second, _Precision));
        Assert.That(first.Max(dim.Along), Is.EqualTo(0).Within(_Precision));
        Assert.That(second.Min(dim.Along), Is.EqualTo(dim.Width).Within(_Precision));

        // The line or arc runs through both arrows, and from one end to the other
        foreach (var arrow in new[] { first, second })
        {
            _AssertDrawnAt(recorder, arrow[1].Lerped(arrow[2], 0.5), "Back of the arrow");
            _AssertDrawnAt(recorder, arrow[0], "Tip of the arrow");
        }

        _AssertExtentsCover(dim.Dimension, recorder);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ArrowsStayInsideALongSpan([Values] Kind kind, [Values(9.5, 25)] double span)
    {
        // An ellipse shortens the arc a little
        var dim = _Create(kind, span * 1.05, "8", 0);
        var recorder = _Render(dim.Dimension);
        var (first, second) = _GetArrows(dim, recorder);
        Assert.That(dim.Along(first[1]), Is.GreaterThan(dim.Along(first[0]) + _ArrowLength / 2), "Back of the first arrow");
        Assert.That(dim.Along(second[1]), Is.LessThan(dim.Along(second[0]) - _ArrowLength / 2), "Back of the second arrow");
        if (kind is not Kind.Diameter)
        {
            Assert.That(recorder.TextCorners.Select(dim.Along), Is.All.InRange(0, dim.Width));
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ArrowsHaveOneSize([Values] Kind kind, [Values(0.5, 4, 8.5, 12, 60)] double span, [Values("8", _LongText)] string text)
    {
        var (length, width) = DrawingRenderHelper.GetArrowSize();
        foreach (var arrow in _Render(_Create(kind, span, text, 30).Dimension).Paths)
        {
            Assert.That(arrow[1].Distance(arrow[2]), Is.EqualTo(width).Within(_Precision));
            Assert.That(arrow[0].Distance(arrow[1].Lerped(arrow[2], 0.5)), Is.EqualTo(length).Within(_Precision));
        }
    }

    //--------------------------------------------------------------------------------------------------

    // An arc around the origin, counter-clockwise, itself as its dimension arc
    static DrawingElement _CreateSmallArc(bool isAngle, double radius, double startDeg, double sweepDeg, string text)
    {
        Pnt2d __At(double deg) => new(radius * Math.Cos(deg.ToRad()), radius * Math.Sin(deg.ToRad()));
        var (first, second, position) = (__At(startDeg), __At(startDeg + sweepDeg), __At(startDeg + sweepDeg / 2));
        return isAngle
            ? new AngleDimension { CenterPoint = Pnt2d.Origin, FirstPoint = first, SecondPoint = second, Position = position, AutoText = false, Text = text }
            : new ArcLengthDimension { CenterPoint = Pnt2d.Origin, FirstPoint = first, SecondPoint = second, Position = position, AutoText = false, Text = text };
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OutsideAnArcRunsStraightAlongItsTangent([Values] bool isAngle, [Values(1, 5, 10, 40)] double radius)
    {
        // The arc ends at the extension lines, there is no curve left to follow
        var sweep = Math.Min(90, (8 / radius).ToDeg());
        var recorder = _Render(_CreateSmallArc(isAngle, radius, 20, sweep, _LongText));
        foreach (var (angle, turn) in new[] { (20.0, -90.0), (20.0 + sweep, 90.0) })
        {
            var end = new Pnt2d(radius * Math.Cos(angle.ToRad()), radius * Math.Sin(angle.ToRad()));
            var outwards = Dir2d.DX.Rotated((angle + turn).ToRad());
            var arrow = recorder.Paths.Single(path => path[0].IsEqual(end, _Precision));
            var back = arrow[1].Lerped(arrow[2], 0.5);
            Assert.That(back.IsEqual(end.Translated(outwards.ToVec(_ArrowLength)), _Precision), $"Arrow at {angle}");
        }

        // The arc itself is drawn from end to end, not past them
        Assert.That(recorder.CurvePoints.First().Distance(recorder.CurvePoints.Last()), Is.EqualTo(2 * radius * Math.Sin(sweep.ToRad() / 2)).Within(1e-4));

        // The text goes on in the direction of the second arrow
        var textDirection = new Vec2d(recorder.TextCorners[0], recorder.TextCorners[1]).Normalized();
        Assert.That(Math.Abs(textDirection.Dot(Dir2d.DX.Rotated((110 + sweep).ToRad()).ToVec())), Is.EqualTo(1).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    // Whether no side of one convex shape has the other one beyond it
    static bool _Overlap(IReadOnlyList<Pnt2d> a, IReadOnlyList<Pnt2d> b)
    {
        bool __Separates(IReadOnlyList<Pnt2d> of, IReadOnlyList<Pnt2d> from) => Enumerable.Range(0, of.Count).Any(i =>
        {
            var side = new Vec2d(of[i], of[(i + 1) % of.Count]);
            var normal = new Vec2d(-side.Y, side.X);
            double __At(Pnt2d point) => new Vec2d(of[i], point).Dot(normal);
            return of.Max(__At) <= from.Min(__At) + _Precision || of.Min(__At) >= from.Max(__At) - _Precision;
        });
        return !__Separates(a, b) && !__Separates(b, a);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NothingOutsideOverlapsOnASmallArc([Values] bool isAngle, [Values(0.75, 1, 1.5, 2, 2.8)] double radius, [Values(20, 90, 150, 180)] double sweep)
    {
        var dimension = _CreateSmallArc(isAngle, radius, 10, sweep, _LongText);
        var recorder = _Render(dimension);
        Assert.That(_Overlap(recorder.Paths[0], recorder.Paths[1]), Is.False, "Arrows");

        var corners = recorder.TextCorners;
        foreach (var arrow in recorder.Paths)
        {
            Assert.That(_Overlap(arrow, [corners[0], corners[1], corners[3], corners[2]]), Is.False, "Text");
            _AssertDrawnAt(recorder, arrow[0], "Tip of the arrow");
            _AssertDrawnAt(recorder, arrow[1].Lerped(arrow[2], 0.5), "Back of the arrow");
        }
        _AssertExtentsCover(dimension, recorder);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void HalfCircleIsPlacedAlikeAtEveryRotation([Values] bool isAngle, [Values(2, 5)] double radius)
    {
        for (double start = 0; start < 360; start += 15)
        {
            var dimension = _CreateSmallArc(isAngle, radius, start, 180, _LongText);
            var recorder = _Render(dimension);

            // Outside is where the half circle is not; it has the arrows only if it is short. An angle of
            // exactly 180° may be drawn on either side.
            var middle = (dimension as AngleDimension)?.ComputeParameters().ArcMiddle ?? dimension.Position;
            var outwards = new Vec2d(middle, Pnt2d.Origin).Normalized();
            foreach (var arrow in recorder.Paths)
            {
                var back = new Vec2d(Pnt2d.Origin, arrow[1].Lerped(arrow[2], 0.5)).Dot(outwards);
                Assert.That(back, radius < 3 ? Is.GreaterThan(1) : Is.LessThan(-1), $"Arrow at {start}");
            }
            Assert.That(recorder.TextCorners.Average(corner => new Vec2d(Pnt2d.Origin, corner).Dot(outwards)), Is.GreaterThan(1), $"Text at {start}");
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TinyReflexArcIsDrawnBetweenItsEnds([Values(0.3, 0.8, 1.5)] double radius)
    {
        Pnt2d __At(double deg) => new(radius * Math.Cos(deg.ToRad()), radius * Math.Sin(deg.ToRad()));
        var dimension = new AngleDimension { CenterPoint = Pnt2d.Origin, FirstPoint = __At(0), SecondPoint = __At(270), Position = __At(135), Reflex = true };
        var recorder = _Render(dimension);
        Assert.That(recorder.CurvePoints, Is.Not.Empty);
        Assert.That(recorder.CurvePoints.Any(point => point.X > 0.01 && point.Y < -0.01), Is.False);
        _AssertExtentsCover(dimension, recorder);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ArrowsStayInsideAnArcThatLeavesNoRoomOutside([Values(false, true)] bool isAngle)
    {
        // Three quarters of a very small circle: the ends are closer to each other outside than inside
        Pnt2d __At(double deg, double r) => new(r * Math.Cos(deg.ToRad()), r * Math.Sin(deg.ToRad()));
        DrawingElement dimension = isAngle
            ? new AngleDimension { CenterPoint = Pnt2d.Origin, FirstPoint = __At(0, 1), SecondPoint = __At(270, 1), Position = __At(135, 1.5), Reflex = true }
            : new ArcLengthDimension { CenterPoint = Pnt2d.Origin, FirstPoint = __At(0, 1), SecondPoint = __At(270, 1), Position = __At(135, 1.5) };

        var recorder = _Render(dimension);
        foreach (var arrow in recorder.Paths)
        {
            // Outside is the quarter at the lower right
            var back = arrow[1].Lerped(arrow[2], 0.5);
            Assert.That(back.X > 0 && back.Y < 0, Is.False);
        }
        _AssertExtentsCover(dimension, recorder);
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Text

    // The text of a diameter has its own position
    static IEnumerable<Kind> _KindsWithTextOnTheLine => Enum.GetValues<Kind>().Where(kind => kind is not Kind.Diameter);

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TextKeepsItsSize([Values] Kind kind, [Values(0.5, 4, 8.5, 12, 60)] double span, [Values("8", _LongText)] string text)
    {
        var recorder = _Render(_Create(kind, span, text, 30).Dimension);
        Assert.That(recorder.TextSizes, Is.EqualTo(new[] { DrawingRenderHelper.GetDefaultFontStyle().Size }));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TextGoesOutsideIfItDoesNotFit([ValueSource(nameof(_KindsWithTextOnTheLine))] Kind kind, [Values(0, 90, 135, 200, 290)] double rotation, [Values(0.5, 4, 8.5, 12)] double span)
    {
        var dim = _Create(kind, span, _LongText, rotation, true);
        var recorder = _Render(dim.Dimension);

        // Beyond the second arrow, also if that one is inside
        Assert.That(recorder.TextCorners.Min(dim.Along), Is.GreaterThan(dim.Width + _ArrowLength * 0.9));

        // Upright on a line that runs on from the arrow
        var corners = recorder.TextCorners;
        var up = new Vec2d(corners[0], corners[2]).Normalized();
        Assert.That(up.Y, Is.GreaterThan(-_Precision));
        var size = DrawingRenderHelper.MeasureText(_LongText, DrawingRenderHelper.GetDefaultFontStyle());
        var origin = recorder.TextOrigins.Single();
        var along = new Vec2d(corners[0], corners[1]).Normalized();
        _AssertDrawnAt(recorder, origin.Translated(up.Multiplied(-1)), "Line below the start of the text");
        _AssertDrawnAt(recorder, origin.Translated(up.Multiplied(-1)).Translated(along.Multiplied(size.X)), "Line below the end of the text");
        _AssertDrawnAt(recorder, dim.Second, "Second end");

        // The underline follows the text
        _AssertDrawnAt(recorder, origin.Translated(up.Multiplied(-0.5)), "Underline");

        _AssertExtentsCover(dim.Dimension, recorder);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TextStaysBetweenOutsideArrowsIfItFits([ValueSource(nameof(_KindsWithTextOnTheLine))] Kind kind)
    {
        var dim = _Create(kind, 8.5, "8", 0);
        Assert.That(_Render(dim.Dimension).TextCorners.Select(dim.Along), Is.All.InRange(0, dim.Width));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(20.0)]
    [TestCase(0.0)]
    [TestCase(-20.0)]
    public void TextOfAShortDiameterStaysAtItsPosition(double position)
    {
        var dim = new DiameterDimension
        {
            FirstPoint = new Pnt2d(1, 0),
            SecondPoint = new Pnt2d(-1, 0),
            Position = new Pnt2d(position, 0)
        };
        var recorder = _Render(dim);
        Assert.That(recorder.TextCorners.Average(corner => corner.X), Is.EqualTo(position).Within(_Precision));

        // One line through both arrows and below the text
        var line = recorder.Lines.Single();
        Assert.That(Math.Min(line.Start.X, line.End.X), Is.EqualTo(Math.Min(-1 - _ArrowLength, recorder.TextCorners.Min(corner => corner.X))).Within(_Precision));
        Assert.That(Math.Max(line.Start.X, line.End.X), Is.EqualTo(Math.Max(1 + _ArrowLength, recorder.TextCorners.Max(corner => corner.X))).Within(_Precision));
        _AssertExtentsCover(dim, recorder);
    }

    #endregion
}
