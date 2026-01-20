using AutoMapper;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Commands.Product;
using Dms.Warehouse.Domain.Entities;

namespace Dms.Warehouse.Api.Application.MappingProfiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<CreateProductCommand, Product>();
            CreateMap<UpdateProductCommand, Product>();
            CreateMap<Product, WareHouseModel>();
        }
    }
}
