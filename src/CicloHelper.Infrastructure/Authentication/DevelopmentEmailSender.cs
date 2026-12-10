using CicloHelper.Application.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Resend;
using System.Collections.Concurrent;

namespace CicloHelper.Infrastructure.Authentication;

/// <summary>
/// Development email sender that captures emails in-memory for automated tests
/// AND sends real emails to allowlisted addresses via Resend.
/// This implementation MUST ONLY be used in Development environment.
/// </summary>
public sealed class DevelopmentEmailSender : IEmailSender
{
    private static readonly ConcurrentDictionary<string, List<CapturedEmail>> _capturedEmails = new();
    private readonly IResend _resend;
    private readonly string _fromEmail;
    private readonly string _fromName;
    private readonly HashSet<string> _allowlistedEmails;
    private readonly ILogger<DevelopmentEmailSender> _logger;

    public DevelopmentEmailSender(
        IConfiguration configuration,
        ILogger<DevelopmentEmailSender> logger)
    {
        var apiKey = configuration["Resend:ApiKey"] ?? Environment.GetEnvironmentVariable("RESEND_API_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("Resend API key not configured for DevelopmentEmailSender.");

        _resend = ResendClient.Create(apiKey);
        _fromEmail = configuration["Resend:FromEmail"] ?? "no-reply@ciclohelper.app";
        _fromName = configuration["Resend:FromName"] ?? "CicloHelper";
        _logger = logger;

        // Read allowlisted emails from environment variable (comma-separated)
        var allowlist = configuration["DEV_EMAIL_ALLOWLIST"] ?? Environment.GetEnvironmentVariable("DEV_EMAIL_ALLOWLIST") ?? string.Empty;
        _allowlistedEmails = allowlist
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(e => e.Trim().ToLowerInvariant())
            .ToHashSet();

        _logger.LogInformation("DevelopmentEmailSender initialized. Allowlisted emails: {Count}", _allowlistedEmails.Count);
    }

    public async Task<bool> SendVerificationCodeAsync(string toEmail, string code, string maskedEmail, CancellationToken cancellationToken = default)
    {
        // ALWAYS capture in memory for automated tests (TestEmailEndpoints)
        var capturedEmail = new CapturedEmail
        {
            ToEmail = toEmail,
            Code = code,
            MaskedEmail = maskedEmail,
            SentAt = DateTimeOffset.UtcNow
        };

        var key = toEmail.Trim().ToLowerInvariant();
        _capturedEmails.AddOrUpdate(key, [capturedEmail], (_, list) => { list.Add(capturedEmail); return list; });

        _logger.LogInformation("Development email captured for {MaskedEmail}. Code: {Code}", maskedEmail, code);

        // ALSO send real email if address is allowlisted
        var normalizedToEmail = toEmail.Trim().ToLowerInvariant();
        if (_allowlistedEmails.Contains(normalizedToEmail))
        {
            try
            {
                var subject = "Seu código de acesso ao CicloHelper";
                var htmlBody = BuildEmailTemplate(code, maskedEmail);

                var response = await _resend.EmailSendAsync(new EmailMessage
                {
                    From = $"{_fromName} <{_fromEmail}>",
                    To = new[] { toEmail },
                    Subject = subject,
                    HtmlBody = htmlBody
                }, cancellationToken);

                if (response.Success && response.Content != Guid.Empty)
                {
                    _logger.LogInformation("Development email SENT to {MaskedEmail}. Resend Id: {ResendId}", maskedEmail, response.Content);
                }
                else
                {
                    _logger.LogWarning("Failed to send development email to {MaskedEmail}: empty or invalid response. Success: {Success}", maskedEmail, response.Success);
                }
            }
            catch (Exception ex)
            {
                // Log but don't fail - the in-memory capture already succeeded for tests
                _logger.LogError(ex, "Error sending real email to {MaskedEmail} (in-memory capture succeeded)", maskedEmail);
            }
        }
        else
        {
            _logger.LogInformation("Email to {MaskedEmail} not in allowlist - captured in memory only (no real send)", maskedEmail);
        }

        return true; // Always return true since in-memory capture succeeded
    }

    // Static methods for test endpoints (same as TestEmailSender)
    public static List<CapturedEmail> GetEmailsFor(string email)
    {
        var key = email.Trim().ToLowerInvariant();
        return _capturedEmails.TryGetValue(key, out var list) ? list : [];
    }

    public static CapturedEmail? GetLatestEmailFor(string email)
    {
        var emails = GetEmailsFor(email);
        return emails.Count > 0 ? emails[^1] : null;
    }

    public static string? GetLatestCodeFor(string email)
    {
        return GetLatestEmailFor(email)?.Code;
    }

    public static void ClearEmailsFor(string email)
    {
        var key = email.Trim().ToLowerInvariant();
        _capturedEmails.TryRemove(key, out _);
    }

    public static void ClearAllEmails()
    {
        _capturedEmails.Clear();
    }

    public static IReadOnlyDictionary<string, List<CapturedEmail>> GetAllEmails()
    {
        return _capturedEmails;
    }

    public sealed class CapturedEmail
    {
        public string ToEmail { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string MaskedEmail { get; set; } = string.Empty;
        public DateTimeOffset SentAt { get; set; }
    }

    private static string BuildEmailTemplate(string code, string maskedEmail)
    {
        return $@"<!DOCTYPE html>
<html lang=""pt-BR"">
<head>
    <meta charset=""UTF-8"">
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
    <title>Código de Acesso - CicloHelper</title>
</head>
<body style=""margin: 0; padding: 0; font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, sans-serif; background-color: #f3f4f6;"">
    <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"" style=""max-width: 600px; margin: 40px auto; background-color: #ffffff; border-radius: 12px; overflow: hidden; box-shadow: 0 4px 6px -1px rgba(0, 0, 0, 0.1);"">
        <tr>
            <td style=""padding: 40px 32px;"">
                <!-- Header -->
                <table role=""presentation"" width=""100%"" cellspacing=""0"" cellpadding=""0"">
                    <tr>
                        <td style=""text-align: center; padding-bottom: 24px;"">
                            <div style=""display: inline-block; width: 48px; height: 48px; background: linear-gradient(135deg, #7c3aed 0%, #a855f7 100%); border-radius: 12px; text-align: center; line-height: 48px;"">
                                <svg width=""24"" height=""24"" viewBox=""0 0 24 24"" fill=""none"" stroke=""white"" stroke-width=""2"" style=""vertical-align: middle;"">
                                    <path stroke-linecap=""round"" stroke-linejoin=""round"" d=""M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z""/>
                                </svg>
                            </div>
                        </td>
                    </tr>
                </table>

                <!-- Title -->
                <h1 style=""margin: 0 0 16px; font-size: 24px; font-weight: 700; color: #111827; text-align: center;"">
                    Código de Acesso
                </h1>

                <!-- Message -->
                <p style=""margin: 0 0 24px; font-size: 16px; color: #4b5563; line-height: 1.6; text-align: center;"">
                    Olá! Você solicitou acesso ao <strong>CicloHelper</strong> para o e-mail <strong>{maskedEmail}</strong>.
                </p>

                <!-- Code Box -->
                <div style=""text-align: center; margin: 32px 0;"">
                    <div style=""display: inline-block; background: #f9fafb; border: 2px dashed #d1d5db; border-radius: 12px; padding: 24px 32px;"">
                        <span style=""font-family: 'SF Mono', 'Monaco', 'Inconsolata', 'Fira Mono', monospace; font-size: 36px; font-weight: 700; color: #7c3aed; letter-spacing: 8px;"">
                            {FormatCode(code)}
                        </span>
                    </div>
                </div>

                <!-- Info -->
                <div style=""background: #fef3c7; border: 1px solid #fcd34d; border-radius: 8px; padding: 16px; margin-bottom: 24px;"">
                    <p style=""margin: 0; font-size: 14px; color: #92400e; text-align: center;"">
                        <strong>⏰ Este código expira em 10 minutos.</strong><br>
                        Use apenas uma vez. Não compartilhe com ninguém.
                    </p>
                </div>

                <!-- Warning -->
                <p style=""margin: 0 0 24px; font-size: 13px; color: #6b7280; text-align: center;"">
                    Se você não solicitou este acesso, por favor ignore este e-mail.
                </p>

                <!-- Footer -->
                <hr style=""border: none; border-top: 1px solid #e5e7eb; margin: 24px 0;"">
                <p style=""margin: 0; font-size: 12px; color: #9ca3af; text-align: center;"">
                    © 2026 CicloHelper. Todos os direitos reservados.<br>
                    Acompanhamento menstrual inteligente com privacidade e segurança.
                </p>
            </td>
        </tr>
    </table>
</body>
</html>";
    }

    private static string FormatCode(string code)
    {
        return string.Join(" ", code.Select(c => c.ToString()));
    }
}
