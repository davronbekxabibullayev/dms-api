using AutoMapper;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Commands.IncomeItem;
using Dms.Warehouse.Domain.Entities;

namespace Dms.Warehouse.Api.Application.MappingProfiles
{
    public class ProductIncomeItemProfile : Profile
    {
        public ProductIncomeItemProfile()
        {
            CreateMap<CreateIncomeItemCommand, IncomeItem>();
            CreateMap<UpdateIncomeItemCommand, IncomeItem>();
            CreateMap<IncomeItem, IncomeItemModel>();
        }
    }
}
