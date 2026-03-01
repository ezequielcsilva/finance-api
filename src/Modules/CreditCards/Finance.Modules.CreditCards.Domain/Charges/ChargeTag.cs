using Finance.Common.Domain;

namespace Finance.Modules.CreditCards.Domain.Charges;

public sealed class ChargeTag : Entity
{
    private ChargeTag() { }

    public ChargeTag(Guid chargeId, Guid tagId)
    {
        ChargeId = chargeId;
        TagId = tagId;
    }

    public Guid ChargeId { get; private set; }
    public Guid TagId { get; private set; }
}
