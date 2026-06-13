using UnitConversion.Domain.Entities;
using UnitConversion.Domain.Enums;

namespace UnitConversion.Domain.Repositories;

public interface IUnitRepository
{
    Task<IReadOnlyCollection<UnitCategory>> GetCategoriesAsync(CancellationToken cancellationToken);

    Task<IReadOnlyCollection<UnitDefinition>> GetUnitsByCategoryAsync(
        UnitCategory category,
        CancellationToken cancellationToken);

    Task<UnitDefinition?> GetUnitAsync(
        UnitCategory category,
        string unitIdOrSymbol,
        CancellationToken cancellationToken);
}
