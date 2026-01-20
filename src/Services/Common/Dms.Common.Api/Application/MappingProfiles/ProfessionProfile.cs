using AutoMapper;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.Profession;
using Dms.Common.Domain.Entities;

namespace Dms.Common.Api.Application.MappingProfiles
{
    public class ProfessionProfile : Profile
    {
        public ProfessionProfile()
        {
            CreateMap<Profession, ProfessionModel>();
            CreateMap<ProfessionModel, Profession>();
            CreateMap<Profession, CreateProfessionCommand>();
            CreateMap<CreateProfessionCommand, Profession>();
            CreateMap<UpdateProfessionCommand, Profession>();

        }
    }
}
