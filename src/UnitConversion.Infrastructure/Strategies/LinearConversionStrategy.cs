using UnitConversion.Domain.Entities;
using UnitConversion.Domain.Enums;
using UnitConversion.Domain.Exceptions;
using UnitConversion.Domain.Strategies;

namespace UnitConversion.Infrastructure.Strategies;

public sealed class LinearConversionStrategy(UnitCategory category) : IConversionStrategy
{
    public UnitCategory Category { get; } = category;

    public decimal Convert(decimal value, UnitDefinition fromUnit, UnitDefinition toUnit)
    {
        if (fromUnit.Category != Category || toUnit.Category != Category)
        {
            throw new UnsupportedConversionException("The selected units do not match the conversion strategy.");
        }

        var baseValue = value * fromUnit.FactorToBase;
        return baseValue / toUnit.FactorToBase;
    }
}

