using CicloHelper.Domain.Authentication;

namespace CicloHelper.Application.Authentication;

public interface IEmailVerificationCodeRepository
{
    Task<EmailVerificationCode?> GetLatestValidAsync(string normalizedEmail, CancellationToken cancellationToken = default);
    Task AddAsync(EmailVerificationCode code, CancellationToken cancellationToken = default);
    Task InvalidateActiveCodesAsync(string normalizedEmail, CancellationToken cancellationToken = default);
    Task<int> CountRecentRequestsAsync(string normalizedEmail, DateTimeOffset since, CancellationToken cancellationToken = default);
}

public interface IIdempotencyKeyRepository
{
    Task<IdempotencyKey?> GetByKeyAndOperationAsync(string key, string operationType, CancellationToken cancellationToken = default);
    Task AddAsync(IdempotencyKey idempotencyKey, CancellationToken cancellationToken = default);
    Task UpdateAsync(IdempotencyKey idempotencyKey, CancellationToken cancellationToken = default);
}

public interface IUserRepository
{
    Task<User?> GetByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(User user, CancellationToken cancellationToken = default);
    Task<bool> ExistsByNormalizedEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default);
}

public interface IEmailSender
{
    Task<bool> SendVerificationCodeAsync(string toEmail, string code, string maskedEmail, CancellationToken cancellationToken = default);
}

public interface ICodeGenerator
{
    string Generate();
}

public interface ICodeHasher
{
    string Hash(string code);
    string HashIp(string ip);
    bool Verify(string code, string hash);
}

public interface IDateTimeProvider
{
    DateTimeOffset UtcNow { get; }
}

public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

public interface ISessionService
{
    Task CreateSessionAsync(Guid userId, string role, CancellationToken cancellationToken = default);
    Task RevokeSessionAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<SessionInfo?> GetSessionAsync(Guid userId, CancellationToken cancellationToken = default);
}

public sealed record SessionInfo(Guid UserId, string Role, DateTimeOffset CreatedAt, DateTimeOffset ExpiresAt);

public interface ICleanupService
{
    Task CleanupExpiredCodesAsync(CancellationToken cancellationToken = default);
    Task CleanupExpiredIdempotencyKeysAsync(CancellationToken cancellationToken = default);
}
