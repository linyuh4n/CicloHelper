namespace CicloHelper.Contracts.Authentication;

/// <summary>
/// Represents an ALTCHA payload submitted by the frontend for validation.
/// </summary>
public sealed record AltchaPayload(
    AltchaChallengeData Challenge,
    AltchaSolution Solution);
