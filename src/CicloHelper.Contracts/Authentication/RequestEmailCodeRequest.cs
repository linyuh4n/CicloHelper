namespace CicloHelper.Contracts.Authentication;

/// <summary>
/// Request to send a verification code via email.
/// </summary>
public sealed record RequestEmailCodeRequest(
    string Email,
    AltchaPayload? Altcha = null,
    string? IdempotencyKey = null,
    string? RequestHash = null);
