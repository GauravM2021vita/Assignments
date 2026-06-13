using Microsoft.Extensions.DependencyInjection;
using UnitConversion.Domain.Enums;
using UnitConversion.Domain.Repositories;
using UnitConversion.Domain.Strategies;
using UnitConversion.Infrastructure.Repositories;
using UnitConversion.Infrastructure.Strategies;

namespace UnitConversion.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IUnitRepository, InMemoryUnitRepository>();
        services.AddSingleton<IConversionStrategy>(_ => new LinearConversionStrategy(UnitCategory.Length));
        services.AddSingleton<IConversionStrategy>(_ => new LinearConversionStrategy(UnitCategory.Weight));
        services.AddSingleton<IConversionStrategy, TemperatureConversionStrategy>();
        services.AddSingleton<IConversionStrategyFactory, ConversionStrategyFactory>();

        return services;
    }
}

