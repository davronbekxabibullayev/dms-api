using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Domain.Commands.Schedule
{
    public sealed record UpdateScheduleCommand(Guid ScheduleId,
          DateTimeOffset From,
          DateTimeOffset To,
          int Duration
        ) : ICommand<Guid>;
}
