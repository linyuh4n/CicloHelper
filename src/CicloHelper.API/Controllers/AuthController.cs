using CicloHelper.Application.Authentication;
using CicloHelper.Application.Authentication.Commands.RequestEmailCode;
using CicloHelper.Application.Authentication.Commands.VerifyEmailCode;
using AppRequestEmailCodeResponse = CicloHelper.Application.Authentication.Commands.RequestEmailCode.RequestEmailCodeResponse;
using AppVerifyEmailCodeResponse = CicloHelper.Application.Authentication.Commands.VerifyEmailCode.VerifyEmailCodeResponse;
using ContractsRequestEmailCodeResponse = CicloHelper.Contracts.Authentication.RequestEmailCodeResponse;
using ContractsVerifyEmailCodeResponse = CicloHelper.Contracts.Authentication.VerifyEmailCodeResponse;
using ContractsAltchaChallengeResponse = CicloHelper.Contracts.Authentication.AltchaChallengeResponse;
using ContractsSessionResponse = CicloHelper.Contracts.Authentication.SessionResponse;
using ContractsRequestEmailCodeRequest = CicloHelper.Contracts.Authentication.RequestEmailCodeRequest;
using ContractsVerifyEmailCodeRequest = CicloHelper.Contracts.Authentication.VerifyEmailCodeRequest;
using ContractsCaptchaConfigResponse = CicloHelper.Contracts.Authentication.CaptchaConfigResponse;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace CicloHelper.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
[EnableRateLimiting("auth")]
public sealed class AuthController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IAltchaService _altchaService;

    public AuthController(IMediator mediator, IAltchaService altchaService)
    {
        _mediator = mediator;
        _altchaService = altchaService;
    }

    /// <summary>
    /// Gets the CAPTCHA configuration for the frontend.
    /// </summary>
    [HttpGet("captcha-config")]
    [ProducesResponseType<ContractsCaptchaConfigResponse>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ContractsCaptchaConfigResponse>> GetCaptchaConfig(CancellationToken cancellationToken)
    {
        return Ok(new ContractsCaptchaConfigResponse(_altchaService.IsEnabled));
    }

    /// <summary>
    /// Generates a new ALTCHA challenge for the frontend.
    /// Returns null fields if CAPTCHA is disabled.
    /// </summary>
    [HttpGet("altcha/challenge")]
    [ProducesResponseType<ContractsAltchaChallengeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<ContractsAltchaChallengeResponse>> GetAltchaChallenge(CancellationToken cancellationToken)
    {
        var challenge = await _altchaService.GenerateChallengeAsync(cancellationToken);

        if (challenge == null)
        {
            // CAPTCHA is disabled - return empty challenge
            return Ok(new ContractsAltchaChallengeResponse(null, null, null, null, null, null));
        }

        return Ok(new ContractsAltchaChallengeResponse(
            Challenge: challenge.Challenge,
            Salt: challenge.Salt,
            Algorithm: challenge.Algorithm,
            Signature: challenge.Signature,
            MaxNumber: challenge.MaxNumber,
            ExpiresAt: challenge.ExpiresAt));
    }

    /// <summary>
    /// Requests a verification code to be sent to the user's email.
    /// </summary>
    [HttpPost("email/request-code")]
    [ProducesResponseType<ContractsRequestEmailCodeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ContractsRequestEmailCodeResponse>> RequestEmailCode(
        [FromBody] ContractsRequestEmailCodeRequest request,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        CancellationToken cancellationToken)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

        var command = new RequestEmailCodeCommand(
            request.Email,
            request.Altcha,
            ipAddress,
            idempotencyKey,
            request.RequestHash);

        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsSuccess)
        {
            // Add Idempotency-Replay header if this was a replay (set on Response directly)
            if (!string.IsNullOrWhiteSpace(idempotencyKey))
            {
                Response.Headers["Idempotency-Replay"] = "true";
            }
            
            return Ok(result.Value);
        }

        var statusCode = result.Error?.Code switch
        {
            "AUTH.INVALID_EMAIL" => StatusCodes.Status400BadRequest,
            "AUTH.TOO_MANY_REQUESTS" => StatusCodes.Status429TooManyRequests,
            "AUTH.ALTCHA_REQUIRED" => StatusCodes.Status400BadRequest,
            "AUTH.ALTCHA_EXPIRED" => StatusCodes.Status400BadRequest,
            "AUTH.ALTCHA_INVALID_SIGNATURE" => StatusCodes.Status400BadRequest,
            "AUTH.ALTCHA_INVALID_SOLUTION" => StatusCodes.Status400BadRequest,
            "AUTH.ALTCHA_INVALID" => StatusCodes.Status400BadRequest,
            "AUTH.ALTCHA_VALIDATION_ERROR" => StatusCodes.Status500InternalServerError,
            "AUTH.IDEMPOTENCY_CONFLICT" => StatusCodes.Status409Conflict,
            "AUTH.IDEMPOTENCY_PENDING" => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

        return Problem(
            detail: result.Error?.Message ?? "Unknown error",
            statusCode: statusCode,
            instance: HttpContext.Request.Path);
    }

    /// <summary>
    /// Verifies the email verification code.
    /// </summary>
    [HttpPost("email/verify-code")]
    [ProducesResponseType<ContractsVerifyEmailCodeResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ContractsVerifyEmailCodeResponse>> VerifyEmailCode(
        [FromBody] ContractsVerifyEmailCodeRequest request,
        CancellationToken cancellationToken)
    {
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();

        var command = new VerifyEmailCodeCommand(
            request.Email,
            request.Code,
            ipAddress);

        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return Problem(
            detail: result.Error?.Message ?? "Unknown error",
            statusCode: result.Error?.Code switch
            {
                "AUTH.INVALID_EMAIL" => StatusCodes.Status400BadRequest,
                "AUTH.INVALID_CODE_FORMAT" => StatusCodes.Status400BadRequest,
                "AUTH.CODE_NOT_FOUND" => StatusCodes.Status401Unauthorized,
                "AUTH.INVALID_CODE" => StatusCodes.Status401Unauthorized,
                "AUTH.MAX_ATTEMPTS" => StatusCodes.Status429TooManyRequests,
                "AUTH.ADMIN_NOT_ALLOWED" => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status500InternalServerError
            },
            instance: HttpContext.Request.Path);
    }

    /// <summary>
    /// Logs out the current user.
    /// </summary>
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout(CancellationToken cancellationToken)
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }

    /// <summary>
    /// Gets the current session information.
    /// </summary>
    [HttpGet("session")]
    [ProducesResponseType<ContractsSessionResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<ContractsSessionResponse>> GetSession(CancellationToken cancellationToken)
    {
        if (!User.Identity?.IsAuthenticated ?? true)
        {
            return Unauthorized();
        }

        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        var roleClaim = User.FindFirst(System.Security.Claims.ClaimTypes.Role);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            return Unauthorized();
        }

        return Ok(new ContractsSessionResponse(userId, roleClaim?.Value ?? "User"));
    }
}
