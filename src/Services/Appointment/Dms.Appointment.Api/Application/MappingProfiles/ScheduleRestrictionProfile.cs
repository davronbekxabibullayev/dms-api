using AutoMapper;
using Dms.Appointment.Contracts.Models;
using Dms.Appointment.Domain.Commands.ScheduleRestriction;
using Dms.Appointment.Domain.Entities;

namespace Dms.Appointment.Api.Application.MappingProfiles
{
    public class ScheduleRestrictionProfile : Profile
    {
        public ScheduleRestrictionProfile()
        {
            CreateMap<CreateScheduleRestrictionCommand, ScheduleRestriction>();
            CreateMap<UpdateScheduleRestrictionCommand, ScheduleRestriction>();
            CreateMap<ScheduleRestriction, ScheduleRestrictionModel>();
        }
    }
}
