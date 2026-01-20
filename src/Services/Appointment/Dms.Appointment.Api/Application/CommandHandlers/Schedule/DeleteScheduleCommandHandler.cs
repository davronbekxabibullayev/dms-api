using Dms.Appointment.Domain.Commands.Schedule;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Api.Application.CommandHandlers.Schedule
{
    public sealed record DeleteScheduleCommandHandler : ICommandHandler<DeleteScheduleCommand, bool>
    {
        private readonly IDbContext _appointmentDbContext;

        public DeleteScheduleCommandHandler(IDbContext appointmentDbContext)
        {
            _appointmentDbContext = appointmentDbContext;
        }
        public async Task<bool> Handle(DeleteScheduleCommand request, CancellationToken cancellationToken)
        {
            var schedule = await _appointmentDbContext.Schedules
                                                       .FirstOrDefaultAsync(x => x.Id == request.scheduleId, cancellationToken);

            if (schedule == null)
            {
                throw new ApplicationException("Schedule Already is Deleted!");
            }

            _appointmentDbContext.Schedules.Remove(schedule);
            var result = await _appointmentDbContext.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
