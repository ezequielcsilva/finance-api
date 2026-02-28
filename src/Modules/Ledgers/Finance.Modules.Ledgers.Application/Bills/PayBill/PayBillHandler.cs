using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Bills;
using Finance.Modules.Ledgers.Application.PlannedTransactions;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.Bills;
using MediatR;

namespace Finance.Modules.Ledgers.Application.Bills.PayBill;

public sealed class PayBillHandler : ICommandHandler<PayBillCommand, Guid>
{
    private readonly IBillRepository _billRepository;
    private readonly IBillPaymentRepository _billPaymentRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IPlannedTransactionRepository _plannedTransactionRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ISender _sender;

    public PayBillHandler(
        IBillRepository billRepository,
        IBillPaymentRepository billPaymentRepository,
        IAccountRepository accountRepository,
        IPlannedTransactionRepository plannedTransactionRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ISender sender)
    {
        _billRepository = billRepository;
        _billPaymentRepository = billPaymentRepository;
        _accountRepository = accountRepository;
        _plannedTransactionRepository = plannedTransactionRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _sender = sender;
    }

    public async Task<Result<Guid>> Handle(PayBillCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Bill? bill = await _billRepository.FindByIdAsync(tenantId, request.BillId, cancellationToken).ConfigureAwait(false);
        if (bill is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Bill.NotFound", "Bill not found"));
        }

        Account? account = await _accountRepository.FindByIdAsync(tenantId, request.AccountId, cancellationToken).ConfigureAwait(false);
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
        DateOnly plannedDate = DateOnly.FromDateTime(occurredAt);
        decimal transactionAmount = -request.Amount;
        string description = $"Pagamento: {bill.Name}";

        if (account.AccountType == AccountType.CreditCard)
        {
            if (!request.CategoryId.HasValue)
            {
                return Result.Failure<Guid>(Error.Validation("Bill.Invalid", "Category is required when paying a bill with credit card"));
            }

            await _plannedTransactionRepository.DeletePendingBySourceLedgerAndDateAsync(
                tenantId,
                PlannedTransactionSourceType.Bill,
                bill.Id,
                bill.LedgerId,
                plannedDate,
                cancellationToken).ConfigureAwait(false);

            BillPayment billPayment = BillPayment.Create(
                tenantId,
                bill.Id,
                request.AccountId,
                request.CategoryId,
                request.Amount,
                plannedDate);

            await _billPaymentRepository.AddAsync(billPayment, cancellationToken).ConfigureAwait(false);

            var planned = PlannedTransaction.Create(
                tenantId,
                bill.LedgerId,
                transactionAmount,
                plannedDate,
                PlannedTransactionSourceType.BillPayment,
                billPayment.Id);

            await _plannedTransactionRepository.AddAsync(planned, cancellationToken).ConfigureAwait(false);
            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            return Result.Success(planned.Id);
        }

        Result<Guid> createResult = await _sender.Send(
            new CreateTransactionCommand(
                request.AccountId,
                transactionAmount,
                description,
                occurredAt,
                CategoryId: request.CategoryId,
                CostCenterId: null,
                Tags: null),
            cancellationToken).ConfigureAwait(false);

        if (createResult.IsFailure)
        {
            return Result.Failure<Guid>(createResult.Error);
        }

        return Result.Success(createResult.Value);
    }
}
