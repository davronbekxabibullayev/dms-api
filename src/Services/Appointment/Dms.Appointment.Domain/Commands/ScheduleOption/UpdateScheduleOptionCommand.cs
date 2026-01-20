using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Domain.Commands.ScheduleOption
{
    public sealed record UpdateScheduleOptionCommand(Guid ScheduleOptionId,
         TimeSpan BeginTime,
         TimeSpan EndTime,
         DayOfWeek WeekDay
    ) : ICommand<Guid>;
}
