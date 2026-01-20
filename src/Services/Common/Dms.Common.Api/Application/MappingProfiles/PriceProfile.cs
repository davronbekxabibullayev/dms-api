using AutoMapper;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.Price;
using Dms.Common.Domain.Entities;

namespace Dms.Common.Api.Application.MappingProfiles
{
    public class PriceProfile : Profile
    {
        public PriceProfile()
        {
            CreateMap<CreatePriceCommand, Price>();
            CreateMap<UpdatePriceCommand, Price>();
            CreateMap<Price, PriceModel>();
        }
    }
}
