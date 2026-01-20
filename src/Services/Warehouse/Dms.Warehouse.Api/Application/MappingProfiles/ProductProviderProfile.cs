using AutoMapper;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Commands.ProductProvider;
using Dms.Warehouse.Domain.Entities;

namespace Dms.Warehouse.Api.Application.MappingProfiles
{
    public class ProductProviderProfile : Profile
    {
        public ProductProviderProfile()
        {
            CreateMap<CreateProductProviderCommand, ProductProvider>();
            CreateMap<UpdateProductProviderCommand, ProductProvider>();
            CreateMap<ProductProvider, ProductProviderModel>();
        }
    }
}
