using System;
using System.Collections.Generic;
using System.Linq;
using Macad.Common;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Core.Drawing;
using Macad.Core.Geom;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Occt.Helper;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Drawings;

/// <summary>
/// Symbols, Numbers, Notes and Point references in a drawing.
/// </summary>
[TestFixture]
public class PointAnnotationDrawingTests
{
    const double _Precision = 1e-6;

    // Seen from the top: the drawing's x and y are the world's
    static readonly Ax3 _TopProjection = new(Pnt.Origin, Dir.DZ, Dir.DX);

    // An oblique view, in which the box's edges are shortened
    static readonly Ax3 _IsoProjection = new(Pnt.Origin, new Vec(1, 1, 1).ToDir(), new Vec(1, -1, 0).ToDir());

    Model _Model;
    Box _Box;
    Body _BoxBody;
    AnnotationSet _Set;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithDefault();
        _Model = CoreContext.Current.Document;

        // Box 20 x 10 x 10 at the origin
        _Box = Box.Create(20, 10, 10);
        _BoxBody = TestGeomGenerator.CreateBody(_Box, Pnt.Origin);
        _Model.Add(_BoxBody);

        _Set = AnnotationSet.Create();
        _Model.Add(_Set);
    }

    //--------------------------------------------------------------------------------------------------

    [TearDown]
    public void TearDown()
    {
        Context.Current.Deinit();
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    MeasurePoint _Vertex(double x, double y, double z)
    {
        var vertex = _Box.GetBRep().Vertices().Single(v => v.Pnt().IsEqual(new Pnt(x, y, z), _Precision));
        return MeasurePoint.CreateAtVertex(_BoxBody, _Box.GetSubshapeReference(vertex));
    }

    //--------------------------------------------------------------------------------------------------

    T _Add<T>(T annotation, double x = 0, double y = 0, double z = 0) where T : PointAnnotation
    {
        annotation.Offset = new Vec(x, y, z);
        _Set.Add(annotation);
        return annotation;
    }

    //--------------------------------------------------------------------------------------------------

    AnnotationSetDrawing _CreateDrawing(Ax3 projection)
    {
        var element = AnnotationSetDrawing.Create(_Set, projection);
        new Drawing().Add(element);
        return element;
    }

    //--------------------------------------------------------------------------------------------------

    static TestDrawingRenderer _Render(DrawingElement element)
    {
        var recorder = new TestDrawingRenderer();
        Assert.That(element.Render(recorder));
        return recorder;
    }

    //--------------------------------------------------------------------------------------------------

    static void _AssertAt(Pnt2d point, double x, double y, double precision = _Precision)
    {
        Assert.That(point.X, Is.EqualTo(x).Within(precision));
        Assert.That(point.Y, Is.EqualTo(y).Within(precision));
    }

    //--------------------------------------------------------------------------------------------------

    static (double Left, double Bottom, double Right, double Top) _GetBox(Bnd_Box2d box)
    {
        double left = 0, bottom = 0, right = 0, top = 0;
        box.Get(ref left, ref bottom, ref right, ref top);
        return (left, bottom, right, top);
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Projection

    [Test]
    public void ProjectedPositionsLineUpWithHlrEdges()
    {
        var offset = new Vec(15, -20, 12);
        foreach (var (x, y, z) in new[] { (0, 0, 10), (20, 0, 10), (20, 10, 0), (20, 10, 10), (0, 10, 10) })
        {
            _Add(new NumberAnnotation(_Vertex(x, y, z), "1"), offset.X, offset.Y, offset.Z);
            _Add(new PointReference(_Vertex(x, y, z)));
        }
        _BoxBody.Position = new Pnt(7, 3, -4);

        var element = _CreateDrawing(_IsoProjection);
        var hlr = HlrDrawing.Create(_IsoProjection, HlrEdgeTypes.VisibleSharp | HlrEdgeTypes.VisibleOutline | HlrEdgeTypes.HiddenSharp, new BodyBrepSource(_BoxBody));
        var corners = _Render(hlr).Points;
        void __AssertIsCorner(Pnt2d point)
        {
            Assert.That(corners.Any(corner => corner.IsEqual(point, 1e-3)), $"{point.X}, {point.Y} is no corner of the HLR drawing");
        }

        var leaders = element.Elements.OfType<AnnotationLeader>().ToList();
        var numbers = element.Elements.OfType<NumberElement>().ToList();
        Assert.That(leaders.Count, Is.EqualTo(5));
        var plane = new Pln(_IsoProjection);
        var projectedOffset = new Vec2d(plane.Parameters(Pnt.Origin), plane.Parameters(Pnt.Origin.Translated(offset)));
        for (int i = 0; i < leaders.Count; i++)
        {
            __AssertIsCorner(leaders[i].Point);
            Assert.That(leaders[i].Point.Translated(projectedOffset).IsEqual(numbers[i].Position, _Precision), "The offset is projected");
        }
        foreach (var reference in element.Elements.OfType<PointReferenceElement>())
        {
            __AssertIsCorner(reference.Position);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ElementsKeepTheirSizeInEveryView()
    {
        _Add(new NumberAnnotation(_Vertex(0, 0, 0), "1"), 30);
        foreach (var projection in new[] { _TopProjection, _IsoProjection })
        {
            var number = _CreateDrawing(projection).Elements.OfType<NumberElement>().Single();
            var (left, bottom, right, top) = _GetBox(number.Extents);
            Assert.That(right - left, Is.EqualTo(6).Within(0.01));
            Assert.That(top - bottom, Is.EqualTo(6).Within(0.01));
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ChangedAnnotationIsProjectedAgain()
    {
        var number = _Add(new NumberAnnotation(_Vertex(0, 0, 0), "1"), -10);
        var element = _CreateDrawing(_TopProjection);
        NumberElement __Number() => element.Elements.OfType<NumberElement>().Single();
        _AssertAt(__Number().Position, -10, 0);
        var extents = element.Extents;

        number.Offset = new Vec(-20, 0, 0);
        _AssertAt(__Number().Position, -20, 0);
        Assert.That(element.Extents, Is.Not.SameAs(extents));

        number.Label = "2";
        Assert.That(__Number().Label, Is.EqualTo("2"));

        _BoxBody.Position = new Pnt(0, 50, 0);
        _AssertAt(__Number().Position, -20, 50);
        _AssertAt(element.Elements.OfType<AnnotationLeader>().Single().Point, 0, 50);

        var note = _Add(new NoteAnnotation(_Vertex(20, 0, 0)));
        Assert.That(element.Elements.OfType<NoteElement>().Count(), Is.EqualTo(1));
        _Set.Remove(note);
        Assert.That(element.Elements.OfType<NoteElement>(), Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BrokenAnnotationIsDrawnFromItsLastPosition()
    {
        _Add(new NumberAnnotation(_Vertex(20, 10, 0), "1"), 10);
        _Add(new PointReference(_Vertex(20, 0, 0)));
        foreach (var annotation in _Set.Annotations)
        {
            annotation.Evaluate();
        }
        var intact = _Render(_CreateDrawing(_TopProjection));
        _Model.Remove(_BoxBody);
        Assert.That(_Set.Annotations.All(annotation => annotation.Evaluate().State == AnnotationState.Broken));

        var broken = _Render(_CreateDrawing(_TopProjection));
        Assert.That(broken.Groups, Is.EqualTo(intact.Groups), "No marker");
        Assert.That(broken.Texts, Is.EqualTo(intact.Texts));
        Assert.That(broken.Points.Count, Is.EqualTo(intact.Points.Count));
        for (int i = 0; i < intact.Points.Count; i++)
        {
            Assert.That(broken.Points[i].IsEqual(intact.Points[i], _Precision));
        }
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Leaders

    [Test]
    public void LeaderEndsAtTheOutline()
    {
        // Round, polygonal and without a border
        _Add(new NumberAnnotation(_Vertex(0, 0, 0), "1"), -30, -40);
        _Add(new NumberAnnotation(_Vertex(0, 0, 0), "1") { BorderShapeName = BorderShape.Square.Name }, -30);
        _Add(new SymbolAnnotation(_Vertex(0, 0, 0), AnnotationSymbol.Cut) { BorderShapeName = "" }, 0, -30);

        var leaders = _CreateDrawing(_TopProjection).Elements.OfType<AnnotationLeader>().ToList();
        Assert.That(leaders.Count, Is.EqualTo(3));
        _AssertAt(leaders[0].Point, 0, 0);
        _AssertAt(leaders[0].End, -30 + 3 * 0.6, -40 + 3 * 0.8, 0.01);
        _AssertAt(leaders[1].End, -30 + 6 * 0.46, 0);
        _AssertAt(leaders[2].End, 0, -30 + 2.5 + 0.6);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LeaderHasADotAtThePoint()
    {
        _Add(new NumberAnnotation(_Vertex(20, 0, 0), "1"), 30);
        var leader = _CreateDrawing(_TopProjection).Elements.OfType<AnnotationLeader>().Single();

        var recorder = _Render(leader);
        Assert.That(recorder.Lines.Single(), Is.EqualTo((leader.Point, leader.End)));
        Assert.That(recorder.CurvePoints, Is.Not.Empty);
        foreach (var point in recorder.CurvePoints)
        {
            Assert.That(point.Distance(new Pnt2d(20, 0)), Is.EqualTo(0.5).Within(_Precision));
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(-40, 5, -1, 0)] // The element is on the left, so the leader ends at its right side
    [TestCase(40, 5, 1, 0)]
    [TestCase(5, 30, 0, 1)]
    [TestCase(5, -30, 0, -1)]
    public void LeaderOfANoteEndsAtTheMiddleOfTheNearestSide(double x, double y, int sideX, int sideY)
    {
        _Add(new NoteAnnotation(_Vertex(0, 0, 0), "First line\nSecond line"), x, y);
        var element = _CreateDrawing(_TopProjection);
        var (left, bottom, right, top) = _GetBox(element.Elements.OfType<NoteElement>().Single().Extents);

        _AssertAt(element.Elements.OfType<AnnotationLeader>().Single().End, x - sideX * (right - left) / 2, y - sideY * (top - bottom) / 2);
    }

    //--------------------------------------------------------------------------------------------------

    static IEnumerable<TestCaseData> _MovableKinds()
    {
        yield return new TestCaseData((Func<MeasurePoint, PointAnnotation>)(point => new NumberAnnotation(point, "1"))).SetArgDisplayNames("Number");
        yield return new TestCaseData((Func<MeasurePoint, PointAnnotation>)(point => new SymbolAnnotation(point, AnnotationSymbol.Glue))).SetArgDisplayNames("Symbol");
        yield return new TestCaseData((Func<MeasurePoint, PointAnnotation>)(point => new SymbolAnnotation(point, AnnotationSymbol.Glue) { BorderShapeName = "" })).SetArgDisplayNames("Symbol without border");
        yield return new TestCaseData((Func<MeasurePoint, PointAnnotation>)(point => new NoteAnnotation(point))).SetArgDisplayNames("Note");
        yield return new TestCaseData((Func<MeasurePoint, PointAnnotation>)(point => new NoteAnnotation(point) { HasBox = false })).SetArgDisplayNames("Note without box");
    }

    //--------------------------------------------------------------------------------------------------

    [TestCaseSource(nameof(_MovableKinds))]
    public void ElementThatCoversItsPointHasNoLeader(Func<MeasurePoint, PointAnnotation> create)
    {
        var annotation = _Add(create(_Vertex(0, 0, 0)));
        var element = _CreateDrawing(_TopProjection);
        void __AssertHasLeader(bool expected, string message)
        {
            Assert.That(element.Elements.OfType<AnnotationLeader>().Any(), Is.EqualTo(expected), message);
            Assert.That(element.Elements.OfType<AnnotationElement>().Count(), Is.EqualTo(1), message);
        }

        __AssertHasLeader(false, "Placed on the point");
        annotation.Offset = new Vec(1, 1, 0);
        __AssertHasLeader(false, "Beside its point, but covers it");
        annotation.Offset = new Vec(0, 0, 30);
        __AssertHasLeader(false, "Appears on its point in this view");
        element.Projection = _IsoProjection;
        __AssertHasLeader(true, "But not in another one");
        element.Projection = _TopProjection;
        annotation.Offset = new Vec(30, 0, 0);
        __AssertHasLeader(true, "Beside its point");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LeadersAreDrawnBeforeAllElements()
    {
        _Add(new NumberAnnotation(_Vertex(0, 0, 0), "1"), -20);
        _Set.Add(new PointDistanceMeasurement(_Vertex(0, 0, 0), _Vertex(20, 0, 0)) { OffsetDirection = Dir.DY.Reversed(), OffsetDistance = 5 });
        _Add(new NoteAnnotation(_Vertex(20, 0, 0), "Note"), 20);
        _Add(new PointReference(_Vertex(20, 10, 0)));
        _Add(new SymbolAnnotation(_Vertex(0, 10, 0), AnnotationSymbol.Cut), -20);

        var element = _CreateDrawing(_TopProjection);
        Assert.That(element.Elements.Select(child => child.GetType()), Is.EqualTo(new[]
        {
            typeof(AnnotationLeader), typeof(AnnotationLeader), typeof(AnnotationLeader),
            typeof(NumberElement), typeof(LengthDimension), typeof(NoteElement), typeof(PointReferenceElement), typeof(SymbolElement)
        }));
        Assert.That(_Render(element).Groups.Where(group => group != "End").Skip(1), Is.EqualTo(new[]
        {
            "Begin Leader", "Begin Leader", "Begin Leader",
            "Begin Number", "Begin Dimension", "Begin Note", "Begin Point reference", "Begin Symbol"
        }), "All in the group of the set");
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Look

    [Test]
    public void StrokesOfASymbolAreAtTheirPlace()
    {
        foreach (var symbol in AnnotationSymbol.All.Append(AnnotationSymbol.Unknown))
        {
            var recorder = _Render(new SymbolElement(new Pnt2d(100, 50), symbol, null));
            foreach (var stroke in symbol.GetStrokes(5))
            {
                foreach (var point in stroke.Flatten().Select(point => new Pnt2d(point.X + 100, point.Y + 50)))
                {
                    Assert.That(recorder.Points.Any(drawn => drawn.IsEqual(point, 0.05)), $"{symbol.Title}: {point.X}, {point.Y}");
                }
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UnknownSymbolIsDrawnAsPlaceholder()
    {
        _Add(new SymbolAnnotation(_Vertex(0, 0, 0), AnnotationSymbol.Cut) { SymbolName = "FromTheFuture" });
        Assert.That((_CreateDrawing(_TopProjection).Elements.Single() as SymbolElement)?.Symbol, Is.SameAs(AnnotationSymbol.Unknown));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OnlyABorderHasABackground()
    {
        var point = new Pnt2d(10, 10);
        foreach (var border in BorderShape.All)
        {
            __AssertBackgrounds(new NumberElement(point, "1", border), 1);
            __AssertBackgrounds(new NumberElement(point, "1234", border), 1);
            __AssertBackgrounds(new SymbolElement(point, AnnotationSymbol.Glue, border), 1);
        }
        __AssertBackgrounds(new NoteElement(point, ["Note"], true), 1);
        __AssertBackgrounds(new NoteElement(point, ["Note"], false), 0);
        __AssertBackgrounds(new SymbolElement(point, AnnotationSymbol.Glue, null), 0);
        __AssertBackgrounds(new PointReferenceElement(point), 0);

        void __AssertBackgrounds(AnnotationElement element, int expected)
        {
            var fills = _Render(element).Fills;
            Assert.That(fills.Count(color => color == Color.White), Is.EqualTo(expected), element.GetType().Name);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ContentFitsIntoItsBorder()
    {
        foreach (var border in BorderShape.All)
        {
            foreach (var label in new[] { "1", "12", "12a", "WWWW" })
            {
                var number = new NumberElement(new Pnt2d(100, 50), label, border);
                var recorder = _Render(number);
                Assert.That(recorder.Texts, Is.EqualTo(new[] { label }));

                // The digits, from the baseline to their height
                var origin = recorder.TextOrigins.Single();
                var width = DrawingRenderHelper.MeasureText(label, DrawingRenderHelper.GetDefaultFontStyle()).X;
                foreach (var corner in new[] { origin, origin.Translated(new Vec2d(width, 0)), origin.Translated(new Vec2d(0, 2.1)), origin.Translated(new Vec2d(width, 2.1)) })
                {
                    Assert.That(number.GetLeaderEnd(corner), Is.Null, $"{label} in {border.Name}");
                }
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoteHasOneTextPerLine()
    {
        _Add(new NoteAnnotation(_Vertex(0, 0, 0), "First\n\nThe third line"), 50);
        var note = _CreateDrawing(_TopProjection).Elements.OfType<NoteElement>().Single();

        var recorder = _Render(note);
        Assert.That(recorder.Texts, Is.EqualTo(new[] { "First", "The third line" }), "Nothing for an empty line");
        Assert.That(recorder.TextOrigins[0].X, Is.EqualTo(recorder.TextOrigins[1].X).Within(_Precision), "Left-aligned");
        Assert.That(recorder.TextOrigins[0].Y - recorder.TextOrigins[1].Y, Is.EqualTo(2 * 4).Within(_Precision));
        foreach (var corner in recorder.TextCorners)
        {
            Assert.That(note.Extents.IsOut(corner), Is.False);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TextTakesTheDefaultFont()
    {
        var parameterSet = CoreContext.Current.Parameters.Get<DrawingParameterSet>();
        parameterSet.DefaultFontSize = 6;

        // What surrounds the text grows with it
        var number = new NumberElement(Pnt2d.Origin, "1", BorderShape.Circle);
        Assert.That(_Render(number).TextSizes, Is.EqualTo(new[] { 6f }));
        Assert.That(_GetBox(number.Extents).Right, Is.EqualTo(6).Within(0.01));

        var recorder = _Render(new NoteElement(Pnt2d.Origin, ["First", "Second"], true));
        Assert.That(recorder.TextOrigins[0].Y - recorder.TextOrigins[1].Y, Is.EqualTo(8).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PointReferenceIsACrossOnThePaper()
    {
        // On a face seen edge-on, where a cross in the face would shrink to a line
        var face = _Box.GetBRep().Faces().Single(f => FaceAlgo.GetFaceNormal(f, f.CenterOfMass(), out var normal) && normal.IsEqual(Dir.DX, _Precision));
        _Set.Add(new PointReference(MeasurePoint.CreateOnFace(_BoxBody, _Box.GetSubshapeReference(face), new Pnt(20, 5, 5))));

        var element = _CreateDrawing(_TopProjection);
        Assert.That(element.Elements.Single(), Is.InstanceOf<PointReferenceElement>());
        var (left, bottom, right, top) = _GetBox(element.Extents);
        Assert.That(new[] { left, bottom, right, top }, Is.EqualTo(new[] { 18.0, 3.0, 22.0, 7.0 }).Within(_Precision));
        Assert.That(_Render(element).Points.Count, Is.EqualTo(4));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ExtentsCoverElementsBordersAndLeaders()
    {
        _Add(new NumberAnnotation(_Vertex(0, 0, 0), "1234") { BorderShapeName = BorderShape.Diamond.Name }, -30, 5);
        _Add(new SymbolAnnotation(_Vertex(20, 10, 0), AnnotationSymbol.Attention), 0, 40);
        _Add(new SymbolAnnotation(_Vertex(20, 0, 0), AnnotationSymbol.Drill) { BorderShapeName = "" }, 5, -30);
        _Add(new NoteAnnotation(_Vertex(20, 10, 10), "First line\nSecond line, much longer"), 40);
        foreach (var projection in new[] { _TopProjection, _IsoProjection })
        {
            var element = _CreateDrawing(projection);
            var recorder = _Render(element);
            Assert.That(recorder.Points, Is.Not.Empty);
            foreach (var point in recorder.Points.Concat(recorder.TextCorners))
            {
                Assert.That(element.Extents.IsOut(point), Is.False, $"{point.X}, {point.Y}");
            }
        }

        // The dot reaches out over the end of the line
        var leader = new AnnotationLeader(new Pnt2d(0, 0), new Pnt2d(10, 0));
        var (left, bottom, right, top) = _GetBox(leader.Extents);
        Assert.That(new[] { left, bottom, right, top }, Is.EqualTo(new[] { -0.5, -0.5, 10.0, 0.5 }).Within(_Precision));
    }

    #endregion
}
