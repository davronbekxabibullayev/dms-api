using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.Clinic;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class ClinicProfile : Profile
    {
        public ClinicProfile()
        {
            CreateMap<CreateClinicCommand, Domain.Entities.Clinic>();
            CreateMap<UpdateClinicCommand, Domain.Entities.Clinic>();
            CreateMap<Domain.Entities.Clinic, ClinicModel>();
        }
    }
}
