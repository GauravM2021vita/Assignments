using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UnitConversion.Api.Authentication;
using UnitConversion.Application.Conversions;
using UnitConversion.Application.Conversions.Dtos;

namespace UnitConversion.Api.Controllers;

/// <summary>
/// Provides unit conversion operations.
/// </summary>
[ApiController]
[Authorize(AuthenticationSchemes = ApiKeyAuthenticationDefaults.AuthenticationScheme)]
[Route("api/v1/conversions")]
[Tags("V1 Conversions")]
public sealed class ConversionsController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Converts a numeric value from one unit to another within the same category.
    /// </summary>
    /// <param name="request">The conversion request.</param>
    /// <param name="cancellationToken">Request cancellation token.</param>
    /// <returns>The converted value and normalized unit identifiers.</returns>
    [HttpPost("convert")]
    [ProducesResponseType(typeof(ConvertUnitResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ConvertUnitResponse>> Convert(
        [FromBody] ConvertUnitRequest request,
        CancellationToken cancellationToken)
    {
        var response = await mediator.Send(
            new ConvertUnitQuery(request.Category, request.FromUnit, request.ToUnit, request.Value),
            cancellationToken);

        return Ok(response);
    }
}
