using UnitConversion.Domain.Entities;
using UnitConversion.Domain.Enums;
using UnitConversion.Domain.Exceptions;
using UnitConversion.Domain.Strategies;

namespace UnitConversion.Infrastructure.Strategies;

public sealed class TemperatureConversionStrategy : IConversionStrategy
{
    public UnitCategory Category => UnitCategory.Temperature;

    public decimal Convert(decimal value, UnitDefinition fromUnit, UnitDefinition toUnit)
    {
        if (fromUnit.Category != UnitCategory.Temperature || toUnit.Category != UnitCategory.Temperature)
        {
            throw new UnsupportedConversionException("Temperature conversions require temperature units.");
        }

        var celsius = ToCelsius(value, fromUnit.Id);
        return FromCelsius(celsius, toUnit.Id);
    }

    private static decimal ToCelsius(decimal value, string unitId) =>
        unitId.ToLowerInvariant() switch
        {
            "celsius" => value,
            "fahrenheit" => (value - 32m) * 5m / 9m,
            "kelvin" => value - 273.15m,
            _ => throw new UnsupportedConversionException($"Unsupported temperature source unit '{unitId}'.")
        };

    private static decimal FromCelsius(decimal celsius, string unitId) =>
        unitId.ToLowerInvariant() switch
        {
            "celsius" => celsius,
            "fahrenheit" => celsius * 9m / 5m + 32m,
            "kelvin" => celsius + 273.15m,
            _ => throw new UnsupportedConversionException($"Unsupported temperature target unit '{unitId}'.")
        };
}

