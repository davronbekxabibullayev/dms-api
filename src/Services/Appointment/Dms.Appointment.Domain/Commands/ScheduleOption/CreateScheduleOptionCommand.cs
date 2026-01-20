using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Domain.Commands.ScheduleOption
{
    public sealed record CreateScheduleOptionCommand(TimeSpan BeginTime,
           TimeSpan EndTime,
           Guid ScheduleId,
           DayOfWeek WeekDay
        ) : ICommand<Guid>;
}
