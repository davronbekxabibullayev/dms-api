using AutoMapper;
using Dms.Appointment.Domain.Commands.ScheduleOption;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Api.Application.CommandHandlers.ScheduleOption
{
    public sealed record UpdateScheduleOptionCommandHandler : ICommandHandler<UpdateScheduleOptionCommand, Guid>
    {
        private readonly IDbContext _appointmentDbContext;
        private readonly IMapper _mapper;

        public UpdateScheduleOptionCommandHandler(IDbContext appointmentDbContext, IMapper mapper)
        {
            _appointmentDbContext = appointmentDbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(UpdateScheduleOptionCommand request, CancellationToken cancellationToken)
        {
            if (request.BeginTime >= request.EndTime)
            {
                throw new ApplicationException("The EndDate must be greater than the StartDate!");
            }

            var scheduleOption = await _appointmentDbContext.ScheduleOptions
                                                            .FirstOrDefaultAsync(x => x.Id == request.ScheduleOptionId, cancellationToken);

            if (scheduleOption == null)
            {
                throw new NotFoundException("ScheduleOption is not Found!");
            }

            scheduleOption = _mapper.Map(request, scheduleOption);

            _appointmentDbContext.ScheduleOptions.Update(scheduleOption);
            await _appointmentDbContext.SaveChangesAsync(cancellationToken);

            return scheduleOption.Id;
        }
    }
}
