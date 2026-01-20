using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Appointment.Api.Application.Queries.ScheduleOption;
using Dms.Appointment.Contracts.Models;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Api.Application.QueryHandlers.ScheduleOption
{
    public sealed record GetAllScheduleOptionsQueryHandler : IQueryHandler<GetScheduleOptionsQuery, IEnumerable<ScheduleOptionModel>>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public GetAllScheduleOptionsQueryHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ScheduleOptionModel>> Handle(GetScheduleOptionsQuery request, CancellationToken cancellationToken)
        {
            var scheduleOptions = _context.ScheduleOptions
                                          .ProjectTo<ScheduleOptionModel>(_mapper.ConfigurationProvider)
                                          .AsEnumerable();

            return scheduleOptions;
        }
    }
}
