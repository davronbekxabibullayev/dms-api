using AutoMapper;
using Dms.Appointment.Domain.Commands.ScheduleRestriction;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Api.Application.CommandHandlers.ScheduleRestriction
{
    public sealed record UpdateScheduleRestrictionCommandHandler : ICommandHandler<UpdateScheduleRestrictionCommand, Guid>
    {
        private readonly IDbContext _appointmentDbContext;
        private readonly IMapper _mapper;

        public UpdateScheduleRestrictionCommandHandler(IDbContext appointmentDbContext, IMapper mapper)
        {
            _appointmentDbContext = appointmentDbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateScheduleRestrictionCommand request, CancellationToken cancellationToken)
        {
            var restriction = await _appointmentDbContext.ScheduleRestrictions
                                                         .FirstOrDefaultAsync(x => x.Id == request.scheduleRestrictionId, cancellationToken);

            if (restriction == null)
            {
                throw new NotFoundException("Restriction Not Found!");
            }

            if (request.From >= request.To)
            {
                throw new ApplicationException("The EndDate must be greater than the StartDate!");
            }

            var schedule = await _appointmentDbContext.Schedules
                                                      .FirstOrDefaultAsync(x => x.Id == restriction.ScheduleId, cancellationToken);

            if (schedule.ScheduleRestrictions.Any(x => x.From <= request.From && x.To >= request.To))
            {
                throw new DublicationException("Restriction");
            }

            restriction = _mapper.Map(request, restriction);

            _appointmentDbContext.ScheduleRestrictions.Update(restriction);
            await _appointmentDbContext.SaveChangesAsync(cancellationToken);

            return restriction.Id;
        }
    }
}
