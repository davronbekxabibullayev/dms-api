using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.PatientAddress;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class PatientAddressProfile : Profile
    {
        public PatientAddressProfile()
        {
            CreateMap<CreatePatientAddressCommand, PatientAddress>();
            CreateMap<UpdatPatientAddressCommand, PatientAddress>();
            CreateMap<PatientAddress, PatientAddressModel>();
        }
    }
}
