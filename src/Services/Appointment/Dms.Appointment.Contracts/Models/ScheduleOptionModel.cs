namespace Dms.Appointment.Contracts.Models
{
    public record ScheduleOptionModel(Guid Id,
     TimeSpan BeginTime,
     TimeSpan EndTime,
     Guid ScheduleId,
     DayOfWeek[] WeekDay);
}
