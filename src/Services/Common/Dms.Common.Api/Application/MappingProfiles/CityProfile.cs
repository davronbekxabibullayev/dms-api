using AutoMapper;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.City;
using Dms.Common.Domain.Entities;

namespace Dms.Common.Api.Application.MappingProfiles
{
    public class CityProfile : Profile
    {
        public CityProfile()
        {
            CreateMap<CreateCityCommand, City>();
            CreateMap<UpdateCityCommand, City>();
            CreateMap<City, CityModel>();
        }
    }
}
