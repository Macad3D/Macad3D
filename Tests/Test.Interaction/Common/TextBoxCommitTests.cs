using System.Threading;
using System.Windows.Controls;
using System.Windows.Data;
using Macad.Common;
using Macad.Presentation;
using NUnit.Framework;

namespace Macad.Test.Interaction.Common;

[TestFixture, Apartment(ApartmentState.STA)]
public class TextBoxCommitTests
{
    class _Source : BaseObject
    {
        public int Changes;

        public string Text
        {
            get { return field; }
            set
            {
                field = value;
                Changes++;
                RaisePropertyChanged();
            }
        } = "Note";

        public double Value { get; set; } = 5;
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TypedTextIsTakenOver()
    {
        var source = new _Source();
        var textBox = new TextBox();
        textBox.SetBinding(TextBox.TextProperty, new Binding(nameof(_Source.Text)) { Source = source });

        PresentationHelper.CommitTextBox(textBox);
        Assert.That(source.Changes, Is.Zero, "Nothing was typed");

        textBox.Text = "Glue here";
        Assert.That(source.Text, Is.EqualTo("Note"), "Only taken over when the focus is lost");
        PresentationHelper.CommitTextBox(textBox);
        Assert.That(source.Text, Is.EqualTo("Glue here"));
        PresentationHelper.CommitTextBox(textBox);
        Assert.That(source.Changes, Is.EqualTo(1));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void TypedValueIsTakenOver()
    {
        var source = new _Source();
        var editBox = new ValueEditBox();
        editBox.SetBinding(ValueEditBox.ValueProperty, new Binding(nameof(_Source.Value)) { Source = source, Mode = BindingMode.TwoWay });

        editBox.Text = "12.5";
        PresentationHelper.CommitTextBox(editBox);
        Assert.That(source.Value, Is.EqualTo(12.5));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void NoTextBoxIsIgnored()
    {
        Assert.DoesNotThrow(() => PresentationHelper.CommitTextBox(null));
        Assert.DoesNotThrow(() => PresentationHelper.CommitTextBox(new TextBox { Text = "Without a binding" }));
        Assert.DoesNotThrow(PresentationHelper.CommitFocusedTextBoxes);
    }
}
