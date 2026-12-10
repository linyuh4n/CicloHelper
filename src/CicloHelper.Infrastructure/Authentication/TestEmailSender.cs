using CicloHelper.Application.Authentication;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace CicloHelper.Infrastructure.Authentication;

/// <summary>
/// Test-only email sender that captures emails in memory for retrieval during automated tests.
/// This implementation MUST NOT be used in Production.
/// </summary>
public sealed class TestEmailSender : IEmailSender
{
    private static readonly ConcurrentDictionary<string, List<CapturedEmail>> _capturedEmails = new();
    private readonly ILogger<TestEmailSender> _logger;

    public TestEmailSender(ILogger<TestEmailSender> logger)
    {
        _logger = logger;
    }

    public async Task<bool> SendVerificationCodeAsync(string toEmail, string code, string maskedEmail, CancellationToken cancellationToken = default)
    {
        var email = new CapturedEmail
        {
            ToEmail = toEmail,
            Code = code,
            MaskedEmail = maskedEmail,
            SentAt = DateTimeOffset.UtcNow
        };

        var key = toEmail.Trim().ToLowerInvariant();
        _capturedEmails.AddOrUpdate(key, [email], (_, list) => { list.Add(email); return list; });

        _logger.LogInformation("Test email captured for {MaskedEmail}. Code: {Code}", maskedEmail, code);
        return await Task.FromResult(true);
    }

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
}
