using Macad.Occt;

namespace Macad.Core.Measurements;

/// <summary>
/// What an angle measures, as last resolved: the arc around the vertex from the start arm to the end
/// arm, see <see cref="Measurement.GetAngleArms"/>.
/// </summary>
/// <param name="Vertex">The vertex of the angle.</param>
/// <param name="StartArm">The direction the arc starts at.</param>
/// <param name="EndArm">The direction the arc ends at.</param>
/// <param name="Normal">The normal of the arc's plane; the arc turns counterclockwise around it.</param>
/// <param name="Sweep">The measured angle in radians, from the start to the end arm, more than PI for a
/// reflex angle.</param>
/// <param name="Radius">The radius of the arc.</param>
/// <param name="StartReach">How far the measured point or edge reaches from the vertex along the start arm;
/// 0 if it does not reach along it, <see cref="double.MaxValue"/> for a face.</param>
/// <param name="EndReach">Likewise along the end arm.</param>
public readonly record struct AngleArms(Pnt Vertex, Dir StartArm, Dir EndArm, Dir Normal, double Sweep, double Radius,
                                        double StartReach, double EndReach);
