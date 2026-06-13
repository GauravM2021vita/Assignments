using MediatR;
using UnitConversion.Application.Categories.Dtos;

namespace UnitConversion.Application.Categories;

public sealed record GetUnitsByCategoryQuery(string Category) : IRequest<IReadOnlyCollection<UnitDto>>;

