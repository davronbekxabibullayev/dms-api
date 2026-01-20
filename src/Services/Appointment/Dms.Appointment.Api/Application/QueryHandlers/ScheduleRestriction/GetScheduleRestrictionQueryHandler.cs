using AutoMapper;
using Dms.Appointment.Api.Application.Queries.ScheduleRestriction;
using Dms.Appointment.Contracts.Models;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Api.Application.QueryHandlers.ScheduleRestriction
{
    public sealed record GetScheduleRestrictionQueryHandler : IQueryHandler<GetScheduleRestrictionQuery, ScheduleRestrictionModel>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public GetScheduleRestrictionQueryHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        public async Task<ScheduleRestrictionModel> Handle(GetScheduleRestrictionQuery request, CancellationToken cancellationToken)
        {
            var scheduleRestriction = await _context.ScheduleRestrictions
                                                    .FirstOrDefaultAsync(x => x.Id == request.ScheduleRestrictionId, cancellationToken);

            if (scheduleRestriction == null)
            {
                throw new NotFoundException("schedule Restriction is not found!");
            }

            var scheduleRestrictionModel = _mapper.Map<ScheduleRestrictionModel>(scheduleRestriction);

            return scheduleRestrictionModel;
        }
    }
}
