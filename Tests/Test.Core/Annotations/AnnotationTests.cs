using System;
using System.IO;
using System.Linq;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Core.Drawing;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction;
using Macad.Interaction.Dialogs;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Annotations;

/// <summary>
/// What the base type gives every kind of annotation, tested with one that is no measurement.
/// </summary>
[TestFixture]
public class AnnotationTests
{
    const double _Precision = 1e-6;

    static Context _Context => Context.Current;
    Model _Model;
    Body _Body;
    Box _Box;
    Body _OtherBody;
    Box _OtherBox;
    AnnotationSet _Set;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        _Model = Context.InitWithDefault().Document;

        _Box = Box.Create(20, 10, 10);
        _Body = TestGeomGenerator.CreateBody(_Box, new Pnt(100, 0, 0));
        _Model.Add(_Body);
        _OtherBox = Box.Create(10, 10, 10);
        _OtherBody = TestGeomGenerator.CreateBody(_OtherBox, new Pnt(200, 0, 0));
        _Model.Add(_OtherBody);

        _Set = AnnotationSet.Create();
        _Model.Add(_Set);
        _Model.UndoHandler.Commit();
    }

    //--------------------------------------------------------------------------------------------------

    #region Helpers

    static MeasurePoint _Vertex(Body body, Box box, Pnt local)
    {
        var vertex = box.GetBRep().Vertices().Single(v => v.Pnt().IsEqual(local, _Precision));
        return MeasurePoint.CreateAtVertex(body, box.GetSubshapeReference(vertex));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// An annotation in the set, on the corner of the box at (120, 0, 0).
    /// </summary>
    TestAnnotation _AddOnCorner()
    {
        var annotation = new TestAnnotation(_Vertex(_Body, _Box, new Pnt(20, 0, 0)));
        _Set.Add(annotation);
        _Model.UndoHandler.Commit();
        return annotation;
    }

    //--------------------------------------------------------------------------------------------------

    static void _AssertAt(Annotation annotation, Pnt foot, AnnotationState state = AnnotationState.Ok)
    {
        var result = annotation.Evaluate();
        Assert.That(result.State, Is.EqualTo(state));
        Assert.That(result.Geometry.Dots.Single().Distance(foot), Is.LessThan(_Precision));
    }

    #endregion

    #region Evaluation

    [Test]
    public void EvaluatesAndIsCached()
    {
        var annotation = _AddOnCorner();
        Assert.That(annotation.Set, Is.SameAs(_Set));

        var result = annotation.Evaluate();
        _AssertAt(annotation, new Pnt(120, 0, 0));
        Assert.That(result.BrokenReason, Is.EqualTo(MeasureReferenceState.Resolved));
        Assert.That(result.Geometry.Anchor.Distance(new Pnt(120, 0, 5)), Is.LessThan(_Precision));
        Assert.That(result.Geometry.Content, Is.Null);
        Assert.That(annotation.Evaluate(), Is.SameAs(result), "Nothing changed");

        annotation.Height = 8;
        Assert.That(annotation.Evaluate().Geometry.Anchor.Distance(new Pnt(120, 0, 8)), Is.LessThan(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FollowsItsBody()
    {
        var annotation = _AddOnCorner();
        _AssertAt(annotation, new Pnt(120, 0, 0));
        int invalidated = 0;
        _Set.AnnotationsInvalidated += _ => invalidated++;

        _Box.DimensionX = 35;
        _AssertAt(annotation, new Pnt(135, 0, 0));
        Assert.That(invalidated, Is.GreaterThan(0));

        _Body.Position = new Pnt(0, 50, 0);
        _AssertAt(annotation, new Pnt(35, 50, 0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BreaksWithItsBodyAndHeals()
    {
        var annotation = _AddOnCorner();
        _AssertAt(annotation, new Pnt(120, 0, 0));

        _Model.Remove(_Body);
        _Model.UndoHandler.Commit();
        _AssertAt(annotation, new Pnt(120, 0, 0), AnnotationState.Broken);
        Assert.That(annotation.Evaluate().BrokenReason, Is.EqualTo(MeasureReferenceState.BodyMissing));

        _Model.UndoHandler.DoUndo(1);
        _AssertAt(_Set.Annotations.Single(), new Pnt(120, 0, 0));
        Assert.That(_Set.Annotations.Single().Evaluate().BrokenReason, Is.EqualTo(MeasureReferenceState.Resolved));

        _Model.UndoHandler.DoRedo(1);
        _AssertAt(_Set.Annotations.Single(), new Pnt(120, 0, 0), AnnotationState.Broken);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReplacingTheReferenceHeals()
    {
        var annotation = _AddOnCorner();
        _Model.Remove(_Body);
        _Model.UndoHandler.Commit();
        Assert.That(annotation.Evaluate().State, Is.EqualTo(AnnotationState.Broken));

        annotation.ReplaceReference(0, _Vertex(_OtherBody, _OtherBox, new Pnt(0, 0, 0)));
        _Model.UndoHandler.Commit();
        _AssertAt(annotation, new Pnt(200, 0, 0));
        Assert.That(_OtherBody.GetDependents(), Does.Contain(_Set), "The set follows the new body");

        _Model.UndoHandler.DoUndo(1);
        Assert.That(_Set.Annotations.Single().Evaluate().State, Is.EqualTo(AnnotationState.Broken));
    }

    #endregion

    #region Undo

    [Test]
    public void AddRemoveAndChangeAreUndoable()
    {
        var annotation = _AddOnCorner();

        _Model.UndoHandler.DoUndo(1);
        Assert.That(_Set.Annotations, Is.Empty);
        _Model.UndoHandler.DoRedo(1);
        annotation = (TestAnnotation)_Set.Annotations.Single();
        Assert.That(annotation.Set, Is.SameAs(_Set));
        _AssertAt(annotation, new Pnt(120, 0, 0));

        annotation.Height = 8;
        _Model.UndoHandler.Commit();
        _Model.UndoHandler.DoUndo(1);
        Assert.That(((TestAnnotation)_Set.Annotations.Single()).Height, Is.EqualTo(5));
        _Model.UndoHandler.DoRedo(1);
        annotation = (TestAnnotation)_Set.Annotations.Single();
        Assert.That(annotation.Height, Is.EqualTo(8));
        Assert.That(annotation.Evaluate().Geometry.Anchor.Distance(new Pnt(120, 0, 8)), Is.LessThan(_Precision));

        Assert.That(_Set.Remove(annotation), Is.True);
        _Model.UndoHandler.Commit();
        Assert.That(_Set.Annotations, Is.Empty);
        _Model.UndoHandler.DoUndo(1);
        _AssertAt(_Set.Annotations.Single(), new Pnt(120, 0, 0));
    }

    #endregion

    #region Set

    [Test]
    public void AnyNumberOfReferences()
    {
        var none = new TestAnnotation(Array.Empty<MeasurePoint>());
        var three = new TestAnnotation(_Vertex(_Body, _Box, new Pnt(20, 0, 0)), MeasurePoint.CreateFree(new Pnt(150, 0, 30)),
                                       _Vertex(_OtherBody, _OtherBox, new Pnt(0, 0, 0)));
        _Set.Add(none);
        _Set.Add(three);
        _Model.UndoHandler.Commit();

        Assert.That(none.Evaluate().State, Is.EqualTo(AnnotationState.Ok));
        Assert.That(none.Evaluate().Geometry, Is.Null);
        Assert.That(three.ReferenceCount, Is.EqualTo(3));
        Assert.That(_Set.GetAnnotationsReferringTo([_OtherBody]), Is.EqualTo(new[] { three }));
        Assert.That(_Set.GetBoundingBox().CornerMax().Distance(new Pnt(200, 0, 30)), Is.LessThan(1e-3));

        _OtherBody.Position = new Pnt(200, 40, 0);
        Assert.That(three.Evaluate().Geometry.Segments[^1].End.Distance(new Pnt(200, 40, 0)), Is.LessThan(_Precision));

        _Model.Remove(_OtherBody);
        Assert.That(three.Evaluate().State, Is.EqualTo(AnnotationState.Broken), "One broken reference is enough");

        three.ReplaceReference(2, MeasurePoint.CreateFree(new Pnt(0, 0, 0)));
        Assert.That(three.Evaluate().State, Is.EqualTo(AnnotationState.Ok));
        Assert.That(() => three.ReplaceReference(3, MeasurePoint.CreateFree(new Pnt(0, 0, 0))), Throws.InstanceOf<ArgumentOutOfRangeException>());
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SaveAndLoad()
    {
        var fileName = TestData.GetTempFilePath("Annotation_SaveAndLoad.model");
        _AddOnCorner().Height = 8;
        _Set.Annotations.Single().Evaluate();
        Assert.That(_Model.SaveToFile(fileName), Is.True);

        var loaded = Model.CreateFromFile(fileName, new SerializationContext());
        var annotation = (TestAnnotation)loaded.OfType<AnnotationSet>().Single().Annotations.Single();
        Assert.That(annotation.Height, Is.EqualTo(8));
        _AssertAt(annotation, new Pnt(120, 0, 0));
        Assert.That(annotation.Points[0].Body.Shape.IsLoadedFromCache, Is.True, "Drawn without building the body");

        File.Delete(fileName);
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(ReferringAnnotationsAnswer.Delete)]
    [TestCase(ReferringAnnotationsAnswer.Keep)]
    public void DeletingABodyAsks(ReferringAnnotationsAnswer answer)
    {
        _AddOnCorner();
        _Context.Dialogs.Answer(nameof(IDialogs.AskDeleteReferringAnnotations), answer);
        _Context.WorkspaceController.Selection.SelectEntity(_Body);
        WorkspaceCommands.DeleteEntity.Execute();

        Assert.That(_Context.Dialogs.WasShown(nameof(IDialogs.AskDeleteReferringAnnotations)), Is.True);
        Assert.That(_Set.Annotations.Count, Is.EqualTo(answer == ReferringAnnotationsAnswer.Delete ? 0 : 1));

        _Model.UndoHandler.DoUndo(1);
        _AssertAt(_Set.Annotations.Single(), new Pnt(120, 0, 0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DrawingSkipsAnnotationsThatAreNoMeasurements()
    {
        _AddOnCorner();
        var element = AnnotationSetDrawing.Create(_Set, new Ax3(Pnt.Origin, Dir.DZ, Dir.DX));
        Assert.That(element.Elements, Is.Empty);

        _Set.Add(new PointDistanceMeasurement(_Vertex(_Body, _Box, new Pnt(0, 0, 0)), _Vertex(_Body, _Box, new Pnt(20, 0, 0))) { OffsetDistance = 4 });
        Assert.That(element.Elements.Single(), Is.InstanceOf<LengthDimension>());
    }

    #endregion
}
