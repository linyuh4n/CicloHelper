namespace CicloHelper.Contracts.Authentication;

/// <summary>
/// Represents the solution sent by the frontend for validation.
/// </summary>
public sealed record AltchaSolution(
    int Counter,
    string DerivedKey,
    long? Time = null);
