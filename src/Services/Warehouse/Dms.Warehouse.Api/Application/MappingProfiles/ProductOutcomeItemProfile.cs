using AutoMapper;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Commands.OutcomeItem;
using Dms.Warehouse.Domain.Entities;

namespace Dms.Warehouse.Api.Application.MappingProfiles
{
    public class ProductOutcomeItemProfile : Profile
    {
        public ProductOutcomeItemProfile()
        {
            CreateMap<CreateOutcomeItemCommand, OutcomeItem>();
            CreateMap<UpdateOutcomeItemCommand, OutcomeItem>();
            CreateMap<OutcomeItem, OutcomeItemModel>();
        }
    }
}
