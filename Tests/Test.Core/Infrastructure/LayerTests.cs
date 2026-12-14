using System;
using System.Linq;
using Macad.Test.Utils;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Core;
using Macad.Core.Topology;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Infrastructure;

[TestFixture]
public class LayerTests
{
    [SetUp]
    public void SetUp()
    {
        Context.InitWithDefault();
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GetDefaultLayer()
    {
        var lc = Context.Current.Layers;
        Assert.That(lc, Is.Not.Null);

        // Guid is empty
        var layer = lc.Find(Guid.Empty);
        Assert.That(layer, Is.Not.Null);
        Assert.That(layer, Is.EqualTo(lc.Default));

        // Guid is null
        layer = lc.Find(null);
        Assert.That(layer, Is.Not.Null);
        Assert.That(layer, Is.EqualTo(lc.Default));

        // Guid is unknown
        layer = lc.Find(new Guid());
        Assert.That(layer, Is.Not.Null);
        Assert.That(layer, Is.EqualTo(lc.Default));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void AddAndRemove()
    {
        var lc = Context.Current.Layers;
        Assert.That(lc, Is.Not.Null);

        var second = new Layer() {Name = "Second"};
        lc.Add(second);
        var third = new Layer() { Name = "Third" };
        lc.Add(third);

        Assert.That(lc.Find(second.Guid), Is.EqualTo(second));
        Assert.That(lc.Find(third.Guid), Is.EqualTo(third));

        lc.Remove(second);
        Assert.That(lc.Find(second.Guid), Is.EqualTo(lc.Default));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void CreateInActiveLayer()
    {
        var layer = new Layer();
        Context.Current.Layers.Add(layer);
        Context.Current.Layers.ActiveLayer = layer;
        var body = TestGeomGenerator.CreateBox().Body;
        Assert.That(body.Layer, Is.EqualTo(layer));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void MoveToLayer()
    {
        var layer = new Layer();
        Context.Current.Layers.Add(layer);
        var body = TestGeomGenerator.CreateBox().Body;
        Assert.That(body.Layer, Is.Not.EqualTo(layer));
        body.Layer = layer;
        Assert.That(body.Layer, Is.EqualTo(layer));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void RemoveDefaultLayer()
    {
        var lc = Context.Current.Layers;
        Assert.That(lc, Is.Not.Null);

        Assert.Catch<ArgumentException>(() => lc.Remove(lc.Default));

        var layer = lc.Find(null);
        Assert.That(layer, Is.Not.Null);
        Assert.That(layer, Is.EqualTo(lc.Default));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void Serialization()
    {
        var lc = Context.Current.Layers;
        Assert.That(lc, Is.Not.Null);

        lc.Default.Name = "MyDefault";
        var second = new Layer()
        {
            Name = "Second",
            IsVisible = false,
            IsLocked = true,
            Color = new(1.0f, 0.0f, 0.0f),
            Transparency = 0.4f,
            LineThickness = LineThickness.Thin,
            LineStyle = LineStyle.DotDash,
            PresentationMode = PresentationMode.Wireframe,
        };
        lc.Add(second);

        var s = Serializer.Serialize(lc, new SerializationContext());
        //Console.WriteLine(s);

        var newLc = Serializer.Deserialize<LayerCollection>(s, new SerializationContext());
        Assert.That(newLc.Default.Name, Is.EqualTo("MyDefault"));
        Assert.That(newLc.Find(second.Guid).Name, Is.EqualTo("Second"));

        var newSecond = newLc.Find(second.Guid);
        Assert.That(newSecond.IsVisible, Is.EqualTo(second.IsVisible));
        Assert.That(newSecond.IsLocked, Is.EqualTo(second.IsLocked));
        Assert.That(newSecond.Color, Is.EqualTo(second.Color));
        Assert.That(newSecond.Transparency, Is.EqualTo(second.Transparency));
        Assert.That(newSecond.LineThickness, Is.EqualTo(second.LineThickness));
        Assert.That(newSecond.LineStyle, Is.EqualTo(second.LineStyle));
        Assert.That(newSecond.PresentationMode, Is.EqualTo(second.PresentationMode));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LayerPropertyUndo()
    {
        var lc = Context.Current.Layers;
        Assert.That(lc, Is.Not.Null);

        var oldName = lc.Default.Name;
        var oldColor = lc.Default.Color;
        lc.Default.Name = "MyDefault";
        lc.Default.Color = new Color(1, 0, 0);

        Context.Current.UndoHandler.Commit();

        Assert.That(Context.Current.UndoHandler.CanUndo);
        Context.Current.UndoHandler.DoUndo(1);

        Assert.That(lc.Default.Name, Is.EqualTo(oldName));
        Assert.That(lc.Default.Color, Is.EqualTo(oldColor));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LayerTopologyUndo()
    {
        var lc = Context.Current.Layers;
        Assert.That(lc, Is.Not.Null);

        lc.Default.Name = "MyDefault";
        var second = new Layer()
        {
            Name = "Second"
        };
        var secGuid = second.Guid;
        lc.Add(second);
        Context.Current.UndoHandler.Commit();

        Assert.That(Context.Current.UndoHandler.CanUndo);

        Context.Current.UndoHandler.DoUndo(1);
        Assert.That(lc.Count, Is.EqualTo(1));

        Context.Current.UndoHandler.DoRedo(1);
        Assert.That(lc.Count, Is.EqualTo(2));
        Assert.That(lc.Find(secGuid), Is.Not.Null);
        Assert.That(lc.Find(secGuid).Name, Is.EqualTo("Second"));

        // Remove
        lc.Remove(lc.Find(secGuid));
        Context.Current.UndoHandler.Commit();

        Assert.That(lc.Count, Is.EqualTo(1));
        Assert.That(Context.Current.UndoHandler.CanUndo);

        Context.Current.UndoHandler.DoUndo(1);
        Assert.That(lc.Count, Is.EqualTo(2));
        Assert.That(lc.Find(secGuid), Is.Not.Null);
        Assert.That(lc.Find(secGuid).Name, Is.EqualTo("Second"));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NewLayerGetsDefaultColorOfContext()
    {
        // The test context sets the default color to #C0C0C0, to keep reference images valid
        var layer = new Layer();
        Assert.That(layer.Color, Is.EqualTo(new Color("#C0C0C0")));

        Context.Current.Parameters.Get<ColorParameterSet>().DefaultColor = new Color("#336699");
        layer = new Layer();
        Assert.That(layer.Color, Is.EqualTo(new Color("#336699")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DefaultColorParameterIsPaletteGray()
    {
        // Gray 300 of the palette
        var parameter = (Parameter<Color>)new ColorParameterSet()["DefaultColor"];
        Assert.That(parameter.DefaultValue, Is.EqualTo(new Color("#BEBEBE")));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void LayerColorIsAlwaysStored()
    {
        // Changing the default color must not change the look of existing documents
        var layer = new Layer();
        Assert.That(layer.Color, Is.EqualTo(Context.Current.Parameters.Get<ColorParameterSet>().DefaultColor));

        var s = Serializer.Serialize(layer, new SerializationContext());

        Assert.That(s, Does.Contain("Color:"));
    }

    //--------------------------------------------------------------------------------------------------

}