# A drawing keeps a live link to each included annotation set

A drawing includes measurements through one element, `AnnotationSetDrawing`, per annotation set. The element serializes a reference to its set and the projection, like `HlrDrawing` with its sources, and derives its dimensions from the set whenever it is rendered after a change. The dimensions are not serialized. The element is also the set's group, so each set becomes its own DXF layer, named after the set.

The alternative was a one-way copy: project the measurements once and store the resulting dimensions. It would have made each dimension editable at once, but a drawing persisted in the document would no longer follow the model it sits next to. Drawings are transient today, inside the export dialog, but once they are kept in the document the choice is hard to undo, because saved drawings would hold either references or copies.

## Consequences

- The element is invalidated by its own changes and by changes of the set and its measurements, and re-projects lazily, like `HlrDrawing`.
- A later drawing editor cannot keep edits on the generated dimensions, which are rebuilt. Edits must live on the measurement, such as its placement, or as overrides per dimension that the element keeps.
- The Scratch set belongs to no document (ADR 0005), so a persisted drawing could not refer to it. Transient drawings may include it; what a persisted drawing does with it is decided when drawings are persisted.
- Symbols, Numbers, Notes and Point references of the set are drawn by the same element, projected in the same way, but as drawing elements of their own, since they are no dimensions. Within the group, all leaders are drawn first and then the elements in the order of the set, so no leader crosses a label. They have a fixed size on paper and are black, on a white background inside a border. A Point reference is a cross flat on the paper, not in its face. An element that covers its point in the view has no leader.
