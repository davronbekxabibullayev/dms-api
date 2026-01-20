using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.Employee;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class EmployeeProfile : Profile
    {
        public EmployeeProfile()
        {
            CreateMap<UpdateEmployeeCommand, Employee>();
            CreateMap<CreateEmployeeCommand, Employee>();
            CreateMap<Employee, EmployeeModel>();
        }
    }
}
