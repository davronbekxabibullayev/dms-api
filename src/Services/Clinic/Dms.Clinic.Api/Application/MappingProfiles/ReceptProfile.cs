using AutoMapper;
using Dms.Clinic.Contracts.Models;
using Dms.Clinic.Domain.Commands.Recept;
using Dms.Clinic.Domain.Entities;

namespace Dms.Clinic.Api.Application.MappingProfiles
{
    public class ReceptProfile : Profile
    {
        public ReceptProfile()
        {
            CreateMap<CreateReceptCommand, Recept>();
            CreateMap<UpdateReceptCommand, Recept>();
            CreateMap<Recept, ReceptModel>();
        }
    }
}
