namespace CicloHelper.Contracts.Authentication;

/// <summary>
/// Response for ALTCHA challenge generation.
/// </summary>
public sealed record AltchaChallengeResponse(
    string Challenge,
    string Salt,
    string Algorithm,
    string Signature,
    int MaxNumber,
    long ExpiresAt);
