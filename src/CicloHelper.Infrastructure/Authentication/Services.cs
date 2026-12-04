using CicloHelper.Application.Authentication;
using CicloHelper.Domain.Authentication;
using CicloHelper.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Resend;
using System.Security.Cryptography;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;

namespace CicloHelper.Infrastructure.Authentication;

public sealed class EmailVerificationCodeRepository : IEmailVerificationCodeRepository
{
    private readonly ApplicationDbContext _context;

    public EmailVerificationCodeRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EmailVerificationCode?> GetLatestValidAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        return await _context.EmailVerificationCodes
            .Where(c => c.NormalizedEmail == normalizedEmail
                && c.ExpiresAtUtc > now
                && c.UsedAtUtc == null
                && c.InvalidatedAtUtc == null)
            .OrderByDescending(c => c.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task AddAsync(EmailVerificationCode code, CancellationToken cancellationToken = default)
    {
        _context.EmailVerificationCodes.Add(code);
        await Task.CompletedTask;
    }

    public async Task InvalidateActiveCodesAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        var activeCodes = await _context.EmailVerificationCodes
            .Where(c => c.NormalizedEmail == normalizedEmail
                && c.ExpiresAtUtc > now
                && c.UsedAtUtc == null
                && c.InvalidatedAtUtc == null)
            .ToListAsync(cancellationToken);

        foreach (var code in activeCodes)
        {
            code.MarkAsInvalidated();
        }
    }

    public async Task<int> CountRecentRequestsAsync(string normalizedEmail, DateTimeOffset since, CancellationToken cancellationToken = default)
    {
        return await _context.EmailVerificationCodes
            .Where(c => c.NormalizedEmail == normalizedEmail && c.CreatedAt >= since)
            .CountAsync(cancellationToken);
    }
}

public sealed class IdempotencyKeyRepository : IIdempotencyKeyRepository
{
    private readonly ApplicationDbContext _context;

    public IdempotencyKeyRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CicloHelper.Domain.Authentication.IdempotencyKey?> GetByKeyAndOperationAsync(string key, string operationType, CancellationToken cancellationToken = default)
    {
        return await _context.IdempotencyKeys
            .FirstOrDefaultAsync(k => k.Key == key && k.OperationType == operationType, cancellationToken);
    }

    public async Task AddAsync(CicloHelper.Domain.Authentication.IdempotencyKey idempotencyKey, CancellationToken cancellationToken = default)
    {
        _context.IdempotencyKeys.Add(idempotencyKey);
        await Task.CompletedTask;
    }

    public async Task UpdateAsync(CicloHelper.Domain.Authentication.IdempotencyKey idempotencyKey, CancellationToken cancellationToken = default)
    {
        _context.IdempotencyKeys.Update(idempotencyKey);
        await Task.CompletedTask;
    }
}

public sealed class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.NormalizedEmail == normalizedEmail && !u.IsDeleted, cancellationToken);
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted, cancellationToken);
    }

    public async Task AddAsync(User user, CancellationToken cancellationToken = default)
    {
        _context.Users.Add(user);
        await Task.CompletedTask;
    }

    public async Task<bool> ExistsByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default)
    {
        return await _context.Users
            .AnyAsync(u => u.NormalizedEmail == normalizedEmail && !u.IsDeleted, cancellationToken);
    }
}

public sealed class ResendEmailSender : IEmailSender
{
    private readonly IResend _resend;
    private readonly string _fromEmail;
    private readonly string _fromName;
    private readonly ILogger<ResendEmailSender> _logger;

    public ResendEmailSender(
        IConfiguration configuration,
        ILogger<ResendEmailSender> logger)
    {
        var apiKey = configuration["Resend:ApiKey"] ?? Environment.GetEnvironmentVariable("RESEND_API_KEY");
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("Resend API key not configured.");

        _resend = ResendClient.Create(apiKey);
        _fromEmail = configuration["Resend:FromEmail"] ?? "no-reply@ciclohelper.app";
        _fromName = configuration["Resend:FromName"] ?? "CicloHelper";
        _logger = logger;
    }

    public async Task<bool> SendVerificationCodeAsync(string toEmail, string code, string maskedEmail, CancellationToken cancellationToken = default)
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

            // Resend SDK returns ResendResponse<Guid> with Content property containing the email ID on success
            // We must validate that the response was successful and contains a valid Content (email ID)
            if (response.Success && response.Content != Guid.Empty)
            {
                _logger.LogInformation("Verification email sent to {MaskedEmail}. Resend Id: {ResendId}", maskedEmail, response.Content);
                return true;
            }

            _logger.LogWarning("Failed to send verification email to {MaskedEmail}: empty or invalid response. Success: {Success}", maskedEmail, response.Success);
            return false;
        }
        catch (ResendException ex)
        {
            _logger.LogError(ex, "Resend API error sending verification email to {MaskedEmail}. Status: {StatusCode}", maskedEmail, ex.StatusCode);
            return false;
        }
        catch (TaskCanceledException ex) when (ex.InnerException is TimeoutException || ex.CancellationToken.IsCancellationRequested)
        {
            _logger.LogError(ex, "Timeout sending verification email to {MaskedEmail}", maskedEmail);
            return false;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Network error sending verification email to {MaskedEmail}", maskedEmail);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error sending verification email to {MaskedEmail}", maskedEmail);
            return false;
        }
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

public sealed class CodeGenerator : ICodeGenerator
{
    private static readonly RandomNumberGenerator _rng = RandomNumberGenerator.Create();

    public string Generate()
    {
        // Use RandomNumberGenerator.GetInt32 for uniform distribution without modulo bias
        var value = RandomNumberGenerator.GetInt32(1_000_000);
        return value.ToString("D6");
    }
}

public sealed class CodeHasher : ICodeHasher
{
    private readonly string _pepper;

    public CodeHasher(IConfiguration configuration)
    {
        _pepper = configuration["Auth:CodeHashPepper"] ?? Environment.GetEnvironmentVariable("CODE_HASH_PEPPER")
            ?? throw new InvalidOperationException("Code hash pepper not configured.");
    }

    public string Hash(string code)
    {
        using var hmac = new HMACSHA256(System.Text.Encoding.UTF8.GetBytes(_pepper));
        var hash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(code));
        return Convert.ToBase64String(hash);
    }

    public string HashIp(string ip)
    {
        using var hmac = new HMACSHA256(System.Text.Encoding.UTF8.GetBytes(_pepper));
        var hash = hmac.ComputeHash(System.Text.Encoding.UTF8.GetBytes(ip));
        return Convert.ToBase64String(hash);
    }

    public bool Verify(string code, string hash)
    {
        var computedHash = Hash(code);
        return CryptographicOperations.FixedTimeEquals(
            System.Text.Encoding.UTF8.GetBytes(computedHash),
            System.Text.Encoding.UTF8.GetBytes(hash));
    }
}

public sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTimeOffset UtcNow => DateTimeOffset.UtcNow;
}

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}

public sealed class CleanupService : ICleanupService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<CleanupService> _logger;

    public CleanupService(ApplicationDbContext context, ILogger<CleanupService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task CleanupExpiredCodesAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        // Delete codes older than 30 days (expired, used, or invalidated)
        var cutoff = now.AddDays(-30);

        var codesToDelete = await _context.EmailVerificationCodes
            .Where(c => (c.ExpiresAtUtc < now || c.UsedAtUtc != null || c.InvalidatedAtUtc != null)
                && c.CreatedAt < cutoff
                && !c.IsDeleted)
            .ToListAsync(cancellationToken);

        if (codesToDelete.Count > 0)
        {
            foreach (var code in codesToDelete)
            {
                code.SoftDelete();
            }

            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Cleaned up {Count} expired email verification codes", codesToDelete.Count);
        }
    }

    public async Task CleanupExpiredIdempotencyKeysAsync(CancellationToken cancellationToken = default)
    {
        var now = DateTimeOffset.UtcNow;
        // Delete idempotency keys older than 2 hours (expired or completed/failed)
        var cutoff = now.AddHours(-2);

        var keysToDelete = await _context.IdempotencyKeys
            .Where(k => (k.ExpiresAt < now || k.Status != IdempotencyStatus.Pending)
                && k.CreatedAt < cutoff
                && !k.IsDeleted)
            .ToListAsync(cancellationToken);

        if (keysToDelete.Count > 0)
        {
            foreach (var key in keysToDelete)
            {
                key.SoftDelete();
            }

            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Cleaned up {Count} expired idempotency keys", keysToDelete.Count);
        }
    }
}

public sealed class CleanupBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<CleanupBackgroundService> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromHours(1);

    public CleanupBackgroundService(IServiceProvider serviceProvider, ILogger<CleanupBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Cleanup background service started");

        // Run immediately on startup
        await RunCleanupAsync(stoppingToken);

        using var timer = new PeriodicTimer(_interval);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await timer.WaitForNextTickAsync(stoppingToken);
                await RunCleanupAsync(stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in cleanup background service");
            }
        }

        _logger.LogInformation("Cleanup background service stopped");
    }

    private async Task RunCleanupAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var cleanupService = scope.ServiceProvider.GetRequiredService<ICleanupService>();

        try
        {
            await cleanupService.CleanupExpiredCodesAsync(cancellationToken);
            await cleanupService.CleanupExpiredIdempotencyKeysAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during cleanup execution");
        }
    }
}
