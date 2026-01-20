using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Domain.Commands.ScheduleRestriction
{
    public sealed record CreateScheduleRestrictionCommand(DateTimeOffset From,
            DateTimeOffset To,
            Guid ScheduleId,
            bool IsActive
        ) : ICommand<Guid>;
}
