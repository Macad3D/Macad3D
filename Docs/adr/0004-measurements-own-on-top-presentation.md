# Measurements use their own on-top presentation, not OCCT's PrsDim

Measurements are drawn in the viewport by an AIS object of our own, `AISX_MeasurementSet` in Macad.Occt, with one instance per measurement set. It draws dimension lines, extension lines, arcs and value labels in 3D, always on top of the model, with screen-aligned labels at a constant size. Parts hidden behind the model are drawn faded and dashed. Each measurement has its own selection owner, so a single measurement can be highlighted, picked and dragged while the set stays the selectable entity.

OCCT's `PrsDim_*` classes were ruled out because they lay a dimension out in one plane: it is readable only from views close to that plane, and their text and arrows do not follow our styling. The building blocks for an own presentation are already wrapped: the Topmost and TopOSD z-layers, `Graphic3d_TransformPers`, 3D text and text aspects. Projection onto a plane is only needed when measurements are rendered into a drawing, and drawings already have their own dimension elements.

## Consequences

- The geometry of a dimension (anchor points, dimension line, extension lines, arc, label anchor) is computed in Core, as plain data, so it can be tested without a viewport and reused for drawing projection later. The C++ object only draws that data. (Superseded for drawings: projected measurements are mapped from what they measure, not from this geometry; see ADR 0007.)
- Missing wrapper pieces (picking classes, fonts, layer constants, mapping a picked owner back to its measurement) are added in Macad.Managed C++.
- Text heights are scaled by the DPI scale by hand.
- On-top objects with transform persistence do not give AIS useful bounds, so the set reports its own bounds for zoom to fit.
