using AutoMapper;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.Tooth;
using Dms.Common.Domain.Entities;

namespace Dms.Common.Api.Application.MappingProfiles
{
    public class ToothProfile : Profile
    {
        public ToothProfile()
        {
            CreateMap<CreateToothCommand, Tooth>();
            CreateMap<UpdateToothCommand, Tooth>();
            CreateMap<Tooth, ToothModel>();
        }
    }
}
