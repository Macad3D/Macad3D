# Symbols and border shapes are stroke definitions in Core, stored by name

The built-in pictograms of **Symbols** and the **Border shapes** are defined once, in a table in `Macad.Core.Annotations` written in C#. Each symbol is a list of strokes on a square grid 24 units wide. A border shape is a function from the size of its content to strokes. Strokes are only straight lines, circular arcs and full circles, all in one line width; there are no filled areas. The viewport, all drawing exports, the drawing preview and the icons in the user interface are made from this table.

Lines and arcs are what every target can draw. The DXF export has no fills and ignores the fill style, and the viewport draws only lines and simple triangle fans, so a filled pictogram would look different in each target or need hatches and triangulation. Arcs stay native entities in DXF, and the existing render helpers turn them into curves for the formats that need it.

SVG files as resources were ruled out. They are easier to draw, but need a parser in Core and invite curves and fills that not every target can draw. An icon set was ruled out too: none of the sets examined has pictograms for glue, do not glue, score, fold or sand, so the pictograms are our own and share one style.

Files store a symbol and a border shape by a stable text name, such as `Glue`. An enum was ruled out because reading an unknown enum value throws.

## Consequences

- The definitions hold no fills, but a target may put a plain background behind the outline of a border shape. The viewport fills it with the colour of the set and draws the strokes dark on it, like the value labels of measurements. All border shapes are convex, so a triangle fan is enough.
- A name this version does not know is kept and written back unchanged. The symbol is drawn as a dashed square with a cross through it, and the annotation can still be moved, re-picked, deleted or given another symbol. It is not Broken, since its geometry is there. An unknown border shape is drawn as a circle on a Number and left out on a Symbol.
- The names are part of the file format and cannot be changed after a release.
- Question and exclamation marks are strokes, not text, so they look the same in every format.
- With longer text the circle, square and hexagon stretch sideways at a fixed height; the triangle and diamond scale evenly. The text height never changes.
- User-defined symbols can be added later: the same field can hold their name with a prefix, and an SVG file can be read into the same strokes.
