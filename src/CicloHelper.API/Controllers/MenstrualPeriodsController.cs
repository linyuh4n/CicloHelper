using CicloHelper.Application.MenstrualTracking.Commands.CreateMenstrualPeriod;
using CicloHelper.Application.MenstrualTracking.Commands.DeleteMenstrualPeriod;
using CicloHelper.Application.MenstrualTracking.Commands.UpdateMenstrualPeriod;
using CicloHelper.Application.MenstrualTracking.Queries.GetMenstrualPeriodById;
using CicloHelper.Application.MenstrualTracking.Queries.GetMenstrualPeriods;
using CicloHelper.Contracts.MenstrualTracking;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CicloHelper.API.Controllers;

[ApiController]
[Route("api/v1/menstrual-periods")]
public sealed class MenstrualPeriodsController : ControllerBase
{
    private readonly IMediator _mediator;

    public MenstrualPeriodsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            throw new UnauthorizedAccessException("User not authenticated");
        }
        return userId;
    }

    /// <summary>
    /// Creates a new menstrual period record.
    /// </summary>
    [HttpPost]
    [ProducesResponseType<CreateMenstrualPeriodResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<CreateMenstrualPeriodResponse>> Create(
        [FromBody] CreateMenstrualPeriodRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        var command = new CreateMenstrualPeriodCommand(userId, request.StartDate, request.EndDate);
        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsSuccess)
        {
            return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
        }

        return Problem(
            detail: result.Error?.Message ?? "Failed to create menstrual period",
            statusCode: result.Error?.Code == "MENSTRUAL_PERIOD.INVALID_DATES" 
                ? StatusCodes.Status400BadRequest 
                : StatusCodes.Status500InternalServerError,
            instance: HttpContext.Request.Path);
    }

    /// <summary>
    /// Gets all menstrual periods for the current user.
    /// </summary>
    [HttpGet]
    [ProducesResponseType<GetMenstrualPeriodsResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<GetMenstrualPeriodsResponse>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        var query = new GetMenstrualPeriodsQuery(userId, page, pageSize);
        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return Problem(
            detail: result.Error?.Message ?? "Failed to get menstrual periods",
            statusCode: StatusCodes.Status500InternalServerError,
            instance: HttpContext.Request.Path);
    }

    /// <summary>
    /// Gets a specific menstrual period by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<MenstrualPeriodResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MenstrualPeriodResponse>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        var query = new GetMenstrualPeriodByIdQuery(userId, id);
        var result = await _mediator.Send(query, cancellationToken);

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        return Problem(
            detail: result.Error?.Message ?? "Menstrual period not found",
            statusCode: result.Error?.Code == "MENSTRUAL_PERIOD.NOT_FOUND" 
                ? StatusCodes.Status404NotFound 
                : StatusCodes.Status403Forbidden,
            instance: HttpContext.Request.Path);
    }

    /// <summary>
    /// Updates a menstrual period.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType<MenstrualPeriodResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MenstrualPeriodResponse>> Update(
        Guid id,
        [FromBody] UpdateMenstrualPeriodRequest request,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        var command = new UpdateMenstrualPeriodCommand(userId, id, request.StartDate, request.EndDate);
        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsSuccess)
        {
            return Ok(result.Value);
        }

        var statusCode = result.Error?.Code switch
        {
            "MENSTRUAL_PERIOD.NOT_FOUND" => StatusCodes.Status404NotFound,
            "MENSTRUAL_PERIOD.ACCESS_DENIED" => StatusCodes.Status403Forbidden,
            "MENSTRUAL_PERIOD.INVALID_DATES" => StatusCodes.Status400BadRequest,
            "MENSTRUAL_PERIOD.INVALID_OPERATION" => StatusCodes.Status400BadRequest,
            _ => StatusCodes.Status500InternalServerError
        };

        return Problem(
            detail: result.Error?.Message ?? "Failed to update menstrual period",
            statusCode: statusCode,
            instance: HttpContext.Request.Path);
    }

    /// <summary>
    /// Deletes a menstrual period.
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        var command = new DeleteMenstrualPeriodCommand(userId, id);
        var result = await _mediator.Send(command, cancellationToken);

        if (result.IsSuccess)
        {
            return NoContent();
        }

        var statusCode = result.Error?.Code switch
        {
            "MENSTRUAL_PERIOD.NOT_FOUND" => StatusCodes.Status404NotFound,
            "MENSTRUAL_PERIOD.ACCESS_DENIED" => StatusCodes.Status403Forbidden,
            _ => StatusCodes.Status500InternalServerError
        };

        return Problem(
            detail: result.Error?.Message ?? "Failed to delete menstrual period",
            statusCode: statusCode,
            instance: HttpContext.Request.Path);
    }
}

