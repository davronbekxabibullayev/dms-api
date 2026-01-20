using Dms.Appointment.Contracts.Requests.Schedule;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Domain.Commands.Schedule
{
    public sealed record CreateScheduleCommand(CreateScheduleRequest Request) : ICommand<Guid>;
}
