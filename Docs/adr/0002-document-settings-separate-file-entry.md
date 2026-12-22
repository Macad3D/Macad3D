# Document settings are a separate entry in the model file

The **Document settings** (description, Scale, and the units and resolutions of model and original lengths) are serialized as their own entry in the model file's zip archive, next to `Model`, `thumbnail.png` and the shape caches. They are not part of the `Model` serialization.

This lets the settings be read before the model is deserialized, so formatting is correct from the start, and on their own, without loading the model. One use is showing a document's description without opening it. A file without the entry, which covers every file written before this change, gets empty settings: no description, no scale, and the application defaults for lengths. No migration is needed.

The settings class is held by `Model` but is not an `Entity`, so changes to it are not undoable. They only mark the document as unsaved, as the Workspace grid settings do.
