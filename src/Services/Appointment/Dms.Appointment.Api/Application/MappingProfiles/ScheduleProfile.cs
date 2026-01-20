using AutoMapper;
using Dms.Appointment.Contracts.Models;
using Dms.Appointment.Domain.Commands.Schedule;
using Dms.Appointment.Domain.Entities;

namespace Dms.Appointment.Api.Application.MappingProfiles
{
    public class ScheduleProfile : Profile
    {
        public ScheduleProfile()
        {
            CreateMap<CreateScheduleCommand, Schedule>();
            CreateMap<UpdateScheduleCommand, Schedule>();
            CreateMap<Schedule, ScheduleModel>();
        }
    }
}
