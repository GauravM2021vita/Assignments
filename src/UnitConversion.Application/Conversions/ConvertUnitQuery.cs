using MediatR;
using UnitConversion.Application.Conversions.Dtos;

namespace UnitConversion.Application.Conversions;

public sealed record ConvertUnitQuery(
    string Category,
    string FromUnit,
    string ToUnit,
    decimal Value) : IRequest<ConvertUnitResponse>;

