using AutoMapper;
using Dms.Appointment.Domain.Commands.Schedule;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Api.Application.CommandHandlers.Schedule
{
    public sealed record UpdateScheduleCommandHandler : ICommandHandler<UpdateScheduleCommand, Guid>
    {
        private readonly IDbContext _appointmentDbContext;
        private readonly IMapper _mapper;

        public UpdateScheduleCommandHandler(IDbContext appointmentDbContext, IMapper mapper)
        {
            _appointmentDbContext = appointmentDbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateScheduleCommand request, CancellationToken cancellationToken)
        {
            if (request.From >= request.To)
            {
                throw new ApplicationException("The EndDate must be greater than the StartDate!");
            }

            var schedule = await _appointmentDbContext.Schedules
                                                      .FirstOrDefaultAsync(x => x.Id == request.ScheduleId, cancellationToken);

            if (schedule == null)
            {
                throw new NotFoundException("Schedule Not Found!");
            }

            schedule = _mapper.Map(request, schedule);

            _appointmentDbContext.Schedules.Update(schedule);
            await _appointmentDbContext.SaveChangesAsync(cancellationToken);

            return schedule.Id;
        }
    }
}
