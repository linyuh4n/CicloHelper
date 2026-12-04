using CicloHelper.Domain.Common;

namespace CicloHelper.Domain.Authentication;

public enum IdempotencyStatus
{
    Pending = 0,
    Completed = 1,
    Failed = 2
}

public sealed class IdempotencyKey : BaseEntity
{
    private IdempotencyKey() { } // EF Core

    public IdempotencyKey(
        string key,
        string operationType,
        string normalizedEmail,
        string requestHash,
        DateTimeOffset expiresAt)
    {
        Key = key;
        OperationType = operationType;
        NormalizedEmail = normalizedEmail;
        RequestHash = requestHash;
        ExpiresAt = expiresAt;
        Status = IdempotencyStatus.Pending;
    }

    public string Key { get; private set; } = string.Empty;
    public string OperationType { get; private set; } = string.Empty;
    public string NormalizedEmail { get; private set; } = string.Empty;
    public string RequestHash { get; private set; } = string.Empty;
    public IdempotencyStatus Status { get; private set; }
    public string? ResponsePayload { get; private set; }
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? CompletedAt { get; private set; }

    public bool IsExpired => DateTimeOffset.UtcNow >= ExpiresAt;
    public bool IsCompleted => Status == IdempotencyStatus.Completed;
    public bool IsPending => Status == IdempotencyStatus.Pending;
    public bool IsFailed => Status == IdempotencyStatus.Failed;

    public void MarkAsCompleted(string responsePayload)
    {
        if (Status == IdempotencyStatus.Completed)
            return; // Idempotent

        Status = IdempotencyStatus.Completed;
        ResponsePayload = responsePayload;
        CompletedAt = DateTimeOffset.UtcNow;
        SetUpdatedAt();
    }

    public void MarkAsFailed()
    {
        Status = IdempotencyStatus.Failed;
        ResponsePayload = null;
        SetUpdatedAt();
    }

    public void ResetForRetry()
    {
        if (Status != IdempotencyStatus.Failed)
            throw new InvalidOperationException("Can only reset failed idempotency keys.");

        Status = IdempotencyStatus.Pending;
        ResponsePayload = null;
        SetUpdatedAt();
    }

    public bool ValidateRequestHash(string requestHash)
    {
        return RequestHash == requestHash;
    }
}
