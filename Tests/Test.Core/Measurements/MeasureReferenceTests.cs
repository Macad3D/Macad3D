using System;
using System.Linq;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Geom;
using Macad.Core.Measurements;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Measurements;

[TestFixture]
public class MeasureReferenceTests
{
    const double _Precision = 1e-6;

    Model _Model;
    Body _Body;
    Box _Box;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        Context.InitWithDefault();
        _Model = CoreContext.Current.Document;

        // Box 20 x 10 x 10, its local origin moved to world (100, 0, 0)
        _Box = Box.Create(20, 10, 10);
        _Body = TestGeomGenerator.CreateBody(_Box, new Pnt(100, 0, 0));
        _Model.Add(_Body);
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    SubshapeReference _VertexAt(Pnt local)
    {
        var brep = _Box.GetBRep();
        var vertex = brep.Vertices().Single(v => v.Pnt().IsEqual(local, _Precision));
        return _Box.GetSubshapeReference(vertex);
    }

    //--------------------------------------------------------------------------------------------------

    SubshapeReference _EdgeBetween(Pnt local1, Pnt local2)
    {
        var brep = _Box.GetBRep();
        var edge = brep.Edges().Single(e =>
        {
            var points = e.Vertices().Select(v => v.Pnt()).ToArray();
            return points.Any(p => p.IsEqual(local1, _Precision)) && points.Any(p => p.IsEqual(local2, _Precision));
        });
        return _Box.GetSubshapeReference(edge);
    }

    //--------------------------------------------------------------------------------------------------

    SubshapeReference _FaceWithNormal(Dir normal)
    {
        var brep = _Box.GetBRep();
        var face = brep.Faces().Single(f => FaceAlgo.GetFaceNormal(f, f.CenterOfMass(), out var n)
                                            && n.IsEqual(normal, _Precision));
        return _Box.GetSubshapeReference(face);
    }

    //--------------------------------------------------------------------------------------------------

    static void _AssertResolved(MeasurePoint point, Pnt expected)
    {
        Assert.That(point.Resolve(out Pnt position), Is.EqualTo(MeasureReferenceState.Resolved));
        Assert.That(position.Distance(expected), Is.LessThan(_Precision), $"Expected {expected}, got {position}");
        Assert.That(point.LastKnownPosition.Distance(expected), Is.LessThan(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    Body _CutGrooveAcrossTop()
    {
        // A groove across the whole top face splits it into two faces
        var toolBody = TestGeomGenerator.CreateBody(Box.Create(2, 20, 5), new Pnt(109, -5, 5));
        _Model.Add(toolBody);
        BooleanCut.Create(_Body, new BodyShapeOperand(toolBody));
        return toolBody;
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Measure points

    [Test]
    public void VertexPoint()
    {
        var point = MeasurePoint.CreateAtVertex(_Body, _VertexAt(new Pnt(20, 10, 10)));

        Assert.That(point.Kind, Is.EqualTo(MeasurePointKind.Vertex));
        _AssertResolved(point, new Pnt(120, 10, 10));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgePointKeepsItsShareOfTheEdge()
    {
        var point = MeasurePoint.CreateOnEdge(_Body, _EdgeBetween(new Pnt(0, 0, 0), new Pnt(20, 0, 0)), 0.5);
        _AssertResolved(point, new Pnt(110, 0, 0));

        _Box.DimensionX = 40;
        _AssertResolved(point, new Pnt(120, 0, 0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgePointFromPickedPosition()
    {
        var point = MeasurePoint.CreateOnEdge(_Body, _EdgeBetween(new Pnt(0, 0, 0), new Pnt(20, 0, 0)), new Pnt(105, 0.2, 0));
        _AssertResolved(point, new Pnt(105, 0, 0));
        Assert.That(point.Parameter, Is.EqualTo(0.25).Or.EqualTo(0.75).Within(_Precision));

        _Box.DimensionX = 40;
        _AssertResolved(point, new Pnt(110, 0, 0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FacePointIsProjectedOntoTheFace()
    {
        var point = MeasurePoint.CreateOnFace(_Body, _FaceWithNormal(Dir.DZ), new Pnt(105, 5, 10));
        Assert.That(point.LocalPosition.Distance(new Pnt(5, 5, 10)), Is.LessThan(_Precision));
        _AssertResolved(point, new Pnt(105, 5, 10));

        _Box.DimensionZ = 20;
        _AssertResolved(point, new Pnt(105, 5, 20));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FreePoint()
    {
        var point = MeasurePoint.CreateFree(new Pnt(1, 2, 3));

        Assert.That(point.Kind, Is.EqualTo(MeasurePointKind.Free));
        Assert.That(point.Body, Is.Null);
        _AssertResolved(point, new Pnt(1, 2, 3));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void PointsFollowTheBody()
    {
        var vertexPoint = MeasurePoint.CreateAtVertex(_Body, _VertexAt(new Pnt(20, 10, 10)));
        var facePoint = MeasurePoint.CreateOnFace(_Body, _FaceWithNormal(Dir.DZ), new Pnt(105, 5, 10));

        _Body.Position = new Pnt(200, 0, 0);
        _AssertResolved(vertexPoint, new Pnt(220, 10, 10));
        _AssertResolved(facePoint, new Pnt(205, 5, 10));

        _Body.Rotation = new Quaternion(new Vec(0, 0, 1), Math.PI / 2);
        _AssertResolved(vertexPoint, new Pnt(190, 20, 10));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SubshapeTypeMustMatchTheKind()
    {
        var face = _FaceWithNormal(Dir.DZ);
        Assert.Throws<ArgumentException>(() => MeasurePoint.CreateAtVertex(_Body, face));
        Assert.Throws<ArgumentException>(() => MeasurePoint.CreateOnEdge(_Body, face, 0.5));
        Assert.Throws<ArgumentException>(() => MeasurePoint.CreateOnFace(_Body, _VertexAt(new Pnt(0, 0, 0)), new Pnt()));
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Shape stack

    [Test]
    public void ResolvedInTheCurrentShapeAfterAModifierIsAdded()
    {
        var point = MeasurePoint.CreateAtVertex(_Body, _VertexAt(new Pnt(20, 10, 10)));
        var edge = new MeasureReference(_Body, _EdgeBetween(new Pnt(0, 0, 0), new Pnt(20, 0, 0)));

        // The fused box does not touch the referenced vertex and edge
        BooleanFuse.Create(_Body, Box.Create(2, 2, 30));
        Assert.That(_Body.Shape, Is.Not.EqualTo(_Box));

        _AssertResolved(point, new Pnt(120, 10, 10));
        Assert.That(edge.Resolve(out TopoDS_Shape resolvedEdge), Is.EqualTo(MeasureReferenceState.Resolved));
        Assert.That(_Body.Shape.GetBRep().Edges().Any(e => e.IsPartner(resolvedEdge)), Is.True, "Edge of the current shape");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EdgeReferenceIsInWorldCoordinates()
    {
        var reference = new MeasureReference(_Body, _EdgeBetween(new Pnt(0, 0, 0), new Pnt(20, 0, 0)), edgeParameter: 0.3);
        Assert.That(reference.EdgeParameter, Is.EqualTo(0.3));

        Assert.That(reference.Resolve(out TopoDS_Shape edge), Is.EqualTo(MeasureReferenceState.Resolved));
        var points = edge.Vertices().Select(v => v.Pnt()).ToArray();
        Assert.That(points.Any(p => p.IsEqual(new Pnt(100, 0, 0), _Precision)), Is.True);
        Assert.That(points.Any(p => p.IsEqual(new Pnt(120, 0, 0), _Precision)), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ResolvedInThePinnedShape()
    {
        var point = MeasurePoint.CreateAtVertex(_Body, _VertexAt(new Pnt(20, 10, 10)), pinnedShape: _Box);
        Assert.That(point.IsShapePinned, Is.True);

        _CutGrooveAcrossTop();
        Assert.That(point.ReferencedShape, Is.EqualTo(_Box));
        _AssertResolved(point, new Pnt(120, 10, 10));
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Broken

    [Test]
    public void BrokenWhenNotFound()
    {
        var point = MeasurePoint.CreateAtVertex(_Body, new SubshapeReference(SubshapeType.Vertex, _Box.Guid, 100));

        Assert.That(point.Resolve(out Pnt _), Is.EqualTo(MeasureReferenceState.NotFound));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BrokenWhenAmbiguousAndHealsWhenTheGeometryIsBack()
    {
        var face = new MeasureReference(_Body, _FaceWithNormal(Dir.DZ));
        var point = MeasurePoint.CreateOnFace(_Body, _FaceWithNormal(Dir.DZ), new Pnt(105, 5, 10));

        var cut = _Body.Shape;
        _CutGrooveAcrossTop();

        Assert.That(face.Resolve(out TopoDS_Shape _), Is.EqualTo(MeasureReferenceState.Ambiguous));
        Assert.That(point.Resolve(out Pnt brokenPosition), Is.EqualTo(MeasureReferenceState.Ambiguous));
        Assert.That(brokenPosition.Distance(new Pnt(105, 5, 10)), Is.LessThan(_Precision), "Broken points keep their last known position");

        // Remove the cut again
        _Body.RemoveShape(_Body.Shape);
        Assert.That(_Body.Shape, Is.EqualTo(cut));
        Assert.That(face.Resolve(out TopoDS_Shape _), Is.EqualTo(MeasureReferenceState.Resolved));
        _AssertResolved(point, new Pnt(105, 5, 10));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BrokenWhenThePinnedShapeIsGoneAndHealsOnUndo()
    {
        _CutGrooveAcrossTop();
        var cut = _Body.Shape;
        var point = MeasurePoint.CreateAtVertex(_Body, _VertexAt(new Pnt(20, 10, 10)), pinnedShape: cut);
        var operand = new BodyShapeOperand(_Body, cut);
        _AssertResolved(point, new Pnt(120, 10, 10));
        _Model.UndoHandler.Commit();

        _Body.RemoveShape(cut);
        _Model.UndoHandler.Commit();

        Assert.That(point.Resolve(out Pnt _), Is.EqualTo(MeasureReferenceState.PinnedShapeMissing));
        Assert.That(point.ReferencedShape, Is.Null);
        Assert.That(operand.Shape, Is.EqualTo(_Body.Shape), "Operands still fall back to the current shape");

        _Model.UndoHandler.DoUndo(1);
        _AssertResolved(point, new Pnt(120, 10, 10));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BrokenWhenTheBodyIsDeleted()
    {
        var point = MeasurePoint.CreateAtVertex(_Body, _VertexAt(new Pnt(20, 10, 10)));

        _Model.Remove(_Body);

        Assert.That(point.Resolve(out Pnt position), Is.EqualTo(MeasureReferenceState.BodyMissing));
        Assert.That(position.Distance(new Pnt(120, 10, 10)), Is.LessThan(_Precision));
    }

    #endregion

    //--------------------------------------------------------------------------------------------------

    #region Serialization

    [Test]
    [TestCase(MeasurePointKind.Vertex)]
    [TestCase(MeasurePointKind.OnEdge)]
    [TestCase(MeasurePointKind.OnFace)]
    [TestCase(MeasurePointKind.Free)]
    public void PointSerializationRoundTrip(MeasurePointKind kind)
    {
        MeasurePoint point = kind switch
        {
            MeasurePointKind.Vertex => MeasurePoint.CreateAtVertex(_Body, _VertexAt(new Pnt(20, 10, 10)), pinnedShape: _Box),
            MeasurePointKind.OnEdge => MeasurePoint.CreateOnEdge(_Body, _EdgeBetween(new Pnt(0, 0, 0), new Pnt(20, 0, 0)), 0.25),
            MeasurePointKind.OnFace => MeasurePoint.CreateOnFace(_Body, _FaceWithNormal(Dir.DZ), new Pnt(105, 5, 10)),
            _ => MeasurePoint.CreateFree(new Pnt(1, 2, 3)),
        };
        point.Resolve(out Pnt expected);

        var read = _RoundTrip(point);

        Assert.That(read.Kind, Is.EqualTo(point.Kind));
        Assert.That(read.Body, Is.SameAs(point.Body), "The body in the model is reused");
        Assert.That(read.ShapeId, Is.EqualTo(point.ShapeId));
        Assert.That(read.Parameter, Is.EqualTo(point.Parameter));
        Assert.That(read.LocalPosition.Distance(point.LocalPosition), Is.LessThan(_Precision));
        Assert.That(read.LastKnownPosition.Distance(point.LastKnownPosition), Is.LessThan(_Precision));
        _AssertResolved(read, expected);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReferenceSerializationRoundTrip()
    {
        var reference = new MeasureReference(_Body, _EdgeBetween(new Pnt(0, 0, 0), new Pnt(20, 0, 0)), _Box, 0.3);

        var read = _RoundTrip(reference);

        Assert.That(read.Body, Is.SameAs(_Body));
        Assert.That(read.ShapeId, Is.EqualTo(_Box.Guid));
        Assert.That(read.Subshape, Is.EqualTo(reference.Subshape));
        Assert.That(read.EdgeParameter, Is.EqualTo(0.3));
        Assert.That(read.Resolve(out TopoDS_Shape _), Is.EqualTo(MeasureReferenceState.Resolved));
    }

    //--------------------------------------------------------------------------------------------------

    T _RoundTrip<T>(T instance) where T : class
    {
        var serialized = Serializer.Serialize(instance, new SerializationContext(SerializationScope.UndoRedo));
        var context = new SerializationContext(SerializationScope.UndoRedo);
        context.SetInstance(_Model);
        context.SetInstance<IDocument>(_Model);
        var read = Serializer.Deserialize<T>(serialized, context);
        Assert.That(read, Is.Not.Null);
        return read;
    }

    #endregion
}
