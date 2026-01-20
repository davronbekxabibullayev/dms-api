using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.DoctorSchedule;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class EmployeeSpecializationProfile : Profile
    {
        public EmployeeSpecializationProfile()
        {
            CreateMap<CreateEmployeeScheduleCommand, EmployeeSpecialization>();
            CreateMap<UpdateEmployeeScheduleCommand, EmployeeSpecialization>();
            CreateMap<EmployeeSpecialization, EmployeeSpecializationModel>();
        }

    }
}
