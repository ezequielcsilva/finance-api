namespace Finance.Modules.Cash.Domain.Ledgers;

/// <summary>0=Personal (PF), 1=Business (PJ). DDL: type=0 exige business_entity_id NULL; type=1 exige business_entity_id NOT NULL.</summary>
public enum LedgerType
{
    Personal = 0,
    Business = 1
}
