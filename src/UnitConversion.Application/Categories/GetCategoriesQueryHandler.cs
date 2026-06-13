using MediatR;
using UnitConversion.Application.Categories.Dtos;
using UnitConversion.Domain.Repositories;

namespace UnitConversion.Application.Categories;

public sealed class GetCategoriesQueryHandler(IUnitRepository unitRepository)
    : IRequestHandler<GetCategoriesQuery, IReadOnlyCollection<CategoryDto>>
{
    public async Task<IReadOnlyCollection<CategoryDto>> Handle(
        GetCategoriesQuery request,
        CancellationToken cancellationToken)
    {
        var categories = await unitRepository.GetCategoriesAsync(cancellationToken);

        return categories
            .Select(category => new CategoryDto(category.ToString(), category.ToString().ToLowerInvariant()))
            .ToArray();
    }
}

