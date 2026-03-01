using Finance.Common.Infrastructure.Outbox;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Pockets.Application.Abstractions.Data;
using Finance.Modules.Pockets.Application.Pockets;
using Finance.Modules.Pockets.Infrastructure.Database;
using Finance.Modules.Pockets.Infrastructure.Idempotency;
using Finance.Modules.Pockets.Infrastructure.Pockets;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Pockets.Infrastructure;

public static class PocketsModule
{
    public static IServiceCollection AddPocketsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<PocketsDbContext>((sp, options) =>
            options
                .AddInterceptors(sp.GetRequiredService<InsertOutboxMessagesInterceptor>())
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Database.Schemas.Pockets))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<PocketsDbContext>());
        services.AddScoped<IPocketRepository, PocketRepository>();
        services.AddScoped<IIdempotencyKeyStore, PocketsIdempotencyKeyStore>();

        services.AddEndpoints(Finance.Modules.Pockets.Presentation.AssemblyReference.Assembly);

        return services;
    }
}
