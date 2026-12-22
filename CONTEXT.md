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

### Measuring

**Measurement**:
A value measured on the model's geometry, such as a distance, an edge length, a radius or an angle. It follows the geometry it was taken from when that geometry changes. Measured lengths are **Scalable lengths**.
_Avoid_: Dimension (that is a drawing element), annotation

**Measurement set**:
A named group of **Measurements** that is part of the document. It can be shown or hidden as a whole and belongs to a layer like the geometry it describes.
_Avoid_: Measurement group, dimension set

**Scratch set**:
The **Measurement set** of a workspace that collects measurements while no **Measurement set** is selected. It is not part of the document and can be kept as a normal set.
_Avoid_: Temp group, temporary set

**Active set**:
The selected **Measurement set**, which new **Measurements** go into. Without one, they go into the **Scratch set**.
_Avoid_: Current set, target set

**Measure point**:
A point a **Measurement** refers to: on a vertex, an edge or a face of a body, or a free point in space.
_Avoid_: Anchor, pick point

**Broken**:
The state of a **Measurement** whose geometry can no longer be found. It keeps its last value and shows a warning until the geometry is found again or the reference is re-picked.
_Avoid_: Invalid, orphaned

### Drawings

**Drawing**:
A 2D view of the model with hidden lines removed, made for paper or another CAD program and exported as DXF, SVG or PDF.
_Avoid_: Sheet, plan, 2D export

**Dimension**:
A drawing element that shows a length, radius, diameter, arc length or angle with arrows and the value, in the 2D plane of a **Drawing**. A **Measurement** included in a drawing is projected into one; its value stays the true 3D value, even where the view shortens the geometry.
_Avoid_: Measurement (that is the value on the model), annotation
