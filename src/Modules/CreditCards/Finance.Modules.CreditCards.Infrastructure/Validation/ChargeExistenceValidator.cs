using Finance.Common.Application.Validation;
using Finance.Modules.CreditCards.Application.Charges;

namespace Finance.Modules.CreditCards.Infrastructure.Validation;

internal sealed class ChargeExistenceValidator : IChargeExistenceValidator
{
    private readonly IChargeRepository _chargeRepository;

    public ChargeExistenceValidator(IChargeRepository chargeRepository)
    {
        _chargeRepository = chargeRepository;
    }

    public async Task<bool> ExistsAsync(Guid tenantId, Guid chargeId, CancellationToken cancellationToken = default)
    {
        return await _chargeRepository.ExistsAsync(tenantId, chargeId, cancellationToken);
    }
}
