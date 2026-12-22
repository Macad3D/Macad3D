using System;
using Macad.Core.Shapes;
using Macad.Common.Serialization;

namespace Macad.Core.Topology;

/// <summary>
/// Refers to a body and, optionally, to one shape of its shape stack.
/// Without a pinned shape, the reference always means the body's current shape.
/// </summary>
/// <remarks>
/// On copy and duplicate, the referenced body is written in full. When read in the same document,
/// the clone options decide whether the existing body is used or the copied one.
/// </remarks>
[SerializeType]
public abstract class BodyShapeReference
{
    /// <summary>
    /// The referenced body, or <c>null</c> if there is none.
    /// </summary>
    [SerializeMember(ReaderFunc = nameof(DeserializeBody), WriterFunc = nameof(SerializeBody))]
    public Body Body { get; private set; } // Setter needed for serialization

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The guid of the pinned shape in the body's shape stack, or <see cref="Guid.Empty"/> if nothing is pinned.
    /// </summary>
    [SerializeMember(Redirect = true)]
    public Guid ShapeId { get; protected set; } // Setter needed for serialization and copies with another pinned shape

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// True if a shape of the body's shape stack is pinned, false if the body's current shape is meant.
    /// </summary>
    public bool IsShapePinned
    {
        get { return !ShapeId.Equals(Guid.Empty); }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The shape this reference names: the pinned shape, or the body's current shape if nothing is pinned.
    /// Null if there is no body, or if the pinned shape cannot be found in the body anymore.
    /// </summary>
    public Shape ReferencedShape
    {
        get
        {
            if (Body == null)
                return null;

            if (!IsShapePinned)
                return Body.Shape;

            var shape = Body.Model?.FindInstance(ShapeId) as Shape;
            if (shape == null || shape.Body != Body)
                return null;

            return shape;
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates a reference to a body and, optionally, to one shape of its shape stack.
    /// </summary>
    /// <param name="body">The referenced body.</param>
    /// <param name="shapeId">The guid of the shape to pin, or <see cref="Guid.Empty"/> to always
    /// use the body's current shape.</param>
    protected BodyShapeReference(Body body, Guid shapeId)
    {
        Body = body;
        ShapeId = shapeId;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Points the reference to another instance of its body. Undo and redo restore a deleted body as a new
    /// instance with the same guid; references held outside the restored data are moved to it with this.
    /// </summary>
    /// <param name="body">The body instance to refer to. It must have the guid of the referenced body.</param>
    internal void RebindBody(Body body)
    {
        System.Diagnostics.Debug.Assert(body == null || Body == null || body.Guid == Body.Guid);
        Body = body;
    }

    //--------------------------------------------------------------------------------------------------

    protected BodyShapeReference()
    {
        // needed for serialization
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Writes the body in a way of its own. By default, it is written in full.
    /// </summary>
    /// <returns>True if the body was written, false to write it in full.</returns>
    protected virtual bool SerializeBody(Writer writer, SerializationContext context)
    {
        return false;
    }

    //--------------------------------------------------------------------------------------------------

    bool DeserializeBody(Reader reader, SerializationContext context)
    {
        IDocument document = context.GetInstance<IDocument>();
        bool reuseModelBodies = false;
        CloneOptions cloneOptions = default;

        switch (context.Scope)
        {
            case SerializationScope.UndoRedo:
                reuseModelBodies = true;
                break;

            case SerializationScope.CopyPaste:
                context.TryGetInstance(out cloneOptions);
                reuseModelBodies = true; // ask later
                break;
        }

        if (reuseModelBodies && document != null)
        {
            // Try to find referenced body shapes in current model
            var anticipated = ClassSerializer.AnticipateType(reader, context);
            if (anticipated.Type != null
                && typeof(Body).IsAssignableFrom(anticipated.Type)
                && !(cloneOptions?.IsEntityToClone(anticipated.Guid) ?? false))
            {
                // Try finding body in model?
                var body = document.FindInstance(anticipated.Guid) as Body;
                if (body != null)
                {
                    // Ask if options are available, otherwise assume re-using
                    if (!(cloneOptions?.CloneReferencedBodies ?? false))
                    {
                        // body already in model, use this
                        Body = body;
                        reader.SkipListOrMapValue();
                        return true;
                    }
                }
            }
        }

        Body oldBody = context.GetInstance<Body>();
        Body = reader.ReadType<Body>(null, context);
        context.SetInstance<Body>(oldBody); // Typed, since there may be no outer body, e.g. for measurements
        return true;
    }

    //--------------------------------------------------------------------------------------------------
}
