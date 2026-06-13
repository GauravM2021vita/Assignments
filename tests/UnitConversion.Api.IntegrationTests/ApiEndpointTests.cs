using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using UnitConversion.Api.Controllers;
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
    public async Task V1_convert_returns_unauthorized_without_api_key()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/v1/conversions/convert",
            new ConvertUnitRequest("length", "meter", "foot", 1m));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task V1_convert_returns_success_with_valid_api_key()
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
    public async Task V1_convert_returns_bad_request_for_validation_failure()
    {
        var client = CreateAuthorizedClient();

        var response = await client.PostAsJsonAsync(
            "/api/v1/conversions/convert",
            new ConvertUnitRequest("temperature", "kelvin", "celsius", -1m));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task V1_categories_returns_supported_categories()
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
    public async Task V1_units_returns_supported_units_for_category()
    {
        var client = CreateAuthorizedClient();

        var response = await client.GetAsync("/api/v1/categories/length/units");

        response.EnsureSuccessStatusCode();
        var units = await response.Content.ReadFromJsonAsync<IReadOnlyCollection<UnitDto>>(JsonOptions);

        Assert.NotNull(units);
        Assert.Contains(units, unit => unit.Id == "meter");
        Assert.Contains(units, unit => unit.Id == "foot");
    }

    [Fact]
    public async Task V2_login_returns_jwt_for_valid_credentials()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/v2/auth/login",
            new LoginRequest("admin", "Password123!"));

        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadFromJsonAsync<LoginResponse>(JsonOptions);

        Assert.NotNull(content);
        Assert.False(string.IsNullOrWhiteSpace(content.AccessToken));
        Assert.Equal("admin", content.Username);
    }

    [Fact]
    public async Task V2_login_returns_unauthorized_for_invalid_credentials()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/v2/auth/login",
            new LoginRequest("admin", "wrong-password"));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task V2_convert_returns_unauthorized_without_jwt()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "/api/v2/conversions/convert",
            new ConvertUnitRequest("length", "meter", "foot", 1m));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task V2_convert_returns_success_with_valid_jwt()
    {
        var client = await CreateJwtClientAsync();

        var response = await client.PostAsJsonAsync(
            "/api/v2/conversions/convert",
            new ConvertUnitRequest("length", "meter", "foot", 1m));

        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadFromJsonAsync<ConvertUnitResponse>(JsonOptions);

        Assert.NotNull(content);
        Assert.Equal(3.28084m, content.ConvertedValue, 5);
    }

    [Fact]
    public async Task V2_categories_returns_success_with_valid_jwt()
    {
        var client = await CreateJwtClientAsync();

        var response = await client.GetAsync("/api/v2/categories");

        response.EnsureSuccessStatusCode();
        var categories = await response.Content.ReadFromJsonAsync<IReadOnlyCollection<CategoryDto>>(JsonOptions);

        Assert.NotNull(categories);
        Assert.Contains(categories, category => category.Slug == "length");
    }

    private HttpClient CreateAuthorizedClient()
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("X-API-KEY", ApiKey);
        return client;
    }

    private async Task<HttpClient> CreateJwtClientAsync()
    {
        var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync(
            "/api/v2/auth/login",
            new LoginRequest("admin", "Password123!"));
        response.EnsureSuccessStatusCode();

        var login = await response.Content.ReadFromJsonAsync<LoginResponse>(JsonOptions);
        Assert.NotNull(login);

        client.DefaultRequestHeaders.Authorization = new("Bearer", login.AccessToken);
        return client;
    }
}
