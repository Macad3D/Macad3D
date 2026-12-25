using System.Collections.Generic;

namespace Macad.Occt.Generator;

public static partial class Configuration
{
    public static List<string> Unseal = new()
    {
        "AIS_ViewCube",
        "AIS_Point",
        "BRepFeat_MakePrism",
        "BRepFeat_MakeDPrism"
    };
}