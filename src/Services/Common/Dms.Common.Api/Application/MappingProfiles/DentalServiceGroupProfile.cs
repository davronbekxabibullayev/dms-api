using AutoMapper;
using Dms.Common.Contracts.Models;
using Dms.Common.Domain.Commands.ServiceCategory;
using Dms.Common.Domain.Commands.ServiceGroup;
using Dms.Common.Domain.Entities;

namespace Dms.Common.Api.Application.MappingProfiles
{
    public class DentalServiceGroupProfile : Profile
    {
        public DentalServiceGroupProfile()
        {
            CreateMap<CreateServiceGroupCommand, ServiceGroup>();
            CreateMap<UpdateServiceGroupCommand, ServiceGroup>();
            CreateMap<ServiceGroup, ServiceGroupModel>();
        }
    }
}
