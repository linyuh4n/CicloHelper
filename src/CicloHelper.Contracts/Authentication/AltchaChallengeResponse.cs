namespace CicloHelper.Contracts.Authentication;

/// <summary>
/// Response for ALTCHA challenge generation.
/// When CAPTCHA is disabled, all fields will be null/empty.
/// </summary>
public sealed record AltchaChallengeResponse(
    string? Challenge,
    string? Salt,
    string? Algorithm,
    string? Signature,
    int? MaxNumber,
    long? ExpiresAt);