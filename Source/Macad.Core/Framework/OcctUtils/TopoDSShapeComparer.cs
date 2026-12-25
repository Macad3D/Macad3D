using System.Collections.Generic;
using Macad.Occt;
using Macad.Occt.Helper;

namespace Macad.Core;

public class TopoDSShapeEqualComparer : IEqualityComparer<TopoDS_Shape>
{
    public bool Equals(TopoDS_Shape shape1, TopoDS_Shape shape2)
    {
        if (shape1 == null)
            return shape2 == null;
        if (shape2 == null)
            return false;

        return shape1.IsEqual(shape2);
    }

    //--------------------------------------------------------------------------------------------------

    public int GetHashCode(TopoDS_Shape shape)
    {
        return TopoDSHelper.GetEqualHashCode(shape);
    }
}

//--------------------------------------------------------------------------------------------------

public class TopoDSShapeSameComparer : IEqualityComparer<TopoDS_Shape>
{
    public bool Equals(TopoDS_Shape shape1, TopoDS_Shape shape2)
    {
        if (shape1 == null)
            return shape2 == null;
        if (shape2 == null)
            return false;

        return shape1.IsSame(shape2);
    }

    //--------------------------------------------------------------------------------------------------

    public int GetHashCode(TopoDS_Shape shape)
    {
        return TopoDSHelper.GetSameHashCode(shape);
    }
}

//--------------------------------------------------------------------------------------------------

public class TopoDSShapePartnerComparer : IEqualityComparer<TopoDS_Shape>
{
    public bool Equals(TopoDS_Shape shape1, TopoDS_Shape shape2)
    {
        if (shape1 == null)
            return shape2 == null;
        if (shape2 == null)
            return false;

        return shape1.IsPartner(shape2);
    }

    //--------------------------------------------------------------------------------------------------

    public int GetHashCode(TopoDS_Shape shape)
    {
        return TopoDSHelper.GetPartnerHashCode(shape);
    }
}

//--------------------------------------------------------------------------------------------------
