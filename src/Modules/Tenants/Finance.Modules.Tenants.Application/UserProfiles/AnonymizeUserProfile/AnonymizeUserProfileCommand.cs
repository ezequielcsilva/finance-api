using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenants.Application.UserProfiles.AnonymizeUserProfile;

public sealed record AnonymizeUserProfileCommand(Guid UserId) : ICommand;
