# Projected measurements become ordinary drawing dimensions, mapped from what they measure

When measurements are included in a drawing, each one becomes an ordinary 2D dimension of the drawing's own family: `LengthDimension`, `AngleDimension`, `RadiusDimension`, `DiameterDimension`, an arc length dimension, or a leader. These elements know nothing about measurements or 3D: they hold 2D points, a position and a text, so any drawing producer can add them. A mapper on the drawing side creates one dimension per measurement from what the measurement measures (its span and offset, the vertex and arms of an angle, the circle of a radius), projected point by point, with the true 3D value as text.

ADR 0004 expected the plain-data `DimensionGeometry` (`AnnotationGeometry` since ADR 0009) to be reused for this. A prototype drew the projected `DimensionGeometry` with one new element and compared it with ordinary dimensions. The raw geometry kept the viewport's look, but it gave no native DXF dimensions, dots instead of arrows, labels whose extents miss the text, and a poor base for a later drawing editor, which needs dimensions it can move on the sheet. Ordinary dimensions read as dimensions on paper and in other CAD programs, so the mapping uses the measurements' semantics and `DimensionGeometry` stays the viewport's.

## Consequences

- The drawing family grows to fit: an oblique extension direction on `LengthDimension`, an elliptical arc on `AngleDimension`, new radius, diameter and arc length dimensions and a leader. Dimensions get an optional true value that their automatic text formats instead of the drawn 2D length.
- The drawing deliberately differs from the viewport where paper needs it: ISO arrows instead of dots, ISO projection lines and a dot at a virtual intersection instead of dashed construction lines and a cross, and an arc length dimension for an open arc instead of a straight dimension between its ends.
- The switch over the measurement types sits on the drawing side, so `Macad.Core.Annotations` has no dependency on drawings.
