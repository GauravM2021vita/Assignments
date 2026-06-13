using UnitConversion.Application.Conversions;
using UnitConversion.Application.Conversions.Validators;
using UnitConversion.Infrastructure.Repositories;

namespace UnitConversion.Application.UnitTests;

public sealed class ConvertUnitQueryValidatorTests
{
    private readonly ConvertUnitQueryValidator validator = new(new InMemoryUnitRepository());

    [Fact]
    public async Task Validator_accepts_supported_conversion()
    {
        var result = await validator.ValidateAsync(new ConvertUnitQuery("weight", "kg", "lb", 5m));

        Assert.True(result.IsValid);
    }

    [Fact]
    public async Task Validator_rejects_same_source_and_target_unit()
    {
        var result = await validator.ValidateAsync(new ConvertUnitQuery("length", "meter", "meter", 1m));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.ErrorMessage.Contains("must be different", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public async Task Validator_rejects_unsupported_unit()
    {
        var result = await validator.ValidateAsync(new ConvertUnitQuery("length", "meter", "parsec", 1m));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == "ToUnit");
    }

    [Fact]
    public async Task Validator_rejects_temperature_below_absolute_zero()
    {
        var result = await validator.ValidateAsync(new ConvertUnitQuery("temperature", "kelvin", "celsius", -1m));

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, error => error.PropertyName == "Value");
    }
}
