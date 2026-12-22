# The Scratch set belongs to the workspace, not the document

The **Scratch set** is a `MeasurementSet` owned by the `WorkspaceController`, one per workspace. It is never added to the model's entity list. It is created on first use and lives as long as the workspace; Clear empties it.

It is interaction state, like the selection, not part of the data model: the Core `Workspace` holds only view state that is saved with the document. Its visibility toggle lives in `EditorState`, the state of the editing UI.

Measuring has to work immediately, without creating anything first, and quick checks must not change the document. Keeping the Scratch set out of the model gives that without special cases: the entity list is serialized whole and has no way to skip an entity, `Document.Add` and `Remove` always record undo, and the Document Explorer lists every entity in the model. Outside the model, the Scratch set is not saved, not part of undo, not shown in the Explorer, never marks the document as modified, and goes away with its document. The alternative, a flagged entity inside the model, would have needed a serialization filter, an undo guard and an Explorer filter, each of which could leak.

## Consequences

- Layers do not apply to the Scratch set. It has a fixed colour, and its visibility is a ribbon toggle. Isolate Selection does not hide it.
- Measuring into the Scratch set and editing it are outside undo.
- Measurements leave the Scratch set by Cut and Paste. Pasting into a saved set is undoable, but undoing the paste does not put the measurement back into the Scratch set.
- "Create set from scratch set" moves the measurements into a new set of the document, in one undo step, and leaves the Scratch set empty.
- A document has one workspace today. If several workspaces ever exist, each has its own Scratch set.
