using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi;

namespace Finance.Api.Extensions;

internal static class OpenApiExtensions
{
    /// <summary>
    /// Configura o OpenAPI nativo do .NET 10 para geração de documentos.
    /// O Scalar API Reference consome o endpoint /openapi/v1.json.
    /// Body, parameters e querystring são descobertos automaticamente a partir dos Minimal APIs.
    /// </summary>
    internal static IServiceCollection AddOpenApiDocumentation(this IServiceCollection services)
    {
        services.AddOpenApi("v1", options =>
        {
            options.AddDocumentTransformer((document, _, _) =>
            {
                document.Info.Title = "Finance API";
                document.Info.Version = "v1";
                document.Info.Description = "Finance API built using the modular monolith architecture.";

                document.Components ??= new OpenApiComponents();
                document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
                document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
                {
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\""
                };

                // Evita /api/api/v1: o runtime pode preencher servers com PathBase (ex: .../api),
                // mas os paths já incluem /api/v1. Forçar server relativo à origem.
                document.Servers ??= [];
                document.Servers.Clear();
                document.Servers.Add(new OpenApiServer { Url = "/", Description = "Current origin" });

                return Task.CompletedTask;
            });
        });
        return services;
    }
}
