using AutoMapper;
using Dms.Appointment.Contracts.Application.Queries.Schedule;
using Dms.Appointment.Contracts.Models;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Api.Application.QueryHandlers.Schedule
{
    public sealed record GetScheduleQueryHandler : IQueryHandler<GetScheduleQuery, ScheduleModel>
    {
        private readonly IDbContext _appointmentDbContext;
        private readonly IMapper _mapper;

        public GetScheduleQueryHandler(IDbContext appointmentDbContext, IMapper mapper)
        {
            _appointmentDbContext = appointmentDbContext;
            _mapper = mapper;
        }
        public async Task<ScheduleModel> Handle(GetScheduleQuery request, CancellationToken cancellationToken)
        {
            var schedule = await _appointmentDbContext.Schedules
                                                      .FirstOrDefaultAsync(x => x.Id == request.ScheduleId, cancellationToken);

            if (schedule == null)
            {
                throw new NotFoundException("schedule is not found!");
            }

            var scheduleModel = _mapper.Map<ScheduleModel>(schedule);

            return scheduleModel;
        }
    }
}
