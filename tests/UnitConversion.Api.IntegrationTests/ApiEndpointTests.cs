using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using UnitConversion.Application.Categories.Dtos;
using UnitConversion.Application.Conversions.Dtos;

namespace UnitConversion.Api.IntegrationTests;

public sealed class ApiEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private const string ApiKey = "integration-test-key";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private readonly WebApplicationFactory<Program> factory;

    public ApiEndpointTests(WebApplicationFactory<Program> factory)
    {
        this.factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, configuration) =>
            {
                configuration.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ApiKey:Key"] = ApiKey
                });
            });
        });
    }

    [Fact]
    public async Task Convert_returns_unauthorized_without_api_key()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/v1/conversions/convert",
            new ConvertUnitRequest("length", "meter", "foot", 1m));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Convert_returns_success_with_valid_api_key()
    {
        var client = CreateAuthorizedClient();

        var response = await client.PostAsJsonAsync(
            "/api/v1/conversions/convert",
            new ConvertUnitRequest("length", "meter", "foot", 1m));

        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadFromJsonAsync<ConvertUnitResponse>(JsonOptions);

        Assert.NotNull(content);
        Assert.Equal("Length", content.Category);
        Assert.Equal(3.28084m, content.ConvertedValue, 5);
    }

    [Fact]
    public async Task Convert_returns_bad_request_for_validation_failure()
    {
        var client = CreateAuthorizedClient();

        var response = await client.PostAsJsonAsync(
            "/api/v1/conversions/convert",
            new ConvertUnitRequest("temperature", "kelvin", "celsius", -1m));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Categories_returns_supported_categories()
    {
        var client = CreateAuthorizedClient();

        var response = await client.GetAsync("/api/v1/categories");

        response.EnsureSuccessStatusCode();
        var categories = await response.Content.ReadFromJsonAsync<IReadOnlyCollection<CategoryDto>>(JsonOptions);

        Assert.NotNull(categories);
        Assert.Contains(categories, category => category.Slug == "length");
        Assert.Contains(categories, category => category.Slug == "temperature");
        Assert.Contains(categories, category => category.Slug == "weight");
    }

    [Fact]
    public async Task Units_returns_supported_units_for_category()
    {
        var client = CreateAuthorizedClient();

        var response = await client.GetAsync("/api/v1/categories/length/units");

        response.EnsureSuccessStatusCode();
        var units = await response.Content.ReadFromJsonAsync<IReadOnlyCollection<UnitDto>>(JsonOptions);

        Assert.NotNull(units);
        Assert.Contains(units, unit => unit.Id == "meter");
        Assert.Contains(units, unit => unit.Id == "foot");
    }

    private HttpClient CreateAuthorizedClient()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-API-KEY", ApiKey);
        return client;
    }
}
