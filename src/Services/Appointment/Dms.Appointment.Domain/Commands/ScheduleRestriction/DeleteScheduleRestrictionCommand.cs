using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Domain.Commands.ScheduleRestriction
{
    public sealed record DeleteScheduleRestrictionCommand(Guid ScheduleRestrictionId) : ICommand<bool>;
}
