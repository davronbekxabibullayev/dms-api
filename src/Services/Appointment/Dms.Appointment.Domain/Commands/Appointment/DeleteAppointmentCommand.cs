using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Domain.Commands.Appointment
{
    public sealed record DeleteAppointmentCommand(Guid Id)
        : ICommand<bool>;
}
