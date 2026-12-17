# Macad3D

A CAD application used mainly to design scale models: physical objects built smaller (or larger) than a real-world original.

## Language

### Documents

**Model**:
The content of a document: its workspaces, layers and bodies.
_Avoid_: Scene, project content

**Document settings**:
Settings saved with a document: its description, its **Scale**, and the units and **Resolution** of its lengths. A length setting the document leaves undefined uses the application's default.
_Avoid_: Document properties, project settings

**Display mode**:
Whether lengths are shown at **Model size** or at **Original size**; the other size is offered on demand. It only matters when the document has a **Scale**.
_Avoid_: View mode, scale mode

### Scale modelling

**Scale**:
The ratio *original : model* of a document, written like 1:87; values below 1 are enlargements. A document has no scale until one is entered.
_Avoid_: Zoom, factor

**Model size**:
A length as it exists in the built object, which is what the geometry stores. Not to be confused with the document **Model**.
_Avoid_: Scaled value, build size

**Original size**:
A length as it would be on the real-world original, derived from model size and **Scale**.
_Avoid_: Prototype, real size, full size

**Scalable length**:
A length of the model's geometry, which can be shown at **Model size** or **Original size**. This includes material thicknesses and bend radii: their original size shows how far they are from a realistic value.
_Avoid_: Dimension, geometry length

**Fixed length**:
A length that has no original, such as a paper size, font size or arrow size on a drawing. It is always shown at its own size.
_Avoid_: Unscaled length, paper length

**Resolution**:
The step a displayed value is rounded to, such as 0.01, 0.25 or 1/16 in. It also determines how many decimals are shown.
_Avoid_: Precision, decimals
