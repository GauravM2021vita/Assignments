using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using UnitConversion.Api.Options;

namespace UnitConversion.Api.Controllers;

/// <summary>
/// Issues JWT access tokens for demo users.
/// </summary>
[ApiController]
[Route("api/v2/auth")]
[Tags("V2 Authentication")]
public sealed class AuthController(IOptions<JwtOptions> jwtOptions) : ControllerBase
{
    private static readonly IReadOnlyDictionary<string, string> DemoUsers =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["admin"] = "Password123!"
        };

    /// <summary>
    /// Authenticates a demo user and returns a JWT access token.
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized)]
    public ActionResult<LoginResponse> Login([FromBody] LoginRequest request)
    {
        if (!DemoUsers.TryGetValue(request.Username.Trim(), out var password) ||
            !string.Equals(password, request.Password, StringComparison.Ordinal))
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Invalid credentials",
                Detail = "The supplied username or password is incorrect."
            });
        }

        var options = jwtOptions.Value;
        var expiresAt = DateTimeOffset.UtcNow.AddMinutes(options.ExpiryMinutes);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, request.Username.Trim()),
            new Claim(JwtRegisteredClaimNames.UniqueName, request.Username.Trim()),
            new Claim(ClaimTypes.Name, request.Username.Trim())
        };

        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(options.SigningKey)),
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: options.Issuer,
            audience: options.Audience,
            claims: claims,
            expires: expiresAt.UtcDateTime,
            signingCredentials: credentials);

        return Ok(new LoginResponse(
            new JwtSecurityTokenHandler().WriteToken(token),
            expiresAt,
            request.Username.Trim()));
    }
}

public sealed record LoginRequest(string Username, string Password);

public sealed record LoginResponse(string AccessToken, DateTimeOffset ExpiresAt, string Username);
