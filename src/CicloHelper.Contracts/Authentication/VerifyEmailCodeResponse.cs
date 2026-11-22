namespace CicloHelper.Contracts.Authentication;

/// <summary>
/// Response for email code verification.
/// </summary>
public sealed record VerifyEmailCodeResponse(
    bool Success,
    Guid UserId,
    string Role);
