using Finance.Common.Application.Messaging;
using Finance.Common.Application.Tenancy;
using Finance.Common.Domain;
using Finance.Modules.Cash.Application.Abstractions.Data;
using Finance.Modules.Cash.Domain.Ledgers;

namespace Finance.Modules.Cash.Application.Ledgers.CreateLedger;

public sealed class CreateLedgerHandler : ICommandHandler<CreateLedgerCommand, Guid>
{
    private readonly ILedgerRepository _ledgerRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentTenant _currentTenant;
    private readonly IBusinessEntityExistenceChecker _businessEntityChecker;

    public CreateLedgerHandler(
        ILedgerRepository ledgerRepository,
        IUnitOfWork unitOfWork,
        ICurrentTenant currentTenant,
        IBusinessEntityExistenceChecker businessEntityChecker)
    {
        _ledgerRepository = ledgerRepository;
        _unitOfWork = unitOfWork;
        _currentTenant = currentTenant;
        _businessEntityChecker = businessEntityChecker;
    }

    public async Task<Result<Guid>> Handle(CreateLedgerCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = _currentTenant.GetRequiredTenantId();

        if (request.Type == LedgerType.Personal && request.BusinessEntityId.HasValue)
        {
            return Result.Failure<Guid>(Error.Validation("CreateLedger.PersonalNoBusinessEntity", "Personal ledger must not have businessEntityId"));
        }

        if (request.Type == LedgerType.Business)
        {
            if (!request.BusinessEntityId.HasValue || request.BusinessEntityId.Value == Guid.Empty)
            {
                return Result.Failure<Guid>(Error.Validation("CreateLedger.BusinessRequiresEntity", "Business ledger requires a valid businessEntityId"));
            }

            bool exists = await _businessEntityChecker.ExistsAsync(tenantId, request.BusinessEntityId.Value, cancellationToken);
            if (!exists)
            {
                return Result.Failure<Guid>(Error.NotFound("CreateLedger.BusinessEntityNotFound", "BusinessEntity not found"));
            }
        }

        var ledger = Ledger.Create(tenantId, request.Type, request.Name, request.BusinessEntityId);

        await _ledgerRepository.AddAsync(ledger, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(ledger.Id);
    }
}
