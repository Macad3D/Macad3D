# Measure references share a base with BodyShapeOperand and copy like it

A measurement refers to geometry through a body, an optional pinned shape in the body's shape stack, and a `SubshapeReference`. The body and pinned shape part is a new base class, `BodyShapeReference`, extracted from `BodyShapeOperand`. `BodyShapeOperand` and the new measure references both derive from it. The `SubshapeReference` is always resolved in the shape the base names, by default `Body.Shape`, whatever its own `ShapeId` says.

The base also carries the serialization of `BodyShapeOperand` unchanged: Copy and Duplicate write the referenced bodies in full. When pasting or duplicating in the same document, the existing "Foreign Body References" dialog asks whether to use the existing bodies or duplicate them; pasting into another document always brings the bodies along. A measurement therefore behaves like every other thing in Macad that refers to a body, and copying a set together with its bodies keeps the references pointing at the copies.

The alternative was to store only the body's id and remap it on paste. It would have copied a set without its bodies and without a dialog, but it would have been a second copy behaviour next to the existing one.

## Consequences

- The two subclasses differ where they must: `BodyShapeOperand` falls back to `Body.Shape` when its pinned shape is gone, a measure reference becomes **Broken** instead. The base can tell a missing pinned shape from no pin.
- Copying a set or a single measurement pulls the referenced bodies into the clipboard. "Use existing bodies" becomes the default button of the dialog, and its text becomes neutral, since it now also appears for measurements.
- Duplicating a body never copies the measurements that refer to it.
