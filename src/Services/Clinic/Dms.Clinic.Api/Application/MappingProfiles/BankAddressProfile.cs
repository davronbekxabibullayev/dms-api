using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.Bank;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class BankAddressProfile : Profile
    {
        public BankAddressProfile()
        {
            CreateMap<CreateBankAddressCommand, BankAddress>();
            CreateMap<UpdateBankAddressCommand, BankAddress>();
            CreateMap<BankAddress, BankAddressModel>();
        }
    }
}
