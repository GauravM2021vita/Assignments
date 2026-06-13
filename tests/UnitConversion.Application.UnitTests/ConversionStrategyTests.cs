using UnitConversion.Domain.Entities;
using UnitConversion.Domain.Enums;
using UnitConversion.Domain.Exceptions;
using UnitConversion.Infrastructure.Strategies;

namespace UnitConversion.Application.UnitTests;

public sealed class ConversionStrategyTests
{
    [Fact]
    public void Linear_strategy_converts_meters_to_feet()
    {
        var strategy = new LinearConversionStrategy(UnitCategory.Length);
        var meter = new UnitDefinition("meter", "Meter", "m", UnitCategory.Length, 1m);
        var foot = new UnitDefinition("foot", "Foot", "ft", UnitCategory.Length, 0.3048m);

        var result = strategy.Convert(1m, meter, foot);

        Assert.Equal(3.28084m, result, 5);
    }

    [Fact]
    public void Linear_strategy_converts_kilograms_to_pounds()
    {
        var strategy = new LinearConversionStrategy(UnitCategory.Weight);
        var kilogram = new UnitDefinition("kilogram", "Kilogram", "kg", UnitCategory.Weight, 1m);
        var pound = new UnitDefinition("pound", "Pound", "lb", UnitCategory.Weight, 0.45359237m);

        var result = strategy.Convert(10m, kilogram, pound);

        Assert.Equal(22.04623m, result, 5);
    }

    [Fact]
    public void Temperature_strategy_converts_celsius_to_fahrenheit()
    {
        var strategy = new TemperatureConversionStrategy();
        var celsius = new UnitDefinition("celsius", "Celsius", "C", UnitCategory.Temperature, 1m, -273.15m);
        var fahrenheit = new UnitDefinition("fahrenheit", "Fahrenheit", "F", UnitCategory.Temperature, 1m, -459.67m);

        var result = strategy.Convert(100m, celsius, fahrenheit);

        Assert.Equal(212m, result);
    }

    [Fact]
    public void Temperature_strategy_converts_absolute_zero_to_kelvin_boundary()
    {
        var strategy = new TemperatureConversionStrategy();
        var celsius = new UnitDefinition("celsius", "Celsius", "C", UnitCategory.Temperature, 1m, -273.15m);
        var kelvin = new UnitDefinition("kelvin", "Kelvin", "K", UnitCategory.Temperature, 1m, 0m);

        var result = strategy.Convert(-273.15m, celsius, kelvin);

        Assert.Equal(0m, result);
    }

    [Fact]
    public void Linear_strategy_rejects_units_from_other_categories()
    {
        var strategy = new LinearConversionStrategy(UnitCategory.Length);
        var meter = new UnitDefinition("meter", "Meter", "m", UnitCategory.Length, 1m);
        var kilogram = new UnitDefinition("kilogram", "Kilogram", "kg", UnitCategory.Weight, 1m);

        Assert.Throws<UnsupportedConversionException>(() => strategy.Convert(1m, meter, kilogram));
    }
}

