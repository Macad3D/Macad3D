using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Core.Geom;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Annotations;

/// <summary>
/// Annotations on subshapes that get their names from modifiers, like the edges beside a fillet or the
/// vertices named by their edges.
/// </summary>
[TestFixture]
public class AnnotationReferenceNamingTests
{
    const double _Precision = 1e-5;

    public enum Setup
    {
        Fillet,
        Chamfer,
        BooleanCut,
        FilletOnBooleanCut,
        Imprint,
        Extrude
    }

    static readonly Setup[] _Setups = Enum.GetValues<Setup>();

    Model _Model;
    Box _Box;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithDefault();
        _Model = CoreContext.Current.Document;
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    Body _CreateBody(Setup setup)
    {
        Body body;
        switch (setup)
        {
            case Setup.Imprint:
                body = TestGeomGenerator.CreateImprint(TestSketchGenerator.SketchType.Rectangle).Body;
                _Model.Add(body);
                break;

            case Setup.Extrude:
                body = TestGeomGenerator.CreateExtrude(TestSketchGenerator.SketchType.Rectangle).Body;
                _Model.Add(body);
                break;

            default:
                _Box = Box.Create(20, 12, 10);
                body = TestGeomGenerator.CreateBody(_Box, new Pnt(100, 0, 0));
                _Model.Add(body);
                if (setup is Setup.BooleanCut or Setup.FilletOnBooleanCut)
                {
                    var toolBody = TestGeomGenerator.CreateBody(Box.Create(6, 5, 5), new Pnt(107, -1, 6));
                    _Model.Add(toolBody);
                    BooleanCut.Create(body, new BodyShapeOperand(toolBody));
                }
                if (setup is Setup.Fillet or Setup.FilletOnBooleanCut)
                {
                    var fillet = Fillet.Create(body);
                    fillet.Radius = 1;
                    fillet.AddEdge(_EdgeAtCorner(fillet));
                }
                if (setup == Setup.Chamfer)
                {
                    var chamfer = Chamfer.Create(body);
                    chamfer.Distance = 1;
                    chamfer.AddEdge(_EdgeAtCorner(chamfer));
                }
                break;
        }

        Assert.That(body.Shape.GetBRep(), Is.Not.Null);
        return body;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>The vertical edge of the box at its far corner.</summary>
    static SubshapeReference _EdgeAtCorner(EdgeModifierBase modifier)
    {
        var operand = (Shape)modifier.Operands[0];
        var edge = operand.GetBRep().Edges().Single(e => e.Vertices().All(v => v.Pnt().X > 19.99 && v.Pnt().Y > 11.99));
        return operand.GetSubshapeReference(edge);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>One annotation on each vertex, edge and face of the body.</summary>
    AnnotationSet _AnnotateEverything(Body body, Shape pinnedShape = null)
    {
        var shape = pinnedShape ?? body.Shape;
        var brep = shape.GetBRep();
        var set = AnnotationSet.Create();
        foreach (var vertex in brep.Vertices())
        {
            set.Add(new PointReference(MeasurePoint.CreateAtVertex(body, shape.GetSubshapeReference(vertex), pinnedShape)));
        }
        foreach (var edge in brep.Edges())
        {
            set.Add(new PointReference(MeasurePoint.CreateOnEdge(body, shape.GetSubshapeReference(edge), 0.3, pinnedShape)));
        }
        foreach (var face in brep.Faces())
        {
            var position = face.Vertices()[0].Pnt().Transformed(body.GetTransformation());
            set.Add(new PointReference(MeasurePoint.CreateOnFace(body, shape.GetSubshapeReference(face), position, pinnedShape)));
        }
        _Model.Add(set);
        return set;
    }

    //--------------------------------------------------------------------------------------------------

    static List<Pnt> _ExpectedPositions(Body body, Shape shape)
    {
        var brep = shape.GetBRep();
        var trsf = body.GetTransformation();
        return
        [
            ..brep.Vertices().Select(vertex => vertex.Pnt().Transformed(trsf)),
            ..brep.Edges().Select(edge =>
            {
                var adaptor = edge.Adaptor();
                var first = adaptor.FirstParameter();
                return adaptor.Value(first + (adaptor.LastParameter() - first) * 0.3).Transformed(trsf);
            }),
            ..brep.Faces().Select(face => face.Vertices()[0].Pnt().Transformed(trsf))
        ];
    }

    //--------------------------------------------------------------------------------------------------

    static List<Pnt> _Positions(AnnotationSet set)
    {
        return set.Annotations.Cast<PointReference>().Select(annotation =>
        {
            annotation.Evaluate();
            annotation.Point.Resolve(out Pnt position);
            return position;
        }).ToList();
    }

    //--------------------------------------------------------------------------------------------------

    static void _AssertAll(AnnotationSet set, IReadOnlyList<Pnt> expected)
    {
        var positions = _Positions(set);
        Assert.That(positions.Count, Is.EqualTo(expected.Count));
        Assert.Multiple(() =>
        {
            for (var i = 0; i < positions.Count; i++)
            {
                var annotation = (PointReference)set.Annotations[i];
                var name = annotation.Point.Subshape.ToShortString();
                Assert.That(annotation.Evaluate().State, Is.EqualTo(AnnotationState.Ok), name);
                Assert.That(positions[i].Distance(expected[i]), Is.LessThan(_Precision), name);
            }
        });
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ResolvesEverySubshape([ValueSource(nameof(_Setups))] Setup setup)
    {
        var body = _CreateBody(setup);
        var set = _AnnotateEverything(body);
        _AssertAll(set, _ExpectedPositions(body, body.Shape));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SaveAndLoad([ValueSource(nameof(_Setups))] Setup setup)
    {
        var fileName = TestData.GetTempFilePath($"AnnotationReferenceNaming_{setup}.model");
        var body = _CreateBody(setup);
        var set = _AnnotateEverything(body);
        var expected = _ExpectedPositions(body, body.Shape);
        Assert.That(_Model.SaveToFile(fileName), Is.True);

        var loaded = Model.CreateFromFile(fileName, new SerializationContext());
        var loadedSet = loaded.OfType<AnnotationSet>().Single();
        Assert.That(loadedSet.Annotations.Cast<PointReference>().Select(a => a.Point.Subshape),
                    Is.EqualTo(set.Annotations.Cast<PointReference>().Select(a => a.Point.Subshape)));
        _AssertAll(loadedSet, expected);

        // And with all shapes made again
        var loadedBody = (Body)loaded.FindInstance(body.Guid);
        loadedBody.RootShape.Invalidate();
        _AssertAll(loadedSet, expected);

        File.Delete(fileName);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PickedAfterLoading([ValueSource(nameof(_Setups))] Setup setup)
    {
        var fileName = TestData.GetTempFilePath($"AnnotationReferenceNaming_Picked_{setup}.model");
        var body = _CreateBody(setup);
        var set = _AnnotateEverything(body);
        Assert.That(_Model.SaveToFile(fileName), Is.True);

        // The references are the same as without loading, whichever subshape is picked first
        for (var i = 0; i < set.Annotations.Count; i++)
        {
            var expected = ((PointReference)set.Annotations[i]).Point.Subshape;
            var loaded = Model.CreateFromFile(fileName, new SerializationContext());
            var shape = ((Body)loaded.FindInstance(body.Guid)).Shape;
            Assert.That(shape.IsLoadedFromCache, Is.True, "Precondition: the shape comes from the cache");

            var brep = shape.GetTransformedBRep();
            var subshape = brep.Vertices().Concat<TopoDS_Shape>(brep.Edges()).Concat(brep.Faces()).ElementAt(i);
            Assert.That(shape.GetSubshapeReference(brep, subshape), Is.EqualTo(expected));
        }

        File.Delete(fileName);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    [TestCase(Setup.Fillet)]
    [TestCase(Setup.Chamfer)]
    [TestCase(Setup.BooleanCut)]
    [TestCase(Setup.FilletOnBooleanCut)]
    public void FollowsAChangeOfTheModel(Setup setup)
    {
        var body = _CreateBody(setup);
        var set = _AnnotateEverything(body);
        var before = _ExpectedPositions(body, body.Shape);

        // Only the upper faces move, the topology stays the same
        _Box.DimensionZ = 10.5;
        var expected = before.Take(body.Shape.GetBRep().Vertices().Count)
                             .Select(p => p.Z > 9.99 ? new Pnt(p.X, p.Y, 10.5) : p)
                             .ToList();
        var positions = _Positions(set);
        Assert.That(set.Annotations.Select(annotation => annotation.Evaluate().State), Is.All.EqualTo(AnnotationState.Ok));
        for (var i = 0; i < expected.Count; i++)
        {
            Assert.That(positions[i].Distance(expected[i]), Is.LessThan(_Precision),
                        ((PointReference)set.Annotations[i]).Point.Subshape.ToShortString());
        }

        _Box.DimensionZ = 10;
        _AssertAll(set, before);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SurvivesAModifierOnTop([ValueSource(nameof(_Setups))] Setup setup)
    {
        var body = _CreateBody(setup);
        var set = _AnnotateEverything(body);
        var expected = _ExpectedPositions(body, body.Shape);

        // The other body is away from this one, so nothing changes
        var otherBody = TestGeomGenerator.CreateBody(Box.Create(5, 5, 5), new Pnt(0, 0, 100));
        _Model.Add(otherBody);
        BooleanCut.Create(body, new BodyShapeOperand(otherBody));

        _AssertAll(set, expected);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ResolvesInThePinnedShape([ValueSource(nameof(_Setups))] Setup setup)
    {
        var body = _CreateBody(setup);
        var pinned = body.Shape;
        var set = _AnnotateEverything(body, pinned);
        var expected = _ExpectedPositions(body, pinned);

        // The whole body is cut in half
        var otherBody = TestGeomGenerator.CreateBody(Box.Create(500, 500, 500), new Pnt(-200, -200, 2));
        _Model.Add(otherBody);
        BooleanCut.Create(body, new BodyShapeOperand(otherBody));
        Assert.That(body.Shape.GetBRep(), Is.Not.Null);

        _AssertAll(set, expected);
    }
}
