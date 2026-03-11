using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.Extensions.Configuration;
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
            options.AddDocumentTransformer((document, context, _) =>
            {
                document.Info.Title = "Finance API";
                document.Info.Version = "v1";
                document.Info.Description = """
                    Finance API built using the modular monolith architecture.

                    **Required Headers (authenticated requests):**
                    - `X-Tenant-Id`: Tenant GUID (required for all tenant-scoped endpoints)
                    - `X-Ledger-Id`: Ledger GUID (required for ledger-scoped endpoints: transactions, accounts, credit cards, etc.)
                    """;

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

                // Override via OpenApi__ServerUrl para corrigir /api/api/v1 quando proxy na VM inferir errado.
                string serverUrl = "/";
                string? configUrl = context.ApplicationServices.GetService<IConfiguration>()?["OpenApi:ServerUrl"]?.Trim();
                if (!string.IsNullOrEmpty(configUrl))
                {
                    serverUrl = configUrl.TrimEnd('/');
                }
                else if (context.ApplicationServices.GetService<IHttpContextAccessor>()?.HttpContext is { } ctx)
                {
                    string scheme = ctx.Request.Scheme;
                    string host = ctx.Request.Host.Value ?? "";
                    string fwdProto = ctx.Request.Headers["X-Forwarded-Proto"].ToString();
                    if (!string.IsNullOrEmpty(fwdProto))
                    {
                        scheme = fwdProto;
                    }
                    string fwdHost = ctx.Request.Headers["X-Forwarded-Host"].ToString();
                    if (!string.IsNullOrEmpty(fwdHost))
                    {
                        host = fwdHost;
                    }
                    string pathBase = ctx.Request.PathBase.Value ?? "";
                    if (host.Length > 0)
                    {
                        serverUrl = $"{scheme}://{host.TrimEnd('/')}{pathBase}".TrimEnd('/');
                        if (serverUrl.Length == 0)
                        {
                            serverUrl = "/";
                        }
                    }
                }
                document.Servers = [new OpenApiServer { Url = serverUrl, Description = "API base URL" }];

                return Task.CompletedTask;
            });
        });
        return services;
    }
}
