using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.ClinicEmployee;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class ClinicEmployeeProfile : Profile
    {
        public ClinicEmployeeProfile()
        {
            CreateMap<CreateClinicEmployeeCommand, ClinicEmployee>();
            CreateMap<UpdateClinicEmployeeCommand, ClinicEmployee>();
            CreateMap<ClinicEmployee, ClinicEmployeeModel>();
        }
    }
}
