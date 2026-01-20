using AutoMapper;
using Dms.Appointment.Contracts.Models;
using Dms.Appointment.Domain.Queries.Appointment;
using Dms.Appointment.Infrastructure.Persistance;
using Dms.Common.Abstractions.Mediator;
using Dms.Core.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Dms.Appointment.Api.Application.QueryHandlers.Appointment
{
    public sealed record GetAppointmentQueryHandler : IQueryHandler<GetAppointmentQuery, AppointmentModel>
    {
        private readonly IDbContext _appointmentDbContext;
        private readonly IMapper _mapper;

        public GetAppointmentQueryHandler(IDbContext appointmentDbContext, IMapper mapper)
        {
            _appointmentDbContext = appointmentDbContext;
            _mapper = mapper;
        }
        public async Task<AppointmentModel> Handle(GetAppointmentQuery request, CancellationToken cancellationToken)
        {
            var appointment = await _appointmentDbContext.Appointments.FirstOrDefaultAsync(x => x.Id == request.AppointmentId, cancellationToken);

            if (appointment == null)
            {
                throw new NotFoundException("appointment is not found!");
            }

            var appontmentModel = _mapper.Map<AppointmentModel>(appointment);

            return appontmentModel;
        }
    }
}
