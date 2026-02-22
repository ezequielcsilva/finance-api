using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Testcontainers.PostgreSql;
using Xunit;

namespace Finance.IntegrationTests;

public sealed class FinanceApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder("postgres:16-alpine")
        .WithDatabase("finance")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    protected override IHost CreateHost(IHostBuilder builder)
    {
        _dbContainer.StartAsync().GetAwaiter().GetResult();
        string connectionString = _dbContainer.GetConnectionString();

        // ConfigureHostConfiguration roda antes de Program.cs e é visível em WebApplication.CreateBuilder
        builder.ConfigureHostConfiguration(config =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Database"] = connectionString,
                ["ConnectionStrings:Cache"] = "",
                ["ConnectionStrings:RabbitMQ"] = "",
                ["Authentication:RequireHttpsMetadata"] = "false",
                ["Authentication:MetadataAddress"] = "http://localhost/.well-known/openid-configuration"
            });
        });

        builder.UseEnvironment("IntegrationTest");

        return base.CreateHost(builder);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("IntegrationTest");
    }

    public async Task InitializeAsync() => await _dbContainer.StartAsync();

    Task IAsyncLifetime.DisposeAsync() => _dbContainer.DisposeAsync().AsTask();
}
