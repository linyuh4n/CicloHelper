using CicloHelper.Application.Common;
using CicloHelper.Contracts.MenstrualTracking;
using CicloHelper.Domain.MenstrualTracking;
using MediatR;

namespace CicloHelper.Application.MenstrualTracking.Queries.GetMenstrualPeriodById;

public sealed record GetMenstrualPeriodByIdQuery(
    Guid UserId,
    Guid PeriodId) : IQuery<Result<MenstrualPeriodResponse>>;

internal sealed class GetMenstrualPeriodByIdQueryHandler : IQueryHandler<GetMenstrualPeriodByIdQuery, Result<MenstrualPeriodResponse>>
{
    private readonly IMenstrualPeriodRepository _repository;

    public GetMenstrualPeriodByIdQueryHandler(IMenstrualPeriodRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<MenstrualPeriodResponse>> Handle(GetMenstrualPeriodByIdQuery request, CancellationToken cancellationToken)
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
}
