# Unit Conversion API

ASP.NET Core Web API for converting numeric values between units of measurement. The implementation targets .NET 8 and uses Clean Architecture, CQRS with MediatR, FluentValidation, strategy/factory/repository patterns, versioned authentication, rate limiting, Swagger, structured logging, and automated tests.

## API Versions

This repository now supports two API versions side by side:

- **Version 1**: `/api/v1/...` keeps the original API-key authentication flow for existing callers.
- **Version 2**: `/api/v2/...` adds JWT authentication for newer clients and the Angular SPA work.

Both versions expose the same conversion and metadata capabilities. Use v1 when you need the original simple service-to-service contract. Use v2 when you want login, token expiry, and Bearer-token authorization.

## Run Locally

Prerequisites:

- .NET SDK 8 or newer
- ASP.NET Core runtime 8 for production-like execution. This repo also sets `RollForward=Major` so it can run on newer local runtimes such as .NET 10.

Commands:

```powershell
dotnet restore UnitConversionApi.sln
dotnet build UnitConversionApi.sln
dotnet test UnitConversionApi.sln
dotnet run --project src/UnitConversion.Api/UnitConversion.Api.csproj
```

Swagger UI is available at `/swagger` in Development.

## Version 1 Usage: API Key

The local v1 API key is configured in `src/UnitConversion.Api/appsettings.json`:

```text
X-API-KEY: local-dev-api-key
```

Override it for real environments with user secrets or environment configuration:

```powershell
dotnet user-secrets set "ApiKey:Key" "your-secret-key" --project src/UnitConversion.Api/UnitConversion.Api.csproj
```

V1 endpoints:

- `POST /api/v1/conversions/convert`
- `GET /api/v1/categories`
- `GET /api/v1/categories/{category}/units`

## Version 2 Usage: JWT

V2 clients first log in to obtain a JWT:

```http
POST /api/v2/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "Password123!"
}
```

Use the returned token on v2 requests:

```text
Authorization: Bearer <accessToken>
```

V2 endpoints:

- `POST /api/v2/auth/login`
- `POST /api/v2/conversions/convert`
- `GET /api/v2/categories`
- `GET /api/v2/categories/{category}/units`

JWT settings are configured under `Jwt` in `appsettings.json`. Override `Jwt:SigningKey`, `Jwt:Issuer`, `Jwt:Audience`, and `Jwt:ExpiryMinutes` with user secrets or environment-specific configuration outside local development.

## Conversion Request

The conversion payload is the same for v1 and v2:

```json
{
  "category": "length",
  "fromUnit": "meter",
  "toUnit": "foot",
  "value": 1
}
```

## Supported Units

Length: meter, kilometer, centimeter, millimeter, foot, inch, mile.

Temperature: celsius, fahrenheit, kelvin.

Weight: kilogram, gram, milligram, pound, ounce.

## Design Notes

The solution is split into `Api`, `Application`, `Domain`, and `Infrastructure` projects. Unit metadata is hardcoded in an in-memory repository for this version, but consumers depend on `IUnitRepository`, so EF Core or another data source can be swapped in later.

V1 and v2 share the same application handlers and conversion logic. Only the presentation/authentication contract differs: v1 uses API-key auth, while v2 uses JWT Bearer auth.

Conversion logic is selected through `IConversionStrategyFactory`. Linear categories such as length and weight use a reusable linear strategy. Temperature uses a dedicated strategy because its formulas are offset-based.

Validation runs through a MediatR pipeline behavior, keeping controllers thin and making handler behavior testable.

See [docs/architecture.md](docs/architecture.md) for more detail.

