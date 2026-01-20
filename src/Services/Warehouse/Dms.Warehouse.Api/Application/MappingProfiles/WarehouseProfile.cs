using AutoMapper;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Commands.Warehouse;

namespace Dms.Warehouse.Api.Application.MappingProfiles
{
    public class WarehouseProfile : Profile
    {
        public WarehouseProfile()
        {
            CreateMap<CreateWarehouseCommand, Warehouse.Domain.Entities.Warehouse>();
            CreateMap<UpdateWareHouseCommand, Warehouse.Domain.Entities.Warehouse>();
            CreateMap<Warehouse.Domain.Entities.Warehouse, WarehouseModel>();

        }
    }
}
