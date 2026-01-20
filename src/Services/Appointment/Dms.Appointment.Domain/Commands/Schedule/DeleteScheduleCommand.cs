using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Domain.Commands.Schedule
{
    public sealed record DeleteScheduleCommand(Guid scheduleId) : ICommand<bool>;
}
