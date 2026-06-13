using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using UnitConversion.Api.Authentication;

namespace UnitConversion.Api.Swagger;

public sealed class ApiKeyOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var authorizeAttributes = context.MethodInfo.DeclaringType?.GetCustomAttributes(true)
            .Union(context.MethodInfo.GetCustomAttributes(true))
            .OfType<AuthorizeAttribute>()
            .ToArray() ?? [];

        if (authorizeAttributes.Length == 0)
        {
            return;
        }

        var scheme = authorizeAttributes.Any(attribute =>
            string.Equals(attribute.AuthenticationSchemes, JwtBearerDefaults.AuthenticationScheme, StringComparison.Ordinal))
            ? "Bearer"
            : ApiKeyAuthenticationDefaults.AuthenticationScheme;

        operation.Security.Add(new OpenApiSecurityRequirement
        {
            [
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = scheme
                    }
                }
            ] = Array.Empty<string>()
        });
    }
}
