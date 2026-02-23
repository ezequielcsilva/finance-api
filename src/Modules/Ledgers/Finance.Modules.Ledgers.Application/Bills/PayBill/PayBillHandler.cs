using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Bills;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Domain;
using MediatR;

namespace Finance.Modules.Ledgers.Application.Bills.PayBill;

public sealed class PayBillHandler : ICommandHandler<PayBillCommand, Guid>
{
    private readonly IBillRepository _billRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ICurrentTenant _currentTenant;
    private readonly ISender _sender;

    public PayBillHandler(
        IBillRepository billRepository,
        IAccountRepository accountRepository,
        ICurrentTenant currentTenant,
        ISender sender)
    {
        _billRepository = billRepository;
        _accountRepository = accountRepository;
        _currentTenant = currentTenant;
        _sender = sender;
    }

    public async Task<Result<Guid>> Handle(PayBillCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Bill? bill = await _billRepository.FindByIdAsync(tenantId, request.BillId, cancellationToken);
        if (bill is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Bill.NotFound", "Bill not found"));
        }

        Account? account = await _accountRepository.FindByIdAsync(tenantId, request.AccountId, cancellationToken);
        if (account is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Account.NotFound", "Account not found"));
        }

        if (account.LedgerId != bill.LedgerId)
        {
            return Result.Failure<Guid>(Error.Validation("Bill.Invalid", "Account must belong to the same ledger as the bill"));
        }

        if (request.Amount <= 0)
        {
            return Result.Failure<Guid>(Error.Validation("Bill.Invalid", "Amount must be greater than zero"));
        }

        DateTime occurredAt = request.OccurredAtUtc ?? DateTime.UtcNow;
        decimal transactionAmount = -request.Amount;
        string description = $"Pagamento: {bill.Name}";

        Result<Guid> createResult = await _sender.Send(
            new CreateTransactionCommand(
                request.AccountId,
                transactionAmount,
                description,
                occurredAt,
                CategoryId: null,
                CostCenterId: null,
                Tags: null),
            cancellationToken);

        if (createResult.IsFailure)
        {
            return Result.Failure<Guid>(createResult.Error);
        }

        return Result.Success(createResult.Value);
    }
}
