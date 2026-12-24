using System.Text;
using Macad.Exchange.Pdf;
using NUnit.Framework;

namespace Macad.Test.Exchange;

[TestFixture]
public class PdfWriterTests
{
    // PDF has no exponent notation
    [TestCase(-2.83e-7, "-0.000000283")]
    [TestCase(1.23456789e-5, "0.0000123456789")]
    [TestCase(1e-30, "0")]
    [TestCase(-1e-30, "0")]
    [TestCase(1e20, "100000000000000000000")]
    [TestCase(-1.5e16, "-15000000000000000")]
    // Ordinary values
    [TestCase(0.0, "0")]
    [TestCase(-0.5, "-0.5")]
    [TestCase(62.362204724409, "62.362204724409")]
    [TestCase(123456.75, "123456.75")]
    public void WritesDoubleWithoutExponent(double value, string expected)
    {
        Assert.That(_Write(value), Is.EqualTo(expected));
    }

    //--------------------------------------------------------------------------------------------------

    [TestCase(-2.5e-7f, "-0.00000025")]
    [TestCase(1e-30f, "0")]
    [TestCase(1e10f, "10000000000")]
    [TestCase(0.1f, "0.1")]
    [TestCase(3.5f, "3.5")]
    public void WritesFloatWithoutExponent(float value, string expected)
    {
        Assert.That(_Write(value), Is.EqualTo(expected));
    }

    //--------------------------------------------------------------------------------------------------

    [Test]
    public void WritesArrayWithoutExponent()
    {
        Assert.That(_Write(new[] { 1.0, -2.83e-7, 0.25 }), Is.EqualTo("[1 -0.000000283 0.25]"));
    }

    //--------------------------------------------------------------------------------------------------

    static string _Write(object value)
    {
        var writer = new PdfWriter(PdfVersion.PDF_1_6, 1);
        writer.Write("<<<");
        writer.Write(value);
        writer.Write(">>>");
        var text = Encoding.Latin1.GetString(writer.Finish().ToArray());
        var start = text.IndexOf("<<<") + 3;
        return text.Substring(start, text.IndexOf(">>>") - start);
    }
}
