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
/// Numbers, and with them what every annotation with a point and an offset does.
/// </summary>
[TestFixture]
public class NumberAnnotationTests
{
    const double _Precision = 1e-6;
    static readonly Vec _Offset = new(3, -4, 12);

    Model _Model;
    Body _Body;
    Box _Box;
    AnnotationSet _Set;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        _Model = Context.InitWithDefault().Document;

        _Box = Box.Create(20, 10, 10);
        _Body = TestGeomGenerator.CreateBody(_Box, new Pnt(100, 0, 0));
        _Model.Add(_Body);

        _Set = AnnotationSet.Create();
        _Model.Add(_Set);
        _Model.UndoHandler.Commit();
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    MeasurePoint _Corner(Body body, Box box)
    {
        var vertex = box.GetBRep().Vertices().Single(v => v.Pnt().IsEqual(new Pnt(20, 0, 0), _Precision));
        return MeasurePoint.CreateAtVertex(body, box.GetSubshapeReference(vertex));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// A Number in the set, beside the corner of the box at (120, 0, 0).
    /// </summary>
    NumberAnnotation _AddNumber(string label = "1")
    {
        var number = new NumberAnnotation(_Corner(_Body, _Box), label) { Offset = _Offset };
        _Set.Add(number);
        _Model.UndoHandler.Commit();
        return number;
    }

    //--------------------------------------------------------------------------------------------------

    NumberAnnotation _Single => (NumberAnnotation)_Set.Annotations.Single();

    //--------------------------------------------------------------------------------------------------

    static void _AssertAt(Annotation annotation, Pnt point, Vec offset, AnnotationState state = AnnotationState.Ok)
    {
        var result = annotation.Evaluate();
        Assert.That(result.State, Is.EqualTo(state));
        Assert.That(result.Geometry.Dots.Single().Distance(point), Is.LessThan(_Precision));
        Assert.That(result.Geometry.Anchor.Distance(point.Translated(offset)), Is.LessThan(_Precision));
    }

    #endregion

    #region Counting

    [TestCase("1")]
    [TestCase("13", "1", "2", "12a")]
    [TestCase("2", "1", "2x")]
    [TestCase("1", "A", "B")]
    [TestCase("6", "5", "3")]
    [TestCase("8", "7Z", "99X", "100ab", "a200", "3.5", "-300", "1 000")]
    [TestCase("8", "007")]
    [TestCase("100000000000000000000", "99999999999999999999")]
    public void NextLabel(string expected, params string[] labels)
    {
        foreach (var label in labels)
        {
            _Set.Add(new NumberAnnotation(MeasurePoint.CreateFree(Pnt.Origin), label));
        }
        Assert.That(NumberAnnotation.GetNextLabel(_Set.Annotations), Is.EqualTo(expected));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NextLabelIgnoresMeasurements()
    {
        _Set.Add(new PointDistanceMeasurement(MeasurePoint.CreateFree(Pnt.Origin), MeasurePoint.CreateFree(new Pnt(25, 0, 0))));
        Assert.That(NumberAnnotation.GetNextLabel(_Set.Annotations), Is.EqualTo("1"));
    }

    #endregion

    #region Label and border shape

    // No test cases, since a test with control characters in its name is left out of a filtered run without a notice
    [Test]
    public void LabelIsASingleLineWithoutControlCharacters()
    {
        foreach (var label in new[] { "1\u00012\va", "\t12\r\na\n", "12\ud83d a\ufffe" })
        {
            Assert.That(new NumberAnnotation(MeasurePoint.CreateFree(Pnt.Origin), label).Label, Is.EqualTo("12 a"));
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Files can contain control characters, from versions that kept them.
    /// </summary>
    [Test]
    public void ControlCharactersAreRemovedOnLoading()
    {
        _AddNumber("PART");
        var fileName = TestData.GetTempFilePath("NumberAnnotation_ControlCharacters.model");
        Assert.That(_Model.SaveToFile(fileName), Is.True);
        TestData.ReplaceInModelFile(fileName, "PART", "12\u0001a");
        var model = Model.CreateFromFile(fileName, new SerializationContext());
        File.Delete(fileName);

        var loaded = (NumberAnnotation)model.OfType<AnnotationSet>().Single().Annotations.Single();
        Assert.That(loaded.Label, Is.EqualTo("12a"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LabelIsNeverEmpty()
    {
        var number = _AddNumber("12a");
        foreach (var empty in new[] { null, "", "  ", "\u0001\v" })
        {
            number.Label = empty;
            Assert.That(number.Label, Is.EqualTo("12a"));
        }
        number.Label = " 7 ";
        Assert.That(number.Label, Is.EqualTo("7"));
        Assert.That(new NumberAnnotation(MeasurePoint.CreateFree(Pnt.Origin), "").Label, Is.EqualTo("1"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShowsLabelAndBorder()
    {
        var number = _AddNumber("12a");
        Assert.That(number.Evaluate().Geometry.Content, Is.EqualTo(new NumberContent("12a", BorderShape.Circle)));

        number.BorderShapeName = "Hexagon";
        Assert.That(number.Evaluate().Geometry.Content, Is.EqualTo(new NumberContent("12a", BorderShape.Hexagon)));

        number.BorderShapeName = "Star";
        Assert.That(number.BorderShapeName, Is.EqualTo("Star"), "Kept");
        Assert.That(number.Evaluate().Geometry.Content, Is.EqualTo(new NumberContent("12a", BorderShape.Circle)), "Drawn as a circle");
        Assert.That(number.Evaluate().State, Is.EqualTo(AnnotationState.Ok));
    }

    #endregion

    #region Point and offset

    [Test]
    public void LeaderOnlyWithOffset()
    {
        var number = _AddNumber();
        var leader = number.Evaluate().Geometry.Segments.Single();
        Assert.That(leader.Kind, Is.EqualTo(AnnotationLineKind.Leader));
        Assert.That(leader.Start.Distance(new Pnt(120, 0, 0)), Is.LessThan(_Precision));
        Assert.That(leader.End.Distance(new Pnt(123, -4, 12)), Is.LessThan(_Precision));

        number.Offset = Vec.Zero;
        Assert.That(number.Evaluate().Geometry.Segments, Is.Empty);
        _AssertAt(number, new Pnt(120, 0, 0), Vec.Zero);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FollowsItsBodyAndKeepsTheOffsetInTheWorld()
    {
        var number = _AddNumber();
        _AssertAt(number, new Pnt(120, 0, 0), _Offset);

        _Box.DimensionX = 35;
        _Box.DimensionX = 20;
        _Body.Position = new Pnt(0, 50, 0);
        _AssertAt(number, new Pnt(20, 50, 0), _Offset);

        // Turned by 90 degrees around Z, the corner goes from +X to +Y; the offset does not turn
        _Body.Rotation = new Quaternion(Dir.DZ.ToVec(), Math.PI * 0.5);
        _AssertAt(number, new Pnt(0, 70, 0), _Offset);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BrokenStaysAtItsLastPositionAndHeals()
    {
        var number = _AddNumber();
        _Body.Position = new Pnt(0, 50, 0);
        _AssertAt(number, new Pnt(20, 50, 0), _Offset);
        _Model.UndoHandler.Commit();

        _Model.Remove(_Body);
        _Model.UndoHandler.Commit();
        _AssertAt(number, new Pnt(20, 50, 0), _Offset, AnnotationState.Broken);

        _Model.UndoHandler.DoUndo(1);
        _AssertAt(_Single, new Pnt(20, 50, 0), _Offset);

        // Picked again, the offset stays
        _Single.ReplaceReference(0, MeasurePoint.CreateFree(new Pnt(1, 2, 3)));
        _AssertAt(_Single, new Pnt(1, 2, 3), _Offset);
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(20, 5, 5, 1, 0, 0)]
    [TestCase(0, 5, 5, -1, 0, 0)]
    [TestCase(10, 5, 10, 0, 0, 1)]
    public void FaceNormalPointsOutwards(double x, double y, double z, double nx, double ny, double nz)
    {
        var picked = new Pnt(x, y, z);
        var face = _Box.GetBRep().Faces().Single(f => new BRepExtrema_DistShapeShape(new BRepBuilderAPI_MakeVertex(picked).Vertex(), f).Value() < _Precision);
        var point = MeasurePoint.CreateOnFace(_Body, _Box.GetSubshapeReference(face), picked.Translated(new Vec(100, 0, 0)));
        Assert.That(point.GetFaceNormal()?.IsEqual(new Dir(nx, ny, nz), _Precision), Is.True);

        // Turns with the body
        _Body.Rotation = new Quaternion(Dir.DZ.ToVec(), Math.PI * 0.5);
        Assert.That(point.GetFaceNormal()?.IsEqual(new Dir(-ny, nx, nz), _Precision), Is.True);

        Assert.That(_Corner(_Body, _Box).GetFaceNormal(), Is.Null);
        Assert.That(MeasurePoint.CreateFree(Pnt.Origin).GetFaceNormal(), Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FaceNormalOfACylinderIsTheOneAtThePoint()
    {
        var cylinder = Cylinder.Create(5, 10);
        var body = TestGeomGenerator.CreateBody(cylinder, new Pnt(0, 0, 0));
        _Model.Add(body);
        var side = cylinder.GetBRep().Faces().Single(face => new BRepAdaptor_Surface(face).GetSurfaceType() == GeomAbs_SurfaceType.Cylinder);
        foreach (double angle in new[] { 0.5, 2.0, 4.0 })
        {
            var normal = new Dir(Math.Cos(angle), Math.Sin(angle), 0);
            var point = MeasurePoint.CreateOnFace(body, cylinder.GetSubshapeReference(side), new Pnt(5 * normal.X, 5 * normal.Y, 4));
            Assert.That(point.GetFaceNormal()?.IsEqual(normal, 1e-4), Is.True);
        }
    }

    #endregion

    #region Undo, saving and loading

    [Test]
    public void EveryChangeIsUndoable()
    {
        _AddNumber();
        _Single.Label = "2";
        _Model.UndoHandler.Commit();
        _Single.BorderShapeName = "Square";
        _Model.UndoHandler.Commit();
        _Single.Offset = new Vec(0, 0, 1);
        _Model.UndoHandler.Commit();

        _Model.UndoHandler.DoUndo(1);
        _AssertAt(_Single, new Pnt(120, 0, 0), _Offset);
        _Model.UndoHandler.DoUndo(1);
        Assert.That(_Single.BorderShapeName, Is.EqualTo("Circle"));
        _Model.UndoHandler.DoUndo(1);
        Assert.That(_Single.Label, Is.EqualTo("1"));

        _Model.UndoHandler.DoRedo(3);
        Assert.That(_Single.Label, Is.EqualTo("2"));
        Assert.That(_Single.BorderShapeName, Is.EqualTo("Square"));
        _AssertAt(_Single, new Pnt(120, 0, 0), new Vec(0, 0, 1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SetToTheSameIsNoChange()
    {
        var number = _AddNumber();
        var result = number.Evaluate();
        number.Label = "1";
        number.BorderShapeName = "Circle";
        number.BorderShapeName = null;
        number.Offset = _Offset;
        Assert.That(number.Evaluate(), Is.SameAs(result));
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase("Diamond", "Diamond")]
    [TestCase("Star", "Circle")]
    public void SaveAndLoad(string borderShapeName, string drawnShape)
    {
        var number = _AddNumber("12a");
        number.BorderShapeName = borderShapeName;
        number.Evaluate();

        // Twice, so an unknown name is also written back by the version that does not know it
        var model = _Model;
        for (int i = 0; i < 2; i++)
        {
            var fileName = TestData.GetTempFilePath("NumberAnnotation_SaveAndLoad.model");
            Assert.That(model.SaveToFile(fileName), Is.True);
            model = Model.CreateFromFile(fileName, new SerializationContext());
            File.Delete(fileName);

            var loaded = (NumberAnnotation)model.OfType<AnnotationSet>().Single().Annotations.Single();
            Assert.That(loaded.BorderShapeName, Is.EqualTo(borderShapeName));
            _AssertAt(loaded, new Pnt(120, 0, 0), _Offset);
            Assert.That(loaded.Evaluate().Geometry.Content, Is.EqualTo(new NumberContent("12a", BorderShape.Find(drawnShape))));
        }
    }

    #endregion
}
