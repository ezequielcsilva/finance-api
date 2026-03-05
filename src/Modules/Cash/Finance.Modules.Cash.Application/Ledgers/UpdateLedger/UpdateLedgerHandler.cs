using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Common.Application.Tenancy;
using Finance.Modules.Cash.Application.Abstractions.Data;

namespace Finance.Modules.Cash.Application.Ledgers.UpdateLedger;

internal sealed class UpdateLedgerHandler(
    ILedgerRepository ledgerRepository,
    IUnitOfWork unitOfWork,
    ICurrentTenant currentTenant) : ICommandHandler<UpdateLedgerCommand>
{
    public async Task<Result> Handle(UpdateLedgerCommand request, CancellationToken cancellationToken)
    {
        Guid tenantId = currentTenant.GetRequiredTenantId();
        Domain.Ledgers.Ledger? ledger = await ledgerRepository.FindByIdAsync(tenantId, request.LedgerId, cancellationToken);

        if (ledger is null)
        {
            return Result.Failure(Error.NotFound("Ledger.NotFound", "Ledger não encontrado."));
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result.Failure(Error.Validation("Ledger.InvalidName", "Nome do ledger é obrigatório."));
        }

        ledger.UpdateName(request.Name);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
