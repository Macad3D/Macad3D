using System.Linq;
using System.Threading;
using Macad.Common;
using Macad.Core.Shapes;
using Macad.Interaction;
using Macad.Interaction.Editors.Shapes;
using Macad.Test.Utils;
using NUnit.Framework;

namespace Macad.Test.Interaction.Common;

[TestFixture, Apartment(ApartmentState.STA)]
public class FormattedSurfacesTests
{
    UnitSettings _PreviousSettings;

    [SetUp]
    public void SetUp()
    {
        Context.InitEmpty();
        _PreviousSettings = UnitSettings.Current;
        UnitSettings.Current = UnitSettings.Default;
    }

    [TearDown]
    public void TearDown()
    {
        UnitSettings.Current = _PreviousSettings;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void GridMenuHeadersUseFormatter()
    {
        Assert.That(WorkspaceCommands.SetGridStepValue.Header(10.0), Is.EqualTo("10.00 mm"));
        Assert.That(WorkspaceCommands.SetGridRotationValue.Header(45.0), Is.EqualTo("45.0°"));

        UnitSettings.Current = new UnitSettings(new LengthSettings(LengthUnit.Inch, Resolution.Decimal(0.01)),
                                                new LengthSettings(LengthUnit.Meter, Resolution.Auto),
                                                0.1, null, DisplayMode.Model);
        Assert.That(WorkspaceCommands.SetGridStepValue.Header(25.4), Is.EqualTo("1.00\""));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void SketchSegmentInfoIsQuantity()
    {
        var sketch = Core.Shapes.Sketch.Create();
        SketchBuilder sb = new(sketch);
        sb.Line(0, 0, 3, 4);
        sb.Circle(0, 0, 2);

        var line = new SketchSegmentsPropertyPanel.SegmentData(sketch, sketch.Segments.Values.OfType<SketchSegmentLine>().First());
        Assert.That(line.Info, Is.EqualTo("Length:"));
        Assert.That(line.InfoValue, Is.EqualTo(5.0).Within(1e-9));
        Assert.That(line.InfoQuantity, Is.EqualTo(QuantityKind.ScalableLength));

        var circle = new SketchSegmentsPropertyPanel.SegmentData(sketch, sketch.Segments.Values.OfType<SketchSegmentCircle>().First());
        Assert.That(circle.Info, Is.EqualTo("Radius:"));
        Assert.That(circle.InfoValue, Is.EqualTo(2.0).Within(1e-9));
        Assert.That(circle.InfoQuantity, Is.EqualTo(QuantityKind.ScalableLength));
    }
}
