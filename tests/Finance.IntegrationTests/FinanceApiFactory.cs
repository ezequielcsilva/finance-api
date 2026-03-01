using System.Reflection;
using Finance.Common.Application.Tenancy;
using Finance.IntegrationTests.Authentication;
using Finance.Modules.Tenancy.Domain.Memberships;
using Finance.Modules.Tenancy.Domain.Plans;
using Finance.Modules.Tenancy.Domain.Subscriptions;
using Finance.Modules.Tenancy.Domain.Tenants;
using Microsoft.EntityFrameworkCore;
using Finance.Modules.Tenancy.Infrastructure.Database;
using Finance.Modules.Tenancy.Infrastructure.Memberships;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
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

    /// <summary>
    /// Tenant ID seeded for integration tests. Use in X-Tenant-Id header.
    /// </summary>
    public static readonly Guid TestTenantId = Guid.Parse("22222222-2222-2222-2222-222222222222");

    protected override IHost CreateHost(IHostBuilder builder)
    {
        _dbContainer.StartAsync().GetAwaiter().GetResult();
        string connectionString = _dbContainer.GetConnectionString();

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

        builder.ConfigureServices(services =>
        {
            services.AddAuthentication("Test")
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", _ => { });
        });
    }

    /// <summary>
    /// Seeds tenant, membership, subscription and banks for integration tests. Call once before making authenticated requests.
    /// </summary>
    public async Task SeedTestDataAsync(CancellationToken cancellationToken = default)
    {
        AsyncServiceScope scope = Services.CreateAsyncScope();
        try
        {
            // Define tenant no escopo para que TenancyDbContext e validações funcionem corretamente
            if (scope.ServiceProvider.GetService<IScopedTenantContext>() is { } tenantContext)
            {
                tenantContext.Set(TestTenantId);
            }

            TenancyDbContext db = scope.ServiceProvider.GetRequiredService<TenancyDbContext>();

            if (await db.Set<Tenant>().AnyAsync(t => t.Id == TestTenantId, cancellationToken))
            {
                return;
            }

            Plan? businessPlan = await db.Plans
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(p => p.Code == PlanCodes.Business, cancellationToken);
            if (businessPlan is null)
            {
                throw new InvalidOperationException("BUSINESS plan not found. Ensure migrations with plan seed have run.");
            }

            Tenant tenant = CreateTenantWithId(TestTenantId, "Integration Test Tenant");
            Membership membership = Membership.Create(TestTenantId, TestAuthHandler.TestUserId, "tenant-admin");
            Subscription subscription = Subscription.Create(TestTenantId, businessPlan.Id, SubscriptionStatus.Active);

            db.Set<Tenant>().Add(tenant);
            db.Set<Membership>().Add(membership);
            db.Set<Subscription>().Add(subscription);
            await db.SaveChangesAsync(cancellationToken);
        }
        finally
        {
            await scope.DisposeAsync();
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _dbContainer.DisposeAsync().AsTask().GetAwaiter().GetResult();
        }
        base.Dispose(disposing);
    }

    private static Tenant CreateTenantWithId(Guid id, string name)
    {
        ConstructorInfo ctor = typeof(Tenant).GetConstructor(
            BindingFlags.Instance | BindingFlags.NonPublic,
            null,
            [typeof(Guid), typeof(string)],
            null)!;
        return (Tenant)ctor.Invoke([id, name]);
    }

    public async Task InitializeAsync() => await _dbContainer.StartAsync();

    Task IAsyncLifetime.DisposeAsync() => _dbContainer.DisposeAsync().AsTask();
}
