using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Runtime.CompilerServices;
using Macad.Common;
using Macad.Common.Serialization;
using Macad.Core.Shapes;
using Macad.Core.Topology;
using Macad.Occt;

namespace Macad.Core.Annotations;

/// <summary>
/// A named group of annotations that is part of the document. It can be shown or hidden as a whole and
/// belongs to a layer like the geometry it describes. It is not a body: modeling tools do not use it,
/// and it is not transformable, since its annotations follow the bodies they refer to.
/// </summary>
/// <remarks>
/// The annotations are child objects of the set. Every change to them is recorded for undo as a change
/// of the set's annotation list.
/// </remarks>
[SerializeType]
public sealed class AnnotationSet : InteractiveEntity, IShapeDependent
{
    #region Properties

    /// <summary>
    /// The set's own colour, or <c>null</c> to draw the set in the default annotation colour.
    /// </summary>
    [SerializeMember]
    public Color? Color
    {
        get { return _Color; }
        set
        {
            if (_Color != value)
            {
                SaveUndo();
                _Color = value;
                RaisePropertyChanged();
                RaiseVisualChanged();
            }
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether this is the Scratch set of a workspace. The Scratch set is not part of the document:
    /// it is not saved, changes to it are not undoable and do not mark the document as unsaved.
    /// Layers do not apply to it, so its <see cref="Layer"/> is <c>null</c>.
    /// </summary>
    public bool IsScratch
    {
        get { return _IsScratch; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Whether this set only shows annotations being created, in the look of the set they will go into.
    /// It belongs to no document, and the workspace does not draw it; the tool creating the annotations does.
    /// </summary>
    public bool IsPreview
    {
        get { return _IsPreview; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    /// <remarks>
    /// <c>null</c> for the Scratch set, since layers do not apply to it.
    /// </remarks>
    public override Layer Layer
    {
        get { return _IsScratch ? null : base.Layer; }
        set { base.Layer = value; }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The annotations of the set, in the order they were added.
    /// </summary>
    public IReadOnlyList<Annotation> Annotations
    {
        get { return _Annotations; }
    }

    //--------------------------------------------------------------------------------------------------

    [SerializeMember]
    List<Annotation> AnnotationList // Serialized and undone as a whole
    {
        get { return _Annotations; }
        set
        {
            SaveAnnotationsUndo(); // While undoing, this records the redo
            _DetachAll();
            _Annotations = value ?? new();
            _RemoveUnknown();
            if (!IsDeserializing)
            {
                // The bodies may have changed since the copies were taken
                _Annotations.ForEach(annotation => annotation.InvalidateReferences());
            }
            _AttachAll();
            RaisePropertyChanged(nameof(Annotations));
            RaiseVisualChanged();
        }
    }

    //--------------------------------------------------------------------------------------------------

    #endregion

    #region Members

    Color? _Color;
    bool _IsScratch;
    bool _IsPreview;
    INotifyCollectionChanged _WatchedDocument;
    List<Annotation> _Annotations = new();
    readonly HashSet<Body> _DependedBodies = new();

    #endregion

    #region Initialization

    /// <summary>
    /// Creates an empty set in the current document, on the active layer, with the next free name
    /// "Annotations_N". The set is not added to the document.
    /// </summary>
    public static AnnotationSet Create()
    {
        var annotationSet = new AnnotationSet()
        {
            Name = CoreContext.Current?.Document?.AddNextNameSuffix("Annotations") ?? "Annotations",
            Layer = CoreContext.Current?.Layers?.ActiveLayer,
            Document = CoreContext.Current?.Document
        };
        annotationSet._WatchDocument(annotationSet.Document);
        annotationSet.RaiseVisualChanged();
        return annotationSet;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates a Scratch set. It belongs to no document and is never added to one; it stays the Scratch
    /// set for its whole life.
    /// </summary>
    /// <param name="model">The model the annotations are taken in. The set watches it for bodies added
    /// by undo, but does not belong to it.</param>
    internal static AnnotationSet CreateScratch(Model model)
    {
        var scratch = new AnnotationSet()
        {
            Name = "Scratch",
            _IsScratch = true
        };
        scratch._WatchDocument(model);
        scratch.RaiseVisualChanged();
        return scratch;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates a preview set, see <see cref="IsPreview"/>.
    /// </summary>
    /// <param name="target">The set the annotations will go into; the preview takes its look.</param>
    internal static AnnotationSet CreatePreview(AnnotationSet target)
    {
        return new AnnotationSet()
        {
            Name = "Preview",
            _IsScratch = target?.IsScratch ?? true,
            _IsPreview = true,
            _Color = target?.Color
        };
    }

    //--------------------------------------------------------------------------------------------------

    public override void Remove()
    {
        _WatchDocument(null);
        _DetachAll();
        base.Remove();
    }

    //--------------------------------------------------------------------------------------------------

    public override void OnDeserialized(SerializationContext context)
    {
        base.OnDeserialized(context);

        // The serializer may fill the existing list without calling the setter
        _RemoveUnknown();
        _AttachAll();
        _WatchDocument(Document);
    }

    #endregion

    #region Annotations

    /// <summary>
    /// The box around the drawn geometry of all annotations: their lines, dots and label anchors.
    /// Labels are drawn at a constant screen size, so their extent is not included.
    /// </summary>
    /// <returns>The box in world coordinates; void if the set draws nothing.</returns>
    public Bnd_Box GetBoundingBox()
    {
        var box = new Bnd_Box();
        foreach (var annotation in _Annotations)
        {
            var geometry = annotation.Evaluate().Geometry;
            if (geometry != null)
            {
                box.Add(geometry.GetBoundingBox());
            }
        }
        return box;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Adds an annotation to the end of the set. Recorded for undo.
    /// </summary>
    /// <param name="annotation">The annotation to add. It must not belong to a set yet.</param>
    /// <exception cref="ArgumentNullException"><paramref name="annotation"/> is <c>null</c>.</exception>
    /// <exception cref="ArgumentException"><paramref name="annotation"/> already belongs to a set.</exception>
    public void Add(Annotation annotation)
    {
        if (annotation == null)
            throw new ArgumentNullException(nameof(annotation));
        if (annotation.Set != null)
            throw new ArgumentException("The annotation already belongs to a set.", nameof(annotation));

        SaveAnnotationsUndo();
        _Annotations.Add(annotation);
        _Attach(annotation);
        RaisePropertyChanged(nameof(Annotations));
        RaiseVisualChanged();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Removes all annotations from the set. Recorded for undo, except in the Scratch set.
    /// </summary>
    public void Clear()
    {
        if (_Annotations.Count == 0)
            return;

        SaveAnnotationsUndo();
        foreach (var annotation in _Annotations)
        {
            annotation.Set = null;
        }
        _Annotations.Clear();
        _UpdateDependencies();
        RaisePropertyChanged(nameof(Annotations));
        RaiseVisualChanged();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Removes an annotation from the set. Recorded for undo.
    /// </summary>
    /// <param name="annotation">The annotation to remove.</param>
    /// <returns>True if the annotation was removed, false if it does not belong to this set.</returns>
    public bool Remove(Annotation annotation)
    {
        if (annotation == null || !_Annotations.Contains(annotation))
            return false;

        SaveAnnotationsUndo();
        _Annotations.Remove(annotation);
        annotation.Set = null;
        _UpdateDependencies();
        RaisePropertyChanged(nameof(Annotations));
        RaiseVisualChanged();
        return true;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Records the annotation list for undo, before an annotation or the list changes.
    /// </summary>
    internal void SaveAnnotationsUndo()
    {
        // Undo keeps the value it is given, so it gets copies the coming change does not touch
        SaveUndo(nameof(AnnotationList), _Annotations.ConvertAll(annotation => annotation.CloneForUndo()));
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Called by an annotation after one of its properties changed.
    /// </summary>
    internal void OnAnnotationChanged(Annotation annotation)
    {
        _UpdateDependencies(); // A reference may have been replaced
        RaisePropertyChanged(nameof(Annotations));
        RaiseVisualChanged();
    }

    //--------------------------------------------------------------------------------------------------

    void _Attach(Annotation annotation)
    {
        annotation.Set = this;
        _UpdateDependencies();
    }

    //--------------------------------------------------------------------------------------------------

    // Annotations of a kind this version does not know are read as null
    void _RemoveUnknown()
    {
        _Annotations.RemoveAll(annotation => annotation == null);
    }

    //--------------------------------------------------------------------------------------------------

    void _AttachAll()
    {
        foreach (var annotation in _Annotations)
        {
            annotation.Set = this;
        }
        _UpdateDependencies();
    }

    //--------------------------------------------------------------------------------------------------

    void _DetachAll()
    {
        foreach (var annotation in _Annotations)
        {
            annotation.Set = null;
        }

        foreach (var body in _DependedBodies)
        {
            body.RemoveDependent(this);
        }
        _DependedBodies.Clear();
    }

    #endregion

    #region Following the referenced bodies

    /// <summary>
    /// Registers the set with every body its annotations refer to, so it is told
    /// when such a body's shape or placement changes.
    /// </summary>
    void _UpdateDependencies()
    {
        _RebindRemovedBodies();

        var bodies = _Annotations.SelectMany(annotation => annotation.References)
                                  .Select(reference => reference?.Body)
                                  .Where(body => body != null)
                                  .ToHashSet();

        foreach (var body in _DependedBodies.Except(bodies).ToList())
        {
            body.RemoveDependent(this);
            _DependedBodies.Remove(body);
        }
        foreach (var body in bodies.Except(_DependedBodies).ToList())
        {
            body.AddDependent(this);
            _DependedBodies.Add(body);
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Moves references to a deleted body to the body with the same guid in the document, if it is back,
    /// e.g. after the deletion was undone. Undo restores a body as a new instance.
    /// </summary>
    /// <returns>True if a reference was moved.</returns>
    bool _RebindRemovedBodies()
    {
        var document = Document ?? CoreContext.Current?.Document;
        if (document == null)
            return false;

        bool rebound = false;
        foreach (var reference in _Annotations.SelectMany(annotation => annotation.References))
        {
            if (reference?.Body == null || reference.Body.Model != null)
                continue;

            if (document.FindInstance(reference.Body.Guid) is Body restored && restored != reference.Body)
            {
                reference.RebindBody(restored);
                rebound = true;
            }
        }

        if (rebound)
        {
            _InvalidateAnnotations(null);
        }
        return rebound;
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Watches a document for added bodies, see <see cref="_OnBodyAdded"/>. A set watches the document
    /// it belongs to, the Scratch set the model it measures in. The document holds the set through its
    /// event, so a removed set stops watching.
    /// </summary>
    /// <param name="document">The document to watch, or <c>null</c> to stop watching.</param>
    void _WatchDocument(IDocument document)
    {
        if (_WatchedDocument != null)
        {
            _WatchedDocument.CollectionChanged -= _WatchedDocument_CollectionChanged;
        }
        _WatchedDocument = document as INotifyCollectionChanged;
        if (_WatchedDocument != null)
        {
            _WatchedDocument.CollectionChanged += _WatchedDocument_CollectionChanged;
        }
    }

    //--------------------------------------------------------------------------------------------------

    void _WatchedDocument_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
    {
        foreach (var body in e.NewItems?.OfType<Body>() ?? [])
        {
            _OnBodyAdded(body);
        }
        foreach (var body in e.OldItems?.OfType<Body>() ?? [])
        {
            _OnBodyRemoved(body);
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Called when a body was added to the watched document, e.g. by undoing its deletion: references to
    /// an earlier instance of the body are moved to it, so their annotations heal.
    /// </summary>
    /// <param name="body">The added body.</param>
    void _OnBodyAdded(Body body)
    {
        bool refers = _Annotations.SelectMany(annotation => annotation.References)
                                   .Any(reference => reference?.Body != null && reference.Body != body && reference.Body.Guid == body.Guid);
        if (!refers)
            return;

        _UpdateDependencies();
        _OnReferencedBodyChanged(null);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Called when a body was removed from the watched document: the annotations referring to it
    /// become Broken.
    /// </summary>
    /// <param name="body">The removed body.</param>
    void _OnBodyRemoved(Body body)
    {
        if (!_DependedBodies.Contains(body))
            return;

        _OnReferencedBodyChanged(body);
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The annotations of this set that refer to any of the given bodies.
    /// </summary>
    /// <param name="bodies">The bodies.</param>
    public IReadOnlyList<Annotation> GetAnnotationsReferringTo(IEnumerable<Body> bodies)
    {
        var bodySet = bodies as ISet<Body> ?? bodies.ToHashSet();
        return _Annotations.Where(annotation => annotation.References.Any(reference => reference?.Body != null && bodySet.Contains(reference.Body)))
                            .ToList();
    }

    //--------------------------------------------------------------------------------------------------

    void IShapeDependent.OnShapeInvalidated(IShapeOperand operand)
    {
        // The body does not tell which one it is
        _OnReferencedBodyChanged(null);
    }

    //--------------------------------------------------------------------------------------------------

    void IShapeDependent.OnTransformInvalidated(Body body)
    {
        _OnReferencedBodyChanged(body);
    }

    //--------------------------------------------------------------------------------------------------

    void _OnReferencedBodyChanged(Body body)
    {
        _InvalidateAnnotations(body);
        AnnotationsInvalidated?.Invoke(this);
        RaiseVisualChanged();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Marks the references of annotations as outdated, so they are resolved again when next evaluated.
    /// </summary>
    /// <param name="body">Only the annotations referring to this body, or <c>null</c> for all.</param>
    void _InvalidateAnnotations(Body body)
    {
        var annotations = body == null ? _Annotations : GetAnnotationsReferringTo([body]);
        foreach (var annotation in annotations)
        {
            annotation.InvalidateReferences();
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Raised when a referenced body changed, so the values of the annotations may have changed too.
    /// This is not a change of the set and is not recorded for undo.
    /// </summary>
    public event Action<AnnotationSet> AnnotationsInvalidated;

    #endregion

    #region Entity

    protected override void RaisePropertyChanged([CallerMemberName] string propertyName = "")
    {
        base.RaisePropertyChanged(propertyName);
        if (!IsDeserializing)
        {
            // Only a set in a document marks it as unsaved, not one outside of it like the Scratch set
            (Document as Model)?.MarkAsUnsaved();
        }
    }

    #endregion
}
