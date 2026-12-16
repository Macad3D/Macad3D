using System.ComponentModel;

namespace Macad.Core;

/// <summary>
/// The background of all viewports of a <see cref="Workspace"/>. Each style is an own implementation,
/// the parameters follow the background options of OCCT.
/// </summary>
public interface IViewportBackground : INotifyPropertyChanged
{
    /// <summary>
    /// Creates an independent copy with the same values.
    /// </summary>
    IViewportBackground Clone();
}
