using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Application.Accounts.CreateAccount;
using Finance.Modules.Ledgers.Domain;
using Finance.Modules.Ledgers.Domain.Bills;

namespace Finance.Modules.Ledgers.Application.Bills.UpdateBill;

public sealed class UpdateBillHandler : ICommandHandler<UpdateBillCommand>
{
    private readonly IBillRepository _billRepository;
    private readonly IAccountRepository _accountRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;

    public UpdateBillHandler(
        IBillRepository billRepository,
        IAccountRepository accountRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser)
    {
        _billRepository = billRepository;
        _accountRepository = accountRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(UpdateBillCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Bill? bill = await _billRepository.FindByIdAsync(tenantId, request.BillId, cancellationToken).ConfigureAwait(false);
        if (bill is null)
        {
            return Result.Failure(Error.NotFound("Bill.NotFound", "Bill not found"));
        }

        if (request.PaymentAccountId.HasValue)
        {
            Account? paymentAccount = await _accountRepository.FindByIdAsync(tenantId, request.PaymentAccountId.Value, cancellationToken).ConfigureAwait(false);
            if (paymentAccount is null)
            {
                return Result.Failure(Error.NotFound("Account.NotFound", "Payment account not found"));
            }

            if (paymentAccount.LedgerId != bill.LedgerId)
            {
                return Result.Failure(Error.Validation("Bill.InvalidPaymentAccount", "Payment account must belong to the same ledger"));
            }
        }

        bill.Update(
            request.Name,
            request.Amount,
            request.DueDay,
            request.Frequency,
            request.Category,
            request.IsEssential,
            request.PaymentAccountId);
        bill.RaiseUpdated(_currentUser.UserId);

        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success();
    }
}
