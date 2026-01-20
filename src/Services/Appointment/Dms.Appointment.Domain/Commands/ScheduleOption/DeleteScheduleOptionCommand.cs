using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Domain.Commands.ScheduleOption
{
    public sealed record DeleteScheduleOptionCommand(Guid ScheduleOptionId) : ICommand<bool>;
}
