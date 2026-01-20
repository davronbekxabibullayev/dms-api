using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.ClinicBank;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class ClinicBankProfile : Profile
    {
        public ClinicBankProfile()
        {
            CreateMap<CreateClinicBankCommand, ClinicBank>();
            CreateMap<UpdateClinicBankCommand, ClinicBank>();
            CreateMap<ClinicBank, ClinicBankModel>();
        }
    }
}
