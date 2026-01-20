using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.ClinicAddress;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class ClinicAddressProfile : Profile
    {
        public ClinicAddressProfile()
        {
            CreateMap<CreateClinicAddressForModelCommand, ClinicAddress>();
            CreateMap<UpdateClinicAddressCommand, ClinicAddress>();
            CreateMap<ClinicAddress, ClinicWithAddressRequest>();
        }
    }

}
