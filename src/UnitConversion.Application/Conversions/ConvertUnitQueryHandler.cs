using MediatR;
using UnitConversion.Application.Common;
using UnitConversion.Application.Conversions.Dtos;
using UnitConversion.Domain.Exceptions;
using UnitConversion.Domain.Repositories;
using UnitConversion.Domain.Strategies;

namespace UnitConversion.Application.Conversions;

public sealed class ConvertUnitQueryHandler(
    IUnitRepository unitRepository,
    IConversionStrategyFactory conversionStrategyFactory)
    : IRequestHandler<ConvertUnitQuery, ConvertUnitResponse>
{
    public async Task<ConvertUnitResponse> Handle(ConvertUnitQuery request, CancellationToken cancellationToken)
    {
        if (!CategoryParser.TryParse(request.Category, out var category))
        {
            throw new UnsupportedConversionException($"Unsupported category '{request.Category}'.");
        }

        var fromUnit = await unitRepository.GetUnitAsync(category, request.FromUnit, cancellationToken)
            ?? throw new UnsupportedConversionException($"Unsupported source unit '{request.FromUnit}' for category '{category}'.");

        var toUnit = await unitRepository.GetUnitAsync(category, request.ToUnit, cancellationToken)
            ?? throw new UnsupportedConversionException($"Unsupported target unit '{request.ToUnit}' for category '{category}'.");

        var strategy = conversionStrategyFactory.GetStrategy(category);
        var convertedValue = strategy.Convert(request.Value, fromUnit, toUnit);

        return new ConvertUnitResponse(
            category.ToString(),
            fromUnit.Id,
            toUnit.Id,
            request.Value,
            convertedValue,
            toUnit.Symbol);
    }
}

