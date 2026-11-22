using CicloHelper.Domain.Common;

namespace CicloHelper.Domain.Authentication;

public sealed class EmailVerificationCode : BaseEntity
{
    private EmailVerificationCode() { } // EF Core

    public EmailVerificationCode(
        string normalizedEmail,
        string codeHash,
        DateTimeOffset expiresAtUtc,
        string? requestIpHash = null)
    {
        NormalizedEmail = normalizedEmail;
        CodeHash = codeHash;
        ExpiresAtUtc = expiresAtUtc;
        RequestIpHash = requestIpHash;
    }

    public string NormalizedEmail { get; private set; } = string.Empty;
    public string CodeHash { get; private set; } = string.Empty;
    public DateTimeOffset ExpiresAtUtc { get; private set; }
    public DateTimeOffset? UsedAtUtc { get; private set; }
    public DateTimeOffset? InvalidatedAtUtc { get; private set; }
    public int FailedAttempts { get; private set; }
    public string? RequestIpHash { get; private set; }
    public Guid CorrelationId { get; private set; } = Guid.NewGuid();

    public bool IsExpired => DateTimeOffset.UtcNow >= ExpiresAtUtc;
    public bool IsUsed => UsedAtUtc.HasValue;
    public bool IsInvalidated => InvalidatedAtUtc.HasValue;
    public bool IsValid => !IsExpired && !IsUsed && !IsInvalidated;

    public void MarkAsUsed()
    {
        if (IsUsed)
            throw new InvalidOperationException("Code already used.");
        if (IsExpired)
            throw new InvalidOperationException("Code expired.");
        if (IsInvalidated)
            throw new InvalidOperationException("Code invalidated.");

        UsedAtUtc = DateTimeOffset.UtcNow;
        SetUpdatedAt();
    }

    public void MarkAsInvalidated()
    {
        InvalidatedAtUtc = DateTimeOffset.UtcNow;
        SetUpdatedAt();
    }

    public void IncrementFailedAttempts()
    {
        FailedAttempts++;
        SetUpdatedAt();
    }
}
