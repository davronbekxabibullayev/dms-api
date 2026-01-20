using AutoMapper;
using Dms.Appointment.Contracts.Models;
using Dms.Appointment.Domain.Commands.Appointment;

namespace Dms.Appointment.Api.Application.MappingProfiles
{
    public class AppointmentProfile : Profile
    {
        public AppointmentProfile()
        {
            CreateMap<CreateAppointmentCommand, Domain.Entities.Appointment>();
            CreateMap<CreateAnonymAppointmentCommand, Domain.Entities.Appointment>();
            CreateMap<UpdateAppointmentCommand, Domain.Entities.Appointment>();
            CreateMap<Domain.Entities.Appointment, AppointmentModel>();
        }
    }
}
