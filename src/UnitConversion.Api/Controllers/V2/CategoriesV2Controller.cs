using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UnitConversion.Application.Categories;
using UnitConversion.Application.Categories.Dtos;

namespace UnitConversion.Api.Controllers.V2;

/// <summary>
/// Exposes JWT-protected category and unit metadata for version 2 clients.
/// </summary>
[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[Route("api/v2/categories")]
[Tags("V2 Categories", "V2 Units")]
public sealed class CategoriesV2Controller(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Lists the supported conversion categories.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyCollection<CategoryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyCollection<CategoryDto>>> GetCategories(CancellationToken cancellationToken)
    {
        var categories = await mediator.Send(new GetCategoriesQuery(), cancellationToken);
        return Ok(categories);
    }

    /// <summary>
    /// Lists supported units for a category.
    /// </summary>
    [HttpGet("{category}/units")]
    [ProducesResponseType(typeof(IReadOnlyCollection<UnitDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<IReadOnlyCollection<UnitDto>>> GetUnits(
        string category,
        CancellationToken cancellationToken)
    {
        var units = await mediator.Send(new GetUnitsByCategoryQuery(category), cancellationToken);
        return Ok(units);
    }
}
