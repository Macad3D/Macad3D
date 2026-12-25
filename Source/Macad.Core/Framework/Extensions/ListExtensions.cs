using Macad.Occt;
using System;
using System.Collections.Generic;
using System.Linq;
using Macad.Common;

namespace Macad.Core;

public static class ListExtensions
{
    public static bool ContainsSame<T>(this IEnumerable<T> list, TopoDS_Shape shape) where T : TopoDS_Shape
    {
        return list.Contains(shape);
    }

    //--------------------------------------------------------------------------------------------------

    public static bool ContainsPartner<T>(this IEnumerable<T> list, TopoDS_Shape shape) where T : TopoDS_Shape
    {
        return list.Contains(shape, new TopoDSShapePartnerComparer());
    }

    //--------------------------------------------------------------------------------------------------

    public static int IndexOfSame<T>(this IList<T> list, TopoDS_Shape item) where T : TopoDS_Shape
    {
        int size = list.Count;
        if (item == null)
        {
            for (int i = 0; i < size; i++)
                if (list[i] == null)
                    return i;
            return -1;
        }
        else
        {
            for (int i = 0; i < size; i++)
            {
                if (item.IsSame(list[i]))
                    return i;
            }
            return -1;
        }
    }

    //--------------------------------------------------------------------------------------------------

    public static T FirstSameOrDefault<T>(this IEnumerable<T> enumerable, TopoDS_Shape shape) where T : TopoDS_Shape
    {
        return enumerable.FirstOrDefault(x => x.IsSame(shape));
    }

    //--------------------------------------------------------------------------------------------------

    public static T FirstPartnerOrDefault<T>(this IEnumerable<T> enumerable, TopoDS_Shape shape) where T : TopoDS_Shape
    {
        return enumerable.FirstOrDefault(x => x.IsPartner(shape));
    }

    //--------------------------------------------------------------------------------------------------

    public static TValue FirstSameOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dict, TopoDS_Shape shape) where TKey : TopoDS_Shape
    {
        return dict.FirstOrDefault(kvp => kvp.Key.IsSame(shape)).Value;
    }

    //--------------------------------------------------------------------------------------------------

    public static TValue FirstPartnerOrDefault<TKey, TValue>(this IDictionary<TKey, TValue> dict, TopoDS_Shape shape) where TKey : TopoDS_Shape
    {
        return dict.FirstOrDefault(kvp => kvp.Key.IsPartner(shape)).Value;
    }

    //--------------------------------------------------------------------------------------------------

}