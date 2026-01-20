using AutoMapper;
using AutoMapper.QueryableExtensions;
using Dms.Appointment.Contracts.Models;
using Dms.Appointment.Domain.Queries.Appointment;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;

namespace Dms.Appointment.Api.Application.QueryHandlers.Appointment
{
    public sealed record GetAllAppointmentsQueryHandler : IQueryHandler<GetAppointmentsQuery, IEnumerable<AppointmentModel>>
    {
        private readonly IDbContext _appointmentDbContext;
        private readonly IMapper _mapper;

        public GetAllAppointmentsQueryHandler(IDbContext appointmentDbContext, IMapper mapper)
        {
            _appointmentDbContext = appointmentDbContext;
            _mapper = mapper;
        }
        public async Task<IEnumerable<AppointmentModel>> Handle(GetAppointmentsQuery request, CancellationToken cancellationToken)
        {
            var appointmentModels = _appointmentDbContext.Appointments
                                                         .ProjectTo<AppointmentModel>(_mapper.ConfigurationProvider)
                                                         .AsEnumerable();

            return appointmentModels;
        }
    }
}
