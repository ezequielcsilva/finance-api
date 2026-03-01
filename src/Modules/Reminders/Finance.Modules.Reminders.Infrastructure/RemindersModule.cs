using Finance.Common.Infrastructure.Configuration;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Reminders.Application.Abstractions.Data;
using Finance.Modules.Reminders.Application.Reminders;
using Finance.Modules.Reminders.Infrastructure.Database;
using Finance.Modules.Reminders.Infrastructure.Reminders;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Reminders.Infrastructure;

public static class RemindersModule
{
    public static IServiceCollection AddRemindersModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<RemindersDbContext>(options =>
            options
                .UseNpgsql(
                    configuration.GetConnectionStringOrThrow("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Database.Schemas.Reminders))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<RemindersDbContext>());
        services.AddScoped<IReminderRepository, ReminderRepository>();
        services.AddEndpoints(Finance.Modules.Reminders.Presentation.AssemblyReference.Assembly);

        return services;
    }
}
