using Dms.Appointment.Domain.Commands.Appointment;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Api.Application.CommandHandlers.Appointment
{
    public sealed record DeleteAppointmentCommandHandler : ICommandHandler<DeleteAppointmentCommand, bool>
    {
        private readonly IDbContext _appointmentDbContext;
        public DeleteAppointmentCommandHandler(IDbContext appointmentDbContext)
        {
            _appointmentDbContext = appointmentDbContext;
        }
        public async Task<bool> Handle(DeleteAppointmentCommand request, CancellationToken cancellationToken)
        {
            var appointment = await _appointmentDbContext.Appointments.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (appointment == null)
            {
                throw new ApplicationException("Appointment Already is Deleted!");
            }

            _appointmentDbContext.Appointments.Remove(appointment);
            var result = await _appointmentDbContext.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
