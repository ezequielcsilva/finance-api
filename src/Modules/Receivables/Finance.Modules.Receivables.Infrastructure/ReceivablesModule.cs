using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Receivables.Application.Abstractions.Data;
using Finance.Modules.Receivables.Application.Customers;
using Finance.Modules.Receivables.Infrastructure.Customers;
using Finance.Modules.Receivables.Application.Receivables;
using Finance.Modules.Receivables.Application.Receivables.GetReceivablesAging;
using Finance.Modules.Receivables.Infrastructure.Database;
using Finance.Modules.Receivables.Infrastructure.Receivables;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Receivables.Infrastructure;

public static class ReceivablesModule
{
    public static IServiceCollection AddReceivablesModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ReceivablesDbContext>((sp, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Database.Schemas.Receivables))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ReceivablesDbContext>());
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IReceivableRepository, ReceivableRepository>();
        services.AddScoped<IReceivablePaymentRepository, ReceivablePaymentRepository>();
        services.AddScoped<IReceivablesAgingReader, ReceivablesAgingReader>();

        services.AddEndpoints(Finance.Modules.Receivables.Presentation.AssemblyReference.Assembly);

        return services;
    }
}
