using Finance.Common.Application.Validation;
using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Taxonomy.Application.Abstractions.Data;
using Finance.Modules.Taxonomy.Application.Categories;
using Finance.Modules.Taxonomy.Application.Tags;
using Finance.Modules.Taxonomy.Infrastructure.Categories;
using Finance.Modules.Taxonomy.Infrastructure.Validation;
using Finance.Modules.Taxonomy.Infrastructure.Database;
using Finance.Modules.Taxonomy.Infrastructure.Tags;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Taxonomy.Infrastructure;

public static class TaxonomyModule
{
    public static IServiceCollection AddTaxonomyModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<TaxonomyDbContext>(options =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.Taxonomy))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<TaxonomyDbContext>());
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<ICategoryExistenceValidator, CategoryExistenceValidator>();
        services.AddScoped<IDefaultCategoryResolver, DefaultCategoryResolver>();
        services.AddScoped<ICategorySeeder, CategorySeeder>();
        services.AddEndpoints(Finance.Modules.Taxonomy.Presentation.AssemblyReference.Assembly);

        return services;
    }
}
