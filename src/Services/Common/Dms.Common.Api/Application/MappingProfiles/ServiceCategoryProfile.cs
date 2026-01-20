using AutoMapper;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.ServiceCategory;
using Dms.Common.Domain.Entities;

namespace Dms.Common.Api.Application.MappingProfiles
{
    public class ServiceCategoryProfile : Profile
    {
        public ServiceCategoryProfile()
        {
            CreateMap<CreateServiceCategoryCommand, ServiceCategory>();
            CreateMap<UpdateServiceCategoryCommand, ServiceCategory>();
            CreateMap<ServiceCategory, ServiceCategoryModel>();
        }
    }
}
