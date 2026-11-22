using Altcha;
using CicloHelper.Application.Authentication;
using CicloHelper.Contracts.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace CicloHelper.Infrastructure.Authentication;

/// <summary>
/// Implementation of ALTCHA challenge generation and validation using the official ALTCHA library.
/// </summary>
public sealed class AltchaService : IAltchaService
{
    private readonly string _hmacKey;
    private readonly ILogger<AltchaService> _logger;
    private readonly bool _isEnabled;

    public AltchaService(IConfiguration configuration, ILogger<AltchaService> logger)
    {
        _isEnabled = configuration.GetValue<bool>("Auth:UseCaptcha", true);

        if (_isEnabled)
        {
            var hmacKey = configuration["Altcha:HmacKey"] ?? Environment.GetEnvironmentVariable("ALTCHA_HMAC_KEY");
            if (string.IsNullOrWhiteSpace(hmacKey) || hmacKey.Length < 32)
            {
                throw new InvalidOperationException("ALTCHA HMAC key not configured or too short (minimum 32 characters).");
            }
            _hmacKey = hmacKey;
        }
        else
        {
            _hmacKey = string.Empty;
        }

        _logger = logger;
    }

    public bool IsEnabled => _isEnabled;

    public Task<AltchaChallenge> GenerateChallengeAsync(CancellationToken cancellationToken = default)
    {
        if (!_isEnabled)
        {
            return Task.FromResult(new AltchaChallenge(
                Challenge: string.Empty,
                Salt: string.Empty,
                Algorithm: "SHA-256",
                Signature: string.Empty,
                MaxNumber: 1000000,
                ExpiresAt: DateTimeOffset.UtcNow.AddSeconds(300).ToUnixTimeSeconds()));
        }

        try
        {
            // Generate challenge with 5 minutes expiry (300 seconds)
            var options = new CreateChallengeOptions
            {
                Algorithm = "SHA-256",
                Cost = 10000, // CPU cost for proof of work
                ExpiresAt = DateTimeOffset.UtcNow.AddSeconds(300),
                HmacAlgorithm = AltchaHashAlgorithm.Sha256,
                HmacSignatureSecret = _hmacKey
            };

            var challenge = AltchaPow.CreateChallenge(options);

            var expiresAt = challenge.Parameters.ExpiresAt ?? DateTimeOffset.UtcNow.AddSeconds(300).ToUnixTimeSeconds();

            return Task.FromResult(new AltchaChallenge(
                Challenge: challenge.Parameters.Nonce ?? string.Empty,
                Salt: challenge.Parameters.Salt ?? string.Empty,
                Algorithm: challenge.Parameters.Algorithm ?? "SHA-256",
                Signature: challenge.Signature ?? string.Empty,
                MaxNumber: 1000000,
                ExpiresAt: (long)expiresAt));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to generate ALTCHA challenge");
            throw;
        }
    }

    public Task<AltchaValidationResult> ValidateAsync(AltchaPayload payload, CancellationToken cancellationToken = default)
    {
        if (!_isEnabled)
        {
            // When CAPTCHA is disabled, always return valid
            return Task.FromResult(new AltchaValidationResult(true));
        }

        try
        {
            // Reconstruct the challenge from the payload
            var challenge = new Challenge
            {
                Parameters = new ChallengeParameters
                {
                    Algorithm = payload.Challenge.Parameters.Algorithm ?? "SHA-256",
                    Nonce = payload.Challenge.Parameters.Nonce ?? string.Empty,
                    Salt = payload.Challenge.Parameters.Salt ?? string.Empty,
                    Cost = payload.Challenge.Parameters.Cost,
                    ExpiresAt = payload.Challenge.Parameters.ExpiresAt,
                    KeyPrefix = payload.Challenge.Parameters.KeyPrefix ?? string.Empty,
                    KeyLength = payload.Challenge.Parameters.KeyLength ?? 0,
                    MemoryCost = payload.Challenge.Parameters.MemoryCost,
                    Parallelism = payload.Challenge.Parameters.Parallelism
                },
                Signature = payload.Challenge.Signature ?? string.Empty
            };

            var solution = new Solution
            {
                Counter = payload.Solution.Counter,
                DerivedKey = payload.Solution.DerivedKey ?? string.Empty,
                Time = payload.Solution.Time
            };

            var verifyOptions = new VerifySolutionOptions
            {
                Challenge = challenge,
                Solution = solution,
                HmacAlgorithm = AltchaHashAlgorithm.Sha256,
                HmacSignatureSecret = _hmacKey
            };

            var result = AltchaPow.VerifySolution(verifyOptions);

            if (result.Verified)
            {
                _logger.LogInformation("ALTCHA validation successful");
                return Task.FromResult(new AltchaValidationResult(true));
            }
            else
            {
                var errorCode = result.Expired ? "EXPIRED" :
                               result.InvalidSignature == true ? "INVALID_SIGNATURE" :
                               result.InvalidSolution == true ? "INVALID_SOLUTION" : "INVALID";
                var errorMessage = result.Expired ? "ALTCHA challenge expired" :
                                  result.InvalidSignature == true ? "Invalid signature" :
                                  result.InvalidSolution == true ? "Invalid solution" : "Invalid ALTCHA payload";

                _logger.LogWarning("ALTCHA validation failed: {ErrorCode} - {ErrorMessage}", errorCode, errorMessage);
                return Task.FromResult(new AltchaValidationResult(false, errorCode, errorMessage));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating ALTCHA payload");
            return Task.FromResult(new AltchaValidationResult(
                false,
                "VALIDATION_ERROR",
                "Failed to validate ALTCHA challenge"));
        }
    }
}
