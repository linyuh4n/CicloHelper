using CicloHelper.Domain.Common;

namespace CicloHelper.Domain.MenstrualTracking;

public sealed class MenstrualPeriod : BaseEntity
{
    private MenstrualPeriod() { } // EF Core

    public MenstrualPeriod(Guid userId, DateOnly startDate, DateOnly? endDate = null)
    {
        UserId = userId;
        StartDate = startDate;
        EndDate = endDate;
    }

    public Guid UserId { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly? EndDate { get; private set; }

    public bool IsOngoing => EndDate == null;
    public int? DurationDays => EndDate.HasValue ? EndDate.Value.DayNumber - StartDate.DayNumber + 1 : null;

    public void UpdateStartDate(DateOnly startDate)
    {
        if (EndDate.HasValue && startDate > EndDate.Value)
            throw new InvalidOperationException("Start date cannot be after end date.");

        StartDate = startDate;
        SetUpdatedAt();
    }

    public void UpdateEndDate(DateOnly? endDate)
    {
        if (endDate.HasValue && endDate.Value < StartDate)
            throw new InvalidOperationException("End date cannot be before start date.");

        EndDate = endDate;
        SetUpdatedAt();
    }

    public void Finalize(DateOnly endDate)
    {
        if (endDate < StartDate)
            throw new InvalidOperationException("End date cannot be before start date.");

        EndDate = endDate;
        SetUpdatedAt();
    }

    public void Reopen()
    {
        EndDate = null;
        SetUpdatedAt();
    }
}
