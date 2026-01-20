using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.DoctorSchedule;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class EmployeeScheduleProfile : Profile
    {
        public EmployeeScheduleProfile()
        {
            CreateMap<UpdateEmployeeScheduleCommand, EmployeeSchedule>();
            CreateMap<CreateEmployeeScheduleCommand, EmployeeSchedule>();
            CreateMap<EmployeeSchedule, EmployeeScheduleModel>();
        }
    }
}
