using UnitConversion.Domain.Entities;
using UnitConversion.Domain.Enums;

namespace UnitConversion.Domain.Strategies;

public interface IConversionStrategy
{
    UnitCategory Category { get; }

    decimal Convert(decimal value, UnitDefinition fromUnit, UnitDefinition toUnit);
}

