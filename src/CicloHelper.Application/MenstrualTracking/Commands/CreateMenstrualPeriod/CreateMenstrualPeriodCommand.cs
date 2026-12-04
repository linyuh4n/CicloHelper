using CicloHelper.Application.Common;
using CicloHelper.Application.Authentication;
using CicloHelper.Contracts.MenstrualTracking;
using CicloHelper.Domain.MenstrualTracking;
using MediatR;

namespace CicloHelper.Application.MenstrualTracking.Commands.CreateMenstrualPeriod;

public sealed record CreateMenstrualPeriodCommand(
    Guid UserId,
    DateOnly StartDate,
    DateOnly? EndDate = null) : ICommand<Result<CreateMenstrualPeriodResponse>>;

public sealed record CreateMenstrualPeriodResponse(
    Guid Id,
    DateOnly StartDate,
    DateOnly? EndDate,
    bool IsOngoing,
    int? DurationDays,
    DateTimeOffset CreatedAt);

internal sealed class CreateMenstrualPeriodCommandHandler : ICommandHandler<CreateMenstrualPeriodCommand, Result<CreateMenstrualPeriodResponse>>
{
    private readonly IMenstrualPeriodRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateMenstrualPeriodCommandHandler(
        IMenstrualPeriodRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<CreateMenstrualPeriodResponse>> Handle(CreateMenstrualPeriodCommand request, CancellationToken cancellationToken)
    {
        if (request.EndDate.HasValue && request.EndDate.Value < request.StartDate)
        {
            return Result.Failure<CreateMenstrualPeriodResponse>(MenstrualPeriodErrors.InvalidDates);
        }

        var period = new MenstrualPeriod(request.UserId, request.StartDate, request.EndDate);
        await _repository.AddAsync(period, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var response = new CreateMenstrualPeriodResponse(
            period.Id,
            period.StartDate,
            period.EndDate,
            period.IsOngoing,
            period.DurationDays,
            period.CreatedAt);

        return Result.Success(response);
    }
}
