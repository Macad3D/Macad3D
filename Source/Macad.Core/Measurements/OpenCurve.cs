using Macad.Occt;

namespace Macad.Core.Measurements;

/// <summary>
/// The open edge an edge length is measured along, as last resolved, see
/// <see cref="EdgeLengthMeasurement.GetOpenCurve"/>.
/// </summary>
/// <param name="Start">The start of the curve.</param>
/// <param name="End">The end of the curve.</param>
/// <param name="Middle">The point halfway along the length of the curve.</param>
/// <param name="MiddleTangent">The direction of the curve at its middle, towards the end.</param>
/// <param name="Circle">For a circular arc, the position of its circle: its centre and the normal of its
/// plane. The arc turns counterclockwise around the normal, from the start to the end.</param>
/// <param name="Radius">The radius of a circular arc, or 0 for any other curve.</param>
public readonly record struct OpenCurve(Pnt Start, Pnt End, Pnt Middle, Dir MiddleTangent, Ax2 Circle, double Radius);
