using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Ledgers.Application.Abstractions.Data;
using Finance.Modules.Ledgers.Domain.Bills;

namespace Finance.Modules.Ledgers.Application.Bills.DeleteBill;

public sealed class DeleteBillHandler : ICommandHandler<DeleteBillCommand>
{
    private readonly IBillRepository _billRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly ICurrentUser _currentUser;

    public DeleteBillHandler(
        IBillRepository billRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        ICurrentUser currentUser)
    {
        _billRepository = billRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
    }

    public async Task<Result> Handle(DeleteBillCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        Bill? bill = await _billRepository.FindByIdAsync(tenantId, request.BillId, cancellationToken).ConfigureAwait(false);
        if (bill is null)
        {
            return Result.Failure(Error.NotFound("Bill.NotFound", "Bill not found"));
        }

        bill.PrepareForDeletion(_currentUser.UserId);
        _billRepository.Remove(bill);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return Result.Success();
    }
}
