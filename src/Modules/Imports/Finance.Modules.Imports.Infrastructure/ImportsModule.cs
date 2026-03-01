using Finance.Common.Infrastructure.Configuration;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Imports.Application.Abstractions.Data;
using Finance.Modules.Imports.Application.ImportMappings;
using Finance.Modules.Imports.Application.Imports;
using Finance.Modules.Imports.Infrastructure.Database;
using Finance.Modules.Imports.Infrastructure.Imports;
using Finance.Modules.Imports.Infrastructure.ImportMappings;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Imports.Infrastructure;

public static class ImportsModule
{
    public static IServiceCollection AddImportsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ImportsDbContext>(options =>
            options
                .UseNpgsql(
                    configuration.GetConnectionStringOrThrow("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Database.Schemas.Imports))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ImportsDbContext>());
        services.AddScoped<IImportJobRepository, ImportJobRepository>();
        services.AddScoped<IImportMappingRepository, ImportMappingRepository>();
        services.AddScoped<IImportStagingRepository, ImportStagingRepository>();
        services.AddScoped<ICsvParser, CsvParser>();
        services.AddScoped<IDedupHashService, DedupHashService>();
        services.AddEndpoints(Finance.Modules.Imports.Presentation.AssemblyReference.Assembly);

        return services;
    }
}
