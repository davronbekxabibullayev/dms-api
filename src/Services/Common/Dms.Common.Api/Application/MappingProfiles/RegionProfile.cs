using AutoMapper;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.Region;
using Dms.Common.Domain.Entities;

namespace Dms.Common.Api.Application.MappingProfiles
{
    public class RegionProfile : Profile
    {
        public RegionProfile()
        {
            CreateMap<Region, RegionModel>();
            CreateMap<RegionModel, Region>();
            CreateMap<Region, CreateRegionCommand>();
            CreateMap<CreateRegionCommand, Region>();
            CreateMap<UpdateRegionCommand, Region>();
        }
    }
}
