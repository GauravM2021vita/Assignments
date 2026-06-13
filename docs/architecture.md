# Architecture

## Layers

`UnitConversion.Api` contains versioned controllers, authentication configuration, Swagger setup, rate limiting, middleware, and application startup wiring.

`UnitConversion.Application` contains MediatR queries, handlers, DTOs, FluentValidation validators, and the validation pipeline behavior.

`UnitConversion.Domain` contains the core vocabulary: unit categories, unit definitions, repository contracts, conversion strategy contracts, and domain exceptions.

`UnitConversion.Infrastructure` contains in-memory unit data, repository implementation, concrete conversion strategies, and the conversion strategy factory.

## Versioning Model

Version 1 remains available under `/api/v1` and is protected with the original `X-API-KEY` contract. This keeps existing service-to-service consumers working without a migration.

Version 2 is available under `/api/v2` and is protected with JWT Bearer authentication. Clients call `/api/v2/auth/login`, receive a signed token, and send it as `Authorization: Bearer <token>` for protected v2 endpoints.

Both versions call the same Application-layer queries and handlers. That keeps conversion behavior consistent while allowing each version to evolve its HTTP and authentication contract independently.

## Request Flow

1. v1 requests authenticate through the API-key authentication scheme.
2. v2 requests authenticate through the JWT Bearer authentication scheme.
3. Controllers translate HTTP requests into MediatR queries.
4. FluentValidation runs through the MediatR pipeline.
5. Query handlers load unit metadata through `IUnitRepository`.
6. `IConversionStrategyFactory` resolves the correct strategy for the category.
7. The handler returns a DTO to the controller.
8. Global exception middleware converts validation and domain errors to `ProblemDetails`.

## Adding a Unit

For an existing linear category, add a `UnitDefinition` in `InMemoryUnitRepository` with the factor to the category base unit. No controller, handler, or strategy code should change.

For temperature, add the unit metadata and extend `TemperatureConversionStrategy` with the source/target formulas.

## Adding a Category

1. Add the category to `UnitCategory`.
2. Add unit metadata through the repository.
3. Implement `IConversionStrategy` for the category.
4. Register the strategy in `Infrastructure.DependencyInjection`.
5. Add tests for normal and boundary conversions.

The public conversion shape remains unchanged because callers already supply `category`, `fromUnit`, `toUnit`, and `value`.

## Adding a Future API Version

Add new controllers under a new route prefix such as `/api/v3`, choose the authentication scheme for that version, and keep shared business behavior in the Application layer. Avoid duplicating conversion logic in controllers.

