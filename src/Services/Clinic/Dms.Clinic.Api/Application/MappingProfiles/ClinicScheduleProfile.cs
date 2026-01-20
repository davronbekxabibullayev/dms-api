using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.ClinicSchedule;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class ClinicScheduleProfile : Profile
    {
        public ClinicScheduleProfile()
        {
            CreateMap<CreateClinicScheduleCommand, ClinicSchedule>();
            CreateMap<UpdateClinicScheduleCommand, ClinicSchedule>();
            CreateMap<ClinicSchedule, ClinicScheduleModel>();
        }
    }
}
