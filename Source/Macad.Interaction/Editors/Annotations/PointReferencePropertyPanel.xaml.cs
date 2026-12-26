using System.Windows;

namespace Macad.Interaction.Editors.Annotations;

/// <summary>
/// The property panel of a Point reference, below the list of its set: only its point.
/// </summary>
public partial class PointReferencePropertyPanel : AnnotationPropertyPanel
{
    /// <inheritdoc/>
    protected override void OnInitialize()
    {
        if (Application.Current != null)
            InitializeComponent();
    }

    //--------------------------------------------------------------------------------------------------

    /// <inheritdoc/>
    protected override void OnItemChanged()
    {
        // Nothing but the references, which the base updates
    }
}
