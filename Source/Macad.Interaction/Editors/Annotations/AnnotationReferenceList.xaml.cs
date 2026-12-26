using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// The references of an annotation in its property panel, one block each: what it refers to, Reselect, and
/// for a body the shape of its shape stack the reference is resolved in.
/// </summary>
public partial class AnnotationReferenceList : UserControl
{
    public static readonly DependencyProperty ReferencesProperty = DependencyProperty.Register(
        nameof(References), typeof(IReadOnlyList<MeasureReferenceViewModel>), typeof(AnnotationReferenceList));

    /// <summary>
    /// The references shown.
    /// </summary>
    public IReadOnlyList<MeasureReferenceViewModel> References
    {
        get { return (IReadOnlyList<MeasureReferenceViewModel>)GetValue(ReferencesProperty); }
        set { SetValue(ReferencesProperty, value); }
    }

    //--------------------------------------------------------------------------------------------------

    public AnnotationReferenceList()
    {
        InitializeComponent();
    }
}
