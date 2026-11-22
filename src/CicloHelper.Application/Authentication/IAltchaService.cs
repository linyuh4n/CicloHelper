using System.Threading;
using System.Threading.Tasks;
using CicloHelper.Contracts.Authentication;

namespace CicloHelper.Application.Authentication;

/// <summary>
/// Interface for ALTCHA challenge generation and validation.
/// </summary>
public interface IAltchaService
{
    /// <summary>
    /// Gets whether ALTCHA CAPTCHA is enabled.
    /// </summary>
    bool IsEnabled { get; }

    /// <summary>
    /// Generates a new ALTCHA challenge for the frontend to solve.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Challenge data including challenge, salt, algorithm, and signature.</returns>
    Task<AltchaChallenge> GenerateChallengeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates an ALTCHA solution payload from the frontend.
    /// </summary>
    /// <param name="payload">The ALTCHA payload to validate.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Validation result with success status and error details if any.</returns>
    Task<AltchaValidationResult> ValidateAsync(AltchaPayload payload, CancellationToken cancellationToken = default);
}

/// <summary>
/// Represents an ALTCHA challenge returned to the frontend.
/// </summary>
public sealed record AltchaChallenge(
    string Challenge,
    string Salt,
    string Algorithm,
    string Signature,
    int MaxNumber,
    long ExpiresAt);

/// <summary>
/// Result of ALTCHA validation.
/// </summary>
public sealed record AltchaValidationResult(
    bool IsValid,
    string? ErrorCode = null,
    string? ErrorMessage = null);
