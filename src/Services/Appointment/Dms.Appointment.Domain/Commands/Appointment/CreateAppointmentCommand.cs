using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Domain.Commands.Appointment
{
    public sealed record CreateAppointmentCommand(DateTimeOffset Date,
        Guid AppointantId,
        Guid AttandanceId) : ICommand<Guid>;
}
