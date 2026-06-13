using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UnitConversion.Api.Authentication;
using UnitConversion.Application.Categories;
using UnitConversion.Application.Categories.Dtos;

namespace UnitConversion.Api.Controllers;

/// <summary>
/// Exposes supported unit categories and unit metadata.
/// </summary>
[ApiController]
[Authorize(AuthenticationSchemes = ApiKeyAuthenticationDefaults.AuthenticationScheme)]
[Route("api/v1/categories")]
[Tags("V1 Categories", "V1 Units")]
public sealed class CategoriesController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Lists the supported conversion categories.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<CategoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyCollection<CategoryDto>>> GetCategories(CancellationToken cancellationToken)
    {
        var categories = await mediator.Send(new GetCategoriesQuery(), cancellationToken);
        return Ok(categories);
    }

    /// <summary>
    /// Lists supported units for a category.
    /// </summary>
    /// <param name="category">Category name, for example length, temperature, or weight.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    [HttpGet("{category}/units")]
    [ProducesResponseType(typeof(IReadOnlyCollection<UnitDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyCollection<UnitDto>>> GetUnits(
        string category,
        CancellationToken cancellationToken)
    {
        var units = await mediator.Send(new GetUnitsByCategoryQuery(category), cancellationToken);
        return Ok(units);
    }
}
