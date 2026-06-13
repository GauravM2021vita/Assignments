using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UnitConversion.Application.Conversions;
using UnitConversion.Application.Conversions.Dtos;

namespace UnitConversion.Api.Controllers.V2;

/// <summary>
/// Provides JWT-protected unit conversion operations for version 2 clients.
/// </summary>
[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
[Route("api/v2/conversions")]
[Tags("V2 Conversions")]
public sealed class ConversionsV2Controller(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Converts a numeric value from one unit to another within the same category.
    /// </summary>
    [HttpPost("convert")]
    [ProducesResponseType(typeof(ConvertUnitResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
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

