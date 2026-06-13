using UnitConversion.Domain.Enums;

namespace UnitConversion.Domain.Strategies;

public interface IConversionStrategyFactory
{
    IConversionStrategy GetStrategy(UnitCategory category);
}

