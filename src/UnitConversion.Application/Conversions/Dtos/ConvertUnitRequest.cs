namespace UnitConversion.Application.Conversions.Dtos;

public sealed record ConvertUnitRequest(
    string Category,
    string FromUnit,
    string ToUnit,
    decimal Value);

