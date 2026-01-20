using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Appointment.Api.Application.Queries.Schedule;
using Dms.Appointment.Contracts.Models;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Api.Application.QueryHandlers.Schedule
{
    public sealed record GetAllSchedulesQueryHandler : IQueryHandler<GetSchedulesQuery, IEnumerable<ScheduleModel>>
    {
        private readonly IDbContext _appointmentDbContext;
        private readonly IMapper _mapper;

        public GetAllSchedulesQueryHandler(IDbContext appointmentDbContext, IMapper mapper)
        {
            _appointmentDbContext = appointmentDbContext;
            _mapper = mapper;
        }
        public async Task<IEnumerable<ScheduleModel>> Handle(GetSchedulesQuery request, CancellationToken cancellationToken)
        {
            var schedules = _appointmentDbContext.Schedules
                                                 .ProjectTo<ScheduleModel>(_mapper.ConfigurationProvider)
                                                 .AsEnumerable();

            return schedules;
        }
    }
}
