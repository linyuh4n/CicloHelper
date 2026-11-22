using CicloHelper.Application.Common;
using CicloHelper.Domain.Authentication;
using CicloHelper.Domain.Common;
using MediatR;
using System.Security.Cryptography;

namespace CicloHelper.Application.Authentication.Commands.VerifyEmailCode;

public sealed record VerifyEmailCodeCommand(string Email, string Code, string? IpAddress = null) : ICommand<Result<VerifyEmailCodeResponse>>;

public sealed record VerifyEmailCodeResponse(bool Success, Guid UserId, string Role);

internal sealed class VerifyEmailCodeCommandHandler : ICommandHandler<VerifyEmailCodeCommand, Result<VerifyEmailCodeResponse>>
{
    private readonly IEmailVerificationCodeRepository _codeRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICodeHasher _codeHasher;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISessionService _sessionService;

    public VerifyEmailCodeCommandHandler(
        IEmailVerificationCodeRepository codeRepository,
        IUserRepository userRepository,
        ICodeHasher codeHasher,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        ISessionService sessionService)
    {
        _codeRepository = codeRepository;
        _userRepository = userRepository;
        _codeHasher = codeHasher;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
        _sessionService = sessionService;
    }

    public async Task<Result<VerifyEmailCodeResponse>> Handle(VerifyEmailCodeCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var code = request.Code.Trim();

        if (!Email.IsValidFormat(normalizedEmail))
            return Result.Failure<VerifyEmailCodeResponse>(AuthErrors.InvalidEmailFormat);

        if (string.IsNullOrWhiteSpace(code) || code.Length != 6 || !code.All(char.IsDigit))
            return Result.Failure<VerifyEmailCodeResponse>(AuthErrors.InvalidCodeFormat);

        // Find the latest valid code for this email
        var verificationCode = await _codeRepository.GetLatestValidAsync(normalizedEmail, cancellationToken);
        if (verificationCode == null)
            return Result.Failure<VerifyEmailCodeResponse>(AuthErrors.CodeNotFoundOrExpired);

        // Check attempts
        if (verificationCode.FailedAttempts >= 5)
        {
            verificationCode.MarkAsInvalidated();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Failure<VerifyEmailCodeResponse>(AuthErrors.MaxAttemptsExceeded);
        }

        // Verify code hash (timing-safe)
        var codeHash = _codeHasher.Hash(code);
        if (!CryptographicOperations.FixedTimeEquals(
            System.Text.Encoding.UTF8.GetBytes(verificationCode.CodeHash),
            System.Text.Encoding.UTF8.GetBytes(codeHash)))
        {
            verificationCode.IncrementFailedAttempts();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Failure<VerifyEmailCodeResponse>(AuthErrors.InvalidCode);
        }

        // Code is valid - mark as used atomically
        verificationCode.MarkAsUsed();

        // Get or create user
        var user = await _userRepository.GetByNormalizedEmailAsync(normalizedEmail, cancellationToken);

        if (user == null)
        {
            // Create new user (common user, not admin)
            user = new User(normalizedEmail, UserRole.User, AuthProvider.EmailCode);
            await _userRepository.AddAsync(user, cancellationToken);
        }
        else if (user.Role == UserRole.Admin)
        {
            // Admin users cannot authenticate via email code flow
            return Result.Failure<VerifyEmailCodeResponse>(AuthErrors.AdminNotAllowed);
        }

        user.RecordLogin();

        // Create session
        await _sessionService.CreateSessionAsync(user.Id, user.Role.ToString(), cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new VerifyEmailCodeResponse(true, user.Id, user.Role.ToString()));
    }
}
