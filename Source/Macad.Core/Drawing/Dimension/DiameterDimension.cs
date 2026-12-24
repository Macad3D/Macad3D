using System.Collections.Generic;
using Macad.Common.Serialization;
using Macad.Occt;

namespace Macad.Core.Drawing;

/// <summary>
/// The diameter of a circle: a dimension line through the centre between two opposite points of the
/// curve, with ISO arrows on both (outside a small circle), and "Ø" with the value on the line. The circle may be seen as an
/// ellipse, see <see cref="RadialDimension"/>; opposite points of the circle stay opposite to the centre
/// of the ellipse.
/// </summary>
public sealed class DiameterDimension : RadialDimension
{
    #region Properties

    /// <summary>
    /// A point of the curve. The text may sit on either side; the DXF export makes the point next to it
    /// the one the leader starts at.
    /// </summary>
    [SerializeMember]
    public Pnt2d FirstPoint
    {
        get { return _FirstPoint; }
        set
        {
            if (_FirstPoint != value)
            {
                SaveUndo();
                _FirstPoint = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The point of the curve opposite to <see cref="FirstPoint"/>.
    /// </summary>
    [SerializeMember]
    public Pnt2d SecondPoint
    {
        get { return _SecondPoint; }
        set
        {
            if (_SecondPoint != value)
            {
                SaveUndo();
                _SecondPoint = value;
                Invalidate();
                RaisePropertyChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The centre of the circle, halfway between the two points.
    /// </summary>
    public Pnt2d CenterPoint
    {
        get { return _FirstPoint.Lerped(_SecondPoint, 0.5); }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    Pnt2d _FirstPoint;
    Pnt2d _SecondPoint;

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Definition

    protected override string ValuePrefix
    {
        get { return "Ø"; }
    }

    //--------------------------------------------------------------------------------------------------

    protected override (Pnt2d Start, Pnt2d End) GetDefiningSegment()
    {
        return (_SecondPoint, _FirstPoint);
    }

    //--------------------------------------------------------------------------------------------------

    protected override bool AreArrowsOutside(double length)
    {
        return DimensionPlacement.AreArrowsOutside(length);
    }

    //--------------------------------------------------------------------------------------------------

    protected override IEnumerable<Ax2d> GetArrows(Dir2d direction, bool areOutside)
    {
        // Onto the curve on both sides, outwards, or inwards if the circle is too small for them
        var firstDirection = areOutside ? direction.Reversed() : direction;
        return [new Ax2d(_FirstPoint, firstDirection), new Ax2d(_SecondPoint, firstDirection.Reversed())];
    }

    //--------------------------------------------------------------------------------------------------

    protected override IEnumerable<Pnt2d> GetDefiningPoints()
    {
        return [_FirstPoint, _SecondPoint];
    }

    //--------------------------------------------------------------------------------------------------

    #endregion
}
