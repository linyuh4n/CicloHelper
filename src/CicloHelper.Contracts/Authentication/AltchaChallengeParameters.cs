namespace CicloHelper.Contracts.Authentication;

/// <summary>
/// Represents the challenge parameters sent by the frontend for validation.
/// </summary>
public sealed record AltchaChallengeParameters(
    string Algorithm,
    string Nonce,
    string Salt,
    int Cost,
    long? ExpiresAt,
    string? KeyPrefix = null,
    int? KeyLength = null,
    int? MemoryCost = null,
    int? Parallelism = null);
