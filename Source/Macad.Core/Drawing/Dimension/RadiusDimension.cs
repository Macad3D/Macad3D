using System.Collections.Generic;
using Macad.Common.Serialization;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// The radius of a circle or an arc: a dimension line from the centre to the curve with an ISO arrow on
/// the curve, and "R" with the value on the line. The circle may be seen as an ellipse, see
/// <see cref="RadialDimension"/>.
/// </summary>
public sealed class RadiusDimension : RadialDimension
{
    #region Properties

    [SerializeMember]
    public Pnt2d CenterPoint
    {
        get { return _CenterPoint; }
        set
        {
            if (_CenterPoint != value)
            {
                SaveUndo();
                _CenterPoint = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The point of the curve the arrow points to.
    /// </summary>
    [SerializeMember]
    public Pnt2d CurvePoint
    {
        get { return _CurvePoint; }
        set
        {
            if (_CurvePoint != value)
            {
                SaveUndo();
                _CurvePoint = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    Pnt2d _CenterPoint;
    Pnt2d _CurvePoint;

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Definition

    protected override string ValuePrefix
    {
        get { return "R"; }
    }

    //--------------------------------------------------------------------------------------------------

    protected override (Pnt2d Start, Pnt2d End) GetDefiningSegment()
    {
        return (_CenterPoint, _CurvePoint);
    }

    //--------------------------------------------------------------------------------------------------

    protected override IEnumerable<Ax2d> GetArrows(Dir2d direction, bool areOutside)
    {
        // From the centre onto the curve
        return [new Ax2d(_CurvePoint, direction)];
    }

    //--------------------------------------------------------------------------------------------------

    protected override IEnumerable<Pnt2d> GetDefiningPoints()
    {
        return [_CenterPoint, _CurvePoint];
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}
