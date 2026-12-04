using CicloHelper.Application.Common;
using CicloHelper.Application.Authentication;
using CicloHelper.Contracts.MenstrualTracking;
using CicloHelper.Domain.MenstrualTracking;
using MediatR;

namespace CicloHelper.Application.MenstrualTracking.Commands.DeleteMenstrualPeriod;

public sealed record DeleteMenstrualPeriodCommand(
    Guid UserId,
    Guid PeriodId) : ICommand<Result>;

internal sealed class DeleteMenstrualPeriodCommandHandler : ICommandHandler<DeleteMenstrualPeriodCommand, Result>
{
    private readonly IMenstrualPeriodRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteMenstrualPeriodCommandHandler(
        IMenstrualPeriodRepository repository,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteMenstrualPeriodCommand request, CancellationToken cancellationToken)
    {
        var period = await _repository.GetByIdAsync(request.PeriodId, cancellationToken);

        if (period == null)
        {
            return Result.Failure(MenstrualPeriodErrors.NotFound);
        }
        if (period.UserId != request.UserId)
        {
            return Result.Failure(MenstrualPeriodErrors.AccessDenied);
        }

        await _repository.DeleteAsync(period, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}