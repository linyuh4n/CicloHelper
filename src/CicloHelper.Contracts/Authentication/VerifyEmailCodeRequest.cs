namespace CicloHelper.Contracts.Authentication;

/// <summary>
/// Request to verify an email verification code.
/// </summary>
public sealed record VerifyEmailCodeRequest(
    string Email,
    string Code);
