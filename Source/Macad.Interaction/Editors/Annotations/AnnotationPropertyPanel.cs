using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using Macad.Common;
using Macad.Core.Annotations;
using Macad.Core.Topology;
using Macad.Interaction.Panels;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// One reference of an annotation in its property panel: what it refers to, the shape of the body's
/// shape stack it is resolved in, and Reselect.
/// </summary>
public sealed class MeasureReferenceViewModel : BaseObject
{
    /// <summary>
    /// The reference slot.
    /// </summary>
    public MeasureReferenceSlot Slot { get; }


    /// <summary>
    /// The name of the reference, like "Start Point".
    /// </summary>
    public string Name
    {
        get { return Slot.Name; }
    }


    /// <summary>
    /// The referenced body, or null for a free point.
    /// </summary>
    public Body Body
    {
        get { return Slot.Reference?.Body; }
    }


    /// <summary>
    /// Whether the reference refers to a body, so a shape of its shape stack can be pinned.
    /// </summary>
    public bool HasBody
    {
        get { return Body != null; }
    }


    /// <summary>
    /// The body the reference refers to, like "Box_1"; "Free point" for a point in space. The kind of
    /// element is told by <see cref="Name"/>.
    /// </summary>
    public string Description
    {
        get
        {
            var reference = Slot.Reference;
            if (reference == null || reference is MeasurePoint { Kind: MeasurePointKind.Free })
                return "Free point";

            return reference.Body?.Name ?? "Deleted body";
        }
    }


    /// <summary>
    /// The guid of the pinned shape, or <see cref="Guid.Empty"/> for the body's current shape. Setting it
    /// replaces the reference, as one undo step.
    /// </summary>
    public Guid ShapeGuid
    {
        get { return Slot.Reference?.ShapeId ?? Guid.Empty; }
        set
        {
            var reference = Slot.Reference;
            if (reference == null || reference.ShapeId == value)
                return;

            Slot.Annotation.ReplaceReference(Slot.Index, reference.WithPinnedShape(value));
            InteractiveContext.Current.UndoHandler.Commit();
            RaisePropertyChanged();
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Creates the view model of a reference slot.
    /// </summary>
    /// <param name="slot">The reference slot.</param>
    public MeasureReferenceViewModel(MeasureReferenceSlot slot)
    {
        Slot = slot;
    }
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// The base of the property panels of an annotation, shown below the list of its set: the annotation and its
/// references.
/// </summary>
public abstract class AnnotationPropertyPanel : PropertyPanel
{
    #region Properties

    /// <summary>
    /// The item of the annotation shown.
    /// </summary>
    public AnnotationItem Item
    {
        get { return _Item; }
        private set
        {
            if (_Item == value)
                return;

            if (_Item != null)
            {
                _Item.PropertyChanged -= _Item_PropertyChanged;
            }
            _Item = value;
            if (_Item != null)
            {
                _Item.PropertyChanged += _Item_PropertyChanged;
            }
            _UpdateReferences();
            RaisePropertyChanged();
        }
    }

    AnnotationItem _Item;


    /// <summary>
    /// The references of the annotation.
    /// </summary>
    public IReadOnlyList<MeasureReferenceViewModel> References
    {
        get { return field; }
        private set
        {
            field = value;
            RaisePropertyChanged();
        }
    } = [];

    #endregion

    #region Initialization

    /// <inheritdoc/>
    public override void Initialize(BaseObject instance)
    {
        Item = instance as AnnotationItem;
        Debug.Assert(Item != null);
        OnInitialize();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Called with <see cref="Item"/> set, to load the panel.
    /// </summary>
    protected abstract void OnInitialize();

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    public override void Cleanup()
    {
        Item = null;
    }

    #endregion

    #region Updates

    void _Item_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(AnnotationItem.ReferenceSlots))
        {
            _UpdateReferences();
        }
        OnItemChanged();
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// Called when the annotation may have changed, to update what the panel shows of it.
    /// </summary>
    protected abstract void OnItemChanged();

    //--------------------------------------------------------------------------------------------------

    void _UpdateReferences()
    {
        References = _Item?.ReferenceSlots.Select(slot => new MeasureReferenceViewModel(slot)).ToList() ?? [];
    }

    #endregion
}
