using Finance.Common.Domain;

namespace Finance.Modules.Tenancy.Domain.UserProfiles;

public sealed class UserProfile : Entity
{
    private UserProfile()
    {
    }

    private UserProfile(Guid id, Guid userId, string? email)
    {
        Id = id;
        UserId = userId;
        Email = email;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid UserId { get; private set; }

    public string? Email { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public static UserProfile Create(Guid userId, string? email)
    {
        return new UserProfile(Guid.NewGuid(), userId, email);
    }

    /// <summary>
    /// Anonimiza dados pessoais do perfil (LGPD). Remove o e-mail.
    /// </summary>
    public void Anonymize() => Email = null;
}
