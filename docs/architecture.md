# Architecture

## Layers

`UnitConversion.Api` contains controllers, middleware, Swagger setup, rate limiting, API key enforcement, and application startup wiring.

`UnitConversion.Application` contains MediatR queries, handlers, DTOs, FluentValidation validators, and the validation pipeline behavior.

`UnitConversion.Domain` contains the core vocabulary: unit categories, unit definitions, repository contracts, conversion strategy contracts, and domain exceptions.

`UnitConversion.Infrastructure` contains in-memory unit data, repository implementation, concrete conversion strategies, and the conversion strategy factory.

## Request Flow

1. API key middleware validates `X-API-KEY`.
2. Controllers translate HTTP requests into MediatR queries.
3. FluentValidation runs through the MediatR pipeline.
4. Query handlers load unit metadata through `IUnitRepository`.
5. `IConversionStrategyFactory` resolves the correct strategy for the category.
6. The handler returns a DTO to the controller.
7. Global exception middleware converts validation and domain errors to `ProblemDetails`.

## Adding a Unit

For an existing linear category, add a `UnitDefinition` in `InMemoryUnitRepository` with the factor to the category base unit. No controller, handler, or strategy code should change.

For temperature, add the unit metadata and extend `TemperatureConversionStrategy` with the source/target formulas.

## Adding a Category

1. Add the category to `UnitCategory`.
2. Add unit metadata through the repository.
3. Implement `IConversionStrategy` for the category.
4. Register the strategy in `Infrastructure.DependencyInjection`.
5. Add tests for normal and boundary conversions.

The public endpoint shape remains unchanged because callers already supply `category`, `fromUnit`, `toUnit`, and `value`.

