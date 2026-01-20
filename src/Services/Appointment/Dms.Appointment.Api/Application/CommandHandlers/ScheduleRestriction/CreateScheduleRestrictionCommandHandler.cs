using AutoMapper;
using Dms.Appointment.Domain.Commands.ScheduleRestriction;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Api.Application.CommandHandlers.ScheduleRestriction
{
    public sealed record CreateScheduleRestrictionCommandHandler : ICommandHandler<CreateScheduleRestrictionCommand, Guid>
    {
        private readonly IDbContext _appointmentDbContext;
        private readonly IMapper _mapper;

        public CreateScheduleRestrictionCommandHandler(IDbContext appointmentDbContext, IMapper mapper)
        {
            _appointmentDbContext = appointmentDbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateScheduleRestrictionCommand request, CancellationToken cancellationToken)
        {
            if (request.From >= request.To)
            {
                throw new ApplicationException("The EndDate must be greater than the StartDate!");
            }

            var scheduleRestriction = await _appointmentDbContext.ScheduleRestrictions.FirstOrDefaultAsync(x => x.ScheduleId == request.ScheduleId
                                                                                                //     && x.IsActive == true
                                                                                                     && x.From <= request.From && x.To >= request.To, cancellationToken);

            if (scheduleRestriction != null)
            {
                throw new DublicationException();
            }

            var schedule = await _appointmentDbContext.Schedules.FirstOrDefaultAsync(x => x.Id == request.ScheduleId, cancellationToken);

            if (schedule == null)
            {
                throw new NotFoundException("Selected Schedule Not Found!");
            }

            scheduleRestriction = _mapper.Map(request, scheduleRestriction);

            await _appointmentDbContext.ScheduleRestrictions.AddAsync(scheduleRestriction, cancellationToken);
            schedule.ScheduleRestrictions.Add(scheduleRestriction);
            await _appointmentDbContext.SaveChangesAsync(cancellationToken);

            return scheduleRestriction.Id;
        }
    }
}
