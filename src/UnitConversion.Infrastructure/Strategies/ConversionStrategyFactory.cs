using UnitConversion.Domain.Enums;
using UnitConversion.Domain.Exceptions;
using UnitConversion.Domain.Strategies;

namespace UnitConversion.Infrastructure.Strategies;

public sealed class ConversionStrategyFactory : IConversionStrategyFactory
{
    private readonly IReadOnlyDictionary<UnitCategory, IConversionStrategy> strategies;

    public ConversionStrategyFactory(IEnumerable<IConversionStrategy> strategies)
    {
        this.strategies = strategies.ToDictionary(strategy => strategy.Category);
    }

    public IConversionStrategy GetStrategy(UnitCategory category)
    {
        if (strategies.TryGetValue(category, out var strategy))
        {
            return strategy;
        }

        throw new UnsupportedConversionException($"No conversion strategy is registered for category '{category}'.");
    }
}
