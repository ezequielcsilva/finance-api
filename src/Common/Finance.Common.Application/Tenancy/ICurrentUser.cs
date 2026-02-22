namespace Finance.Common.Application.Tenancy;

public interface ICurrentUser
{
    Guid UserId { get; }

    string? Email { get; }
}
