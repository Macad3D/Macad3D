using System;
using System.Globalization;
using Macad.Common.Serialization;

namespace Macad.Common;

/// <summary>
/// What a displayed or typed number means. It decides the unit, the resolution and whether the Scale applies.
/// </summary>
public enum QuantityKind
{
    /// <summary>A length of the model's geometry. Shown at model or original size.</summary>
    ScalableLength,
    /// <summary>A length that has no original, like a font size on a drawing. Always at model size, in mm or inches (see <see cref="QuantityFormatter.FixedLengthSettings"/>).</summary>
    FixedLength,
    /// <summary>An angle in degrees. Never scaled.</summary>
    Angle,
    Percent,
    Count,
    DotsPerInch,
    Seconds,
    Pixels
}

//--------------------------------------------------------------------------------------------------

public enum LengthUnit
{
    Millimeter,
    Meter,
    Inch,
    /// <summary>Feet and inches, like 12' 6 1/4". Values without a unit are inches.</summary>
    FootInch,
    Centimeter
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// Whether scalable lengths are shown at model size or original size.
/// </summary>
public enum DisplayMode
{
    Model,
    Original
}

//--------------------------------------------------------------------------------------------------

public enum ResolutionKind
{
    /// <summary>A decimal step in the unit, like 0.01 mm or 0.5".</summary>
    Decimal,
    /// <summary>A fraction of an inch, like 1/16".</summary>
    Fraction,
    /// <summary>Whole feet, only for <see cref="LengthUnit.FootInch"/>.</summary>
    Foot,
    /// <summary>Derived from the model resolution and the Scale. Only for original sizes.</summary>
    Auto
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// The step a displayed value is rounded to. It also determines how many decimals are shown.
/// </summary>
[SerializeType]
public readonly struct Resolution : IEquatable<Resolution>
{
    [SerializeMember]
    public ResolutionKind Kind { get; private init; }

    /// <summary>The step in the unit of the length (inches for inch and feet-inch). Only for <see cref="ResolutionKind.Decimal"/>.</summary>
    [SerializeMember]
    public double Step { get; private init; }

    /// <summary>The denominator of the inch fraction. Only for <see cref="ResolutionKind.Fraction"/>.</summary>
    [SerializeMember]
    public int Denominator { get; private init; }

    //--------------------------------------------------------------------------------------------------

    Resolution(ResolutionKind kind, double step, int denominator)
    {
        Kind = kind;
        Step = step;
        Denominator = denominator;
    }

    //--------------------------------------------------------------------------------------------------

    public static Resolution Decimal(double step)
    {
        if (!(step > 0) || double.IsInfinity(step))
            throw new ArgumentOutOfRangeException(nameof(step), "The step must be a positive number.");
        return new Resolution(ResolutionKind.Decimal, step, 0);
    }

    public static Resolution Fraction(int denominator)
    {
        if (denominator < 1)
            throw new ArgumentOutOfRangeException(nameof(denominator), "The denominator must be at least 1.");
        return new Resolution(ResolutionKind.Fraction, 0, denominator);
    }

    public static Resolution Foot { get; } = new(ResolutionKind.Foot, 0, 0);

    public static Resolution Auto { get; } = new(ResolutionKind.Auto, 0, 0);

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// False if the values can't come from the factory methods, e.g. after reading a damaged file.
    /// </summary>
    public bool IsValid
    {
        get
        {
            return Kind switch
            {
                ResolutionKind.Decimal => Step > 0 && !double.IsInfinity(Step) && Denominator == 0,
                ResolutionKind.Fraction => Denominator >= 1 && Step == 0,
                ResolutionKind.Foot => Step == 0 && Denominator == 0,
                ResolutionKind.Auto => Step == 0 && Denominator == 0,
                _ => false
            };
        }
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The step as a decimal, in the unit of the length (inches for inch and feet-inch).
    /// </summary>
    internal decimal StepInUnit
    {
        get
        {
            return Kind switch
            {
                ResolutionKind.Decimal => (decimal)Step,
                ResolutionKind.Fraction => 1m / Denominator,
                ResolutionKind.Foot => 12m,
                ResolutionKind.Auto => throw new InvalidOperationException("An Auto resolution has no step."),
                _ => throw new NotImplementedException("Unknown resolution kind: " + Kind)
            };
        }
    }

    //--------------------------------------------------------------------------------------------------

    public bool Equals(Resolution other)
    {
        return Kind == other.Kind && Step.Equals(other.Step) && Denominator == other.Denominator;
    }

    public override bool Equals(object obj)
    {
        return obj is Resolution other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine((int)Kind, Step, Denominator);
    }

    public static bool operator ==(Resolution left, Resolution right) => left.Equals(right);
    public static bool operator !=(Resolution left, Resolution right) => !left.Equals(right);

    public override string ToString()
    {
        return Kind switch
        {
            ResolutionKind.Decimal => Step.ToString(CultureInfo.InvariantCulture),
            ResolutionKind.Fraction => $"1/{Denominator}\"",
            ResolutionKind.Foot => "1'",
            ResolutionKind.Auto => "Auto",
            _ => Kind.ToString() // ToString must not throw (CA1065)
        };
    }
}

//--------------------------------------------------------------------------------------------------

/// <summary>
/// The unit and resolution used for one kind of size (model or original): a length group.
/// </summary>
[SerializeType]
public sealed record LengthSettings
{
    [SerializeMember]
    public LengthUnit Unit { get; private init; }

    [SerializeMember]
    public Resolution Resolution { get; private init; }

    //--------------------------------------------------------------------------------------------------

    public LengthSettings(LengthUnit unit, Resolution resolution)
    {
        Unit = unit;
        Resolution = resolution;
    }

    LengthSettings()
    {
        // Used by the serializer
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// True if the resolution fits the unit and is not Auto. Every unit can be used for model sizes.
    /// </summary>
    public bool IsValidForModelSize => _IsResolutionValidForUnit(false);

    /// <summary>
    /// True if the resolution fits the unit or is Auto. Every unit can be used for original sizes.
    /// </summary>
    public bool IsValidForOriginalSize => _IsResolutionValidForUnit(true);

    bool _IsResolutionValidForUnit(bool allowAuto)
    {
        if (!Resolution.IsValid)
            return false;

        return Resolution.Kind switch
        {
            ResolutionKind.Decimal => true,
            ResolutionKind.Fraction => Unit is LengthUnit.Inch or LengthUnit.FootInch,
            ResolutionKind.Foot => Unit == LengthUnit.FootInch,
            ResolutionKind.Auto => allowAuto,
            _ => false
        };
    }

    //--------------------------------------------------------------------------------------------------

    /// <summary>
    /// The resolution a length group gets when its unit is chosen: 0.01 mm, 0.001 cm, 0.0001 m or 1/64".
    /// </summary>
    public static Resolution DefaultResolution(LengthUnit unit)
    {
        return unit switch
        {
            LengthUnit.Millimeter => Resolution.Decimal(0.01),
            LengthUnit.Centimeter => Resolution.Decimal(0.001),
            LengthUnit.Meter => Resolution.Decimal(0.0001),
            LengthUnit.Inch => Resolution.Fraction(64),
            LengthUnit.FootInch => Resolution.Fraction(64),
            _ => throw new NotImplementedException("Unknown length unit: " + unit)
        };
    }
}
