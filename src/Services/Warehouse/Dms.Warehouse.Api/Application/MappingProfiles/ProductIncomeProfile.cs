using AutoMapper;
using Dms.Warehouse.Contracts.Models;
using Dms.Warehouse.Domain.Commands.Income;
using Dms.Warehouse.Domain.Entities;

namespace Dms.Warehouse.Api.Application.MappingProfiles
{
    public class ProductIncomeProfile : Profile
    {
        public ProductIncomeProfile()
        {
            CreateMap<CreateIncomeCommand, Income>();
            CreateMap<UpdateIncomeCommand, Income>();
            CreateMap<Income, IncomeModel>();
        }
    }
}
