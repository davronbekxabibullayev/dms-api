using AutoMapper;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.DentalService;
using Dms.Common.Domain.Entities;

namespace Dms.Common.Api.Application.MappingProfiles
{
    public class DentalServiceProfile : Profile
    {
        public DentalServiceProfile()
        {

            CreateMap<DentalService, DentalServiceModel>()
                .ForMember(f => f.CurrentPrice, opt => opt.MapFrom(m => m.DentalServicePrices.OrderByDescending(o => o.FromDate).FirstOrDefault() == null ? 0 : m.DentalServicePrices.OrderByDescending(o => o.FromDate).FirstOrDefault().Amount));
            CreateMap<DentalServiceModel, DentalService>();
            CreateMap<DentalService, CreateDentalServiceCommand>();
            CreateMap<CreateDentalServiceCommand, DentalService>();
            CreateMap<UpdateDentalServiceCommand, DentalService>();
        }
    }
}
