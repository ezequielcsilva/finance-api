using Finance.Common.Presentation.Endpoints;
using Finance.Modules.CreditCards.Application.Abstractions.Data;
using Finance.Modules.CreditCards.Application.Cards;
using Finance.Modules.CreditCards.Application.Charges;
using Finance.Modules.CreditCards.Application.Statements;
using Finance.Modules.CreditCards.IntegrationEvents;
using Finance.Modules.CreditCards.Infrastructure.Cards;
using Finance.Modules.CreditCards.Application.Payments;
using Finance.Modules.CreditCards.Infrastructure.Charges;
using Finance.Modules.CreditCards.Infrastructure.Payments;
using Finance.Modules.CreditCards.Infrastructure.Statements;
using Finance.Modules.CreditCards.Infrastructure.Database;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.CreditCards.Infrastructure;

public static class CreditCardsModule
{
    public static void ConfigureConsumers(IBusRegistrationConfigurator _)
    {
        // CreditCards publishes PaymentCreatedIntegrationEvent; Cash consumes it.
    }

    public static IServiceCollection AddCreditCardsModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<CreditCardsDbContext>((sp, options) =>
            options
                .UseNpgsql(
                    configuration.GetConnectionString("Database"),
                    npgsqlOptions => npgsqlOptions
                        .MigrationsHistoryTable(HistoryRepository.DefaultTableName, Schemas.CreditCards))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<CreditCardsDbContext>());
        services.AddScoped<ICardRepository, CardRepository>();
        services.AddScoped<IStatementRepository, StatementRepository>();
        services.AddScoped<IStatementResolver, StatementResolver>();
        services.AddScoped<IChargeRepository, ChargeRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<Finance.Common.Application.Validation.IChargeExistenceValidator, Validation.ChargeExistenceValidator>();
        services.AddScoped<Finance.Common.Application.Validation.ICardExistenceValidator, Validation.CardExistenceValidator>();
        services.AddScoped<Finance.Modules.Cash.Application.RecurringRules.IRecurringRuleProcessor, Recurring.CreditCardRecurringRuleProcessor>();
        services.AddScoped<ICardMetaReader, CardMetaReader>();
        services.AddScoped<ICardStatementBalanceReader, CardStatementBalanceReader>();
        services.AddScoped<ICreditCardChargeReader, CreditCardChargeReader>();
        services.AddScoped<ICreditCardPaymentReader, CreditCardPaymentReader>();

        services.AddEndpoints(Finance.Modules.CreditCards.Presentation.AssemblyReference.Assembly);

        return services;
    }
}
