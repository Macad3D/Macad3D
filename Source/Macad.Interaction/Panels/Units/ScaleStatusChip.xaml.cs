using System.Windows.Controls;

namespace Macad.Interaction.Panels;

/// <summary>
/// The status bar chip showing the scale and the display mode, like <c>1:87 · Model</c>.
/// It is only visible if the document has a scale.
/// </summary>
public partial class ScaleStatusChip : UserControl
{
    public ScaleStatusChip()
        : this(ScaleIndicatorModel.Instance)
    {
    }

    //--------------------------------------------------------------------------------------------------

    public ScaleStatusChip(ScaleIndicatorModel model)
    {
        DataContext = model;
        InitializeComponent();
    }
}
