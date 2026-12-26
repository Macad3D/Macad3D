using System;
using System.IO;
using System.Linq;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Annotations;

/// <summary>
/// Point references: the directions of their lines, and the normal of the face they keep.
/// </summary>
[TestFixture]
public class PointReferenceTests
{
    const double _Precision = 1e-6;

    Model _Model;
    Body _Body;
    Box _Box;
    AnnotationSet _Set;

    // On the box, 20 x 10 x 10 at the origin
    static readonly Pnt _OnFront = new(8, 0, 5);

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        _Model = Context.InitWithDefault().Document;

        _Box = Box.Create(20, 10, 10);
        _Body = TestGeomGenerator.CreateBody(_Box, new Pnt(0, 0, 0));
        _Model.Add(_Body);

        _Set = AnnotationSet.Create();
        _Model.Add(_Set);
        _Model.UndoHandler.Commit();
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    static MeasurePoint _PointOnFace(Body body, Pnt local)
    {
        var vertex = new BRepBuilderAPI_MakeVertex(local).Vertex();
        var face = body.Shape.GetBRep().Faces().Single(f => new BRepExtrema_DistShapeShape(vertex, f).Value() < 1e-4);
        return MeasurePoint.CreateOnFace(body, body.Shape.GetSubshapeReference(face), local.Transformed(body.GetTransformation()));
    }

    //--------------------------------------------------------------------------------------------------

    MeasurePoint _Corner()
    {
        var vertex = _Box.GetBRep().Vertices().Single(v => v.Pnt().IsEqual(new Pnt(20, 0, 0), _Precision));
        return MeasurePoint.CreateAtVertex(_Body, _Box.GetSubshapeReference(vertex));
    }

    //--------------------------------------------------------------------------------------------------

    MeasurePoint _OnEdge()
    {
        return MeasurePoint.CreateOnEdge(_Body, _Box.GetSubshapeReference(_Box.GetBRep().Edges()[0]), 0.3);
    }

    //--------------------------------------------------------------------------------------------------

    PointReference _Add(MeasurePoint point)
    {
        var reference = new PointReference(point);
        _Set.Add(reference);
        _Model.UndoHandler.Commit();
        return reference;
    }

    //--------------------------------------------------------------------------------------------------

    PointReference _Single => (PointReference)_Set.Annotations.Single();

    //--------------------------------------------------------------------------------------------------

    static PointReferenceDirections? _Directions(Annotation annotation)
    {
        return ((PointReferenceContent)annotation.Evaluate().Geometry.Content).Directions;
    }

    //--------------------------------------------------------------------------------------------------

    static void _AssertDirections(Annotation annotation, Dir horizontal, Dir upward, double tolerance = _Precision)
    {
        var directions = _Directions(annotation);
        Assert.That(directions, Is.Not.Null);
        Assert.That(directions.Value.Horizontal.IsEqual(horizontal, tolerance), Is.True, $"Horizontal {directions.Value.Horizontal}");
        Assert.That(directions.Value.Upward.IsEqual(upward, tolerance), Is.True, $"Upward {directions.Value.Upward}");
    }

    //--------------------------------------------------------------------------------------------------

    static Model _SaveAndLoad(Model model)
    {
        var fileName = TestData.GetTempFilePath("PointReference_SaveAndLoad.model");
        Assert.That(model.SaveToFile(fileName), Is.True);
        var loaded = Model.CreateFromFile(fileName, new SerializationContext());
        File.Delete(fileName);
        return loaded;
    }

    #endregion

    #region Directions

    [TestCase(8, 5, 10, TestName = "Top")]
    [TestCase(8, 5, 0, TestName = "Bottom")]
    public void HorizontalFaceUsesWorldXAndY(double x, double y, double z)
    {
        var reference = _Add(_PointOnFace(_Body, new Pnt(x, y, z)));
        _AssertDirections(reference, Dir.DX, Dir.DY);

        // Also when the body is turned around Z
        _Body.Rotation = new Quaternion(Dir.DZ.ToVec(), 0.5);
        _AssertDirections(reference, Dir.DX, Dir.DY);
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(8, 0, 5, 1, 0, TestName = "Front")]
    [TestCase(20, 5, 5, 0, 1, TestName = "Right")]
    [TestCase(8, 10, 5, -1, 0, TestName = "Back")]
    public void VerticalFaceUsesZ(double x, double y, double z, double horizontalX, double horizontalY)
    {
        _AssertDirections(_Add(_PointOnFace(_Body, new Pnt(x, y, z))), new Dir(horizontalX, horizontalY, 0), Dir.DZ);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SlopedFace()
    {
        // Tipped over by 30 degrees around X
        const double angle = Math.PI / 6;
        _Body.Rotation = new Quaternion(Dir.DX.ToVec(), angle);
        _AssertDirections(_Add(_PointOnFace(_Body, _OnFront)), Dir.DX, new Dir(0, -Math.Sin(angle), Math.Cos(angle)));

        // The former top face
        _Set.Remove(_Single);
        _AssertDirections(_Add(_PointOnFace(_Body, new Pnt(8, 5, 10))), Dir.DX, new Dir(0, Math.Cos(angle), Math.Sin(angle)));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AlmostHorizontalFaceIsHorizontal()
    {
        Assert.That(PointReferenceDirections.FromNormal(new Dir(1e-6, -1e-6, 1)), Is.EqualTo(new PointReferenceDirections(Dir.DX, Dir.DY)));
        Assert.That(PointReferenceDirections.FromNormal(new Dir(0, -0.01, 1)).Upward.Z, Is.EqualTo(0.01).Within(1e-4));
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(0.5)]
    [TestCase(2.0)]
    [TestCase(4.0)]
    public void CylinderUsesTheTangentPlaneAtThePoint(double angle)
    {
        var body = TestGeomGenerator.CreateBody(Cylinder.Create(5, 10), new Pnt(0, 50, 0));
        _Model.Add(body);
        var reference = _Add(_PointOnFace(body, new Pnt(5 * Math.Cos(angle), 5 * Math.Sin(angle), 4)));
        _AssertDirections(reference, new Dir(-Math.Sin(angle), Math.Cos(angle), 0), Dir.DZ, 1e-4);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FollowsATurnedBody()
    {
        var reference = _Add(_PointOnFace(_Body, _OnFront));
        _AssertDirections(reference, Dir.DX, Dir.DZ);

        _Body.Rotation = new Quaternion(Dir.DZ.ToVec(), 0.5);
        _AssertDirections(reference, new Dir(Math.Cos(0.5), Math.Sin(0.5), 0), Dir.DZ);
        Assert.That(reference.LastKnownNormal?.IsEqual(new Dir(Math.Sin(0.5), -Math.Cos(0.5), 0), _Precision), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FacesTheViewerWithoutAFace()
    {
        foreach (var point in new[] { _Corner(), _OnEdge(), MeasurePoint.CreateFree(new Pnt(1, 2, 3)) })
        {
            var reference = new PointReference(point);
            Assert.That(_Directions(reference), Is.Null, point.Kind.ToString());
            Assert.That(reference.LastKnownNormal, Is.Null, point.Kind.ToString());
        }
    }

    #endregion

    #region Point

    [Test]
    public void IsAlwaysOnItsPoint()
    {
        var reference = _Add(_PointOnFace(_Body, _OnFront));
        Assert.That(reference.CanBeMoved, Is.False);
        reference.Offset = new Vec(1, 2, 3);
        Assert.That(reference.Offset, Is.EqualTo(Vec.Zero));

        var geometry = reference.Evaluate().Geometry;
        Assert.That(geometry.Anchor.Distance(_OnFront), Is.LessThan(_Precision));
        Assert.That(geometry.Segments, Is.Empty, "No leader");
        Assert.That(geometry.Dots, Is.Empty, "Only the lines");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AnotherPointReplacesTheNormal()
    {
        var reference = _Add(_PointOnFace(_Body, _OnFront));
        reference.Evaluate();
        reference.ReplaceReference(0, _Corner());
        Assert.That(_Directions(reference), Is.Null);
        _Model.UndoHandler.Commit();

        _Model.UndoHandler.DoUndo(1);
        _AssertDirections(_Single, Dir.DX, Dir.DZ);
        _Model.UndoHandler.DoRedo(1);
        Assert.That(_Directions(_Single), Is.Null);

        _Single.ReplaceReference(0, _PointOnFace(_Body, new Pnt(8, 5, 10)));
        _AssertDirections(_Single, Dir.DX, Dir.DY);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void KeepsTheNormalWhileBroken()
    {
        var reference = _Add(_PointOnFace(_Body, _OnFront));
        _Body.Rotation = new Quaternion(Dir.DZ.ToVec(), 0.5);
        reference.Evaluate();
        _Model.UndoHandler.Commit();
        var horizontal = new Dir(Math.Cos(0.5), Math.Sin(0.5), 0);

        _Model.Remove(_Body);
        _Model.UndoHandler.Commit();
        Assert.That(reference.Evaluate().State, Is.EqualTo(AnnotationState.Broken));
        _AssertDirections(reference, horizontal, Dir.DZ);

        // Also in the file
        var loaded = _SaveAndLoad(_Model).OfType<AnnotationSet>().Single().Annotations.Single();
        Assert.That(loaded.Evaluate().State, Is.EqualTo(AnnotationState.Broken));
        _AssertDirections(loaded, horizontal, Dir.DZ);
    }

    #endregion

    #region Saving and loading

    [Test]
    public void LoadedWithoutBuildingTheBody()
    {
        _Add(_PointOnFace(_Body, _OnFront)).Evaluate();
        var loaded = (PointReference)_SaveAndLoad(_Model).OfType<AnnotationSet>().Single().Annotations.Single();

        _AssertDirections(loaded, Dir.DX, Dir.DZ);
        Assert.That(loaded.Evaluate().State, Is.EqualTo(AnnotationState.Ok));
        Assert.That(loaded.Evaluate().Geometry.Anchor.Distance(_OnFront), Is.LessThan(_Precision));
        Assert.That(loaded.Point.Body.Shape.IsLoadedFromCache, Is.True, "Drawn without building the body");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LoadedWithoutAFace()
    {
        _Add(_Corner()).Evaluate();
        var loaded = (PointReference)_SaveAndLoad(_Model).OfType<AnnotationSet>().Single().Annotations.Single();
        Assert.That(loaded.LastKnownNormal, Is.Null);
        Assert.That(_Directions(loaded), Is.Null);
    }

    #endregion
}
