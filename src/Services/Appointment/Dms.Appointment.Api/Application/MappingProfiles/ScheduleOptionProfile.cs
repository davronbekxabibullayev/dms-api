using AutoMapper;
using Dms.Appointment.Contracts.Models;
using Dms.Appointment.Domain.Commands.ScheduleOption;
using Dms.Appointment.Domain.Entities;

namespace Dms.Appointment.Api.Application.MappingProfiles
{
    public class ScheduleOptionProfile : Profile
    {
        public ScheduleOptionProfile()
        {
            CreateMap<CreateScheduleOptionCommand, ScheduleOption>();
            CreateMap<UpdateScheduleOptionCommand, ScheduleOption>();
            CreateMap<ScheduleOption, ScheduleOptionModel>();
        }
    }
}
