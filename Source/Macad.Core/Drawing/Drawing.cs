using Macad.Common.Serialization;
using Macad.Core.Topology;
using Macad.Occt;

namespace Macad.Core.Drawing;

public sealed class Drawing : EntityContainer<DrawingElement>
{
    [SerializeMember(SortKey = -900)]
    public override string Name
    {
        get { return _Name; }
        set
        {
            if (_Name != value)
            {
                SaveUndo();
                _Name = value;
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    string _Name;

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// How the automatic texts of the dimensions in this drawing are formatted, or null for
    /// <see cref="Core.Drawing.DimensionTextFormat.Default"/>. A dimension with its own format keeps it.
    /// </summary>
    [SerializeMember]
    public DimensionTextFormat DimensionTextFormat
    {
        get { return _DimensionTextFormat; }
        set
        {
            if (_DimensionTextFormat != value)
            {
                SaveUndo();
                _DimensionTextFormat = value;
                _NotifyElements();
                RaisePropertyChanged();
            }
        }
    }

    DimensionTextFormat _DimensionTextFormat;

    //--------------------------------------------------------------------------------------------------

    public Drawing()
    {
        _Name = CoreContext.Current?.Document?.AddNextNameSuffix(nameof(Drawing)) ?? "Drawing";
    }

    //--------------------------------------------------------------------------------------------------

    public override void Add(DrawingElement entity, bool update = true)
    {
        base.Add(entity, update);
        entity.Drawing = this;
    }

    //--------------------------------------------------------------------------------------------------

    public override void Remove(DrawingElement entity, bool update = true)
    {
        base.Remove(entity, update);
        if (entity.Drawing == this)
        {
            entity.Drawing = null;
        }
    }

    //--------------------------------------------------------------------------------------------------

    public override void OnDeserialized(SerializationContext context)
    {
        base.OnDeserialized(context);
        foreach (var element in this)
        {
            element.Drawing = this;
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _NotifyElements()
    {
        foreach (var element in this)
        {
            element.OnDrawingSettingsChanged();
        }
    }

    //--------------------------------------------------------------------------------------------------

    public Bnd_Box2d GetBoundingBox()
    {
        Bnd_Box2d aabb = new();
        foreach (var element in this)
        {
            aabb.Add(element.Extents.Transformed(new Trsf2d(element.Position, element.Rotation)));
        }

        // Add border
        aabb.SetGap(10.0); // 1cm on each side

        return aabb;
    }

    //--------------------------------------------------------------------------------------------------

    public void Render(IDrawingRenderer renderer)
    {
        foreach (var element in this)
        {
            element.Render(renderer);
        }
    }
}