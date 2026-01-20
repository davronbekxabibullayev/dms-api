using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.Bank;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class BankProfile : Profile
    {
        public BankProfile()
        {
            CreateMap<CreateBankAddressCommand, Bank>();
            CreateMap<UpdateBankAddressCommand, Bank>();
            CreateMap<Bank, BankModel>();
        }
    }
}
