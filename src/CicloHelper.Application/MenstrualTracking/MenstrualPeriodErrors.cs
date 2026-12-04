using CicloHelper.Application.Common;

namespace CicloHelper.Application.MenstrualTracking;

public static class MenstrualPeriodErrors
{
    public static readonly Error NotFound = new("MENSTRUAL_PERIOD.NOT_FOUND", "Menstrual period not found.");
    public static readonly Error AccessDenied = new("MENSTRUAL_PERIOD.ACCESS_DENIED", "You do not have permission to access this menstrual period.");
    public static readonly Error InvalidDates = new("MENSTRUAL_PERIOD.INVALID_DATES", "End date cannot be before start date.");
    public static readonly Error StartDateAfterEndDate = new("MENSTRUAL_PERIOD.START_DATE_AFTER_END_DATE", "Start date cannot be after end date.");
    public static readonly Error EndDateBeforeStartDate =new("MENSTRUAL_PERIOD.END_DATE_BEFORE_START_DATE", "End date cannot be before start date.");
    public static readonly Error PeriodAlreadyFinalized =new("MENSTRUAL_PERIOD.ALREADY_FINALIZED", "This period is already finalized.");
    public static readonly Error CannotDeleteOtherUser = new("MENSTRUAL_PERIOD.CANNOT_DELETE_OTHER_USER", "Cannot delete another user's menstrual period.");
}