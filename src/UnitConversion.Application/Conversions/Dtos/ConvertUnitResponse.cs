namespace UnitConversion.Application.Conversions.Dtos;

public sealed record ConvertUnitResponse(
    string Category,
    string FromUnit,
    string ToUnit,
    decimal InputValue,
    decimal ConvertedValue,
    string TargetSymbol);

