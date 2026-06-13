using UnitConversion.Application.Conversions;
using UnitConversion.Infrastructure.Repositories;
using UnitConversion.Infrastructure.Strategies;

namespace UnitConversion.Application.UnitTests;

public sealed class ConvertUnitQueryHandlerTests
{
    [Fact]
    public async Task Handler_converts_length_units()
    {
        var repository = new InMemoryUnitRepository();
        var factory = new ConversionStrategyFactory(
        [
            new LinearConversionStrategy(UnitConversion.Domain.Enums.UnitCategory.Length),
            new LinearConversionStrategy(UnitConversion.Domain.Enums.UnitCategory.Weight),
            new TemperatureConversionStrategy()
        ]);
        var handler = new ConvertUnitQueryHandler(repository, factory);

        var response = await handler.Handle(
            new ConvertUnitQuery("length", "meter", "foot", 2m),
            CancellationToken.None);

        Assert.Equal("Length", response.Category);
        Assert.Equal("meter", response.FromUnit);
        Assert.Equal("foot", response.ToUnit);
        Assert.Equal(6.56168m, response.ConvertedValue, 5);
    }

    [Fact]
    public async Task Handler_converts_temperature_units()
    {
        var repository = new InMemoryUnitRepository();
        var factory = new ConversionStrategyFactory(
        [
            new LinearConversionStrategy(UnitConversion.Domain.Enums.UnitCategory.Length),
            new LinearConversionStrategy(UnitConversion.Domain.Enums.UnitCategory.Weight),
            new TemperatureConversionStrategy()
        ]);
        var handler = new ConvertUnitQueryHandler(repository, factory);

        var response = await handler.Handle(
            new ConvertUnitQuery("temperature", "fahrenheit", "celsius", 32m),
            CancellationToken.None);

        Assert.Equal(0m, response.ConvertedValue);
    }
}

