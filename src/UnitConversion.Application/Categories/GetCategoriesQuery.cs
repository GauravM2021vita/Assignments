using MediatR;
using UnitConversion.Application.Categories.Dtos;

namespace UnitConversion.Application.Categories;

public sealed record GetCategoriesQuery : IRequest<IReadOnlyCollection<CategoryDto>>;

