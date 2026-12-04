using CicloHelper.Application.Common;
using CicloHelper.Contracts.MenstrualTracking;
using CicloHelper.Domain.MenstrualTracking;
using MediatR;

namespace CicloHelper.Application.MenstrualTracking.Queries.GetMenstrualPeriods;

public sealed record GetMenstrualPeriodsQuery(
    Guid UserId,
    int Page = 1,
    int PageSize = 20) : IQuery<Result<GetMenstrualPeriodsResponse>>;

public sealed record GetMenstrualPeriodsResponse(
    IReadOnlyList<MenstrualPeriodResponse> Periods,
    int TotalCount,
    int Page,
    int PageSize);

internal sealed class GetMenstrualPeriodsQueryHandler : IQueryHandler<GetMenstrualPeriodsQuery, Result<GetMenstrualPeriodsResponse>>
{
    private readonly IMenstrualPeriodRepository _repository;

    public GetMenstrualPeriodsQueryHandler(IMenstrualPeriodRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<GetMenstrualPeriodsResponse>> Handle(GetMenstrualPeriodsQuery request, CancellationToken cancellationToken)
    {
        var periods = await _repository.GetByUserIdAsync(request.UserId, cancellationToken);
        
        var totalCount = periods.Count;
        var pagedPeriods = periods
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var response = new GetMenstrualPeriodsResponse(
            pagedPeriods.Select(p => new MenstrualPeriodResponse(
                p.Id,
                p.StartDate,
                p.EndDate,
                p.IsOngoing,
                p.DurationDays,
                p.CreatedAt,
                p.UpdatedAt)).ToList(),
            totalCount,
            request.Page,
            request.PageSize);

        return Result.Success(response);
    }
}
