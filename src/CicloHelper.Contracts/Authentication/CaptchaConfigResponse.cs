namespace CicloHelper.Contracts.Authentication;

/// <summary>
/// Response indicating whether CAPTCHA is enabled.
/// </summary>
public sealed record CaptchaConfigResponse(bool UseCaptcha);
