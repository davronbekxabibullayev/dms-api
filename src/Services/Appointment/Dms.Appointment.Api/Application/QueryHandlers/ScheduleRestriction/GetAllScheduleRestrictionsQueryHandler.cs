using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Appointment.Api.Application.Queries.ScheduleRestriction;
using Dms.Appointment.Contracts.Models;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Api.Application.QueryHandlers.ScheduleRestriction
{
    public sealed record GetAllScheduleRestrictionsQueryHandler : IQueryHandler<GetScheduleRestrictionsQuery, IEnumerable<ScheduleRestrictionModel>>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public GetAllScheduleRestrictionsQueryHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ScheduleRestrictionModel>> Handle(GetScheduleRestrictionsQuery request, CancellationToken cancellationToken)
        {

            var scheduleRestrictions = _context.ScheduleRestrictions
                                               .ProjectTo<ScheduleRestrictionModel>(_mapper.ConfigurationProvider)
                                               .AsEnumerable();

            return scheduleRestrictions;
        }
    }
}
