using Finance.Common.Application.Messaging;
using Finance.Modules.Tenancy.Application.BusinessEntities.GetBusinessEntities;

namespace Finance.Modules.Tenancy.Application.BusinessEntities.GetBusinessEntity;

public sealed record GetBusinessEntityQuery(Guid BusinessEntityId) : IQuery<BusinessEntityDto?>;
