namespace CicloHelper.Contracts.MenstrualTracking;

public sealed record MenstrualPeriodResponse(
    Guid Id,
    DateOnly StartDate,
    DateOnly? EndDate,
    bool IsOngoing,
    int? DurationDays,
    DateTimeOffset CreatedAt,
    DateTimeOffset? UpdatedAt);
