using Macad.Core.Geom;
using Macad.Occt;
using Macad.Test.Utils;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using Macad.Core;

namespace Macad.Test.Core.Modeling.Geom;

[TestFixture]
internal class BRepHistoryTests
{
    [Test]
    public void GetModifiedSubshapes_OriginalIsUnknown()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);

        var result = history.GetModified(original);

        Assert.That(result, Is.EqualTo(BRepHistory.EmptyList));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AddOrUpdate_EmptyModified()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);

        history.AddOrUpdate(original, (TopoDS_Shape)null);

        Assert.That(history.GetModified(original), Is.EqualTo(BRepHistory.EmptyList));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Clear()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var modified = _CreateFace(20);
        history.AddOrUpdate(original, modified);

        history.Clear();

        Assert.That(history.GetModified(original), Is.EqualTo(BRepHistory.EmptyList));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AddModified_AddsChainedModifiedShape()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var intermediate = _CreateFace(20);
        var final = _CreateFace(30);

        history.AddOrUpdate(original, intermediate);
        history.AddOrUpdate(intermediate, final);

        var result = history.GetModified(original);
        Assert.That(result, Is.Not.EqualTo(BRepHistory.EmptyList));
        Assert.That(result!.Any(s => s.IsSame(intermediate)), Is.False);
        Assert.That(result.Any(s => s.IsSame(final)), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AddModified_KeepsChainedModifiedShape()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var intermediate = _CreateFace(20);
        var final = _CreateFace(30);

        history.AddOrUpdate(original, intermediate);
        history.AddOrUpdate(intermediate, final);

        var result = history.GetModified(intermediate);
        Assert.That(result, Is.Not.EqualTo(BRepHistory.EmptyList));
        Assert.That(result!.Any(s => s.IsSame(intermediate)), Is.False);
        Assert.That(result.Any(s => s.IsSame(final)), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AddModifiedList_AddsChainedModifiedShape()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var intermediate = _CreateFace(20);
        var finalA = _CreateFace(30);
        var finalB = _CreateFace(40);

        history.AddOrUpdate(original, intermediate);
        history.AddOrUpdate(intermediate, [finalA, finalB]);

        var result = history.GetModified(original);

        Assert.That(result, Is.Not.EqualTo(BRepHistory.EmptyList));
        Assert.That(result!.Any(s => s.IsSame(intermediate)), Is.False);
        Assert.That(result.Any(s => s.IsSame(finalA)), Is.True);
        Assert.That(result.Any(s => s.IsSame(finalB)), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AddModifiedList_ReplacesChainedModifiedShape()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var intermediate = _CreateFace(20);
        var finalA = _CreateFace(30);
        var finalB = _CreateFace(40);

        history.AddOrUpdate(original, intermediate);
        history.AddOrUpdate(intermediate, [finalA, finalB]);

        var result = history.GetModified(intermediate);

        Assert.That(result, Is.Not.EqualTo(BRepHistory.EmptyList));
        Assert.That(result!.Any(s => s.IsSame(intermediate)), Is.False);
        Assert.That(result.Any(s => s.IsSame(finalA)), Is.True);
        Assert.That(result.Any(s => s.IsSame(finalB)), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Remove_RemoveSingleMapping()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var modified = _CreateFace(20);

        history.AddOrUpdate(original, modified);
        history.Remove(modified);

        Assert.That(history.GetModified(original), Is.EqualTo(BRepHistory.EmptyList));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Remove_RemoveOnlyRequestedModifiedShape()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var modifiedA = _CreateFace(20);
        var modifiedB = _CreateFace(30);

        history.AddOrUpdate(original, modifiedA);
        history.AddOrUpdate(original, modifiedB);
        history.Remove(modifiedA);

        var result = history.GetModified(original);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Count, Is.EqualTo(1));
        Assert.That(result[0].IsSame(modifiedB), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MergeHistory_ReplaceChainedModifiedShape()
    {
        var left = new BRepHistory();
        var right = new BRepHistory();

        var original = _CreateFace(10);
        var intermediate = _CreateFace(20);
        var final = _CreateFace(30);

        left.AddOrUpdate(original, intermediate);
        right.AddOrUpdate(intermediate, final);

        left.Merge(right);

        var result = left.GetModified(original);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Any(s => s.IsSame(intermediate)), Is.False);
        Assert.That(result.Any(s => s.IsSame(final)), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetModifiedSubshapes()
    {
        var history = new BRepHistory();
        var originalA = _CreateFace(10);
        var originalB = _CreateFace(20);
        var modifiedA = _CreateFace(30);
        var modifiedB = _CreateFace(40);

        history.AddOrUpdate(originalA, modifiedA);
        history.AddOrUpdate(originalB, modifiedB);

        var result = history.GetModified([originalA, originalB]);

        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result.Any(s => s.IsSame(modifiedA)), Is.True);
        Assert.That(result.Any(s => s.IsSame(modifiedB)), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetModifiedSubshapes_MultiChainedMapping()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var intermediate = _CreateFace(20);
        var final = _CreateFace(30);

        history.AddOrUpdate(intermediate, final);
        history.AddOrUpdate(original, intermediate);

        var result = history.GetModified(original);
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result.Any(s => s.IsSame(final)), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetOriginals_ModifiedIsUnknown()
    {
        var history = new BRepHistory();
        var modified = _CreateFace(10);

        var result = history.GetOriginals(modified).ToList();

        Assert.That(result, Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetOriginals_UniqueOriginal()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var modified = _CreateFace(20);
        history.AddOrUpdate(original, modified);

        var result = history.GetOriginals(modified).ToList();

        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].IsSame(original), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetOriginals_AmbiguousModified()
    {
        var history = new BRepHistory();
        var originalA = _CreateFace(10);
        var originalB = _CreateFace(20);
        var modified = _CreateFace(30);

        history.AddOrUpdate(originalA, modified);
        history.AddOrUpdate(originalB, modified);

        var result = history.GetOriginals(modified).ToList();

        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result.Any(s => s.IsSame(originalA)), Is.True);
        Assert.That(result.Any(s => s.IsSame(originalB)), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetOriginals_ChainedMapping()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var intermediate = _CreateFace(20);
        var final = _CreateFace(30);

        history.AddOrUpdate(original, intermediate);
        history.AddOrUpdate(intermediate, final);

        var result = history.GetOriginals(final).ToList();

        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].IsSame(original), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test] public void GetOriginals_MultiChainedMapping()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var original2 = _CreateFace(11);
        var original3 = _CreateFace(12);
        var intermediate = _CreateFace(20);
        var final = _CreateFace(30);

        history.AddOrUpdate(original, intermediate);
        history.AddOrUpdate(original2, intermediate);
        history.AddOrUpdate(intermediate, final);
        history.AddOrUpdate(original3, final);

        var result = history.GetOriginals(final).ToList();

        Assert.That(result.Count, Is.EqualTo(3));
        Assert.That(result.Any(s => s.IsSame(original)), Is.True);
        Assert.That(result.Any(s => s.IsSame(original2)), Is.True);
        Assert.That(result.Any(s => s.IsSame(original3)), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetModifiedSubshapes_ReverseOrderChainMerge()
    {
        var left = new BRepHistory();
        var right = new BRepHistory();
        var original = _CreateFace(10);
        var intermediate = _CreateFace(20);
        var final = _CreateFace(30);

        left.AddOrUpdate(intermediate, final);
        right.AddOrUpdate(original, intermediate);
        left.Merge(right);

        var result = left.GetModified(original);
        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].IsSame(final), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetModified_ChainedWithSplit()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var intermediate = _CreateFace(20);
        var finalA = _CreateFace(30);
        var finalB = _CreateFace(40);

        history.AddOrUpdate(intermediate, [finalA, finalB]);
        history.AddOrUpdate(original, intermediate);

        var result = history.GetModified(original);
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result.Any(s => s.IsSame(finalA)), Is.True);
        Assert.That(result.Any(s => s.IsSame(finalB)), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetModified_ExistingModificationsKeptWhenSuccessorAdded()
    {
        // Chain continues from one of two modified shapes, the other one must be kept
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var modifiedA = _CreateFace(20);
        var modifiedB = _CreateFace(30);
        var final = _CreateFace(40);

        history.AddOrUpdate(original, modifiedA);
        history.AddOrUpdate(original, modifiedB);
        history.AddOrUpdate(modifiedA, final);

        var result = history.GetModified(original);
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result.Any(s => s.IsSame(modifiedA)), Is.False);
        Assert.That(result.Any(s => s.IsSame(modifiedB)), Is.True);
        Assert.That(result.Any(s => s.IsSame(final)), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetModified_MixedTypesKeepsBoth()
    {
        var history = new BRepHistory();
        var original = _CreateEdge(10);
        var modifiedEdge = _CreateEdge(20);
        var modifiedFace = _CreateFace(30);

        history.AddOrUpdate(original, modifiedEdge);
        history.AddOrUpdate(modifiedEdge, modifiedFace);

        var result = history.GetModified(original);
        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result.Any(s => s.IsSame(modifiedEdge)), Is.True);
        Assert.That(result.Any(s => s.IsSame(modifiedFace)), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetModified_ModifiedIsAddedOnlyOnce()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var modified = _CreateFace(20);

        history.AddOrUpdate(original, modified);
        history.AddOrUpdate(original, modified);
        history.AddOrUpdate(original, [modified]);

        Assert.That(history.GetModified(original).Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetModified_SelfMapping()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);

        history.AddOrUpdate(original, original);

        var result = history.GetModified(original);
        Assert.That(result.Count, Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetModified_CircularMappingTerminates()
    {
        var history = new BRepHistory();
        var a = _CreateFace(10);
        var b = _CreateFace(20);

        history.AddOrUpdate(a, b);
        history.AddOrUpdate(b, a);

        Assert.That(history.GetModified(a), Is.Not.Null);
        Assert.That(history.GetOriginals(a), Is.Not.Null);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetModified_MultipleOriginalsShareIntermediate()
    {
        var history = new BRepHistory();
        var originalA = _CreateFace(10);
        var originalB = _CreateFace(20);
        var intermediate = _CreateFace(30);
        var final = _CreateFace(40);

        history.AddOrUpdate(originalA, intermediate);
        history.AddOrUpdate(originalB, intermediate);
        history.AddOrUpdate(intermediate, final);

        foreach (var original in new[] { originalA, originalB })
        {
            var result = history.GetModified(original);
            Assert.That(result.Count, Is.EqualTo(1));
            Assert.That(result[0].IsSame(final), Is.True);
        }
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetModified_ListOverloadUnknownOriginals()
    {
        var history = new BRepHistory();

        var result = history.GetModified([_CreateFace(10), _CreateFace(20)]);

        Assert.That(result, Is.EqualTo(BRepHistory.EmptyList));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetModified_ListOverloadHasNoDuplicates()
    {
        var history = new BRepHistory();
        var originalA = _CreateFace(10);
        var originalB = _CreateFace(20);
        var modified = _CreateFace(30);
        history.AddOrUpdate(originalA, modified);
        history.AddOrUpdate(originalB, modified);

        var result = history.GetModified([originalA, originalB]);

        Assert.That(result.Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetModifiedOfSameType_FiltersOtherTypes()
    {
        var history = new BRepHistory();
        var original = _CreateEdge(10);
        var modifiedEdge = _CreateEdge(20);
        var modifiedFace = _CreateFace(30);
        history.AddOrUpdate(original, modifiedEdge);
        history.AddOrUpdate(original, modifiedFace);

        var result = history.GetModifiedOfSameType(original);

        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].IsSame(modifiedEdge), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetModifiedOfSameType_OnlyOtherTypes()
    {
        var history = new BRepHistory();
        var original = _CreateEdge(10);
        history.AddOrUpdate(original, _CreateFace(30));

        Assert.That(history.GetModifiedOfSameType(original), Is.EqualTo(BRepHistory.EmptyList));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetModifiedOfSameType_UnknownOriginal()
    {
        var history = new BRepHistory();

        Assert.That(history.GetModifiedOfSameType(_CreateFace(10)), Is.EqualTo(BRepHistory.EmptyList));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetModifiedOfSameType_ChainedResolved()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var intermediate = _CreateFace(20);
        var final = _CreateFace(30);
        history.AddOrUpdate(intermediate, final);
        history.AddOrUpdate(original, intermediate);

        var result = history.GetModifiedOfSameType(original);

        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].IsSame(final), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetModified_ModifiedIsEdgeOrVertexOnly()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var wire = new BRepPrimAPI_MakeBox(5, 5, 5).Shape().Wires().First();

        history.AddOrUpdate(original, [wire]);

        Assert.That(history.GetModified(original), Is.EqualTo(BRepHistory.EmptyList));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AddOrUpdate_NullModifiedList()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);

        history.AddOrUpdate(original, (IEnumerable<TopoDS_Shape>)null);

        Assert.That(history.GetModified(original), Is.EqualTo(BRepHistory.EmptyList));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AddOrUpdate_OriginalListToSingleModified()
    {
        var history = new BRepHistory();
        var originalA = _CreateFace(10);
        var originalB = _CreateFace(20);
        var modified = _CreateFace(30);

        history.AddOrUpdate([originalA, originalB], modified);

        Assert.That(history.GetModified(originalA).Count, Is.EqualTo(1));
        Assert.That(history.GetModified(originalB).Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AddOrUpdate_OriginalListToModifiedList()
    {
        var history = new BRepHistory();
        var originalA = _CreateFace(10);
        var originalB = _CreateFace(20);
        var modifiedA = _CreateFace(30);
        var modifiedB = _CreateFace(40);

        history.AddOrUpdate([originalA, originalB], [modifiedA, modifiedB]);

        Assert.That(history.GetModified(originalA).Count, Is.EqualTo(2));
        Assert.That(history.GetModified(originalB).Count, Is.EqualTo(2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AddOrUpdate_ShapeOriginalDistributesToSubshapes()
    {
        var history = new BRepHistory();
        var box = new BRepPrimAPI_MakeBox(10, 10, 10).Shape();
        var modified = _CreateFace(20);

        history.AddOrUpdate(box, modified);

        Assert.That(history.GetModified(box.Faces()[0]).Any(s => s.IsSame(modified)), Is.True);
        Assert.That(history.GetModified(box.Edges()[0]).Any(s => s.IsSame(modified)), Is.True);
        Assert.That(history.GetModified(box.Vertices()[0]).Any(s => s.IsSame(modified)), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Remove_NullAndUnknown()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var modified = _CreateFace(20);
        history.AddOrUpdate(original, modified);

        history.Remove(null);
        history.Remove(_CreateFace(30));

        Assert.That(history.GetModified(original).Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Remove_RemovesFromAllOriginals()
    {
        var history = new BRepHistory();
        var originalA = _CreateFace(10);
        var originalB = _CreateFace(20);
        var modified = _CreateFace(30);
        history.AddOrUpdate(originalA, modified);
        history.AddOrUpdate(originalB, modified);

        history.Remove(modified);

        Assert.That(history.GetModified(originalA), Is.EqualTo(BRepHistory.EmptyList));
        Assert.That(history.GetModified(originalB), Is.EqualTo(BRepHistory.EmptyList));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Remove_IntermediateBreaksChain()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var intermediate = _CreateFace(20);
        var final = _CreateFace(30);
        history.AddOrUpdate(original, intermediate);
        history.AddOrUpdate(intermediate, final);

        history.Remove(intermediate);

        Assert.That(history.GetModified(original), Is.EqualTo(BRepHistory.EmptyList));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Merge_DoesNotAlterOther()
    {
        var left = new BRepHistory();
        var right = new BRepHistory();
        var original = _CreateFace(10);
        var modified = _CreateFace(20);
        right.AddOrUpdate(original, modified);

        left.Merge(right);
        left.Clear();

        Assert.That(right.GetModified(original).Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Merge_DoesNotDuplicateExisting()
    {
        var left = new BRepHistory();
        var right = new BRepHistory();
        var original = _CreateFace(10);
        var modified = _CreateFace(20);
        left.AddOrUpdate(original, modified);
        right.AddOrUpdate(original, modified);

        left.Merge(right);

        Assert.That(left.GetModified(original).Count, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetOriginalsAll_Empty()
    {
        Assert.That(new BRepHistory().GetOriginals(), Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetOriginalsAll_ExcludesIntermediates()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var intermediate = _CreateFace(20);
        var final = _CreateFace(30);
        history.AddOrUpdate(original, intermediate);
        history.AddOrUpdate(intermediate, final);

        var result = history.GetOriginals().ToList();

        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].IsSame(original), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetOriginalsAll_ExcludesIntermediatesAddedInReverseOrder()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var intermediate = _CreateFace(20);
        var final = _CreateFace(30);
        history.AddOrUpdate(intermediate, final);
        history.AddOrUpdate(original, intermediate);

        var result = history.GetOriginals().ToList();

        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].IsSame(original), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetOriginalsAll_MultipleIndependentOriginals()
    {
        var history = new BRepHistory();
        var originalA = _CreateFace(10);
        var originalB = _CreateFace(20);
        history.AddOrUpdate(originalA, _CreateFace(30));
        history.AddOrUpdate(originalB, _CreateFace(40));

        var result = history.GetOriginals().ToList();

        Assert.That(result.Count, Is.EqualTo(2));
        Assert.That(result.Any(s => s.IsSame(originalA)), Is.True);
        Assert.That(result.Any(s => s.IsSame(originalB)), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetOriginalsAll_AfterClear()
    {
        var history = new BRepHistory();
        history.AddOrUpdate(_CreateFace(10), _CreateFace(20));

        history.Clear();

        Assert.That(history.GetOriginals(), Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetOriginals_ChainAddedInReverseOrder()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var intermediate = _CreateFace(20);
        var final = _CreateFace(30);
        history.AddOrUpdate(intermediate, final);
        history.AddOrUpdate(original, intermediate);

        var result = history.GetOriginals(final).ToList();

        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].IsSame(original), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetOriginals_OriginalHasNoOriginals()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        history.AddOrUpdate(original, _CreateFace(20));

        Assert.That(history.GetOriginals(original), Is.Empty);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetOriginals_IntermediateReturnsOriginal()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        var intermediate = _CreateFace(20);
        history.AddOrUpdate(original, intermediate);
        history.AddOrUpdate(intermediate, _CreateFace(30));

        var result = history.GetOriginals(intermediate).ToList();

        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].IsSame(original), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetOriginals_ModifiedFromDifferentType()
    {
        var history = new BRepHistory();
        var originalEdge = _CreateEdge(10);
        var modifiedFace = _CreateFace(20);
        history.AddOrUpdate(originalEdge, modifiedFace);

        var result = history.GetOriginals(modifiedFace).ToList();

        Assert.That(result.Count, Is.EqualTo(1));
        Assert.That(result[0].IsSame(originalEdge), Is.True);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetOriginals_SelfMapping()
    {
        var history = new BRepHistory();
        var original = _CreateFace(10);
        history.AddOrUpdate(original, original);

        Assert.That(history.GetOriginals(original), Is.Empty);
        Assert.That(history.GetOriginals().Count(), Is.EqualTo(0));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void BendScenario_ChainedWithSharedModified()
    {
        // Mirrors the history built by Pipe for two connected segments with a following bend:
        // source -> copy -> (arc | cut edge), cut edge -> second arc
        var history = new BRepHistory();
        var source1 = _CreateEdge(10);
        var source2 = _CreateEdge(11);
        var source3 = _CreateEdge(12);
        var copy1 = _CreateEdge(20);
        var copy2 = _CreateEdge(21);
        var copy3 = _CreateEdge(22);
        var arc1 = _CreateEdge(30);
        var arc2 = _CreateEdge(31);
        var cut2 = _CreateEdge(40);

        history.AddOrUpdate(source1, copy1);
        history.AddOrUpdate(source2, copy2);
        history.AddOrUpdate(source3, copy3);
        history.AddOrUpdate([copy1, copy2], arc1);
        history.AddOrUpdate(copy2, cut2);
        history.AddOrUpdate([cut2, copy3], arc2);

        var originals1 = history.GetOriginals(arc1);
        Assert.That(originals1.Count, Is.EqualTo(2));
        Assert.That(originals1.Any(s => s.IsSame(source1)), Is.True);
        Assert.That(originals1.Any(s => s.IsSame(source2)), Is.True);

        var originals2 = history.GetOriginals(arc2);
        Assert.That(originals2.Count, Is.EqualTo(2));
        Assert.That(originals2.Any(s => s.IsSame(source2)), Is.True);
        Assert.That(originals2.Any(s => s.IsSame(source3)), Is.True);

        var modified2 = history.GetModified(source2);
        Assert.That(modified2.Any(s => s.IsSame(arc1)), Is.True);
        Assert.That(modified2.Any(s => s.IsSame(arc2)), Is.True);
        Assert.That(modified2.Any(s => s.IsSame(copy2)), Is.False);
        Assert.That(modified2.Any(s => s.IsSame(cut2)), Is.False);
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RestrictOriginals_RemovesChainsWithForeignStart()
    {
        var source = TestBRepGenerator.MakeClosedRectWire(0, 0, 10, 10);
        var edges = source.Edges();
        var others = TestBRepGenerator.MakeClosedRectWire(20, 20, 30, 30).Edges();
        var results = TestBRepGenerator.MakeClosedRectWire(40, 40, 50, 50).Edges();

        var history = new BRepHistory();
        // Starts at the source
        history.AddOrUpdate(edges[0], others[0]);
        history.AddOrUpdate(others[0], results[0]);
        // Starts anywhere else, in two steps
        history.AddOrUpdate(others[1], others[2]);
        history.AddOrUpdate(others[2], results[1]);

        history.RestrictOriginals(source);

        Assert.That(history.GetOriginals(results[0]), Is.EquivalentTo(new[] {edges[0]}));
        Assert.That(history.GetOriginals(results[1]), Is.Empty);
        Assert.That(history.GetOriginals(), Is.EquivalentTo(new[] {edges[0]}));
    }

    //--------------------------------------------------------------------------------------------------
    //  Utility Methods
    //--------------------------------------------------------------------------------------------------

    static TopoDS_Shape _CreateFace(double size)
    {
        return new BRepPrimAPI_MakeBox(size, size, size).Shape().Faces().First();
    }

    static TopoDS_Shape _CreateEdge(double size)
    {
        return new BRepPrimAPI_MakeBox(size, size, size).Shape().Edges().First();
    }
}