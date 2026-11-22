namespace CicloHelper.Contracts.Authentication;

/// <summary>
/// Response for email code request.
/// </summary>
public sealed record RequestEmailCodeResponse(
    bool Sent,
    string MaskedEmail,
    int ResendCooldownSeconds);
