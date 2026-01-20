using AutoMapper;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.Country;
using Dms.Common.Domain.Entities;

namespace Dms.Common.Api.Application.MappingProfiles
{
    public class CountryProfile : Profile
    {
        public CountryProfile()
        {
            CreateMap<Country, CountryModel>();
            CreateMap<CountryModel, Country>();
            CreateMap<Country, CreateCountryCommand>();
            CreateMap<CreateCountryCommand, Country>();
            CreateMap<UpdateCountryCommand, Country>();
        }
    }
}
