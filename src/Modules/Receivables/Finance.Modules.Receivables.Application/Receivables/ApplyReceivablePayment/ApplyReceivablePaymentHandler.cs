using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Application.Transactions.CreateTransaction;
using Finance.Modules.Receivables.Application.Abstractions.Data;
using Finance.Modules.Receivables.Domain.Receivables;
using MediatR;

namespace Finance.Modules.Receivables.Application.Receivables.ApplyReceivablePayment;

public sealed class ApplyReceivablePaymentHandler : ICommandHandler<ApplyReceivablePaymentCommand, Guid>
{
    private readonly IReceivableRepository _receivableRepository;
    private readonly IReceivablePaymentRepository _paymentRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly ISender _sender;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;

    public ApplyReceivablePaymentHandler(
        IReceivableRepository receivableRepository,
        IReceivablePaymentRepository paymentRepository,
        IAccountRepository accountRepository,
        ISender sender,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant)
    {
        _receivableRepository = receivableRepository;
        _paymentRepository = paymentRepository;
        _accountRepository = accountRepository;
        _sender = sender;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
    }

    public async Task<Result<Guid>> Handle(ApplyReceivablePaymentCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Receivable? receivable = await _receivableRepository.FindByIdAsync(tenantId, request.ReceivableId, cancellationToken).ConfigureAwait(false);
        if (receivable is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Receivable.NotFound", "Receivable not found"));
        }

        Finance.Modules.Ledgers.Domain.Accounts.Account? account = await _accountRepository.FindByIdAsync(tenantId, request.DepositAccountId, cancellationToken).ConfigureAwait(false);
        if (account is null)
        {
            return Result.Failure<Guid>(Error.NotFound("Account.NotFound", "Deposit account not found"));
        }

        if (account.LedgerId != receivable.LedgerId)
        {
            return Result.Failure<Guid>(Error.Validation("Receivable.LedgerMismatch", "Deposit account must belong to the same ledger as the receivable"));
        }

        try
        {
            receivable.ApplyPayment(request.Amount, request.OccurredAtUtc);

            Guid? linkedTransactionId = null;
            if (request.CreateLedgerTransaction)
            {
                Result<Guid> txResult = await _sender.Send(
                    new CreateTransactionCommand(
                        request.DepositAccountId,
                        request.Amount,
                        $"Recebimento: {receivable.Customer.Name} - {receivable.Description}",
                        request.OccurredAtUtc,
                        null),
                    cancellationToken).ConfigureAwait(false);

                if (txResult.IsFailure)
                {
                    return Result.Failure<Guid>(txResult.Error);
                }

                linkedTransactionId = txResult.Value;
            }

            var payment = ReceivablePayment.Create(
                tenantId,
                request.ReceivableId,
                request.Amount,
                request.OccurredAtUtc,
                request.DepositAccountId,
                linkedTransactionId);

            await _paymentRepository.AddAsync(payment, cancellationToken).ConfigureAwait(false);
            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            return Result.Success(payment.Id);
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<Guid>(Error.Validation("ReceivablePayment.Invalid", ex.Message));
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure<Guid>(Error.Validation("ReceivablePayment.Invalid", ex.Message));
        }
    }
}
