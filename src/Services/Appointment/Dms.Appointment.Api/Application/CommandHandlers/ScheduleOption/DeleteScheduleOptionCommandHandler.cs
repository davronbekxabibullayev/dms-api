using Dms.Appointment.Domain.Commands.ScheduleOption;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Api.Application.CommandHandlers.ScheduleOption
{
    public sealed record DeleteScheduleOptionCommandHandler : ICommandHandler<DeleteScheduleOptionCommand, bool>
    {
        private readonly IDbContext _appointmentDbContext;

        public DeleteScheduleOptionCommandHandler(IDbContext appointmentDbContext)
        {
            _appointmentDbContext = appointmentDbContext;
        }
        public async Task<bool> Handle(DeleteScheduleOptionCommand request, CancellationToken cancellationToken)
        {
            var scheduleOption = await _appointmentDbContext.ScheduleOptions
                                                            .FirstOrDefaultAsync(x => x.Id == request.ScheduleOptionId, cancellationToken);

            if (scheduleOption == null)
            {
                throw new ApplicationException("ScheduleOption Already is Deleted!");
            }

            _appointmentDbContext.ScheduleOptions.Remove(scheduleOption);
            var result = await _appointmentDbContext.SaveChangesAsync(cancellationToken);

            return result > 0;
        }
    }
}
