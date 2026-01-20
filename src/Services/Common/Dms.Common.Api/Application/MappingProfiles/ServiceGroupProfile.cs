using AutoMapper;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Entities;

namespace Dms.Common.Api.Application.MappingProfiles
{
    public class ServiceGroupProfile : Profile
    {
        public ServiceGroupProfile()
        {
            CreateMap<ServiceGroup, ServiceGroupModel>()
                .ForMember(f => f.DentalServices, opt => opt.MapFrom(m => m.DentalServiceGroups.Select(s => s.DentalService)));
            //.AfterMap((entity, viewModel) =>
            //{
            //    if (entity.DentalServiceGroups.Any())
            //    {
            //        viewModel.DentalServices = new List<DentalServiceModel>();
            //        foreach (var item in m.DentalServiceGroups)
            //        {
            //            viewModel.DentalServices.Add(new DentalServiceModel
            //            {
            //                Code = item.DentalService.Code,
            //                NameKa = item.DentalService.NameKa,
            //                NameUz = item.DentalService.NameUz,
            //                NameRu = item.DentalService.NameRu,
            //                Name = item.DentalService.Name
            //            });
            //        }
            //    }
            //});
        }
    }
}
