namespace Finance.Modules.Tenancy.Application.Memberships.GetMemberships;

public sealed record MembershipDto(
    Guid Id,
    Guid UserId,
    string Role,
    DateTime CreatedAtUtc);
