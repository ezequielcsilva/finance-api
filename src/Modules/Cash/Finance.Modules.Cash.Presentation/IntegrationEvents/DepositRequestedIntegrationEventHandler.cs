using Finance.Common.Application.EventBus;
using Finance.Common.Application.Tenancy;
using Finance.Common.Application.Validation;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Accounts;
using Finance.Modules.Cash.Application.PocketTransfers;
using Finance.Modules.Cash.Domain.Transactions;
using Finance.Modules.Pockets.IntegrationEvents;

namespace Finance.Modules.Cash.Presentation.IntegrationEvents;

internal sealed class DepositRequestedIntegrationEventHandler(
    IScopedTenantContext scopedTenantContext,
    IAccountRepository accountRepository,
    ITransactionRepository transactionRepository,
    IUnitOfWork unitOfWork,
    ICashIdempotencyKeyStore idempotencyStore,
    IDefaultCategoryResolver categoryResolver) : IIntegrationEventHandler<DepositRequestedIntegrationEvent>
{
    private const string Scope = "pocket_deposit";

    public Task Handle(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default) =>
        Handle((DepositRequestedIntegrationEvent)integrationEvent, cancellationToken);

    public async Task Handle(DepositRequestedIntegrationEvent e, CancellationToken cancellationToken = default)
    {
        scopedTenantContext.Set(e.TenantId);

        if (!string.IsNullOrEmpty(e.IdempotencyKey) &&
            await idempotencyStore.ExistsAsync(e.TenantId, e.IdempotencyKey, Scope, cancellationToken))
        {
            return;
        }

        Account? pocketAccount = await accountRepository.FindByIdAsync(e.TenantId, e.PocketAccountId, cancellationToken);
        if (pocketAccount is null || pocketAccount.ParentAccountId is null)
        {
            return;
        }

        Guid fundingAccountId = pocketAccount.ParentAccountId.Value;
        string description = string.IsNullOrWhiteSpace(e.Description) ? "Depósito no cofrinho" : e.Description;
        var transferGroupId = Guid.NewGuid();

        Guid? expenseCategoryId = await categoryResolver.ResolveAsync(e.TenantId, "Transferências", "Aporte em Cofrinho", 0, cancellationToken);
        Guid? incomeCategoryId = await categoryResolver.ResolveAsync(e.TenantId, "Transferências", "Aporte em Cofrinho", 1, cancellationToken);

        var fundingDebit = Transaction.CreateTransfer(
            e.TenantId,
            fundingAccountId,
            -e.Amount,
            description,
            e.OccurredAtUtc,
            transferGroupId,
            "PocketDeposit",
            expenseCategoryId);

        var pocketCredit = Transaction.CreateTransfer(
            e.TenantId,
            e.PocketAccountId,
            e.Amount,
            description,
            e.OccurredAtUtc,
            transferGroupId,
            "PocketDeposit",
            incomeCategoryId);

        await transactionRepository.AddAsync(fundingDebit, cancellationToken);
        await transactionRepository.AddAsync(pocketCredit, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrEmpty(e.IdempotencyKey))
        {
            string responseJson = System.Text.Json.JsonSerializer.Serialize(new { transferGroupId });
            await idempotencyStore.AddAsync(e.TenantId, e.IdempotencyKey, Scope, responseJson, cancellationToken);
        }
    }
}
