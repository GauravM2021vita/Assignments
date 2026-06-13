using MediatR;
using UnitConversion.Application.Categories.Dtos;
using UnitConversion.Application.Common;
using UnitConversion.Domain.Exceptions;
using UnitConversion.Domain.Repositories;

namespace UnitConversion.Application.Categories;

public sealed class GetUnitsByCategoryQueryHandler(IUnitRepository unitRepository)
    : IRequestHandler<GetUnitsByCategoryQuery, IReadOnlyCollection<UnitDto>>
{
    public async Task<IReadOnlyCollection<UnitDto>> Handle(
        GetUnitsByCategoryQuery request,
        CancellationToken cancellationToken)
    {
        if (!CategoryParser.TryParse(request.Category, out var category))
        {
            throw new UnsupportedConversionException($"Unsupported category '{request.Category}'.");
        }

        var units = await unitRepository.GetUnitsByCategoryAsync(category, cancellationToken);

        return units
            .Select(unit => new UnitDto(unit.Id, unit.Name, unit.Symbol, unit.Category.ToString()))
            .ToArray();
    }
}

