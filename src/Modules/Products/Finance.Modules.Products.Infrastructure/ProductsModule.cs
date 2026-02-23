using Finance.Common.Presentation.Endpoints;
using Finance.Modules.Products.Application.Abstractions.Data;
using Finance.Modules.Products.Application.Products;
using Finance.Modules.Products.Application.Sales;
using Finance.Modules.Products.Infrastructure.Database;
using Finance.Modules.Products.Infrastructure.Products;
using Finance.Modules.Products.Infrastructure.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.Products.Infrastructure;

public static class ProductsModule
{
    public static IServiceCollection AddProductsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ProductsDbContext>((sp, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Database.Schemas.Products))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ProductsDbContext>());
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ISaleRepository, SaleRepository>();

        services.AddEndpoints(Finance.Modules.Products.Presentation.AssemblyReference.Assembly);

        return services;
    }
}
