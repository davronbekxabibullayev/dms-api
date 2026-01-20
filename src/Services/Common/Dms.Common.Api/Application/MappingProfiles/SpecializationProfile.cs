using AutoMapper;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.Specialization;
using Dms.Common.Domain.Entities;

namespace Dms.Common.Api.Application.MappingProfiles
{
    public class SpecializationProfile : Profile
    {
        public SpecializationProfile()
        {
            CreateMap<Specialization, SpecializationModel>();
            CreateMap<SpecializationModel, Specialization>();
            CreateMap<Specialization, CreateSpecializationCommand>();
            CreateMap<CreateSpecializationCommand, Specialization>();
            CreateMap<UpdateSpecializationCommand, Specialization>();
        }
    }
}
