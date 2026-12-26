using System.IO;
using System.IO.Compression;
using System.Linq;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Interaction;
using Macad.Interaction.Dialogs;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Annotations;

[TestFixture]
public class AnnotationSetTests
{
    const double _Precision = 1e-6;

    static Context _Context => Context.Current;
    Model _Model;
    Body _Body;
    Box _Box;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        _Model = Context.InitWithDefault().Document;

        _Box = Box.Create(20, 10, 10);
        _Body = TestGeomGenerator.CreateBody(_Box, new Pnt(100, 0, 0));
        _Model.Add(_Body);
        _Model.UndoHandler.Commit();
    }

    //--------------------------------------------------------------------------------------------------

    EdgeLengthMeasurement _CreateEdgeLength()
    {
        var edge = _Box.GetBRep().Edges().Single(e =>
        {
            var points = e.Vertices().Select(v => v.Pnt()).ToArray();
            return points.Any(p => p.IsEqual(new Pnt(0, 0, 0), _Precision)) && points.Any(p => p.IsEqual(new Pnt(20, 0, 0), _Precision));
        });
        return new EdgeLengthMeasurement(new MeasureReference(_Body, _Box.GetSubshapeReference(edge))) { OffsetDistance = 4 };
    }

    //--------------------------------------------------------------------------------------------------

    AnnotationSet _CreateSetWithMeasurement()
    {
        var set = AnnotationSet.Create();
        _Model.Add(set);
        set.Add(_CreateEdgeLength());
        _Model.UndoHandler.Commit();
        return set;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates a set with one measurement of every type, on the box and on a cylinder.
    /// </summary>
    AnnotationSet _CreateSetWithEveryType()
    {
        var cylinder = Cylinder.Create(5, 10);
        var cylinderBody = TestGeomGenerator.CreateBody(cylinder, new Pnt(150, 0, 0));
        _Model.Add(cylinderBody);

        MeasurePoint __Vertex(Pnt point)
        {
            var vertex = _Box.GetBRep().Vertices().Single(v => v.Pnt().IsEqual(point, _Precision));
            return MeasurePoint.CreateAtVertex(_Body, _Box.GetSubshapeReference(vertex));
        }

        MeasureReference __Edge(Pnt point1, Pnt point2)
        {
            var edge = _Box.GetBRep().Edges().Single(e =>
            {
                var points = e.Vertices().Select(v => v.Pnt()).ToArray();
                return points.Any(p => p.IsEqual(point1, _Precision)) && points.Any(p => p.IsEqual(point2, _Precision));
            });
            return new MeasureReference(_Body, _Box.GetSubshapeReference(edge));
        }

        var origin = new Pnt(0, 0, 0);
        var alongX = new Pnt(20, 0, 0);
        var alongY = new Pnt(0, 10, 0);

        var set = AnnotationSet.Create();
        _Model.Add(set);
        set.Add(new PointDistanceMeasurement(__Vertex(origin), __Vertex(alongX)) { OffsetDistance = 4 });
        set.Add(new EdgeLengthMeasurement(__Edge(origin, alongY)) { OffsetDistance = 4 });
        set.Add(new RadiusMeasurement(TestMeasurementGenerator.GetCircularEdge(cylinderBody, cylinder, 10), RadiusMode.Radius) { OffsetDistance = 4 });
        set.Add(new PointAngleMeasurement(__Vertex(alongX), __Vertex(origin), __Vertex(alongY), reflex: false) { OffsetDistance = 4 });
        set.Add(new EdgeAngleMeasurement(__Edge(origin, alongX), __Edge(origin, alongY)) { OffsetDistance = 4 });
        _Model.UndoHandler.Commit();
        return set;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Create()
    {
        var layer = new Layer { Name = "Measures" };
        _Model.Layers.Add(layer);
        _Model.Layers.ActiveLayer = layer;

        var set = AnnotationSet.Create();

        Assert.That(set.Name, Is.EqualTo("Annotations_1"));
        Assert.That(set.Layer, Is.EqualTo(layer));
        Assert.That(set.Document, Is.EqualTo(_Model));
        Assert.That(set.Measurements(), Is.Empty);
        Assert.That(set.Color, Is.Null, "Drawn in the layer colour");
        Assert.That(set, Is.Not.InstanceOf<ITransformable>());
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void OwnColorIsUndoable()
    {
        var set = AnnotationSet.Create();
        _Model.Add(set);
        _Model.UndoHandler.Commit();

        set.Color = new Macad.Common.Color(0.2f, 0.8f, 0.9f);
        _Model.UndoHandler.Commit();
        Assert.That(set.Color, Is.EqualTo(new Macad.Common.Color(0.2f, 0.8f, 0.9f)));

        _Model.UndoHandler.DoUndo(1);
        Assert.That(set.Color, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AddAndRemoveAreUndoable()
    {
        var set = AnnotationSet.Create();
        _Model.Add(set);
        _Model.UndoHandler.Commit();

        var measurement = _CreateEdgeLength();
        set.Add(measurement);
        _Model.UndoHandler.Commit();
        Assert.That(set.Measurements(), Is.EqualTo(new[] { measurement }));
        Assert.That(measurement.Set, Is.EqualTo(set));

        _Model.UndoHandler.DoUndo(1);
        Assert.That(set.Measurements(), Is.Empty);

        _Model.UndoHandler.DoRedo(1);
        Assert.That(set.Measurements().Count, Is.EqualTo(1));
        Assert.That(set.Measurements()[0].Set, Is.EqualTo(set));
        Assert.That(set.Measurements()[0].Evaluate().Value, Is.EqualTo(20).Within(_Precision));

        Assert.That(set.Remove(set.Measurements()[0]), Is.True);
        _Model.UndoHandler.Commit();
        Assert.That(set.Measurements(), Is.Empty);

        _Model.UndoHandler.DoUndo(1);
        Assert.That(set.Measurements().Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ChangesToAMeasurementAreUndoneThroughTheSet()
    {
        var set = _CreateSetWithMeasurement();

        set.Measurements()[0].OffsetDistance = 9;
        set.Measurements()[0].ValueOverride = 30;
        _Model.UndoHandler.Commit();

        _Model.UndoHandler.DoUndo(1);
        Assert.That(set.Measurements()[0].OffsetDistance, Is.EqualTo(4));
        Assert.That(set.Measurements()[0].ValueOverride, Is.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ChangesMarkTheDocumentAsUnsaved()
    {
        var set = _CreateSetWithMeasurement();
        _Model.ResetUnsavedChanges();

        set.Measurements()[0].ValueOverride = 30;
        Assert.That(_Model.HasUnsavedChanges, Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SaveAndLoad()
    {
        var fileName = TestData.GetTempFilePath("AnnotationSet_SaveAndLoad.model");
        var set = _CreateSetWithMeasurement();
        set.Measurements()[0].ValueOverride = 30;
        set.Color = new Macad.Common.Color(0.2f, 0.8f, 0.9f);
        Assert.That(_Model.SaveToFile(fileName), Is.True);

        var loaded = Model.CreateFromFile(fileName, new SerializationContext());
        Assert.That(loaded, Is.Not.Null);
        var loadedSet = loaded.OfType<AnnotationSet>().Single();
        var loadedBody = loaded.OfType<Body>().Single();
        Assert.That(loadedSet.Name, Is.EqualTo(set.Name));
        Assert.That(loadedSet.Color, Is.EqualTo(new Macad.Common.Color(0.2f, 0.8f, 0.9f)));

        var measurement = (EdgeLengthMeasurement)loadedSet.Measurements().Single();
        Assert.That(measurement.Set, Is.EqualTo(loadedSet));
        Assert.That(measurement.Edge.Body, Is.SameAs(loadedBody), "The reference points to the loaded body");
        Assert.That(measurement.ValueOverride, Is.EqualTo(30));
        Assert.That(measurement.OffsetDistance, Is.EqualTo(4));
        Assert.That(measurement.Evaluate().Value, Is.EqualTo(20).Within(_Precision));

        File.Delete(fileName);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SaveAndLoadEveryType()
    {
        var fileName = TestData.GetTempFilePath("AnnotationSet_SaveAndLoadEveryType.model");
        var set = _CreateSetWithEveryType();
        var values = set.Measurements().Select(m => m.Evaluate().Value).ToArray();
        Assert.That(set.Measurements().Select(m => m.Evaluate().State), Is.All.EqualTo(AnnotationState.Ok));
        Assert.That(_Model.SaveToFile(fileName), Is.True);

        using (var archive = ZipFile.OpenRead(fileName))
        using (var modelReader = new StreamReader(archive.GetEntry("Model").Open()))
        {
            var content = modelReader.ReadToEnd();
            Assert.That(content, Does.Contain("!Annotations.AnnotationSet"));
            foreach (var measurement in set.Measurements())
            {
                Assert.That(content, Does.Contain("!Annotations." + measurement.GetType().Name));
            }
            Assert.That(content, Does.Not.Contain("Measurements."), "The former namespace");
        }

        var loaded = Model.CreateFromFile(fileName, new SerializationContext());
        var loadedSet = loaded.OfType<AnnotationSet>().Single();
        Assert.That(loadedSet.Measurements().Select(m => m.GetType()), Is.EqualTo(set.Measurements().Select(m => m.GetType())));
        Assert.That(loadedSet.Measurements().Select(m => m.Evaluate().Value), Is.EqualTo(values).Within(_Precision));

        File.Delete(fileName);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// A file of a later version can contain kinds of annotations that this one does not know.
    /// </summary>
    [Test]
    public void AnnotationsOfAnUnknownKindAreSkippedOnLoading()
    {
        var fileName = TestData.GetTempFilePath("AnnotationSet_UnknownKind.model");
        var set = _CreateSetWithMeasurement();
        set.Add(new NumberAnnotation(MeasurePoint.CreateFree(new Pnt(1, 2, 3)), "7"));
        set.Add(new NoteAnnotation(MeasurePoint.CreateFree(new Pnt(4, 5, 6)), "Glue here"));
        Assert.That(_Model.SaveToFile(fileName), Is.True);
        TestData.ReplaceInModelFile(fileName, "!Annotations.NumberAnnotation", "!Annotations.FutureAnnotation");

        // Through the controller, as when opened by the user
        Assert.That(_Context.DocumentController.OpenModel(fileName), Is.True);
        var loadedSet = _Context.Document.OfType<AnnotationSet>().Single();
        Assert.That(loadedSet.Annotations.Select(annotation => annotation.GetType()),
                    Is.EqualTo(new[] { typeof(EdgeLengthMeasurement), typeof(NoteAnnotation) }));
        Assert.That(loadedSet.Annotations.Select(annotation => annotation.Set), Is.All.SameAs(loadedSet));
        Assert.That(loadedSet.Annotations.Select(annotation => annotation.Evaluate().State), Is.All.EqualTo(AnnotationState.Ok));

        // It can be edited, undone and saved again
        loadedSet.Remove(loadedSet.Annotations[1]);
        _Context.UndoHandler.Commit();
        _Context.UndoHandler.DoUndo(1);
        Assert.That(loadedSet.Annotations.Count, Is.EqualTo(2));
        Assert.That(_Context.Document.SaveToFile(fileName), Is.True);
        Assert.That(Model.CreateFromFile(fileName, new SerializationContext()).OfType<AnnotationSet>().Single().Annotations.Count, Is.EqualTo(2));

        File.Delete(fileName);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Files written by development builds, before the set and its namespace got their current names. In
    /// the second file the set comes before a body it refers to, so the body is written inside of the set.
    /// </summary>
    [Test]
    [TestCase("AnnotationSet_BeforeRename.model", 2)]
    [TestCase("AnnotationSet_BeforeRename_SetFirst.model", 2)]
    public void FileFromBeforeTheRenameOpensWithoutTheSet(string filename, int bodyCount)
    {
        var path = Path.Combine(TestData.TestDataDirectory, @"SourceData\OldVersions", filename);
        Assert.That(_Context.DocumentController.OpenModel(path), Is.True);

        var document = _Context.Document;
        Assert.That(document, Has.None.Null);
        Assert.That(document.OfType<AnnotationSet>(), Is.Empty);
        Assert.That(document.EntityCount, Is.EqualTo(bodyCount));
        Assert.That(document.OfType<Body>().Count(), Is.EqualTo(bodyCount));
        Assert.That(document.OfType<Body>().Select(body => body.GetTransformedBRep()), Has.None.Null);
        Assert.That(document.OfType<Body>().Select(body => body.Layer), Is.All.SameAs(document.Layers.Default));
        Assert.That(document.OfType<Body>().Select(body => document.FindInstance(body.Guid)), Is.EqualTo(document.OfType<Body>()));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LoadingDoesNotRebuildTheReferencedBodies()
    {
        var fileName = TestData.GetTempFilePath("AnnotationSet_LoadingDoesNotRebuild.model");
        var set = _CreateSetWithMeasurement();
        set.Measurements()[0].Evaluate();
        Assert.That(_Model.SaveToFile(fileName), Is.True);

        var loaded = Model.CreateFromFile(fileName, new SerializationContext());
        var loadedSet = loaded.OfType<AnnotationSet>().Single();
        var loadedBody = loaded.OfType<Body>().Single();
        Assert.That(loadedBody.Shape.IsLoadedFromCache, Is.True, "Precondition: the shape comes from the cache");

        var measurement = loadedSet.Measurements().Single();
        var result = measurement.Evaluate();
        measurement.FormatLabelText();
        loadedSet.GetBoundingBox();
        measurement.OffsetDistance = 8;
        var moved = measurement.Evaluate();

        Assert.That(loadedBody.Shape.IsLoadedFromCache, Is.True, "The body was not rebuilt");
        Assert.That(result.State, Is.EqualTo(AnnotationState.Ok));
        Assert.That(result.Value, Is.EqualTo(20).Within(_Precision));
        Assert.That(result.Geometry, Is.Not.Null);
        Assert.That(moved.Geometry.Anchor.Distance(result.Geometry.Anchor), Is.EqualTo(4).Within(_Precision),
                    "A new placement is drawn from the kept geometry");

        File.Delete(fileName);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LoadedMeasurementFollowsItsBodyWhenItChanges()
    {
        var fileName = TestData.GetTempFilePath("AnnotationSet_LoadedFollowsBody.model");
        var set = _CreateSetWithMeasurement();
        set.Measurements()[0].Evaluate();
        Assert.That(_Model.SaveToFile(fileName), Is.True);

        var loaded = Model.CreateFromFile(fileName, new SerializationContext());
        var measurement = loaded.OfType<AnnotationSet>().Single().Measurements().Single();
        var loadedBox = (Box)loaded.OfType<Body>().Single().RootShape;
        Assert.That(measurement.Evaluate().Value, Is.EqualTo(20).Within(_Precision));

        loadedBox.DimensionX = 35;

        Assert.That(measurement.Evaluate().Value, Is.EqualTo(35).Within(_Precision));

        File.Delete(fileName);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MeasurementOutdatedWhenSavedResolvesAfterLoading()
    {
        var fileName = TestData.GetTempFilePath("AnnotationSet_OutdatedWhenSaved.model");
        var set = _CreateSetWithMeasurement();
        set.Measurements()[0].Evaluate();
        _Box.DimensionX = 35; // Not evaluated again before saving
        Assert.That(_Model.SaveToFile(fileName), Is.True);

        var loaded = Model.CreateFromFile(fileName, new SerializationContext());
        var measurement = loaded.OfType<AnnotationSet>().Single().Measurements().Single();

        Assert.That(measurement.Evaluate().Value, Is.EqualTo(35).Within(_Precision));

        File.Delete(fileName);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TypeNamesUseTheNamespaceAlias()
    {
        var set = _CreateSetWithMeasurement();

        var serialized = Serializer.Serialize(set, new SerializationContext());
        Assert.That(serialized, Does.Contain("Annotations.AnnotationSet"));
        Assert.That(serialized, Does.Contain("Annotations.EdgeLengthMeasurement"));
        Assert.That(serialized, Does.Not.Contain("Macad.Core.Annotations"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void FollowsOnlyTheBodiesItRefersTo()
    {
        var set = _CreateSetWithMeasurement();
        Assert.That(_Body.GetDependents(), Does.Contain(set));

        set.Remove(set.Measurements()[0]);
        Assert.That(_Body.GetDependents(), Does.Not.Contain(set));

        set.Add(_CreateEdgeLength());
        _Model.Remove(set);
        Assert.That(_Body.GetDependents(), Does.Not.Contain(set), "A deleted set no longer follows the body");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DeleteWithTheExistingCommand()
    {
        var set = _CreateSetWithMeasurement();
        _Context.WorkspaceController.Selection.SelectEntity(set);

        Assert.That(WorkspaceCommands.DeleteEntity.CanExecute(), Is.True);
        WorkspaceCommands.DeleteEntity.Execute();
        Assert.That(_Model.Contains(set), Is.False);
        Assert.That(_Model.Contains(_Body), Is.True);

        _Model.UndoHandler.DoUndo(1);
        var restored = _Model.OfType<AnnotationSet>().Single();
        Assert.That(restored.Measurements().Single().Evaluate().Value, Is.EqualTo(20).Within(_Precision));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DuplicateWithTheExistingCommand()
    {
        var set = _CreateSetWithMeasurement();
        _Context.Dialogs.Answer(nameof(IDialogs.AskBodyCloneBehaviour), ReferencedBodiesAnswer.UseExisting);
        _Context.WorkspaceController.Selection.SelectEntity(set);

        Assert.That(WorkspaceCommands.DuplicateEntity.CanExecute(), Is.True);
        WorkspaceCommands.DuplicateEntity.Execute();

        var sets = _Model.OfType<AnnotationSet>().ToList();
        Assert.That(sets.Count, Is.EqualTo(2));
        var copy = sets.Single(s => s != set);
        var measurement = (EdgeLengthMeasurement)copy.Measurements().Single();
        Assert.That(measurement.Edge.Body, Is.SameAs(_Body), "The copy measures the existing body");
        Assert.That(_Model.OfType<Body>().Count(), Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EntityPropertiesWork()
    {
        var set = _CreateSetWithMeasurement();
        var layer = new Layer { Name = "Other" };
        _Model.Layers.Add(layer);

        var folder = new Folder { Name = "Cabinet" };
        _Model.Folders.Add(folder);

        set.Layer = layer;
        set.Folder = folder;
        set.IsVisible = false;
        set.Name = "Carcass";
        Assert.That(set.Layer, Is.EqualTo(layer));
        Assert.That(set.Folder, Is.EqualTo(folder));
        Assert.That(set.IsVisible, Is.False);
        Assert.That(set.Name, Is.EqualTo("Carcass"));
        Assert.That(_Body.Layer, Is.Not.EqualTo(layer), "Moving a set does not move bodies");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TransformIsDisabledForASelectionWithASet()
    {
        var set = _CreateSetWithMeasurement();

        _Context.WorkspaceController.Selection.SelectEntity(_Body);
        Assert.That(WorkspaceCommands.Transform.CanExecute(), Is.True);

        _Context.WorkspaceController.Selection.SelectEntities([_Body, set]);
        Assert.That(WorkspaceCommands.Transform.CanExecute(), Is.False);
    }
}
