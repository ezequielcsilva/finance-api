using Finance.Common.Application.EventBus;
using Finance.Common.Application.Tenancy;
using Finance.Common.Application.Validation;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Accounts;
using Finance.Modules.Cash.Application.PocketTransfers;
using Finance.Modules.Cash.Domain.Transactions;
using Finance.Modules.Pockets.IntegrationEvents;

namespace Finance.Modules.Cash.Presentation.IntegrationEvents;

internal sealed class WithdrawRequestedIntegrationEventHandler(
    IScopedTenantContext scopedTenantContext,
    IAccountRepository accountRepository,
    ITransactionRepository transactionRepository,
    IUnitOfWork unitOfWork,
    ICashIdempotencyKeyStore idempotencyStore,
    IDefaultCategoryResolver categoryResolver) : IIntegrationEventHandler<WithdrawRequestedIntegrationEvent>
{
    private const string Scope = "pocket_withdraw";

    public Task Handle(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default) =>
        Handle((WithdrawRequestedIntegrationEvent)integrationEvent, cancellationToken);

    public async Task Handle(WithdrawRequestedIntegrationEvent e, CancellationToken cancellationToken = default)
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
        string description = string.IsNullOrWhiteSpace(e.Description) ? "Saque do cofrinho" : e.Description;
        var transferGroupId = Guid.NewGuid();

        Guid? expenseCategoryId = await categoryResolver.ResolveAsync(e.TenantId, "Transferências", "Resgate de Cofrinho", 0, cancellationToken);
        Guid? incomeCategoryId = await categoryResolver.ResolveAsync(e.TenantId, "Transferências", "Resgate de Cofrinho", 1, cancellationToken);

        var pocketDebit = Transaction.CreateTransfer(
            e.TenantId,
            e.PocketAccountId,
            -e.Amount,
            description,
            e.OccurredAtUtc,
            transferGroupId,
            "PocketWithdraw",
            expenseCategoryId);

        var fundingCredit = Transaction.CreateTransfer(
            e.TenantId,
            fundingAccountId,
            e.Amount,
            description,
            e.OccurredAtUtc,
            transferGroupId,
            "PocketWithdraw",
            incomeCategoryId);

        await transactionRepository.AddAsync(pocketDebit, cancellationToken);
        await transactionRepository.AddAsync(fundingCredit, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        if (!string.IsNullOrEmpty(e.IdempotencyKey))
        {
            string responseJson = System.Text.Json.JsonSerializer.Serialize(new { transferGroupId });
            await idempotencyStore.AddAsync(e.TenantId, e.IdempotencyKey, Scope, responseJson, cancellationToken);
        }
    }
}
