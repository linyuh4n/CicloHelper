namespace CicloHelper.Contracts.MenstrualTracking;

public sealed record UpdateMenstrualPeriodRequest(
    DateOnly StartDate,
    DateOnly? EndDate = null);
