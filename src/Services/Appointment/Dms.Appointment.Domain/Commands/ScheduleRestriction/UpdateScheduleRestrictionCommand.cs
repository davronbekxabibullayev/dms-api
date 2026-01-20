using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Domain.Commands.ScheduleRestriction
{
    public sealed record UpdateScheduleRestrictionCommand(Guid scheduleRestrictionId,
            DateTimeOffset From,
            DateTimeOffset To,
            bool IsActive
        ) : ICommand<Guid>;
}
