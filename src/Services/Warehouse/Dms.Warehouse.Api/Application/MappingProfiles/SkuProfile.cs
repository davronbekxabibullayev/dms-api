using AutoMapper;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Commands.Sku;
using Dms.Warehouse.Domain.Entities;

namespace Dms.Warehouse.Api.Application.MappingProfiles
{
    public class SkuProfile : Profile
    {
        public SkuProfile()
        {
            CreateMap<CreateSkuCommand, Sku>();
            CreateMap<UpdateSkuCommand, Sku>();
            CreateMap<Sku, SkuModel>();
        }
    }
}