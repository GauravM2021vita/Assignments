using FluentValidation;
using UnitConversion.Application.Common;
using UnitConversion.Domain.Repositories;

namespace UnitConversion.Application.Conversions.Validators;

public sealed class ConvertUnitQueryValidator : AbstractValidator<ConvertUnitQuery>
{
    public ConvertUnitQueryValidator(IUnitRepository unitRepository)
    {
        RuleFor(query => query.Category)
            .NotEmpty()
            .Must(value => CategoryParser.TryParse(value, out _))
            .WithMessage("Category must be one of: Length, Temperature, Weight, Volume, Area, Speed.");

        RuleFor(query => query.FromUnit).NotEmpty().MaximumLength(64);
        RuleFor(query => query.ToUnit).NotEmpty().MaximumLength(64);
        RuleFor(query => query.Value)
            .InclusiveBetween(-1_000_000_000m, 1_000_000_000m);

        RuleFor(query => query)
            .Must(query => !string.Equals(query.FromUnit?.Trim(), query.ToUnit?.Trim(), StringComparison.OrdinalIgnoreCase))
            .WithMessage("Source and target units must be different.");

        RuleFor(query => query).CustomAsync(async (query, context, cancellationToken) =>
        {
            if (!CategoryParser.TryParse(query.Category, out var category))
            {
                return;
            }

            var fromUnit = await unitRepository.GetUnitAsync(category, query.FromUnit, cancellationToken);
            var toUnit = await unitRepository.GetUnitAsync(category, query.ToUnit, cancellationToken);

            if (fromUnit is null)
            {
                context.AddFailure(nameof(query.FromUnit), $"Unsupported source unit '{query.FromUnit}' for category '{category}'.");
                return;
            }

            if (toUnit is null)
            {
                context.AddFailure(nameof(query.ToUnit), $"Unsupported target unit '{query.ToUnit}' for category '{category}'.");
                return;
            }

            if (fromUnit.IsBelowMinimum(query.Value))
            {
                context.AddFailure(nameof(query.Value), $"Value cannot be below {fromUnit.MinimumValue} {fromUnit.Symbol}.");
            }
        });
    }
}

