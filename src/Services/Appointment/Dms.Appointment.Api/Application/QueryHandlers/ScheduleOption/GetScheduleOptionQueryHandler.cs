using AutoMapper;
using Dms.Appointment.Api.Application.Queries.ScheduleOption;
using Dms.Appointment.Contracts.Models;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Api.Application.QueryHandlers.ScheduleOption
{
    public sealed record GetScheduleOptionQueryHandler : IQueryHandler<GetScheduleOptionQuery, ScheduleOptionModel>
    {
        private readonly IDbContext _context;
        private readonly IMapper _mapper;

        public GetScheduleOptionQueryHandler(IDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ScheduleOptionModel> Handle(GetScheduleOptionQuery request, CancellationToken cancellationToken)
        {
            var scheduleOption = await _context.ScheduleOptions
                                               .FirstOrDefaultAsync(x => x.Id == request.ScheduleOptionId, cancellationToken);

            if (scheduleOption == null)
            {
                throw new NotFoundException("schedule option is not found!");
            }

            var scheduleOptionModel = _mapper.Map<ScheduleOptionModel>(scheduleOption);

            return scheduleOptionModel;
        }
    }
}
