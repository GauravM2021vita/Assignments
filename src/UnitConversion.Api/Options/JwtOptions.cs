namespace UnitConversion.Api.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = "UnitConversionApi";

    public string Audience { get; init; } = "UnitConversionClient";

    public string SigningKey { get; init; } = "local-development-signing-key-with-at-least-32-characters";

    public int ExpiryMinutes { get; init; } = 60;
}

