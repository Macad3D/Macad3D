# Geometry is stored at model size; the Scale only changes display and input

Macad3D is used to build scale models, so a document can have a **Scale** (original : model, e.g. 1:87) and show lengths at **Original size**. We store all geometry at **Model size**, in millimetres, and never at original size. The Scale is only a lens: it changes how lengths are displayed and how typed lengths are read, never the stored values.

The model is the thing that is physically built, cut, printed and exported, so its dimensions must be exact and must not change when the Scale is changed. Changing or removing the Scale is therefore free, and export formats, the MCP tools and the shape caches never need to know about it.

## Considered Options

- **Store original-size geometry and scale on export.** Rejected: every export, drawing and machining path would have to apply the Scale, and changing the Scale would silently resize the built object.
- **Let each document choose which size is stored.** Rejected: two storage conventions would double every code path that reads geometry.
