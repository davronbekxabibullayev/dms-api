using AutoMapper;
using Dms.Appointment.Domain.Commands.ScheduleOption;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Api.Application.CommandHandlers.ScheduleOption
{
    public sealed record CreateScheduleOptionCommandHandler : ICommandHandler<CreateScheduleOptionCommand, Guid>
    {
        private readonly IDbContext _appointmentDbContext;
        private readonly IMapper _mapper;

        public CreateScheduleOptionCommandHandler(IDbContext appointmentDbContext, IMapper mapper)
        {
            _appointmentDbContext = appointmentDbContext;
            _mapper = mapper;
        }
        public async Task<Guid> Handle(CreateScheduleOptionCommand request, CancellationToken cancellationToken)
        {
            if (request.BeginTime >= request.EndTime)
            {
                throw new ApplicationException("The EndDate must be greater than the StartDate!");
            }

            var scheduleOption = await _appointmentDbContext.ScheduleOptions.Include(x=>x.ScheduleOptionDays)
                                                            .FirstOrDefaultAsync(x => x.ScheduleId == request.ScheduleId
                                                                                      && (x.BeginTime == request.BeginTime || x.EndTime == request.EndTime)
                                                                                      && x.ScheduleId == request.ScheduleId, cancellationToken) ;
            if (scheduleOption != null)
            {
                throw new AlreadyExistException("ScheduleOption Already Exist!");
            }

            scheduleOption = _mapper.Map(request, scheduleOption);

            await _appointmentDbContext.ScheduleOptions.AddAsync(scheduleOption, cancellationToken);
            await _appointmentDbContext.SaveChangesAsync(cancellationToken);

            return scheduleOption.Id;
        }
    }
}
