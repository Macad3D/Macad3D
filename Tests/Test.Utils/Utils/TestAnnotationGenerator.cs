using System.Linq;
using Macad.Core;
using Macad.Core.Annotations;
using Macad.Core.Drawing;
using Macad.Core.Geom;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;
using Macad.Occt.Helper;

namespace Macad.Test.Utils;

/// <summary>
/// A small model with every kind of annotation, drawn with its annotation set in an oblique view.
/// </summary>
public static class TestAnnotationGenerator
{
    static readonly Ax3 _Projection = new(Pnt.Origin, new Vec(1, -1.2, 1).ToDir(), new Vec(1.2, 1, 0).ToDir());

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the drawing: annotations on the model, and beside it all symbols with and without a border and
    /// all border shapes with a short and a long label. Needs a context with a document.
    /// </summary>
    public static Drawing Create()
    {
        var model = CoreContext.Current.Document;

        // A plate 100 x 60 x 10 with a wall 10 x 60 x 45 on its left end
        var plate = Box.Create(100, 60, 10);
        var plateBody = TestGeomGenerator.CreateBody(plate, new Pnt(10, 10, 0));
        model.Add(plateBody);
        var wall = Box.Create(10, 60, 45);
        var wallBody = TestGeomGenerator.CreateBody(wall, new Pnt(10, 10, 10));
        model.Add(wallBody);

        var set = AnnotationSet.Create();
        set.Name = "Build steps";

        MeasurePoint __Vertex(Body body, Box box, double x, double y, double z)
        {
            var vertex = box.GetBRep().Vertices().Single(v => v.Pnt().IsEqual(new Pnt(x, y, z), 1e-6));
            return MeasurePoint.CreateAtVertex(body, box.GetSubshapeReference(vertex));
        }

        MeasurePoint __Free(double x, double y, double z)
        {
            return MeasurePoint.CreateFree(new Pnt(x, y, z));
        }

        // Adds an annotation at a place on the paper, from its point
        void __Add(PointAnnotation annotation, double right = 0, double up = 0)
        {
            annotation.Offset = _OnPaper(right, up);
            set.Add(annotation);
        }

        // On the model
        set.Add(new PointDistanceMeasurement(__Vertex(plateBody, plate, 0, 0, 0), __Vertex(plateBody, plate, 100, 0, 0))
        {
            OffsetDirection = Dir.DZ.Reversed(),
            OffsetDistance = 12
        });
        __Add(new NumberAnnotation(__Free(50, 25, 10), "1"));
        __Add(new NumberAnnotation(__Vertex(wallBody, wall, 0, 0, 45), "2"), -14, 12);
        __Add(new NumberAnnotation(__Vertex(plateBody, plate, 100, 0, 10), "12a") { BorderShapeName = BorderShape.Hexagon.Name }, 14, -12);
        __Add(new NumberAnnotation(__Vertex(plateBody, plate, 100, 60, 0), "104") { BorderShapeName = BorderShape.Square.Name }, 6, -16);
        __Add(new NumberAnnotation(__Free(110, 40, 5), "3") { BorderShapeName = BorderShape.Diamond.Name }, 8, -18);
        __Add(new NumberAnnotation(__Free(70, 10, 5), "4") { BorderShapeName = BorderShape.Triangle.Name }, 4, -24);
        __Add(new SymbolAnnotation(__Free(10, 40, 30), AnnotationSymbol.Sand) { BorderShapeName = BorderShape.Square.Name }, -20, 4);
        __Add(new SymbolAnnotation(__Free(20, 40, 35), AnnotationSymbol.Glue), 16, 3);
        __Add(new SymbolAnnotation(__Free(15, 40, 55), AnnotationSymbol.Optional) { BorderShapeName = "" }, -8, 18);
        __Add(new SymbolAnnotation(__Free(90, 50, 10), AnnotationSymbol.Attention), 3, 22);
        __Add(new NoteAnnotation(__Vertex(plateBody, plate, 100, 60, 10), "Sand the edges before\ngluing, 240 grit\nBoth sides (ü)"), -14, 34);
        __Add(new NoteAnnotation(__Vertex(wallBody, wall, 10, 60, 45), "Paint after assembly") { HasBox = false }, 32, 8);
        set.Add(new PointReference(__Free(80, 30, 10)));
        set.Add(new PointReference(MeasurePoint.CreateOnFace(plateBody, _FindFace(plate, Dir.DX), new Pnt(110, 30, 5))));

        // All symbols beside the model, on their points: with their own border and without one. The last one is unknown.
        const double top = 66, step = 12;
        var names = AnnotationSymbol.All.Select(symbol => symbol.Name).Append("FromTheFuture").ToArray();
        for (int i = 0; i < names.Length; i++)
        {
            double x = 150 + i / 7 * 26, y = top - i % 7 * step;
            var symbol = AnnotationSymbol.Find(names[i]) ?? AnnotationSymbol.Glue;
            set.Add(new SymbolAnnotation(MeasurePoint.CreateFree(_OnPaper(x, y).ToPnt()), symbol) { SymbolName = names[i] });
            set.Add(new SymbolAnnotation(MeasurePoint.CreateFree(_OnPaper(x + step, y).ToPnt()), symbol) { SymbolName = names[i], BorderShapeName = "" });
        }

        // All border shapes
        for (int i = 0; i < BorderShape.All.Count; i++)
        {
            double y = top - 1.4 * i * step;
            set.Add(new NumberAnnotation(MeasurePoint.CreateFree(_OnPaper(206, y).ToPnt()), "12") { BorderShapeName = BorderShape.All[i].Name });
            set.Add(new NumberAnnotation(MeasurePoint.CreateFree(_OnPaper(224, y).ToPnt()), "1234") { BorderShapeName = BorderShape.All[i].Name });
            set.Add(new SymbolAnnotation(MeasurePoint.CreateFree(_OnPaper(242, y).ToPnt()), AnnotationSymbol.Cut) { BorderShapeName = BorderShape.All[i].Name });
        }
        model.Add(set);

        var drawing = new Drawing();
        drawing.Add(HlrDrawing.Create(_Projection, HlrEdgeTypes.VisibleSharp | HlrEdgeTypes.VisibleOutline,
                                      new BodyBrepSource(plateBody), new BodyBrepSource(wallBody)));
        drawing.Add(AnnotationSetDrawing.Create(set, _Projection));
        return drawing;
    }

    //--------------------------------------------------------------------------------------------------

    // The vector in space that is seen like this on the paper
    static Vec _OnPaper(double right, double up)
    {
        return _Projection.XDirection.ToVec().Multiplied(right).Added(_Projection.YDirection.ToVec().Multiplied(up));
    }

    //--------------------------------------------------------------------------------------------------

    static SubshapeReference _FindFace(Box box, Dir normal)
    {
        var face = box.GetBRep().Faces().Single(f => FaceAlgo.GetFaceNormal(f, f.CenterOfMass(), out var n) && n.IsEqual(normal, 1e-6));
        return box.GetSubshapeReference(face);
    }
}
