using FluentValidation;
using UnitConversion.Application.Common;
using UnitConversion.Domain.Repositories;

namespace UnitConversion.Application.Categories.Validators;

public sealed class GetUnitsByCategoryQueryValidator : AbstractValidator<GetUnitsByCategoryQuery>
{
    public GetUnitsByCategoryQueryValidator(IUnitRepository unitRepository)
    {
        RuleFor(query => query.Category)
            .NotEmpty()
            .Must(value => CategoryParser.TryParse(value, out _))
            .WithMessage("Category must be one of: Length, Temperature, Weight, Volume, Area, Speed.");

        RuleFor(query => query).CustomAsync(async (query, context, cancellationToken) =>
        {
            if (!CategoryParser.TryParse(query.Category, out var category))
            {
                return;
            }

            var units = await unitRepository.GetUnitsByCategoryAsync(category, cancellationToken);
            if (units.Count == 0)
            {
                context.AddFailure(nameof(query.Category), $"Category '{query.Category}' is not currently supported.");
            }
        });
    }
}
