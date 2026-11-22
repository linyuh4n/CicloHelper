namespace CicloHelper.Contracts.Authentication;

/// <summary>
/// Represents the challenge sent by the frontend for validation.
/// </summary>
public sealed record AltchaChallengeData(
    AltchaChallengeParameters Parameters,
    string Signature);
