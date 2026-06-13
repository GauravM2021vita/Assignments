using UnitConversion.Domain.Entities;
using UnitConversion.Domain.Enums;
using UnitConversion.Domain.Repositories;

namespace UnitConversion.Infrastructure.Repositories;

public sealed class InMemoryUnitRepository : IUnitRepository
{
    private static readonly IReadOnlyCollection<UnitDefinition> Units =
    [
        new("meter", "Meter", "m", UnitCategory.Length, 1m),
        new("kilometer", "Kilometer", "km", UnitCategory.Length, 1000m),
        new("centimeter", "Centimeter", "cm", UnitCategory.Length, 0.01m),
        new("millimeter", "Millimeter", "mm", UnitCategory.Length, 0.001m),
        new("foot", "Foot", "ft", UnitCategory.Length, 0.3048m),
        new("inch", "Inch", "in", UnitCategory.Length, 0.0254m),
        new("mile", "Mile", "mi", UnitCategory.Length, 1609.344m),
        new("celsius", "Celsius", "C", UnitCategory.Temperature, 1m, -273.15m),
        new("fahrenheit", "Fahrenheit", "F", UnitCategory.Temperature, 1m, -459.67m),
        new("kelvin", "Kelvin", "K", UnitCategory.Temperature, 1m, 0m),
        new("kilogram", "Kilogram", "kg", UnitCategory.Weight, 1m, 0m),
        new("gram", "Gram", "g", UnitCategory.Weight, 0.001m, 0m),
        new("milligram", "Milligram", "mg", UnitCategory.Weight, 0.000001m, 0m),
        new("pound", "Pound", "lb", UnitCategory.Weight, 0.45359237m, 0m),
        new("ounce", "Ounce", "oz", UnitCategory.Weight, 0.028349523125m, 0m)
    ];

    public Task<IReadOnlyCollection<UnitCategory>> GetCategoriesAsync(CancellationToken cancellationToken)
    {
        IReadOnlyCollection<UnitCategory> categories = Units
            .Select(unit => unit.Category)
            .Distinct()
            .OrderBy(category => category)
            .ToArray();

        return Task.FromResult(categories);
    }

    public Task<IReadOnlyCollection<UnitDefinition>> GetUnitsByCategoryAsync(
        UnitCategory category,
        CancellationToken cancellationToken)
    {
        IReadOnlyCollection<UnitDefinition> units = Units
            .Where(unit => unit.Category == category)
            .OrderBy(unit => unit.Name)
            .ToArray();

        return Task.FromResult(units);
    }

    public Task<UnitDefinition?> GetUnitAsync(
        UnitCategory category,
        string unitIdOrSymbol,
        CancellationToken cancellationToken)
    {
        var normalizedUnit = unitIdOrSymbol.Trim();

        var unit = Units.FirstOrDefault(candidate =>
            candidate.Category == category &&
            (candidate.Id.Equals(normalizedUnit, StringComparison.OrdinalIgnoreCase) ||
             candidate.Symbol.Equals(normalizedUnit, StringComparison.OrdinalIgnoreCase)));

        return Task.FromResult(unit);
    }
}

