using UnitConversion.Domain.Enums;

namespace UnitConversion.Domain.Entities;

public sealed record UnitDefinition(
    string Id,
    string Name,
    string Symbol,
    UnitCategory Category,
    decimal FactorToBase,
    decimal? MinimumValue = null)
{
    public bool IsBelowMinimum(decimal value) => MinimumValue.HasValue && value < MinimumValue.Value;
}

