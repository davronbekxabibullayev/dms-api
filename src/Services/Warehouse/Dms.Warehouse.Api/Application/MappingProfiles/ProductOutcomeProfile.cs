using AutoMapper;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Commands.Outcome;
using Dms.Warehouse.Domain.Entities;

namespace Dms.Warehouse.Api.Application.MappingProfiles
{
    public class ProductOutcomeProfile : Profile
    {
        public ProductOutcomeProfile()
        {
            CreateMap<CreateOutcomeCommand, Outcome>();
            CreateMap<UpdateOutcomeCommand, Outcome>();
            CreateMap<Outcome, OutcomeModel>();
        }
    }
}
