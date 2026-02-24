using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Api.Extensions;

internal static class OpenApiExtensions
{
    /// <summary>
    /// Configura o OpenAPI nativo do .NET 10 para geração de documentos.
    /// O Swagger UI consome o endpoint /openapi/v1.json.
    /// Body, parameters e querystring são descobertos automaticamente a partir dos Minimal APIs.
    /// </summary>
    internal static IServiceCollection AddOpenApiDocumentation(this IServiceCollection services)
    {
        services.AddOpenApi("v1");
        return services;
    }
}
