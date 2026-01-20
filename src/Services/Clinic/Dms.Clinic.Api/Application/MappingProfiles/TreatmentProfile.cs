using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.Treatment;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class TreatmentProfile : Profile
    {
        public TreatmentProfile()
        {
            CreateMap<CreateTreatmentCommand, Treatment>();
            CreateMap<UpdateTreatmentCommand, Treatment>();
            CreateMap<Treatment, TreatmentModel>();
        }
    }
}
