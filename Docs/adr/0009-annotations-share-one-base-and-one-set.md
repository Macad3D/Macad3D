# All annotations share one base type and live in one set

An **Annotation set** holds **Measurements**, **Symbols**, **Numbers**, **Notes** and **Point references** in one list. All derive from an abstract `Annotation`, extracted from `Measurement`: it has the set, the references and replacing them, the cached evaluation, the Ok/Broken state with its reason, and undo and change handling. `Measurement` keeps what belongs to a value: the override, the last and secondary values, the formatting and the offset placement. The four other kinds derive from `PointAnnotation`, which holds one **Measure point** and an offset.

The offset is a vector in world coordinates from the point to the annotation. A zero offset puts the annotation on its point, without a leader. When the body moves or turns, the annotation follows its point and keeps its offset in the world, as the dimension line of a measurement already does. An offset in the body's coordinates would turn with the body, so a note above a corner could end up beside or inside the model, and it has no meaning for a free point. An absolute position would leave the annotation behind when its geometry moves.

Separate lists for measurements and the other kinds were ruled out: undo, following the referenced bodies, picking and the order in the set would all exist twice.

## Consequences

- `MeasurementSet` becomes `AnnotationSet`, and everything named after the set or serving any kind follows. What is about measuring keeps its name: the measurement types, `MeasurePoint`, `MeasureReference` and the measure tools.
- All of it is in one namespace, `Macad.Core.Annotations`. The base needs the measure references and the measurements need the base, so two namespaces would depend on each other.
- Files store the namespace and type name, and the serializer has no aliases for renamed types. Sets saved by development builds before the rename are lost. The rename must therefore be done before the first release that contains measurements.
- Evaluating gives an `AnnotationResult` with one kind of plain data for the viewport, `AnnotationGeometry`: lines, polylines, dots, an anchor and optionally what is shown at the anchor. The viewport draws it without knowing the kind. `MeasurementResult` adds the values. The text of a measurement still depends on the unit settings and is formatted when it is drawn.
- Drawings keep mapping from what an annotation means, not from this geometry (ADR 0007).
- A Broken annotation is drawn at its offset from the last known position of its point. Re-picking the point keeps the offset.
- A Point reference on a face lies in that face, so it also keeps the last known normal of the face. Without it, it could not be drawn after loading before its body is built, or while it is Broken. On a vertex, an edge or a free point it has no normal and faces the viewer.
- An annotation of the new kinds has one point. Code outside these classes only uses the list of references and never assumes a single one, so more points can be added later as an additional member without changing existing files.
