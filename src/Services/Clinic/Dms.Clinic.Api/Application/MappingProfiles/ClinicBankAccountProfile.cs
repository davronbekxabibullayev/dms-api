using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.ClinicBankAccount;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class ClinicBankAccountProfile : Profile
    {
        public ClinicBankAccountProfile()
        {
            CreateMap<CreateClinicBankAccountCommand, ClinicBankAccount>();
            CreateMap<UpdateClinicBankAccountCommand, ClinicBankAccount>();
            CreateMap<ClinicBankAccount, ClinicBankAccountModel>();
        }
    }
}
