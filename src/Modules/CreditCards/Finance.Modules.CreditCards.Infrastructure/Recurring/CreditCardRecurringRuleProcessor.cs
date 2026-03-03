using Finance.Common.Application.Tenancy;
using Finance.Modules.Cash.Application.RecurringRules;
using Finance.Modules.Cash.Domain.Recurring;
using Finance.Modules.CreditCards.Application.Cards;
using Finance.Modules.CreditCards.Application.Charges;
using Finance.Modules.CreditCards.Application.Statements;
using Finance.Modules.CreditCards.Domain.Charges;
using Finance.Modules.CreditCards.Domain.Statements;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Modules.CreditCards.Infrastructure.Recurring;

internal sealed class CreditCardRecurringRuleProcessor : IRecurringRuleProcessor
{
    public bool CanProcess(RecurringRule rule) => rule.IsCreditCardRule;

    public async Task ProcessAsync(RecurringRule rule, IServiceProvider scope, CancellationToken cancellationToken = default)
    {
        IScopedTenantContext tenantContext = scope.GetRequiredService<IScopedTenantContext>();
        tenantContext.Set(rule.TenantId);

        ICardRepository cardRepository = scope.GetRequiredService<ICardRepository>();
        IStatementResolver statementResolver = scope.GetRequiredService<IStatementResolver>();
        IChargeRepository chargeRepository = scope.GetRequiredService<IChargeRepository>();

        Domain.Cards.Card? card = await cardRepository.FindByIdAsync(rule.TenantId, rule.CreditCardId!.Value, cancellationToken);
        if (card is null)
        {
            return;
        }

        Statement statement = await statementResolver.GetOrCreateForCardAndOccurredAtAsync(card, rule.NextOccurrenceUtc, cancellationToken);

        var charge = new Charge(
            Guid.NewGuid(),
            rule.TenantId,
            statement.Id,
            rule.Amount,
            rule.Description,
            rule.NextOccurrenceUtc,
            rule.CategoryId,
            rule.Notes,
            null,
            null,
            null);

        statement.AddCharge(Math.Abs(rule.Amount));
        await chargeRepository.AddAsync(charge, cancellationToken);
    }
}
