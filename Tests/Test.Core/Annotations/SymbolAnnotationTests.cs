using System;
using System.IO;
using System.Linq;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Core.Annotations;

/// <summary>
/// What is special about Symbols. The point and the offset are tested with Numbers.
/// </summary>
[TestFixture]
public class SymbolAnnotationTests
{
    Model _Model;
    AnnotationSet _Set;

    //--------------------------------------------------------------------------------------------------

    [SetUp]
    public void SetUp()
    {
        _Model = Context.InitWithDefault().Document;
        _Set = AnnotationSet.Create();
        _Model.Add(_Set);
        _Model.UndoHandler.Commit();
    }

    //--------------------------------------------------------------------------------------------------

    SymbolAnnotation _AddSymbol(AnnotationSymbol symbol)
    {
        var annotation = new SymbolAnnotation(MeasurePoint.CreateFree(new Pnt(1, 2, 3)), symbol);
        _Set.Add(annotation);
        _Model.UndoHandler.Commit();
        return annotation;
    }

    //--------------------------------------------------------------------------------------------------

    SymbolAnnotation _Single => (SymbolAnnotation)_Set.Annotations.Single();

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void StartsWithTheBorderOfItsSymbol()
    {
        foreach (var symbol in AnnotationSymbol.All)
        {
            var annotation = new SymbolAnnotation(MeasurePoint.CreateFree(Pnt.Origin), symbol);
            Assert.That(annotation.BorderShapeName, Is.EqualTo(symbol == AnnotationSymbol.Attention ? "Triangle" : "Circle"));
            Assert.That(annotation.Title, Is.EqualTo(symbol.Title));
        }
        Assert.Throws<ArgumentNullException>(() => _ = new SymbolAnnotation(MeasurePoint.CreateFree(Pnt.Origin), null));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ShowsSymbolAndBorder()
    {
        var annotation = _AddSymbol(AnnotationSymbol.Cut);
        Assert.That(annotation.Evaluate().Geometry.Content, Is.EqualTo(new SymbolContent(AnnotationSymbol.Cut, BorderShape.Circle)));

        annotation.BorderShapeName = "";
        Assert.That(annotation.Evaluate().Geometry.Content, Is.EqualTo(new SymbolContent(AnnotationSymbol.Cut, null)));

        annotation.BorderShapeName = "Star";
        Assert.That(annotation.BorderShapeName, Is.EqualTo("Star"), "Kept");
        Assert.That(annotation.Evaluate().Geometry.Content, Is.EqualTo(new SymbolContent(AnnotationSymbol.Cut, null)), "Left out");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void UnknownSymbolIsNotBroken()
    {
        var annotation = _AddSymbol(AnnotationSymbol.Cut);
        annotation.SymbolName = "Weld";
        Assert.That(annotation.Symbol, Is.Null);
        Assert.That(annotation.Title, Is.EqualTo("Weld"));
        Assert.That(annotation.Evaluate().State, Is.EqualTo(AnnotationState.Ok));
        Assert.That(annotation.Evaluate().Geometry.Content, Is.EqualTo(new SymbolContent(AnnotationSymbol.Unknown, BorderShape.Circle)));

        annotation.SymbolName = "";
        annotation.SymbolName = null;
        Assert.That(annotation.SymbolName, Is.EqualTo("Weld"), "Never empty");
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void EveryChangeIsUndoable()
    {
        _AddSymbol(AnnotationSymbol.Cut);
        _Single.SymbolName = "Drill";
        _Model.UndoHandler.Commit();
        _Single.BorderShapeName = "";
        _Model.UndoHandler.Commit();

        _Model.UndoHandler.DoUndo(1);
        Assert.That(_Single.BorderShapeName, Is.EqualTo("Circle"));
        _Model.UndoHandler.DoUndo(1);
        Assert.That(_Single.SymbolName, Is.EqualTo("Cut"));
        _Model.UndoHandler.DoRedo(2);
        Assert.That(_Single.SymbolName, Is.EqualTo("Drill"));
        Assert.That(_Single.BorderShapeName, Is.EqualTo(""));
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase("MountainFold", "Diamond")]
    [TestCase("MountainFold", "")]
    [TestCase("Weld", "Circle")]
    [TestCase("Weld", "Star")]
    public void SaveAndLoad(string symbolName, string borderShapeName)
    {
        var annotation = _AddSymbol(AnnotationSymbol.Glue);
        annotation.SymbolName = symbolName;
        annotation.BorderShapeName = borderShapeName;
        annotation.Offset = new Vec(3, -4, 12);

        // Twice, so an unknown name is also written back by the version that does not know it
        var model = _Model;
        for (int i = 0; i < 2; i++)
        {
            var fileName = TestData.GetTempFilePath("SymbolAnnotation_SaveAndLoad.model");
            Assert.That(model.SaveToFile(fileName), Is.True);
            model = Model.CreateFromFile(fileName, new SerializationContext());
            File.Delete(fileName);

            var loaded = (SymbolAnnotation)model.OfType<AnnotationSet>().Single().Annotations.Single();
            Assert.That(loaded.SymbolName, Is.EqualTo(symbolName));
            Assert.That(loaded.BorderShapeName, Is.EqualTo(borderShapeName));
            Assert.That(loaded.Evaluate().State, Is.EqualTo(AnnotationState.Ok));
            Assert.That(loaded.Evaluate().Geometry.Content,
                        Is.EqualTo(new SymbolContent(AnnotationSymbol.Find(symbolName) ?? AnnotationSymbol.Unknown, BorderShape.Find(borderShapeName))));
            Assert.That(loaded.Evaluate().Geometry.Anchor.Distance(new Pnt(4, -2, 15)), Is.LessThan(1e-6));
        }
    }
}
