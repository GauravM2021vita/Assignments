# Unit Conversion API

ASP.NET Core Web API for converting numeric values between units of measurement. The implementation targets .NET 8 and uses Clean Architecture, CQRS with MediatR, FluentValidation, strategy/factory/repository patterns, API key authentication, rate limiting, Swagger, structured logging, and automated tests.

## Run locally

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

The local API key is configured in `src/UnitConversion.Api/appsettings.json`:

```text
X-API-KEY: local-dev-api-key
```

For a real environment, override it with user secrets or environment configuration:

```powershell
dotnet user-secrets set "ApiKey:Key" "your-secret-key" --project src/UnitConversion.Api/UnitConversion.Api.csproj
```

Swagger UI is available at `/swagger` in Development. Use the Swagger **Authorize** button and enter the configured API key.

## Endpoints

- `POST /api/v1/conversions/convert`
- `GET /api/v1/categories`
- `GET /api/v1/categories/{category}/units`

Example conversion request:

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

Conversion logic is selected through `IConversionStrategyFactory`. Linear categories such as length and weight use a reusable linear strategy. Temperature uses a dedicated strategy because its formulas are offset-based.

Validation runs through a MediatR pipeline behavior, keeping controllers thin and making handler behavior testable.

See [docs/architecture.md](docs/architecture.md) for more detail.

