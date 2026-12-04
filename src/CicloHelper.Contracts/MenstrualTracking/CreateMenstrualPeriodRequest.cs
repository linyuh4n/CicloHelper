namespace CicloHelper.Contracts.MenstrualTracking;

public sealed record CreateMenstrualPeriodRequest(
    DateOnly StartDate,
    DateOnly? EndDate = null);
