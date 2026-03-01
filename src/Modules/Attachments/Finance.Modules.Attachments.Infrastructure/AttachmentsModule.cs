using Finance.Common.Infrastructure.Configuration;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Attachments.Application.Abstractions.Data;
using Finance.Modules.Attachments.Application.Attachments;
using Finance.Modules.Attachments.Infrastructure.Attachments;
using Finance.Modules.Attachments.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Attachments.Infrastructure;

public static class AttachmentsModule
{
    public static IServiceCollection AddAttachmentsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AttachmentsDbContext>(options =>
            options
                .UseNpgsql(
                    configuration.GetConnectionStringOrThrow("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Database.Schemas.Attachments))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AttachmentsDbContext>());
        services.AddScoped<IAttachmentRepository, AttachmentRepository>();
        services.AddScoped<IAttachmentStorage, LocalAttachmentStorage>();
        services.AddEndpoints(Finance.Modules.Attachments.Presentation.AssemblyReference.Assembly);

        return services;
    }
}
