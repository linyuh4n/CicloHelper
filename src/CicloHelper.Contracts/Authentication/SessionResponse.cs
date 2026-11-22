namespace CicloHelper.Contracts.Authentication;

/// <summary>
/// Response for current session information.
/// </summary>
public sealed record SessionResponse(
    Guid UserId,
    string Role);
