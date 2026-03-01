using Finance.Common.Application.Messaging;

namespace Finance.Modules.Tenancy.Application.UserProfiles.AnonymizeUserProfile;

public sealed record AnonymizeUserProfileCommand(Guid UserId) : ICommand;
