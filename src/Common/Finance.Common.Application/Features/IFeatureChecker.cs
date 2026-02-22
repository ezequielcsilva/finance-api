namespace Finance.Common.Application.Features;

public interface IFeatureChecker
{
    /// <summary>
    /// Returns true if the feature is allowed for the current tenant/user.
    /// Platform-admin always has access. Otherwise, checks subscription plan.
    /// </summary>
    Task<bool> IsAllowedAsync(string feature, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the human-readable message when feature is denied (for 403 response).
    /// </summary>
    string GetDeniedMessage(string feature);
}
