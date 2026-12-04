using CicloHelper.Application.Common;
using CicloHelper.Application.Authentication;
using CicloHelper.Contracts.MenstrualTracking;
using CicloHelper.Domain.MenstrualTracking;
using MediatR;

namespace CicloHelper.Application.MenstrualTracking.Commands.UpdateMenstrualPeriod;

public sealed record UpdateMenstrualPeriodCommand(
    Guid UserId,
    Guid PeriodId,
    DateOnly StartDate,
    DateOnly? EndDate = null) : ICommand<Result<MenstrualPeriodResponse>>;

internal sealed class UpdateMenstrualPeriodCommandHandler : ICommandHandler<UpdateMenstrualPeriodCommand, Result<MenstrualPeriodResponse>>
{
    private readonly IMenstrualPeriodRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateMenstrualPeriodCommandHandler(
        IMenstrualPeriodRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<MenstrualPeriodResponse>> Handle(UpdateMenstrualPeriodCommand request, CancellationToken cancellationToken)
    {
        var period = await _repository.GetByIdAsync(request.PeriodId, cancellationToken);

        if (period == null)
        {
            return Result.Failure<MenstrualPeriodResponse>(MenstrualPeriodErrors.NotFound);
        }
        if (period.UserId != request.UserId)
        {
            return Result.Failure<MenstrualPeriodResponse>(MenstrualPeriodErrors.AccessDenied);
        }

        try
        {
            if (request.EndDate.HasValue)
            {
                if (request.EndDate.Value < request.StartDate)
                {
                    return Result.Failure<MenstrualPeriodResponse>(MenstrualPeriodErrors.InvalidDates);
                }

                if (period.EndDate.HasValue)
                {
                    // Already finalized - update end date
                    period.UpdateEndDate(request.EndDate);
                }
                else
                {
                    // Finalize an ongoing period

                    period.Finalize(request.EndDate.Value);
                }
            }
            else
            {
                // Reopen - remove end date
                if (!period.EndDate.HasValue)
                {
                    return Result.Failure<MenstrualPeriodResponse>(MenstrualPeriodErrors.InvalidDates);
                }
                period.Reopen();
            }

            // Update start date if different
            if (period.StartDate != request.StartDate)
            {
                period.UpdateStartDate(request.StartDate);
            }

            await _repository.UpdateAsync(period, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            var response = new MenstrualPeriodResponse(
                period.Id,
                period.StartDate,
                period.EndDate,
                period.IsOngoing,
                period.DurationDays,
                period.CreatedAt,
                period.UpdatedAt);

            return Result.Success(response);
        }
        catch (InvalidOperationException ex)
        {
            return Result.Failure<MenstrualPeriodResponse>(new Error("MENSTRUAL_PERIOD.INVALID_OPERETION", ex.Message));
        }
    }
}