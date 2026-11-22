using CicloHelper.Application.Common;
using CicloHelper.Contracts.Authentication;
using CicloHelper.Domain.Authentication;
using CicloHelper.Domain.Common;
using MediatR;

namespace CicloHelper.Application.Authentication.Commands.RequestEmailCode;

public sealed record RequestEmailCodeCommand(
    string Email,
    AltchaPayload? Altcha = null,
    string? IpAddress = null) : ICommand<Result<RequestEmailCodeResponse>>;

public sealed record RequestEmailCodeResponse(bool Sent, string MaskedEmail, int ResendCooldownSeconds);

internal sealed class RequestEmailCodeCommandHandler : ICommandHandler<RequestEmailCodeCommand, Result<RequestEmailCodeResponse>>
{
    private readonly IEmailVerificationCodeRepository _repository;
    private readonly IEmailSender _emailSender;
    private readonly ICodeGenerator _codeGenerator;
    private readonly ICodeHasher _codeHasher;
    private readonly IDateTimeProvider _dateTimeProvider;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAltchaService _altchaService;

    public RequestEmailCodeCommandHandler(
        IEmailVerificationCodeRepository repository,
        IEmailSender emailSender,
        ICodeGenerator codeGenerator,
        ICodeHasher codeHasher,
        IDateTimeProvider dateTimeProvider,
        IUnitOfWork unitOfWork,
        IAltchaService altchaService)
    {
        _repository = repository;
        _emailSender = emailSender;
        _codeGenerator = codeGenerator;
        _codeHasher = codeHasher;
        _dateTimeProvider = dateTimeProvider;
        _unitOfWork = unitOfWork;
        _altchaService = altchaService;
    }

    public async Task<Result<RequestEmailCodeResponse>> Handle(RequestEmailCodeCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        if (!Email.IsValidFormat(normalizedEmail))
            return Result.Failure<RequestEmailCodeResponse>(AuthErrors.InvalidEmailFormat);

        // Validate ALTCHA only if enabled (fail-closed when enabled)
        if (_altchaService.IsEnabled)
        {
            if (request.Altcha == null)
            {
                return Result.Failure<RequestEmailCodeResponse>(
                    new Error("AUTH.ALTCHA_REQUIRED", "Verificação ALTCHA obrigatória."));
            }

            var altchaResult = await _altchaService.ValidateAsync(request.Altcha, cancellationToken);
            if (!altchaResult.IsValid)
            {
                return Result.Failure<RequestEmailCodeResponse>(
                    new Error($"AUTH.ALTCHA_{altchaResult.ErrorCode}", altchaResult.ErrorMessage ?? "Verificação ALTCHA falhou."));
            }
        }

        // Check rate limiting: max 3 requests per hour per email
        var recentRequests = await _repository.CountRecentRequestsAsync(normalizedEmail, _dateTimeProvider.UtcNow.AddHours(-1), cancellationToken);
        if (recentRequests >= 3)
            return Result.Failure<RequestEmailCodeResponse>(AuthErrors.TooManyRequests);

        // Invalidate any existing active codes for this email
        await _repository.InvalidateActiveCodesAsync(normalizedEmail, cancellationToken);

        // Generate new code
        var code = _codeGenerator.Generate();
        var codeHash = _codeHasher.Hash(code);
        var expiresAt = _dateTimeProvider.UtcNow.AddMinutes(10);
        var ipHash = request.IpAddress != null ? _codeHasher.HashIp(request.IpAddress) : null;

        var verificationCode = new EmailVerificationCode(normalizedEmail, codeHash, expiresAt, ipHash);
        await _repository.AddAsync(verificationCode, cancellationToken);

        // Send email
        var maskedEmail = MaskEmail(normalizedEmail);
        var emailSent = await _emailSender.SendVerificationCodeAsync(normalizedEmail, code, maskedEmail, cancellationToken);

        if (!emailSent)
        {
            // If email fails, invalidate the code and return error
            verificationCode.MarkAsInvalidated();
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Failure<RequestEmailCodeResponse>(AuthErrors.EmailSendFailed);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new RequestEmailCodeResponse(true, maskedEmail, 60));
    }

    private static string MaskEmail(string email)
    {
        var parts = email.Split("@");
        if (parts.Length != 2) return email;

        var local = parts[0];
        var domain = parts[1];

        if (local.Length <= 2)
            return local[0] + "***@" + domain;

        return local[0] + "***" + local[^1] + "@" + domain;
    }
}
