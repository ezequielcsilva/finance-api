using Finance.Common.Application.Messaging;
using Finance.Common.Domain;
using Finance.Modules.Tenants.Application.Abstractions.Data;
using Finance.Modules.Tenants.Application.UserProfiles;

namespace Finance.Modules.Tenants.Application.UserProfiles.AnonymizeUserProfile;

public sealed class AnonymizeUserProfileHandler : ICommandHandler<AnonymizeUserProfileCommand>
{
    private readonly IUserProfileRepository _userProfileRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AnonymizeUserProfileHandler(
        IUserProfileRepository userProfileRepository,
        IUnitOfWork unitOfWork)
    {
        _userProfileRepository = userProfileRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(AnonymizeUserProfileCommand request, CancellationToken cancellationToken)
    {
        Domain.UserProfile? profile = await _userProfileRepository.GetByUserIdAsync(request.UserId, cancellationToken).ConfigureAwait(false);
        if (profile is null)
        {
            return Result.Failure(Error.NotFound("UserProfile.NotFound", "User profile not found"));
        }

        profile.Anonymize();
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Result.Success();
    }
}
