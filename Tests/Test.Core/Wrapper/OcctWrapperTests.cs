using System.Linq;
using System.IO;
using Macad.Test.Utils;
using Macad.Core;
using Macad.Core.Shapes;
using Macad.Occt;
using NUnit.Framework;

namespace Macad.Test.Core.Wrapper;

[TestFixture]
public class OcctWrapperTests
{
    [Test]
    public void TopoDSEquality()
    {
        var shape = new Box
        {
            DimensionX = 10,
            DimensionY = 5,
            DimensionZ = 2
        };

        Assert.That(shape.Make(Shape.MakeFlags.None), Is.True);

        var ocShape = shape.GetBRep();

        var edges1 = ocShape.Edges();
        var edges2 = ocShape.Edges();
        Assert.That(edges2[0], Is.Not.EqualTo(edges1[1]));
        Assert.That(edges2[0], Is.EqualTo(edges1[0]));

        var faces1 = ocShape.Faces();
        var faces2 = ocShape.Faces();
        Assert.That(faces2[0], Is.Not.EqualTo(faces1[1]));
        Assert.That(faces2[0], Is.EqualTo(faces1[0]));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TopoDSEquality_LocationDifferent()
    {
        var ocShape = TestGeomGenerator.CreateBox().GetBRep();
        var edges1 = ocShape.Edges();
        var edges2 = ocShape.Edges();
        Assert.That(edges2[0], Is.Not.EqualTo(edges1[1]));
        Assert.That(edges2[0], Is.EqualTo(edges1[0]));

        var trsf = new Trsf(new Vec(1, 0, 0));
        var ocShape2 = ocShape.Moved(new TopLoc_Location(trsf));
        edges2 = ocShape2.Edges();
        Assert.That(ocShape2.Location(), Is.Not.EqualTo(ocShape.Location()));
        Assert.That(edges2[0].Location(), Is.Not.EqualTo(edges1[0].Location()));
        Assert.That(edges2[0], Is.Not.EqualTo(edges1[0]));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TopoDSEquality_OrientationDifferent()
    {
        var ocShape = TestGeomGenerator.CreateBox().GetBRep();
        var edge1 = ocShape.Edges()[0];
        var edge2 = ocShape.Edges()[0];
        Assert.That(edge2, Is.EqualTo(edge1));
        Assert.That(edge2.Reversed(), Is.EqualTo(edge1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void ReferenceValues()
    {
        Bnd_Box2d box = new Bnd_Box2d();
        box.Add(new Pnt2d(1, 2));
        box.Add(new Pnt2d(-1, -2));
        double xmin = 0, ymin = 0, xmax = 0, ymax = 0;
        box.Get(ref xmin, ref ymin, ref xmax, ref ymax);
        Assert.That(xmin, Is.EqualTo(-1));
        Assert.That(xmax, Is.EqualTo(1));
        Assert.That(ymin, Is.EqualTo(-2));
        Assert.That(ymax, Is.EqualTo(2));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DowncastedReturnType()
    {
        var shape = TestGeomGenerator.CreateBox().GetBRep();
        var adaptor = shape.Edges().First().Adaptor();
        var curve = adaptor.Curve().Curve();
        Assert.That(curve, Is.Not.Null);
        Assert.That(curve, Is.InstanceOf<Geom_Curve>());
        Assert.That(curve, Is.InstanceOf<Geom_Line>());
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IndexEnumerator()
    {
        TColStd_Array1OfInteger arrayOfInt = new TColStd_Array1OfInteger(1,3);
        arrayOfInt.SetValue(1, 11);
        arrayOfInt.SetValue(2, 12);
        arrayOfInt.SetValue(3, 13);

        var list = arrayOfInt.ToList();
        Assert.That(list.Count, Is.EqualTo(3));
        Assert.That(list[0], Is.EqualTo(11));
        Assert.That(list[1], Is.EqualTo(12));
        Assert.That(list[2], Is.EqualTo(13));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void IteratorEnumerator()
    {
        TColStd_ListOfInteger listOfInt = new TColStd_ListOfInteger();
        listOfInt.Append(11);
        listOfInt.Append(12);
        listOfInt.Append(13);

        var list = listOfInt.ToList();
        Assert.That(list.Count, Is.EqualTo(3));
        Assert.That(list[0], Is.EqualTo(11));
        Assert.That(list[1], Is.EqualTo(12));
        Assert.That(list[2], Is.EqualTo(13));
    }
        
    //--------------------------------------------------------------------------------------------------

    [Test]
    public void DumpJsonToString()
    {
        var shape = TestGeomGenerator.CreateBox().GetBRep();
        using StringWriter sw = new();
        shape.DumpJson(sw);
        var s = sw.ToString();
        Assert.That(s.Length > 0);
        Assert.That(s.Contains("className\": \"TopoDS_Shape"));
    }
}